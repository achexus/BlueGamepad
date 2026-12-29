using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.Diagnostics;

partial class Studio {
    static int Quality(string[] rows){
        if(rows.Length!=22&&rows.Length!=29&&rows.Length!=targets.Length+2)return -1;
        var used=new HashSet<string>();int count=0;
        for(int j=0;j<20;j++){
            var t=rows[j+2].Split(';');int dir,zero;
            if(t.Length!=3||!int.TryParse(t[1],out zero)||zero< -32768||zero>32768||!int.TryParse(t[2],out dir)||(dir!=1&&dir!=-1))return -1;
            if(t[0]==""||t[0]=="?"||t[0]=="-")continue;
            if(!System.Text.RegularExpressions.Regex.IsMatch(t[0],@"^([ab][0-9]{1,3}|h[0-9]{1,3}\.[1248])$")||Stick(j)&&t[0][0]!='a')return -1;
            if(!used.Add(t[0]+(t[0][0]=='a'&&!Stick(j)?":"+dir:"")))return -1;
            count++;
        }
        for(int j=4;j<=7;j++){
            var k=rows[j+2].Split(';')[0];if(k.StartsWith("a")&&used.Contains(k))count--;
        }
        return count;
    }
    void MixedPicker(){
        pairRequested=false;Devices(null);
        var devices=list.Items.Cast<Device>().ToArray();
        Clear();page=12;back=TwoPads;
        Btn(T("‹   Geri","‹   Back"),36,31,138,TwoPads);
        Btn(T("Yenile","Refresh"),784,31,153,MixedPicker);
        L("USB + Xbox",105,99,770,54,30,ink,true);
        L(T("Sanal Xbox kaynağı","Virtual Xbox source"),106,177,365,32,16,blue,true);
        L(T("Doğrudan kullanılacak kol","Direct controller"),504,177,368,32,16,blue,true);
        var deviceTip=new ToolTip{AutoPopDelay=8000,InitialDelay=300};
        Func<int,string,ComboBox> box=(x,titleText)=>{
            var c=new ComboBox{Bounds=new Rectangle(x,218,366,40),DropDownStyle=ComboBoxStyle.DropDownList,Font=new Font("Segoe UI",11),AccessibleName=titleText,DropDownWidth=560};
            c.SelectedIndexChanged+=(o,e)=>deviceTip.SetToolTip(c,c.SelectedItem==null?"":c.SelectedItem.ToString());
            Controls.Add(c);return c;
        };
        var source=box(106,"USB");var native=box(504,"XInput");
        foreach(var d in devices)(NativeSlot(d.id)<0?source:native).Items.Add(d);
        L(T("Uyumlu projeler","Compatible projects"),106,278,660,30,16,ink,true);
        var choices=new ListBox{Bounds=new Rectangle(106,320,764,126),IntegralHeight=false,Font=new Font("Segoe UI",11),AccessibleName=T("Uyumlu projeler","Compatible projects")};
        StyleList(choices,41);Controls.Add(choices);
        var empty=L("",128,352,717,54,16,muted);empty.BackColor=Color.White;empty.TextAlign=ContentAlignment.MiddleCenter;empty.BringToFront();
        var note=L("",106,459,760,47,14,muted);
        Btn(T("Yeni proje","New project"),105,520,225,()=>Devices(null));
        var run=Btn(T("Oturumu başlat","Start session"),618,520,252,()=>{},true);
        var paths=new List<string>();
        Action sync=()=>{
            choices.Visible=paths.Count>0;empty.Visible=paths.Count==0;
            empty.Text=source.SelectedIndex<0?T("USB kolu seçildiğinde projelerin burada görünecek.","Select a USB controller to see its profiles."):T("Bu cihaz için tamamlanmış eşleme yok.","No completed mappings for this device.");
            run.Enabled=choices.SelectedIndex>=0&&native.SelectedIndex>=0;
            note.Text=source.Items.Count==0?T("USB kolunu bağla ve Yenile’ye bas.","Connect your USB pad and refresh."):
                native.Items.Count==0?T("Xbox bulunamadı. Xbox’ı bağla ve yenile.","Connect the Xbox controller and refresh."):
                source.SelectedIndex<0?T("USB kolunu seç.","Select a USB controller."):
                native.SelectedIndex<0?T("Doğrudan kullanılacak Xbox’ı seç.","Choose the direct Xbox controller."):
                paths.Count==0?T("Bu USB kolu için kullanılabilir proje yok. Yeni proje oluştur.","No usable profile for this pad. Create a project."):
                choices.SelectedIndex<0?T("USB için bir proje seç.","Choose a USB profile."):
                T("Yalnız USB kolu dönüştürülür. Sayı, eşlenen temel girişleri gösterir.","Only the USB pad is converted. Counts show mapped controls.");
        };
        choices.SelectedIndexChanged+=(o,e)=>sync();native.SelectedIndexChanged+=(o,e)=>sync();
        source.SelectedIndexChanged+=(o,e)=>{
            choices.Items.Clear();paths.Clear();var selected=source.SelectedItem as Device;
            if(selected==null){sync();return;}
            try{
                var rows=new List<Tuple<int,string,string>>();
                if(Directory.Exists(folder))foreach(var path in Directory.GetFiles(folder,"*.pad")){
                    try{
                        var entry=ReadProfile(path);if(entry[1]!=selected.guid)continue;
                        int score=Quality(entry);if(score>0&&!entry.Skip(2).Take(20).Any(x=>x.StartsWith(";")))rows.Add(Tuple.Create(score,entry[0],path));
                    }catch(Exception ex){if(!(ex is IOException||ex is UnauthorizedAccessException||ex is FormatException||ex is ArgumentException||ex is IndexOutOfRangeException))throw;}
                }
                foreach(var entry in rows.OrderByDescending(r=>r.Item1).ThenBy(r=>r.Item2)){
                    paths.Add(entry.Item3);choices.Items.Add(entry.Item2+"\t"+entry.Item1+" / 20");
                }
                if(paths.Count==1)choices.SelectedIndex=0;sync();
            }catch(IOException){note.Text=T("Proje klasörü okunamadı.","Cannot read projects.");}
            catch(UnauthorizedAccessException){note.Text=T("Klasöre erişim yok.","No folder access.");}
        };
        run.Click+=(o,e)=>{
            if(!run.Enabled||choices.SelectedIndex<0)return;
            var usb=(Device)source.SelectedItem;var directPad=(Device)native.SelectedItem;
            string path=paths[choices.SelectedIndex];
            try{
                SDL_UpdateJoysticks();
                if(NativeSlot(directPad.id)<0||GuidOf(usb.id)!=usb.guid||ReadProfile(path)[1]!=usb.guid){
                    note.Text=T("Bağlantı değişti. Yenile’ye bas.","Connection changed. Refresh.");return;}
                list.SelectedItem=usb;if(!object.ReferenceEquals(list.SelectedItem,usb))throw new IOException();
                selectedFile=path;ResumeProject();
                if(!live||mode!=2||!Supported(map))return;
                StartMixed(directPad.id);SessionScreen();
            }catch(Exception){
                Stop();if(live){Review();hint=T("Oturum açılamadı. Açık Xbox çıkışını kapat ve tekrar dene.","Cannot start. Close other outputs and retry.");UpdateText();}
                else if(!note.IsDisposed)note.Text=T("Profil veya kol değişti. Yenile’ye bas.","Profile or device changed. Refresh.");
            }
        };
        if(source.Items.Count==1)source.SelectedIndex=0;
        if(native.Items.Count==1)native.SelectedIndex=0;
        sync();AcceptButton=run;Invalidate();
    }

