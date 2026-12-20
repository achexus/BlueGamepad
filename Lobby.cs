using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;

partial class Studio {
    [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]
    static extern IntPtr SDL_GetJoystickPathForID(uint id);
    static int SlotOf(string path){
        int n;
        return path!=null&&path.StartsWith("XInput#",StringComparison.OrdinalIgnoreCase)&&int.TryParse(path.Substring(7),out n)&&n>=0&&n<4?n:-1;
    }
    static int NativeSlot(uint id){return SlotOf(Utf(SDL_GetJoystickPathForID(id)));}
    static string DeviceCaption(uint id,int index){
        int slot=NativeSlot(id);
        return Utf(SDL_GetJoystickNameForID(id))+"   ·   "+(slot<0?index.ToString():"XInput "+(slot+1)+T(" (doğrudan)"," (direct)"));
    }
    bool NativePad(){return pad!=IntPtr.Zero&&NativeSlot(SDL_GetJoystickID(pad))>=0;}
    int direct=-1;
    uint nativeID;
    XState directState,virtualState;
    bool directOK,virtualOK;
    int[] BeforeSlots(){
        XState x;
        return Enumerable.Range(0,4).Where(i=>ReadXbox((uint)i,out x)==0).ToArray();
    }
    void QuickMixed(string name){
        try{
            Library();
            var path=files.Single(p=>ReadProfile(p)[0]==name);
            string device=ReadProfile(path)[1];Devices(path);
            var pads=list.Items.Cast<Device>().ToArray();
            var native=pads.Single(d=>NativeSlot(d.id)>=0);
            list.SelectedItem=pads.Single(d=>d.guid==device&&NativeSlot(d.id)<0);
            ResumeProject();
            if(!live||mode!=2||!Supported(map))return;
            StartMixed(native.id);SessionScreen();
        }catch{
            Home();Library();status.Text=T("USB projesini ve tek bir Xbox bağlantısını kontrol et.","Check USB profile and one existing Xbox pad.");
        }
    }
    void StartMixed(uint id){
        int slot=NativeSlot(id);
        if(!Supported(map)||slot<0||NativePad()||!BeforeSlots().Contains(slot)||SDL_JoystickConnected(pad)==0)throw new IOException();
        direct=slot;nativeID=id;
        OpenBus();
    }
    string StateText(XState s){
        var names=new[]{"A","B","X","Y","↑","→","↓","←","LB","RB","LT","RT","Back","Start","L3","R3"};
        var values=new List<string>();
        for(int i=0;i<masks.Length;i++)if((s.bits&masks[i])!=0)values.Add(names[i]);
        if(s.lt>45)values.Add("LT");if(s.rt>45)values.Add("RT");
        if(Math.Abs((int)s.lx)>8000||Math.Abs((int)s.ly)>8000)values.Add("L");
        if(Math.Abs((int)s.rx)>8000||Math.Abs((int)s.ry)>8000)values.Add("R");
        return values.Count==0?T("Giriş bekleniyor","Waiting for input"):string.Join("   ",values.Take(6));
    }
    void DirectText(){
        int slot=echo.slot;
        directOK=NativeSlot(nativeID)==direct&&ReadXbox((uint)direct,out directState)==0;
        virtualOK=slot>=0&&slot!=direct&&ReadXbox((uint)slot,out virtualState)==0;
        stateLabels[0].Text=virtualOK?T("Sanal Xbox   ·   ","Virtual Xbox   ·   ")+(slot+1):T("Çıkış bekleniyor","Waiting for output");
        stateLabels[1].Text=directOK?T("Doğrudan Xbox   ·   ","Direct Xbox   ·   ")+(direct+1):T("Bağlantı kesildi","Disconnected");
        activityLabels[0].Text=virtualOK?StateText(virtualState):"—";
        activityLabels[1].Text=directOK?StateText(directState):"—";
        testButton.Enabled=directOK&&virtualOK;
        testButton.Text=checkRoutes.Running?T("İptal","Cancel"):T("Girişleri sına","Test inputs");
        sessionNote.Text=!directOK?T("Fiziksel Xbox ayrıldı. USB çıkışı devam ediyor.","Xbox disconnected. USB output stays active."):
            checkRoutes.Message()!=""?checkRoutes.Message():T("Oyunda bu iki Xbox yuvasını kullan. USB Gamepad’i ayrıca seçme.","Use both Xbox slots in game. Do not assign the USB pad again.");
        if(paintClock.ElapsedMilliseconds>=32){paintClock.Restart();Invalidate(new Rectangle(ox+44,oy+186,886,181));}
    }
    void DirectMini(Graphics g,int x,XState s){
        for(int k=0;k<16;k++){
            float px=x+95+(xs[k]-60)*.4875f,py=199+(ys[k]-154)*.4875f;
            if(k==10||k==11)py=197;
            if((s.bits&masks[k])!=0||k==10&&s.lt>45||k==11&&s.rt>45)g.FillEllipse(Brushes.Gold,px-7,py-7,14,14);
            if(k>=14)g.FillEllipse(Brushes.Cyan,px-4+(k==14?s.lx:s.rx)/2800f,py-4-(k==14?s.ly:s.ry)/2800f,8,8);
        }
    }
    void SaveRoutes(){
        using(var dialog=new SaveFileDialog{FileName="BlueGamepad-routes.txt",Filter="TXT|*.txt"}){
            if(dialog.ShowDialog(this)!=DialogResult.OK||direct<0)return;
            try{
                var lines=new List<string>{"Blue Gamepad 0.10.0  ·  "+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    T("Proje  ·  ","Project  ·  ")+project,
                    T("USB → Sanal Xbox  ","USB → Virtual Xbox  ")+(virtualOK?(echo.slot+1).ToString():"—"),
                    T("Doğrudan Xbox  ","Direct Xbox  ")+(directOK?(direct+1).ToString():"—"),
                    T("Windows yuvaları  ·  ","Windows slots  ·  ")+string.Join(", ",BeforeSlots().Select(x=>x+1)),
                    "",T("Giriş testi","Input test"),
                    checkRoutes.Running?T("Tamamlanmadı","Incomplete"):checkRoutes.result==""?T("Yapılmadı","Not run"):checkRoutes.result,
                    "",T("Test başlangıcından itibaren değişimler (ilk 60)","Transitions since test start (first 60)")};
                lines.AddRange(checkRoutes.events);
                lines.Add("");lines.Add(T("Süreler gecikme ölçümü değildir. Bu test oyunun ham USB girişini okuyup okumadığını göstermez.","Times are relative to test start. This test cannot tell if a game also reads the raw USB device."));
                File.WriteAllLines(dialog.FileName,lines,System.Text.Encoding.UTF8);
            }
            catch(Exception){MessageBox.Show(T("Dosya yazılamadı.","Cannot save file."));}
        }
    }

