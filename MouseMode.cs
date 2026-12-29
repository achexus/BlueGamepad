using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Studio {
    [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    static void UsePhysicalPixels(){
        try{SetProcessDpiAwarenessContext(new IntPtr(-4));}
        catch(EntryPointNotFoundException){SetProcessDPIAware();}
    }
    sealed class PadMouse {
        [DllImport("user32.dll")] static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
        public Action<uint,int,int,int> Mouse;
        public Action<int,bool> Key=(k,down)=>keybd_event((byte)k,0,((k>=37&&k<=40)?1u:0u)|(down?0u:2u),UIntPtr.Zero);
        int previous,held;
        double dx,dy,wheel,zoom;
        public bool active;
        static int Step(double input,double speed,ref double remainder){
            double v=(Math.Abs(input)/32767-.19)/.81;
            if(v<=0){remainder=0;return 0;}
            remainder+=Math.Sign(input)*v*v*speed;
            int n=(int)remainder;remainder-=n;return n;
        }
        void Tap(int k){Key(k,true);Key(k,false);}
        void Control(Action action){
            bool temp=(held&64)==0 && (System.Windows.Forms.Control.ModifierKeys&Keys.Control)==0;
            if(temp)Key(17,true);
            try{action();}finally{if(temp)Key(17,false);}
        }
        static readonly int[] arrows={38,40,37,39};
        void Hold(int next){
            int change=held^next;
            if((change&64)!=0)Key(17,(next&64)!=0);
            for(int i=0;i<4;i++)if((change&(1<<i))!=0)Key(arrows[i],(next&(1<<i))!=0);
            if((change&4096)!=0)Mouse((next&4096)!=0?2u:4u,0,0,0);

            held=next;
        }
        public Action CancelClick,Keyboard;
        public PadKeys panel;
        bool waitLeft,waitRight;
        int blocked;
        public void LeaveKeys(){
            panel=null;blocked=previous;
            waitLeft=waitRight=true;
        }
        bool menu;
        int direction;
        double repeat,lastX,lastY;
        void Move(XState r,double dt){
            double x=r.lx/32767.0,y=-r.ly/32767.0,len=Math.Sqrt(x*x+y*y);
            if(len<=.16){dx=dy=0;return;}
            double strength=(Math.Min(1,len)-.16)/.84;
            if(x*lastX+y*lastY<0){dx=dy=0;}
            lastX=x;lastY=y;
            double speed=900*strength;
            dx+=x/len*speed*dt;dy+=y/len*speed*dt;
            int mx=(int)dx,my=(int)dy;dx-=mx;dy-=my;
            if(mx!=0||my!=0)Mouse(1,mx,my,0);
        }
        public void Toggle(){
            if(active&&CancelClick!=null)CancelClick();
            if(menu)Tap(27);
            menu=false;direction=0;Hold(0);dx=dy=wheel=zoom=0;active=!active;
        }
        public void Feed(XState r,double dt){
            int now=r.bits|(r.lt>128?65536:0)|(r.rt>128?131072:0);
            blocked&=now;
            now&=~blocked;
            int edge=now&~previous;previous=now;
            if((edge&16)!=0){Toggle();return;}
            if(!active)return;
            if((edge&32)!=0||panel!=null&&(edge&8192)!=0){
                if(CancelClick!=null)CancelClick();
                Hold(0);dx=dy=wheel=zoom=0;
                if(menu)Tap(27);
                menu=false;direction=0;
                if(Keyboard!=null)Keyboard();
                return;
            }
            if(panel!=null){
                panel.Navigate(r,edge,dt);
                return;
            }
            if(waitLeft){
                waitLeft=(double)r.lx*r.lx+(double)r.ly*r.ly>5000*5000;
                r.lx=r.ly=0;
            }
            if(waitRight){
                waitRight=Math.Max(Math.Abs((int)r.rx),Math.Abs((int)r.ry))>5000;
                r.rx=r.ry=0;
            }
            if(menu&&(Math.Abs((int)r.lx)>12000||Math.Abs((int)r.ly)>12000)){
                menu=false;direction=0;
            }
            if(menu){
                if((edge&(8192|128|4096))!=0){
                    Tap((edge&4096)!=0?13:27);menu=false;direction=0;return;
                }
                int x=r.rx,y=r.ry;
                int k=Math.Max(Math.Abs(x),Math.Abs(y))<16000?0:
                    Math.Abs(y)>=Math.Abs(x)?(y>0?38:40):(x>0?39:37);
                repeat-=dt;
                if(k!=0&&(k!=direction||repeat<=0)){Tap(k);repeat=k==direction?.13:.38;}
                direction=k;return;
            }
            if((edge&128)!=0){
                Hold(0);Mouse(8,0,0,0);Mouse(16,0,0,0);menu=true;return;
            }
            // Only a new A press may start a drag after selecting a menu item.
            Hold((now&~4096) | ((held|edge)&now&4096));
            Move(r,dt);
            int scroll=Step(r.ry,13*dt,ref wheel),z=Step(r.rx,5*dt,ref zoom);
            if(scroll!=0)Mouse(2048,0,0,120*scroll);
            if(z!=0)Mouse(2049,0,0,120*z);
            if((edge&65536)!=0)Control(()=>Tap(67));
            if((edge&131072)!=0)Control(()=>Tap(86));
            if((edge&32768)!=0)Control(()=>Tap(65));
            if((edge&8192)!=0)Control(()=>Tap(90));
            if((edge&16384)!=0)Tap(8);
            if((edge&256)!=0)Control(()=>{Key(16,true);Tap(9);Key(16,false);});
            if((edge&512)!=0)Control(()=>Tap(9));
        }
    }
}
partial class Studio {
    PadMouse mouse;
    SecondPointer pointer;
    IntPtr standardPad;
    readonly Stopwatch mouseClock=new Stopwatch();
    void MousePanel(){
        uint id=SDL_GetJoystickID(pad);string path=file;
        Home();MousePicker(id,path);
    }
    void MouseHelp(){
        MessageBox.Show(this,T(
            "Sol analog   İmleç     •     L3   Ctrl\nA   Sol tık, çift tık veya basılı tutarak sürükle\nR3   Sağ tık     •     B veya R3   Menüyü kapat\nSağ analog   Kaydır / yakınlaştır, menüde gezin\nMenüde A   Seç     •     B   Menü dışında geri al\nYön tuşları   ↑ ↓ ← →\nLB / RB   Önceki / sonraki sekme\nLT / RT   Kopyala / yapıştır\nX   Geri sil     •     Y   Tümünü seç\nSelect   Klavyeyi aç / kapat\nKlavyede sol analog   Gezin   •   A   Yaz   •   B   Kapat\nX   Sil   •   Y   Boşluk   •   LB   Shift   •   RB   Enter\nStart   Duraklat / devam et\n\nPencereyi küçültebilirsin. İkinci imleç desteği uygulamaya göre değişir.",
            "Left stick   Pointer     •     L3   Ctrl\nA   Click, double-click or hold to drag\nR3   Right-click     •     B or R3   Close menu\nRight stick   Scroll / zoom or navigate menu\nA in menu   Select     •     B outside menu   Undo\nD-pad   ↑ ↓ ← →\nLB / RB   Previous / next tab\nLT / RT   Copy / paste\nX   Backspace     •     Y   Select all\nSelect   Toggle keyboard\nKeyboard   Left stick to move, A to type, B to close\nX   Delete   •   Y   Space   •   LB   Shift   •   RB   Enter\nStart   Pause / resume\n\nYou can minimize this window. Second pointer support varies by app."),T("Fare modu","Mouse mode"));
    }
    void RefreshMouse(){
        if(!mouse.active&&keyboard!=null)keyboard.Close();
        pointer.Visible=mouse.active;
        start.Text=mouse.active?T("Fare modunu kapat","Turn off mouse mode"):T("Duraklatıldı · Kapat","Paused · Turn off");
        status.Text=mouse.active?T("Fare açık  ·  Start ile duraklat","Mouse on  ·  Start to pause"):T("Start ile devam et","Press Start to resume");
    }
    void RunMouse(IntPtr handle){
        standardPad=handle;pointer=new SecondPointer();
        mouse=new PadMouse{Mouse=pointer.Dispatch,CancelClick=pointer.CancelClick,Keyboard=ToggleKeys};
        mouse.Toggle();mouseClock.Restart();
        foreach(Control c in Controls)if(c==list||c is ComboBox||c is Button&&c!=start&&c.Text==T("Yenile","Refresh"))c.Enabled=false;
        RefreshMouse();
    }
    void EndMouse(){
        if(mouse==null)return;
        if(mouse.active)mouse.Toggle();
        if(keyboard!=null){keyboard.Dispose();keyboard=null;}
        mouse=null;pointer.Dispose();pointer=null;
        if(standardPad!=IntPtr.Zero)SDL_CloseGamepad(standardPad);
        standardPad=IntPtr.Zero;
        if(pad!=IntPtr.Zero)SDL_CloseJoystick(pad);
        pad=IntPtr.Zero;live=false;
        foreach(Control c in Controls)if(c==list||c is ComboBox||c is Button&&c.Text==T("Yenile","Refresh"))c.Enabled=true;
    }
    void PollMouse(){
        SDL_UpdateJoysticks();
        if(SDL_JoystickConnected(pad)==0){EndMouse();Scan();return;}
        if(standardPad==IntPtr.Zero)frame=Read();
        bool was=mouse.active;
        double dt=Math.Min(.05,mouseClock.Elapsed.TotalSeconds);mouseClock.Restart();
        mouse.Feed(standardPad==IntPtr.Zero?BuildReport():StandardMouseReport(standardPad),dt);
        if(was!=mouse.active)RefreshMouse();
    }
}
partial class Studio {
    sealed class SecondPointer : Form {
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
        [DllImport("user32.dll")] static extern bool ScreenToClient(IntPtr h,ref Point p);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h,int msg,IntPtr w,IntPtr l);
        [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h,uint flag);
        [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
        protected override bool ShowWithoutActivation {get{return true;}}
        protected override CreateParams CreateParams {
            get{var c=base.CreateParams;c.ExStyle|=0x080800A0;return c;}
        }
        public SecondPointer(){
            FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
            StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;
            BackColor=TransparencyKey=Color.Magenta;
            Location=System.Windows.Forms.Cursor.Position;ClientSize=Cursors.Arrow.Size;
            arrow=new Bitmap(Width,Height);
            using(var g=Graphics.FromImage(arrow)){
                g.Clear(Color.Magenta);
                Cursors.Arrow.Draw(g,ClientRectangle);
            }
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
                Color c=arrow.GetPixel(x,y);
                if(c.G>150&&c.R>150&&c.B>150)arrow.SetPixel(x,y,Color.FromArgb(0,126,235));
                else if(c.G<60&&c.R<60&&c.B<60)arrow.SetPixel(x,y,Color.White);
            }
        }
        protected override void WndProc(ref Message msg){
            if(msg.Msg==0x84){msg.Result=(IntPtr)(-1);return;}
            base.WndProc(ref msg);
        }
        readonly Bitmap arrow;
        protected override void Dispose(bool disposing){
            if(disposing&&arrow!=null)arrow.Dispose();
            base.Dispose(disposing);
        }
        protected override void OnPaint(PaintEventArgs e){e.Graphics.DrawImageUnscaled(arrow,0,0);}
        readonly Stopwatch clicks=new Stopwatch();
        Point lastPoint;
        IntPtr lastTarget;
        int LeftDown(Point pos){
            Size box=SystemInformation.DoubleClickSize;
            if(clicks.IsRunning&&clicks.ElapsedMilliseconds<=SystemInformation.DoubleClickTime&&target==lastTarget
                &&Math.Abs(pos.X-lastPoint.X)<=box.Width/2&&Math.Abs(pos.Y-lastPoint.Y)<=box.Height/2){
                clicks.Reset();return 0x203;
            }
            lastPoint=pos;lastTarget=target;clicks.Restart();return 0x201;
        }
        IntPtr target;
        public bool IsOver(IntPtr window){return WindowFromPoint(Location)==window;}
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr order,int x,int y,int w,int height,uint flags);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder name,int size);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr h,uint msg,IntPtr w,IntPtr l,uint flags,uint timeout,out IntPtr result);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll")] static extern uint SendInput(uint count,Input[] inputs,int size);
        [StructLayout(LayoutKind.Sequential)]
        struct Input {
            public uint type;
            public MouseInput mouse;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct MouseInput {
            public int x,y;
            public uint data,flags,time;
            public UIntPtr extra;
        }
        static bool Tray(IntPtr root){
            var name=new System.Text.StringBuilder(128);
            GetClassName(root,name,name.Capacity);
            string cls=name.ToString();
            return cls=="Shell_TrayWnd"||cls=="Shell_SecondaryTrayWnd";
        }
        static int CaptionButton(IntPtr root,Point pos){
            IntPtr hit;
            var packed=(IntPtr)((pos.X&65535)|(pos.Y<<16));
            if(SendMessageTimeout(root,0x84,IntPtr.Zero,packed,2,50,out hit)==IntPtr.Zero)return 0;
            int code=hit.ToInt32();
            if(code==2||code==0||code==1){
                // DWM may report HTCAPTION across all three buttons.
                const int bytes=4+16+6*4+6*16;
                IntPtr info=Marshal.AllocHGlobal(bytes);
                try{
                    Marshal.Copy(new byte[bytes],0,info,bytes);
                    Marshal.WriteInt32(info,bytes);
                    if(SendMessageTimeout(root,0x33F,IntPtr.Zero,info,2,100,out hit)!=IntPtr.Zero){
                        for(int i=2;i<=5;i++){
                            if(i==4||(Marshal.ReadInt32(info,20+i*4)&0x8001)!=0)continue;
                            int off=44+i*16;
                            var rect=Rectangle.FromLTRB(Marshal.ReadInt32(info,off),Marshal.ReadInt32(info,off+4),
                                Marshal.ReadInt32(info,off+8),Marshal.ReadInt32(info,off+12));
                            if(rect.Contains(pos))return i==2?8:i==3?9:20;
                        }
                    }
                }finally{Marshal.FreeHGlobal(info);}
            }
            return code==8||code==9||code==20?code:0;
        }
        public static readonly int InputSize=Marshal.SizeOf(typeof(Input));
        static readonly System.Threading.SemaphoreSlim clickGate=new System.Threading.SemaphoreSlim(1,1);
        async System.Threading.Tasks.Task<bool> ShellClick(Point pos,bool right,IntPtr root){
            int token=clickToken;
            if(!await clickGate.WaitAsync(450))return false;
            Point previous=System.Windows.Forms.Cursor.Position;
            try{
                if(IsDisposed||token!=clickToken||Control.MouseButtons!=MouseButtons.None||
                    GetAncestor(WindowFromPoint(pos),2)!=root)return false;
                System.Windows.Forms.Cursor.Position=pos;
                // Allow Explorer to hit-test the new position before pressing.
                await System.Threading.Tasks.Task.Delay(35);
                if(IsDisposed||token!=clickToken||System.Windows.Forms.Cursor.Position!=pos||Control.MouseButtons!=MouseButtons.None
                    ||GetAncestor(WindowFromPoint(pos),2)!=root)return false;
                var batch=new[]{new Input{mouse=new MouseInput{flags=right?8u:2u}},new Input{mouse=new MouseInput{flags=right?16u:4u}}};
                uint sent=SendInput(2,batch,InputSize);
                if(sent==1)SendInput(1,new[]{batch[1]},InputSize);
                await System.Threading.Tasks.Task.Delay(55);
                return sent==2;
            }finally{
                if(System.Windows.Forms.Cursor.Position==pos)System.Windows.Forms.Cursor.Position=previous;
                clickGate.Release();
            }
        }
        async void TrayClick(Point pos,bool right){
            await ShellClick(pos,right,specialRoot);
        }
        int clickToken;
        bool suppressUp;
        public void CancelClick(){
            clickToken++;clicks.Reset();
            if(release==4||buttons==1&&Control.FromHandle(target) is Button){release=0;buttons=0;suppressUp=true;}
        }
        IntPtr specialRoot;
        int caption;
        uint release;
        Point pressedAt;
        bool SpecialClick(uint flag,Point pos){
            if(suppressUp&&flag==4){suppressUp=false;return true;}
            if(release!=0){
                if(flag==release){
                    release=0;
                    if(GetAncestor(WindowFromPoint(pos),2)!=specialRoot)return true;
                    if(caption==0){
                        TrayClick(pressedAt,flag==16);
                    }else if(CaptionButton(specialRoot,pos)==caption){
                        var own=Control.FromHandle(specialRoot) as Studio;
                        if(caption==20&&own!=null){own.BeginInvoke((Action)own.Close);return true;}
                        int cmd=caption==8?0xF020:caption==20?0xF060:IsZoomed(specialRoot)?0xF120:0xF030;
                        PostMessage(specialRoot,0x112,(IntPtr)cmd,IntPtr.Zero);
                    }
                }
                return true;
            }
            if(flag!=2&&flag!=8)return false;
            specialRoot=GetAncestor(target,2);
            if(specialRoot==IntPtr.Zero)return false;
            bool tray=Tray(specialRoot);
            caption=tray||flag!=2?0:CaptionButton(specialRoot,pos);
            if(!tray&&caption==0)return false;
            clicks.Reset();pressedAt=pos;release=flag==2?4u:16u;
            return true;
        }
        int buttons;
        public void Dispatch(uint flag,int x,int y,int data){
            if(flag==1){
                var p=new Point(Left+x,Top+y);
                var b=Screen.FromPoint(p).Bounds;
                // Keep the tip on screen even when the rest of the overlay extends below it.
                SetWindowPos(Handle,new IntPtr(-1),Math.Max(b.Left,Math.Min(b.Right-1,p.X)),
                    Math.Max(b.Top,Math.Min(b.Bottom-1,p.Y)),0,0,0x11);
            }
            Point pos=Location;
            bool wheel=flag==2048||flag==2049;
            bool down=flag==2||flag==8;
            if(buttons==0)target=WindowFromPoint(pos);
            if(buttons==0&&SpecialClick(flag,pos))return;
            if(target==IntPtr.Zero||target==Handle){buttons=0;return;}
            if(flag==2||flag==4){
                var local=Control.FromHandle(target) as Button;
                if(local!=null&&(local.FindForm() is Studio||local.FindForm() is PadKeys)){
                    buttons=flag==2?1:0;
                    if(flag==4&&WindowFromPoint(pos)==target&&local.Enabled)local.BeginInvoke((Action)local.PerformClick);
                    return;
                }
            }
            if(down&&buttons==0)SetForegroundWindow(GetAncestor(target,2));
            int msg=0x200;
            switch(flag){
                case 2:buttons|=1;msg=LeftDown(pos);break;
                case 4:buttons&=~1;msg=0x202;break;
                case 8:clicks.Reset();buttons|=2;msg=0x204;break;
                case 16:buttons&=~2;msg=0x205;break;
            }
            int state=buttons;
            if(wheel){msg=0x20A;state|=(data<<16)|(flag==2049?8:0);}
            else if(!ScreenToClient(target,ref pos)){buttons=0;return;}
            PostMessage(target,msg,(IntPtr)state,(IntPtr)((pos.X&65535)|(pos.Y<<16)));
        }
    }
}
partial class Studio {
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)] static extern byte SDL_IsGamepad(uint id);
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)] static extern IntPtr SDL_OpenGamepad(uint id);
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)] static extern void SDL_CloseGamepad(IntPtr handle);
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)] static extern byte SDL_GetGamepadButton(IntPtr handle,int button);
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)] static extern short SDL_GetGamepadAxis(IntPtr handle,int axis);
    static readonly int[] standardButtons={0,1,2,3,11,14,12,13,9,10,-1,-1,4,6,7,8};
    static XState StandardMouseReport(IntPtr handle){
        var r=new XState();
        for(int i=0;i<16;i++)if(standardButtons[i]>=0&&SDL_GetGamepadButton(handle,standardButtons[i])!=0)r.bits|=masks[i];
        r.lx=SDL_GetGamepadAxis(handle,0);r.ly=(short)Math.Min(32767,-SDL_GetGamepadAxis(handle,1));
        r.rx=SDL_GetGamepadAxis(handle,2);r.ry=(short)Math.Min(32767,-SDL_GetGamepadAxis(handle,3));
        r.lt=(byte)(SDL_GetGamepadAxis(handle,4)>>7);r.rt=(byte)(SDL_GetGamepadAxis(handle,5)>>7);
        return r;
    }
    void MousePicker(uint preferred=0,string pathHint=null){
        Devices(null,false,true);
        if(preferred!=0)for(int j=0;j<list.Items.Count;j++)if(((Device)list.Items[j]).id==preferred)list.SelectedIndex=j;
        start.Dispose();
        var profiles=new ComboBox{Bounds=new Rectangle(241+ox,353+oy,494,34),DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=T("Eşleme","Mapping"),Font=Font};
        Controls.Add(profiles);
        var paths=new System.Collections.Generic.List<string>();
        EventHandler update=(s,e)=>{
            profiles.Items.Clear();paths.Clear();
            var d=list.SelectedItem as Device;
            profiles.Visible=d!=null;
            if(d==null)return;
            if(SDL_IsGamepad(d.id)!=0){profiles.Items.Add(T("Doğrudan kullan","Use directly"));paths.Add(null);}
            try{
                if(System.IO.Directory.Exists(folder))foreach(string path in System.IO.Directory.GetFiles(folder,"*.pad")){
                    try{
                        var rows=ReadProfile(path);
                        if(rows[1]==d.guid&&Quality(rows)>0&&rows[18].StartsWith("a")&&rows[19].StartsWith("a")){
                            paths.Add(path);profiles.Items.Add(rows[0]);
                        }
                    }catch(Exception){continue;}
                }
            }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
            profiles.Items.Add(T("Yeni eşleme oluştur","Create a mapping"));profiles.SelectedIndex=0;
        };
        profiles.SelectedIndexChanged+=(s,e)=>start.Text=profiles.SelectedIndex<0?T("Devam et","Continue"):profiles.SelectedIndex==paths.Count?T("Eşleme oluştur","Create mapping"):T("Fare modunu aç","Open mouse mode");
        list.SelectedIndexChanged+=update;
        profiles.Disposed+=(s,e)=>list.SelectedIndexChanged-=update;
        start=Btn(T("Devam et","Continue"),412,405,268,()=>{
            if(mouse!=null){EndMouse();Scan();return;}
            var d=list.SelectedItem as Device;int i=profiles.SelectedIndex;
            if(d==null||i<0)return;
            if(i==paths.Count){DeviceNext();return;}
            if(!Connect())return;
            IntPtr handle=IntPtr.Zero;
            try{
                if(paths[i]==null){
                    handle=SDL_OpenGamepad(d.id);
                    if(handle==IntPtr.Zero){status.Text=T("Kol açılamadı. Yenile ve tekrar dene.","Cannot open controller. Refresh and retry.");return;}
                }else{
                    try{LoadFile(paths[i]);ClearCenter();}
                    catch(Exception){status.Text=T("Eşleme bu kolla uyumsuz.","Incompatible controller mapping.");return;}
                }
                RunMouse(handle);
            }finally{
                if(mouse==null){
                if(handle!=IntPtr.Zero)SDL_CloseGamepad(handle);
                SDL_CloseJoystick(pad);pad=IntPtr.Zero;live=false;Scan();}
            }
        },true);
        AcceptButton=start;start.Enabled=list.SelectedIndex>=0;
        Btn(T("Uygulamayı kapat","Exit app"),750,30,190,Close);
        Btn("ⓘ",689,405,46,MouseHelp).AccessibleName=T("Fare kontrolleri","Mouse controls");
        update(null,null);
        if(pathHint!=null&&paths.Contains(pathHint))profiles.SelectedIndex=paths.IndexOf(pathHint);
    }
}
partial class Studio {
    PadKeys keyboard;
    void ToggleKeys(){
        if(keyboard!=null){keyboard.Close();return;}
        var owner=mouse;
        var keys=new PadKeys(Screen.FromPoint(pointer.Location).WorkingArea);
        keyboard=owner.panel=keys;
        keys.FormClosed+=(s,e)=>{
            owner.LeaveKeys();
            if(keyboard==keys)keyboard=null;
            if(mouse==owner&&owner.active)pointer.Show();
        };
        pointer.Hide();
        keys.Show();
    }
    sealed class PadKeys:Form {
        protected override bool ShowWithoutActivation{get{return true;}}
        protected override CreateParams CreateParams{
            get{var cp=base.CreateParams;cp.ExStyle|=0x08000080;return cp;}
        }
        protected override void WndProc(ref Message m){
            if(m.Msg==0x21){m.Result=(IntPtr)3;return;}
            base.WndProc(ref m);
        }
        readonly Button[,] grid=new Button[5,12];
        int column=5,line=2,move;
        double delay;
        bool shift;
        public Button Selected{get{return grid[line,column];}}
        void Highlight(){
            Selected.BackColor=Color.FromArgb(26,103,242);
            Selected.FlatAppearance.BorderColor=Color.White;
            Selected.FlatAppearance.BorderSize=2;
        }
        public void Navigate(XState state,int edge,double dt){
            int x=state.lx,y=state.ly;
            int magnitude=Math.Max(Math.Abs(x),Math.Abs(y));
            int next=0;
            if(magnitude>=(move==0?15500:9500)){
                int ax=Math.Abs(x),ay=Math.Abs(y);
                bool horizontal=move==1||move==2?ax*5>=ay*4:move==0?ax>=ay:ax*4>ay*5;
                next=horizontal?(x>0?1:2):(y>0?3:4);
            }
            delay-=dt;
            if(next!=0&&(next!=move||delay<=0)){
                var old=Selected;
                old.BackColor=Color.FromArgb(49,67,94);
                old.FlatAppearance.BorderSize=0;
                if(next<=2){
                    do{column=(column+(next==1?1:11))%12;}while(Selected==old);
                }else line=(line+(next==3?4:1))%5;
                Highlight();
                delay=next!=move?.33:magnitude>27000?.095:.16;
            }
            move=next;
            if((edge&4096)!=0)Selected.PerformClick();
            else if((edge&16384)!=0)grid[4,8].PerformClick();
            else if((edge&32768)!=0)grid[4,2].PerformClick();
            else if((edge&256)!=0)grid[4,0].PerformClick();
            else if((edge&512)!=0)grid[4,10].PerformClick();
        }
        static readonly string[] rows={"1234567890-=","qwertyuıopğü","asdfghjklşi","zxcvbnmöç.,?"};
        static readonly string[] upper={"!@#$%&*()_+:","QWERTYUIOPĞÜ","ASDFGHJKLŞİ","ZXCVBNMÖÇ;:/"};
        public PadKeys(Rectangle area){
            FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;
            StartPosition=FormStartPosition.Manual;AutoScaleMode=AutoScaleMode.None;
            BackColor=Color.FromArgb(26,36,54);ClientSize=new Size(688,296);
            Location=new Point(area.Left+(area.Width-Width)/2,area.Bottom-Height-10);
            for(int j=0;j<rows.Length;j++)for(int i=0;i<rows[j].Length;i++){
                int row=j,col=i;
                Button btn=Add(rows[j][i].ToString(),i,j,1);
                btn.Click+=(s,e)=>Type((shift?upper:rows)[row][col]);
                btn.Tag=j*16+i;
            }
            Add("×",11,2,1).Click+=(s,e)=>Close();
            Add("Shift",0,4,2).Click+=(s,e)=>{
                shift=!shift;
                foreach(Control b in Controls)if(b is Button&&b.Tag!=null){
                    int n=(int)b.Tag;b.Text=(shift?upper:rows)[n/16][n%16].ToString();
                }
            };
            Add("Space",2,4,6).Click+=(s,e)=>Type(' ');
            Add("⌫",8,4,2).Click+=(s,e)=>SendKeys.SendWait("{BACKSPACE}");
            Add("Enter",10,4,2).Click+=(s,e)=>SendKeys.SendWait("{ENTER}");
            Controls.Add(new Label{Bounds=new Rectangle(10,251,668,35),ForeColor=Color.White,TextAlign=ContentAlignment.MiddleCenter,
                Text=en?"A  Type    B  Close    X  Delete    Y  Space    LB  Shift    RB  Enter":"A  Yaz    B  Kapat    X  Sil    Y  Boşluk    LB  Shift    RB  Enter"});
            Highlight();
        }
        Button Add(string label,int x,int y,int width){
            var b=new Button{Text=label,UseMnemonic=false,FlatStyle=FlatStyle.Flat,TabStop=false,
                Bounds=new Rectangle(10+x*56,10+y*48,width*56-4,44),ForeColor=Color.White,
                BackColor=Color.FromArgb(49,67,94),Font=SystemFonts.MessageBoxFont};
            b.FlatAppearance.BorderSize=0;
            for(int i=x;i<x+width;i++)grid[y,i]=b;
            Controls.Add(b);return b;
        }
        [StructLayout(LayoutKind.Explicit,Size=40)]
        struct UnicodeInput{
            [FieldOffset(0)] public uint type;
            [FieldOffset(10)] public ushort scan;
            [FieldOffset(12)] public uint flags;
        }
        [DllImport("user32.dll")] static extern uint SendInput(uint n,UnicodeInput[] data,int size);
        void Type(char c){
            var data=new[]{new UnicodeInput{type=1,scan=c,flags=4},new UnicodeInput{type=1,scan=c,flags=6}};
            if(SendInput(2,data,40)!=2)System.Media.SystemSounds.Beep.Play();
        }
    }
}
