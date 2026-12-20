using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Diagnostics;

partial class Studio {
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]
    static extern uint SDL_GetJoystickID(IntPtr joystick);
    [DllImport("winmm.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    static extern uint timeEndPeriod(uint ms);

    // Poll on the SDL owner thread. Never queue more than one outstanding sample.
    sealed class Pulse : IDisposable {
        readonly Studio owner;
        [DllImport("kernel32.dll",EntryPoint="CreateWaitableTimerExW",ExactSpelling=true)]
        static extern IntPtr CreateTimer(IntPtr attrs,IntPtr name,uint flags,uint access);
        [DllImport("kernel32.dll")]
        static extern bool SetWaitableTimer(IntPtr handle,ref long due,int period,IntPtr callback,IntPtr arg,bool resume);
        [DllImport("kernel32.dll")]
        static extern uint WaitForSingleObject(IntPtr handle,uint timeout);
        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr handle);
        public sealed class Clock : IDisposable {
            IntPtr handle=CreateTimer(IntPtr.Zero,IntPtr.Zero,2,0x100002);
            public void Wait(){
                long due=-10000;
                if(handle==IntPtr.Zero||!SetWaitableTimer(handle,ref due,0,IntPtr.Zero,IntPtr.Zero,false)||WaitForSingleObject(handle,20)!=0)
                    System.Threading.Thread.Sleep(1);
            }
            public void Dispose(){if(handle!=IntPtr.Zero)CloseHandle(handle);handle=IntPtr.Zero;}
        }
        System.Threading.Thread worker;
        void Loop(){
            using(var clock=new Clock())while(!closed){clock.Wait();Post(null);}
        }
        volatile bool closed;
        int queued;
        readonly bool resolution;
        public Pulse(Studio s){
            owner=s;resolution=timeBeginPeriod(1)==0;
            try{worker=new System.Threading.Thread(Loop){IsBackground=true};worker.Start();}
            catch{Dispose();throw;}
        }
        void Post(object state){
            if(closed||System.Threading.Interlocked.Exchange(ref queued,1)!=0)return;
            try{owner.BeginInvoke((Action)Run);}catch(InvalidOperationException){System.Threading.Interlocked.Exchange(ref queued,0);}
        }
        void Run(){
            try{if(!closed)owner.Sample();}
            finally{System.Threading.Interlocked.Exchange(ref queued,0);}
        }
        public void Dispose(){
            if(closed)return;
            closed=true;if(worker!=null&&worker.IsAlive)worker.Join(60);
            if(resolution)timeEndPeriod(1);
        }
    }
    Pulse pulse;
    Studio peer;
    XState previousSent;
    bool sent;
    int submissions;
    // A second independent mapping, SDL handle and XInput target, under the session lock.
    Studio(bool second){tick.Stop();}
    void DropPeer(){
        var other=peer;peer=null;
        if(other==null)return;
        other.Stop();
        if(other.pad!=IntPtr.Zero)SDL_CloseJoystick(other.pad);
        other.pad=IntPtr.Zero;other.tick.Dispose();other.controllerArt.Dispose();other.list.Dispose();other.projects.Dispose();other.title.Dispose();other.Dispose();
    }
    void AddPeer(uint id,string path){
        if(NativeSlot(id)>=0||peer!=null||id==0||id==SDL_GetJoystickID(pad)||!live||SDL_JoystickConnected(pad)==0)throw new InvalidOperationException();
        peer=new Studio(true);
        try{
            peer.guid=GuidOf(id);peer.pad=SDL_OpenJoystick(id);
            if(peer.pad==IntPtr.Zero||peer.pad==pad)throw new InvalidOperationException();
            peer.nb=SDL_GetNumJoystickButtons(peer.pad);peer.na=SDL_GetNumJoystickAxes(peer.pad);peer.nh=SDL_GetNumJoystickHats(peer.pad);
            peer.live=true;peer.frame=peer.Read();peer.LoadFile(path);
            if(!Supported(peer.map))throw new FormatException();RememberOthers();
        }catch{DropPeer();throw;}
    }
    void Sample(){
        if((!session&&xbox==null)||!live||polling)return;
        SDL_UpdateJoysticks();
        if(!session&&SDL_JoystickConnected(pad)==0){Poll();return;}
        if(intervals!=null){
            long now=Stopwatch.GetTimestamp();
            if(lastSample!=0)intervals.Add((now-lastSample)*1000.0/Stopwatch.Frequency);
            lastSample=now;
        }
        if(session){PairSample();return;}
        ReadInto(frame);Push();
    }
    void PairDialog(){
        if(!live||xbox!=null||!Supported(map))return;
        if(NativePad()){hint=T("Önce USB Gamepad projesini aç. Xbox doğrudan çalışır.","Open the USB pad project first. Xbox works directly.");UpdateText();return;}
        int token=generation;
        using(var dialog=new Form{Text=T("İki oyuncu","Two players"),BackColor=paper,Font=new Font("Segoe UI",11),ClientSize=new Size(520,330),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
            var devices=new ComboBox{Bounds=new Rectangle(28,105,464,34),DropDownStyle=ComboBoxStyle.DropDownList};
            var profiles=new ComboBox{Bounds=new Rectangle(28,187,464,34),DropDownStyle=ComboBoxStyle.DropDownList};
            var go=new KeyButton{main=true,Text=T("İkisini başlat","Start both"),Enabled=false,Bounds=new Rectangle(307,263,185,41)};
            var refresh=new KeyButton{Text=T("Yenile","Refresh"),Bounds=new Rectangle(28,263,125,41)};
            var note=new Label{Bounds=new Rectangle(28,222,464,35),ForeColor=muted};
            dialog.Controls.AddRange(new Control[]{devices,profiles,go,refresh,note,
                new Label{Text=T("1. oyuncu   ·   ","Player 1   ·   ")+project,AutoEllipsis=true,Bounds=new Rectangle(28,22,464,34),ForeColor=blue},
                new Label{Text=T("2. oyuncunun kolu","Player 2 controller"),Bounds=new Rectangle(28,75,464,26)},
                new Label{Text=T("2. oyuncunun eşlemesi","Player 2 mapping"),Bounds=new Rectangle(28,155,464,26)}});
            var paths=new List<string>();
            profiles.SelectedIndexChanged+=(o,e)=>go.Enabled=profiles.SelectedIndex>=0;
            devices.SelectedIndexChanged+=(o,e)=>{
                profiles.Items.Clear();paths.Clear();go.Enabled=false;
                var d=devices.SelectedItem as Device;if(d==null)return;
                bool native=NativeSlot(d.id)>=0;
                profiles.Enabled=!native;
                go.Text=native?"USB + Xbox":T("İkisini başlat","Start both");
                if(native){
                    profiles.Items.Add(T("Doğrudan · Yeni çıkış oluşturulmaz","Direct · No extra output"));profiles.SelectedIndex=0;
                    note.Text=T("Yalnız USB Gamepad sanal Xbox olur.","Only the USB pad gets a virtual Xbox.");return;
                }
                string[] available;
                try{available=Directory.GetFiles(folder,"*.pad");}
                catch(Exception){note.Text=T("Proje klasörü okunamadı.","Cannot read projects.");return;}
                foreach(var path in available){
                    try{var rows=ReadProfile(path);if(rows[1]==d.guid){paths.Add(path);profiles.Items.Add(rows[0]);}}catch(Exception){}
                }
                if(paths.Count==1)profiles.SelectedIndex=0;
                note.Text=paths.Count==0?T("Önce bu kol için proje oluştur.","Create a project for this pad first."):"";
            };
            refresh.Click+=(o,e)=>{
                devices.Items.Clear();profiles.Items.Clear();go.Enabled=false;
                SDL_UpdateJoysticks();int count;var ptr=SDL_GetJoysticks(out count);
                try{for(int j=0;ptr!=IntPtr.Zero&&j<count;j++){
                    uint id=(uint)Marshal.ReadInt32(ptr,j*4);if(id==SDL_GetJoystickID(pad))continue;
                    devices.Items.Add(new Device{id=id,guid=GuidOf(id),name=DeviceCaption(id,j+1)});
                }}finally{if(ptr!=IntPtr.Zero)SDL_free(ptr);}
                note.Text=devices.Items.Count==0?T("İkinci kolu bağla ve yenile.","Connect a second pad and refresh."):"";
                if(devices.Items.Count==1)devices.SelectedIndex=0;
            };
            go.Click+=(o,e)=>{
                if(!live||generation!=token){dialog.Close();return;}
                try{
                    uint selected=((Device)devices.SelectedItem).id;
                    if(NativeSlot(selected)>=0){StartMixed(selected);dialog.Close();SessionScreen();return;}
                    AddPeer(selected,paths[profiles.SelectedIndex]);
                    OpenBus();
                    hint=T("İki oyuncu etkin   ·   ","Two players active   ·   ")+project+"  +  "+peer.project;
                    dialog.Close();SessionScreen();
                }catch{Stop();note.Text=T("Eşlemeyi, sürücüyü ve iki boş Xbox yuvasını kontrol et.","Check mapping, driver and two free Xbox slots.");}
            };
            dialog.Shown+=(o,e)=>refresh.PerformClick();dialog.ShowDialog(this);
        }
    }
    void DualTest(){
        byte[] desc=new byte[136];desc[0]=136;desc[12]=6;desc[14]=13;desc[18]=1;
        uint second=SDL_AttachVirtualJoystick(desc);uint third=SDL_AttachVirtualJoystick(desc);
        try{
            bool rejected=false;try{AddPeer(SDL_GetJoystickID(pad),file);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"duplicate source");AddPeer(second,file);OpenBus();SessionScreen();
            for(int j=0;j<60&&(echo.slot<0||peer.echo.slot<0);j++){Sample();System.Threading.Thread.Sleep(25);}
            int a=echo.slot,b=peer.echo.slot;
            Check(a>=0&&b>=0&&a!=b,"distinct slots");
            File.AppendAllText("XInput.txt","Two players "+a+" / "+b+Environment.NewLine);
            SDL_SetJoystickVirtualButton(pad,0,1);SDL_SetJoystickVirtualHat(peer.pad,0,2);Sample();
            MinimizePair();Sample();Check(!Visible&&tray.Visible,"tray");RestorePair();SessionText();Shot("Playing");External(a,"4096,0,0,0,0,0,0");External(b,"8,0,0,0,0,0,0");
            SDL_SetJoystickVirtualButton(pad,0,0);SDL_SetJoystickVirtualHat(peer.pad,0,0);
            SDL_SetJoystickVirtualAxis(peer.pad,0,32767);Sample();
            External(a,"0,0,0,0,0,0,0");External(b,"0,0,0,32767,0,0,0");
            SessionText();Shot("Players");
            SDL_SetJoystickVirtualAxis(peer.pad,0,0);Sample();System.Threading.Thread.Sleep(60);
            var outsider=SDL_OpenJoystick(third);
            BeginCheck();Check(isolation.IsRunning,"watch third");
            Watch(true);Check(!detected&&!changed&&!invalid,"no false pass");
            BeginCheck();Check(isolation.IsRunning,"watch again");
            try{
                Check(outsider!=IntPtr.Zero&&outsider!=pad&&outsider!=peer.pad,"independent third source");
                for(int i=0;i<256;i++){
                    SDL_SetJoystickVirtualButton(outsider,0,(byte)(i%2));
                    SDL_SetJoystickVirtualAxis(outsider,0,(short)(i%2==0?32767:-32767));
                    SDL_SetJoystickVirtualHat(outsider,0,(byte)(1<<(i%4)));Sample();
                    Check(SDL_GetJoystickHat(outsider,0)==(1<<(i%4)),"external input");
                    Watch(false);Check(!BuildReport().Active()&&peer.BuildReport().lx==0&&peer.BuildReport().bits==0,"isolation");
                }
                Watch(true);Check(detected&&!invalid&&!changed,"isolation ok");SessionText();Shot("Isolated");
                External(a,"0,0,0,0,0,0,0");External(b,"0,0,0,0,0,0,0");
                BeginCheck();SDL_SetJoystickVirtualButton(outsider,0,0);SDL_SetJoystickVirtualButton(pad,0,1);Sample();
                System.Threading.Thread.Sleep(50);Watch(true);Check(detected&&changed,"detect interference");
                SDL_SetJoystickVirtualButton(pad,0,0);Sample();
                File.AppendAllText("XInput.txt","PASS unrelated third SDL input x256"+Environment.NewLine);
            }finally{SDL_CloseJoystick(outsider);SDL_DetachVirtualJoystick(third);third=0;}
            int before=submissions+peer.submissions;
            for(int i=0;i<500;i++)Sample();
            Check(before==submissions+peer.submissions,"idle suppression");
            foreach(bool fast in new[]{false,true}){
            var values=intervals=new List<double>();lastSample=0;
            using(var legacy=new Timer{Interval=15}){
            legacy.Tick+=(o,e)=>Sample();
            if(fast)pulse=new Pulse(this);else legacy.Start();
            using(var wait=new Timer{Interval=1500})
            using(var pump=new Form{Opacity=0,ShowInTaskbar=false}){
                wait.Tick+=(o,e)=>pump.Close();wait.Start();pump.ShowDialog(this);
            }
            intervals=null;
            if(fast){pulse.Dispose();pulse=null;}else legacy.Stop();}
            values.Sort();Check(values.Count>10,"pulse "+values.Count+" handle="+IsHandleCreated+" session="+session+" visible="+Visible);
            File.AppendAllText("XInput.txt",(fast?"fast":"15ms timer")+" dual sample intervals ms n="+values.Count+" median="+values[values.Count/2].ToString("F3")+" p95="+values[values.Count*95/100].ToString("F3")+Environment.NewLine);
            }
            SDL_DetachVirtualJoystick(second);second=0;Sample();Check(peer==null&&xbox!=null,"surviving player");
            External(b,"absent");External(a,"0,0,0,0,0,0,0");
            EndSession();
            IntPtr original=pad;uint first=SDL_AttachVirtualJoystick(desc);
            try{
                pad=SDL_OpenJoystick(first);second=SDL_AttachVirtualJoystick(desc);
                AddPeer(second,file);OpenBus();SessionScreen();
                for(int j=0;j<60&&(echo.slot<0||peer.echo.slot<0);j++){Sample();System.Threading.Thread.Sleep(25);}
                a=echo.slot;b=peer.echo.slot;Check(a>=0&&b>=0&&a!=b,"restart slots");
                SDL_DetachVirtualJoystick(first);first=0;Sample();
                Check(firstGone&&peer!=null&&peer.xbox!=null,"surviving second");
                SDL_SetJoystickVirtualButton(peer.pad,0,1);Sample();
                External(a,"absent");External(b,"4096,0,0,0,0,0,0");
                File.AppendAllText("XInput.txt","PASS player 2 survives"+Environment.NewLine);
            }finally{
                Stop();SDL_CloseJoystick(pad);pad=original;frame=Read();
                if(first!=0)SDL_DetachVirtualJoystick(first);Review();
            }
        }finally{Stop();if(third!=0)SDL_DetachVirtualJoystick(third);if(second!=0)SDL_DetachVirtualJoystick(second);}
    }
    long lastSample;List<double> intervals;
}