    // Only allow IDs already present before the two virtual outputs existed.
    uint[] outsiders=new uint[0];
    readonly List<IntPtr> watching=new List<IntPtr>();
    readonly List<Frame> roots=new List<Frame>();
    readonly System.Diagnostics.Stopwatch isolation=new System.Diagnostics.Stopwatch();
    Button testButton;
    bool detected,changed,invalid;
    string finding="";
    XState initialOne,initialTwo;
    void RememberOthers(){
        SDL_UpdateJoysticks();int count;var ptr=SDL_GetJoysticks(out count);
        var ids=new List<uint>();
        try{for(int j=0;ptr!=IntPtr.Zero&&j<count;j++){
            uint id=(uint)System.Runtime.InteropServices.Marshal.ReadInt32(ptr,j*4);
            if(id!=SDL_GetJoystickID(pad)&&id!=SDL_GetJoystickID(peer.pad))ids.Add(id);
        }}finally{if(ptr!=IntPtr.Zero)SDL_free(ptr);}
        outsiders=ids.ToArray();
    }
    void CloseWatch(){
        isolation.Reset();
        foreach(var handle in watching)SDL_CloseJoystick(handle);
        watching.Clear();roots.Clear();
    }
    Frame OutsideState(IntPtr h){
        var f=new Frame();
        for(int j=0;j<SDL_GetNumJoystickAxes(h);j++)f["a"+j]=SDL_GetJoystickAxis(h,j);
        for(int j=0;j<SDL_GetNumJoystickButtons(h);j++)f["b"+j]=SDL_GetJoystickButton(h,j)*32767;
        for(int j=0;j<SDL_GetNumJoystickHats(h);j++)f["h"+j]=SDL_GetJoystickHat(h,j)*32767;
        return f;
    }
    void BeginCheck(){
        if(firstGone||peer==null||isolation.IsRunning)return;
        CloseWatch();detected=changed=invalid=false;
        if(echo.slot<0||peer.echo.slot<0||ReadXbox((uint)echo.slot,out initialOne)!=0||ReadXbox((uint)peer.echo.slot,out initialTwo)!=0||initialOne.Active()||initialTwo.Active()){
            finding=T("İki kolu bırakıp Xbox bağlantısını bekle.","Release both pads and wait for Xbox.");return;}
        foreach(var id in outsiders){
            var h=SDL_OpenJoystick(id);if(h==IntPtr.Zero)continue;
            watching.Add(h);roots.Add(OutsideState(h));
        }
        if(watching.Count==0){finding=T("Üçüncü kolu oturumdan önce bağla ve yeniden başlat.","Connect the third pad before starting the session.");return;}
        finding="";isolation.Restart();
    }
    static bool Different(XState a,XState b){
        return a.bits!=b.bits||Math.Abs(a.lt-b.lt)>12||Math.Abs(a.rt-b.rt)>12||
            Math.Abs(a.lx-b.lx)>3000||Math.Abs(a.ly-b.ly)>3000||Math.Abs(a.rx-b.rx)>3000||Math.Abs(a.ry-b.ry)>3000;
    }
    void Watch(bool finish){
        if(!isolation.IsRunning)return;
        XState a,b;
        if(firstGone||peer==null||echo.slot<0||peer.echo.slot<0||ReadXbox((uint)echo.slot,out a)!=0||ReadXbox((uint)peer.echo.slot,out b)!=0)invalid=true;
        else if(Different(a,initialOne)||Different(b,initialTwo))changed=true;
        for(int j=0;j<watching.Count;j++){
            if(SDL_JoystickConnected(watching[j])==0){invalid=true;break;}
            if(!detected&&OutsideState(watching[j]).Any(k=>Math.Abs(k.Value-roots[j].Get(k.Key))>9000))detected=true;
        }
        if(finish||invalid||isolation.ElapsedMilliseconds>=6000){
            finding=invalid?T("Bağlantı kesildi. Test geçersiz.","Disconnected. Test inconclusive."):
            !detected?T("Harici giriş görülmedi. Testi tekrarla.","No external input detected. Repeat the test."):
            changed?T("Xbox girişi değişti. İki oyuncu kolunu bırakıp tekrar dene.","Xbox input changed. Release both player pads and retry."):
            T("Harici giriş algılandı. Xbox çıkışlarında değişim görülmedi.","External input detected. Xbox outputs stayed stable.");
            CloseWatch();
        }
    }
    void MiniPad(Graphics g,int x,Studio player){
        if(player==null||player.xbox==null)return;
        for(int k=0;k<16;k++){
            float px=x+95+(xs[k]-60)*.4875f,py=199+(ys[k]-154)*.4875f;
            if(k==10||k==11)py=197;
            if(player.Output(k)>.5f)g.FillEllipse(Brushes.Gold,px-7,py-7,14,14);
            if(k>=14){
                int axis=16+(k-14)*2;
                g.FillEllipse(Brushes.Cyan,px-4+12*player.Output(axis),py-4+12*player.Output(axis+1),8,8);
            }
        }
    }

