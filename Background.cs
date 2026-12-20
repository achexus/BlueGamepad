using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

partial class Studio {
    const string LockName=@"Local\BlueGamepad.Output.v1";
    System.Threading.Mutex outputLock;
    void AcquireOutput(){
        bool owner;
        var gate=new System.Threading.Mutex(true,LockName,out owner);
        if(!owner){gate.Dispose();throw new InvalidOperationException("Output busy");}
        outputLock=gate;
    }
    void ReleaseOutput(){
        if(outputLock==null)return;
        outputLock.ReleaseMutex();outputLock.Dispose();outputLock=null;
    }
    string Snapshot(){
        var bindings=Exclusive();
        for(int i=0;i<4;i++)if(adjusted[i]!=null)bindings[16+i]=adjusted[i];
        return new Model{title="Blue Gamepad",device=guid,shape=Shape(),binds=bindings}.Pack();
    }
    async void LaunchBackground(){
        if(!live||xbox!=null||testing)return;
        if(MessageBox.Show(this,T("Çıkış ayrı süreçte çalışır. Durdurmak için bildirim alanındaki simgeye sağ tıkla. Başlatılsın mı?","Output runs separately. Right-click the tray icon to stop it. Start?"),"Blue Gamepad",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        if(!live||home)return;
        int token=generation;
        string message=T("Başlatılamadı. Tek eşleşen kol ve boş bir Xbox yuvası gerekli.","Start failed. Check controller identity and Xbox availability.");
        try{
            var config=Snapshot();
            using(var p=Process.Start(new ProcessStartInfo(Application.ExecutablePath,"--background"){
                WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory,UseShellExecute=false,
                RedirectStandardInput=true,RedirectStandardOutput=true,CreateNoWindow=true})){
                p.StandardInput.Write(Convert.ToBase64String(Encoding.UTF8.GetBytes(config)));
                p.StandardInput.Close();
                string reply=await p.StandardOutput.ReadLineAsync();
                if(reply=="READY")message=T("Arka plan etkin. Pencereyi kapatabilirsin. Ayarlar oturum boyunca sabit.","Background active. You can close this window. Settings are fixed for this session.");
                if(reply=="BUSY")message=T("Çıkış zaten açık. Bildirim alanından durdur.","Output already active. Stop it from the tray.");
            }
        }catch(Exception){}
        if(!IsDisposed&&generation==token){hint=message;UpdateText();}
    }
    uint UniqueSource(string device){
        SDL_UpdateJoysticks();int count;var ptr=SDL_GetJoysticks(out count);
        try{
            if(ptr==IntPtr.Zero)return 0;
            uint candidate=0;
            for(int n=0;n<count;n++){
                uint id=(uint)System.Runtime.InteropServices.Marshal.ReadInt32(ptr,4*n);
                if(GuidOf(id)!=device)continue;
                if(candidate!=0)return 0;
                candidate=id;
            }
            return candidate;
        }finally{if(ptr!=IntPtr.Zero)SDL_free(ptr);}
    }
    int Background(bool simulate){
        tick.Stop();bool quit=false;
        try{
            var line=Console.ReadLine();
            if(line==null||line.Length>6000)return 10;
            var model=Model.Parse(Encoding.UTF8.GetString(Convert.FromBase64String(line)));
            if(!Supported(model.binds))return 11;
            if(simulate){
                byte[] desc=new byte[136];desc[0]=136;desc[12]=6;desc[14]=13;desc[18]=1;
                uint temp=SDL_AttachVirtualJoystick(desc);if(temp==0)return 12;
                model.device=GuidOf(temp);
            }
            uint id=UniqueSource(model.device);if(id==0)return 13;
            pad=SDL_OpenJoystick(id);if(pad==IntPtr.Zero)return 14;
            nb=SDL_GetNumJoystickButtons(pad);na=SDL_GetNumJoystickAxes(pad);nh=SDL_GetNumJoystickHats(pad);
            if(Shape()!=model.shape)return 15;
            map=model.binds;frame=Read();live=true;
            try{OpenBus();}catch(InvalidOperationException){Console.WriteLine("BUSY");return 16;}
            if(xbox==null)return 17;
            using(var clock=new Pulse.Clock())
            using(var menu=new ContextMenuStrip())
            using(var icon=new NotifyIcon{Text="Blue Gamepad · Xbox",Icon=SystemIcons.Application,ContextMenuStrip=menu}){
                menu.Items.Add(T("Çıkışı durdur","Stop output"),null,(s,e)=>quit=true);
                icon.Visible=!simulate;
                var time=Stopwatch.StartNew();bool ready=false;
                while(!quit&&xbox!=null){
                    Application.DoEvents();SDL_UpdateJoysticks();
                    if(quit||SDL_JoystickConnected(pad)==0)break;
                    if(simulate)SDL_SetJoystickVirtualButton(pad,0,(byte)(time.ElapsedMilliseconds>=1500&&time.ElapsedMilliseconds<2300?1:0));
                    ReadInto(frame);Push();
                    if(!ready&&echo.slot>=0&&echo.phase>=0){Console.WriteLine("READY");Console.Out.Flush();ready=true;}
                    if(!ready&&time.ElapsedMilliseconds>4500)return 18;
                    if(simulate&&time.ElapsedMilliseconds>3000)return echo.phase==3?0:19;
                    clock.Wait();
                }
                return quit?0:20;
            }
        }catch(Exception){return 21;}
        finally{Stop();if(pad!=IntPtr.Zero)SDL_CloseJoystick(pad);pad=IntPtr.Zero;}
    }
}