    sealed class RouteCheck{
        public int phase;
        public string result="";
        public bool Running{get{return phase>=1&&phase<=6;}}
        public readonly List<string> events=new List<string>();
        long released;
        int last=-1;
        public void Start(){phase=1;result="";events.Clear();last=-1;}
        public void Finish(string s){result=s;phase=0;}
        public void Feed(bool usb,bool native,bool online,long elapsed){
            if(!Running)return;
            int mask=(usb?1:0)+(native?2:0);
            if(online&&mask!=last){
                last=mask;
                if(events.Count<60)events.Add(elapsed+" ms    USB "+(usb?"ON":"—")+"    Xbox "+(native?"ON":"—"));
            }
            if(!online){Finish(T("Bağlantı kesildi. Test geçersiz.","Disconnected. Test invalid."));return;}
            if(elapsed>=25000){Finish(T("Süre doldu. İki giriş doğrulanamadı.","Timed out. Both inputs were not confirmed."));return;}
            if(phase==1){if(!usb&&!native)phase=2;return;}
            if(usb&&native){Finish(T("İki yuva birlikte hareket etti. Tek kol kullanarak tekrarla.","Both slots active. Retry with one pad at a time."));return;}
            if(phase==2){
                if(native)Finish(T("Önce Xbox yanıt verdi. USB koluyla tekrar başla.","Xbox responded first. Start again with USB."));
                else if(usb)phase=3;
            }else if(phase==3){
                if(native)Finish(T("USB bırakılmadan Xbox yanıt verdi. Tekrar dene.","Xbox responded before release. Retry."));
                else if(!usb)phase=4;
            }else if(phase==4){
                if(usb)Finish(T("USB yeniden yanıt verdi. İkinci adımda Xbox’ı kullan.","USB responded again. Use Xbox for the second step."));
                else if(native)phase=5;
            }else if(phase==5){
                if(usb)Finish(T("USB de yanıt verdi. Tekrar dene.","USB responded too. Try again."));
                else if(!native){phase=6;released=elapsed;}
            }else if(phase==6){
                if(usb||native)Finish(T("Bırakma sonrası hareket algılandı. Tekrar dene.","Input after release. Repeat the check."));
                else if(elapsed-released>=250)Finish(T("XInput girişleri ayrı. Çift hareket sürerse oyun içi atamaları kontrol et.","XInput responses were separate. Check in-game assignments if needed."));
            }
        }
        public string Message(){
            switch(phase){
                case 1:return T("İki kolu da bırak.","Release both controllers.");
                case 2:return T("Yalnız USB kolunda bir tuşa bas.","Press a button on the USB pad only.");
                case 3:return T("USB tuşunu bırak.","Release the USB button.");
                case 4:return T("Şimdi yalnız fiziksel Xbox’ta bir tuşa bas.","Now press a button on the physical Xbox only.");
                case 5:return T("Xbox tuşunu bırak.","Release the Xbox button.");
                case 6:return T("Son kontrol…","Checking release…");
                default:return result;
            }
        }
    }
    readonly RouteCheck checkRoutes=new RouteCheck();
    readonly Stopwatch routeTime=new Stopwatch();
    void RunCheck(){
        if(checkRoutes.Running){checkRoutes.Finish(T("Test iptal edildi.","Test cancelled."));return;}
        checkRoutes.Start();routeTime.Restart();
    }
    void TrackSlots(){
        if(!checkRoutes.Running)return;
        XState usb,native;
        if(NativeSlot(nativeID)!=direct||echo.slot<0||echo.slot==direct||ReadXbox((uint)echo.slot,out usb)!=0||ReadXbox((uint)direct,out native)!=0){
            checkRoutes.Feed(false,false,false,0);return;}
        checkRoutes.Feed(usb.Active(),native.Active(),true,routeTime.ElapsedMilliseconds);
    }
}