    readonly System.Diagnostics.Stopwatch paintClock=System.Diagnostics.Stopwatch.StartNew();
    bool session,firstGone,pairRequested;
    NotifyIcon tray;
    ContextMenuStrip trayMenu;
    Label[] stateLabels=new Label[2],activityLabels=new Label[2];
    Label sessionNote;
    void Welcome(Graphics g){
        Round(g,Color.FromArgb(17,39,86),32,32,448,544,26);
        var save=g.Save();
        using(var clip=new GraphicsPath()){
            clip.AddRectangle(new Rectangle(32,70,448,460));g.SetClip(clip);
            using(var light=new LinearGradientBrush(new Rectangle(32,70,448,460),Color.FromArgb(17,39,86),Color.FromArgb(17,39,86),90f)){
                light.InterpolationColors=new ColorBlend{Positions=new float[]{0,.52f,1},Colors=new[]{Color.FromArgb(17,39,86),Color.FromArgb(36,92,182),Color.FromArgb(17,39,86)}};
                g.FillRectangle(light,32,70,448,460);
            }
            using(var line=new Pen(Color.FromArgb(30,Color.White),1))
                for(int r=132;r<=280;r+=36)g.DrawEllipse(line,256-r,308-r,2*r,2*r);
            g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.DrawImage(controllerArt,60,178,392,261);
        }
        g.Restore(save);
        using(var f=new Font("Segoe UI",29,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var small=new Font("Segoe UI",14,FontStyle.Regular,GraphicsUnit.Pixel)){
            g.DrawString("Blue Gamepad",f,Brushes.White,64,69);
            g.DrawString("WINDOWS    /    0.10.0",small,Brushes.LightBlue,67,503);
        }
    }
    void MainMenu(){
        pairRequested=false;
        Btn(en?"TR   Türkçe":"EN   English",770,42,158,Language);
        L(T("Oyun kolları","Controllers"),538,100,385,56,32,ink,true);
        var add=Btn(T("Yeni proje","New project"),537,178,384,()=>Devices(null),true);add.Height=58;
        var open=Btn(T("Proje aç","Open project"),537,247,384,Library);open.Height=58;
        Btn("USB + Xbox",537,316,384,MixedPicker).Height=58;
        var pair=Btn(T("İki USB kolu","Two USB pads"),537,385,384,()=>{pairRequested=true;Library();});pair.Height=58;
        Btn(T("Hazır modeller","Saved models"),537,454,384,Catalog).Height=58;
        AcceptButton=add;ActiveControl=add;Invalidate();
    }
    void SessionScreen(){
        if(direct>=0)Text="Blue Gamepad  ·  0.10.0   /   USB + Xbox   /   "+project;session=true;firstGone=false;finding="";Clear();generation++;
        L(direct>=0?T("USB + Xbox","USB + Xbox"):T("İki oyuncu","Two players"),44,31,296,55,28,ink,true);
        if(direct>=0){
            checkRoutes.events.Clear();checkRoutes.Finish("");testButton=Btn(T("Girişleri sına","Test inputs"),349,39,168,RunCheck,true);
            Btn(T("Raporu kaydet","Save report"),528,39,176,SaveRoutes);
        }else testButton=Btn(T("Çakışma testi","Isolation test"),528,39,176,BeginCheck);
        Btn(T("Arka plana al","Minimize to tray"),711,39,220,MinimizePair);
        for(int i=0;i<2;i++){
            int x=48+i*454;
            L(direct>=0?(i==0?"USB GAMEPAD":"XINPUT"):T("OYUNCU  ","PLAYER  ")+(i+1),x,108,410,25,14,blue,true);
            L(i==0?project:direct>=0?T("Mevcut Xbox","Existing Xbox"):peer.project,x,138,410,42,21,ink,true);
            stateLabels[i]=L("",x,374,410,32,15,muted);
            activityLabels[i]=L("",x,410,410,52,16,ink,true);
        }
        sessionNote=L("",46,498,605,76,15,muted);
        Btn(T("Oturumu bitir","End session"),693,516,238,EndSession,true);
        SessionText();Invalidate();
    }
    void SessionText(){if(direct>=0){DirectText();return;}
        Watch(false);
        testButton.Enabled=!firstGone&&peer!=null&&!isolation.IsRunning;
        if(paintClock.ElapsedMilliseconds>=32){paintClock.Restart();Invalidate(new Rectangle(ox+44,oy+186,886,181));}
        var names=labels;
        for(int p=0;p<2;p++){
            var player=p==0?this:peer;
            bool on=player!=null&&player.xbox!=null;
            stateLabels[p].Text=!on?T("Bağlantı kesildi","Disconnected"):player.echo.slot<0?T("Xbox bağlanıyor…","Connecting Xbox…"):"Xbox  "+(player.echo.slot+1)+T("    ·    Bağlı","    ·    Connected");
            if(!on){activityLabels[p].Text="—";continue;}
            var active=new List<string>();
            for(int k=0;k<=20;k++)if(Math.Abs(player.Output(k))>.35f)active.Add(k>=16&&k<=19?new[]{"LX","LY","RX","RY"}[k-16]+(player.Output(k)>0?"+":"−"):names[k]);
            activityLabels[p].Text=active.Count==0?T("Giriş bekleniyor","Waiting for input"):string.Join("   ",active.Take(4));
        }
        sessionNote.Text=isolation.IsRunning?T("Yalnız üçüncü kolu oynat   ·   ","Move only the third pad   ·   ")+(6-isolation.ElapsedMilliseconds/1000)+" s":firstGone||peer==null?T("Diğer oyuncu devam ediyor. Yeniden bağlamak için oturumu bitir.","The other player can continue. End this session to reconnect."):finding!=""?finding:T("Her kol kendi Xbox yuvasına bağlı.","Each controller has its own Xbox slot.");
    }
    void DrawSession(Graphics g){
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        for(int i=0;i<2;i++){
            int x=47+i*454;
            Round(g,Color.White,x,189,424,176,16);
            g.DrawImage(controllerArt,x+95,199,234,156);if(direct<0)MiniPad(g,x,i==0?this:peer);else if(i==0?virtualOK:directOK)DirectMini(g,x,i==0?virtualState:directState);
        }
        using(var pen=new Pen(Color.FromArgb(211,222,239)))g.DrawLine(pen,45,480,930,480);
    }
    void MinimizePair(){
        if(checkRoutes.Running)checkRoutes.Finish(T("Test durduruldu.","Test stopped."));if(isolation.IsRunning){CloseWatch();finding=T("Test durduruldu.","Test stopped.");}if(tray==null){
            trayMenu=new ContextMenuStrip();
            trayMenu.Items.Add(T("Pencereyi aç","Show window"),null,(s,e)=>RestorePair());
            trayMenu.Items.Add(T("Oturumu bitir","End session"),null,(s,e)=>EndSession());
            tray=new NotifyIcon{Icon=SystemIcons.Application,Text="Blue Gamepad · 2P",ContextMenuStrip=trayMenu};
            tray.DoubleClick+=(s,e)=>RestorePair();
        }
        tray.Visible=true;Hide();
    }
    void RestorePair(){
        if(tray!=null)tray.Visible=false;
        Show();WindowState=FormWindowState.Normal;Activate();
    }
    void LeaveSession(){
        direct=-1;nativeID=0;directOK=virtualOK=false;CloseWatch();session=false;firstGone=false;
        if(tray!=null){tray.Visible=false;tray.Dispose();tray=null;trayMenu.Dispose();trayMenu=null;}
    }
    void EndSession(){
        if(!session)return;
        if(!Visible)RestorePair();
        bool lost=firstGone||SDL_JoystickConnected(pad)==0;
        if(lost)Home();else Review();
    }
    void PairSample(){
        if(direct>=0){
            if(SDL_JoystickConnected(pad)==0){EndSession();return;}
            ReadInto(frame);Push();
            if(!session){if(!Visible)RestorePair();Review();return;}
            TrackSlots();if(echo.slot==direct){EndSession();hint=T("Xbox yuva çakışması. Çıkış durdu.","Xbox slot conflict. Output stopped.");UpdateText();}
            return;
        }
        if(!firstGone){
            if(SDL_JoystickConnected(pad)==0){
                firstGone=true;
                try{if(xbox!=null)xbox.Disconnect();}catch{}
                xbox=null;
            }else{ReadInto(frame);Push();if(!session)return;}
        }
        if(peer!=null){
            if(SDL_JoystickConnected(peer.pad)!=0){peer.ReadInto(peer.frame);peer.Push();}
            if(SDL_JoystickConnected(peer.pad)==0||peer.xbox==null)DropPeer();
        }
        if(firstGone&&peer==null)EndSession();
    }
}
