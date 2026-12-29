using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
partial class Studio{
 static List<string> cases=new List<string>();
 static void Verify(string id,bool pass){cases.Add((pass?"PASS":"FAIL")+"\t"+id);}
 void LibrarySuite(){
 Home();Directory.CreateDirectory(folder);var path=Path.Combine(folder,"reference.pad");
 var data=new[]{"Reference",new string('f',32)}.Concat(Blank().Select(b=>b.ToString())).ToArray();
 File.WriteAllLines(path,data);Library();Verify("list reference",files.Count==1);
 foreach(var invalid in new[]{"","  ","name\\nname".Replace("\\n","\n"),new string('a',39),"REFERENCE"," reference "}){bool bad=false;try{StoreAs(path,invalid,true);}catch(ArgumentException){bad=true;}Verify("invalid title "+invalid.Length+" code "+(invalid.Length>0?(int)invalid[0]:0),bad);}
 var alt=StoreAs(path,"Mavi çubuk",true);Library();Verify("copy preserved source",File.ReadAllLines(path).SequenceEqual(data));Verify("copy preserved mappings",File.ReadAllLines(alt).Skip(1).SequenceEqual(data.Skip(1)));
 StoreAs(alt,"İkinci kol",false);Library();Verify("renamed Unicode",File.ReadAllLines(alt)[0]=="İkinci kol");
 var recycled=ArchiveFile(alt);Library();Verify("trash retains file",File.Exists(recycled)&&!File.Exists(alt)&&HasDeleted());
 string other=StoreAs(path,"İkinci kol",true);Library();bool blocked=false;try{Restore(recycled);}catch(ArgumentException){blocked=true;}
 Verify("restore never overwrites",blocked&&File.Exists(other)&&File.Exists(recycled));StoreAs(other,"spare",false);Library();var restored=Restore(recycled);Verify("restored content",File.ReadAllLines(restored).Skip(1).SequenceEqual(data.Skip(1)));Verify("trash empty",!HasDeleted());
 Verify("no maximize",!MaximizeBox);Verify("small bytes",SizeOfFile(700)=="700 B");Verify("KB",SizeOfFile(1024)=="1 KB");Verify("MB",SizeOfFile(1048576)=="1 MB");
 var tempCopy=StoreAs(restored,"Disposable",true);var item=new FileInfo(ArchiveFile(tempCopy));long len=item.Length;
 Verify("reject active profile",!SafeTrash(restored));Deleted();Verify("trash size displayed",Controls.OfType<System.Windows.Forms.ListBox>().Single().Items[0].ToString().Contains(SizeOfFile(len)));
 File.AppendAllText(item.FullName,"x");bool stale=false;try{Purge(item);}catch(IOException){stale=true;}Verify("changed file protected",stale&&File.Exists(item.FullName));
 item.Refresh();Verify("purge bytes",Purge(item)==len+1);Verify("purge isolation",!HasDeleted()&&File.Exists(restored));Library();
 Home();Verify("home actions",Controls.OfType<System.Windows.Forms.Button>().Count()==7);
 for(int k=0;k<16;k++){
 Verify("hit "+k,HitInput(xs[k],ys[k]+(k==10||k==11?16:0))==k);
 Verify("second point "+k,Enumerable.Range(0,16).Count(z=>IconPoint(z,true)==IconPoint(k,true))==1);}
 var testValues=new float[21];
 for(int input=0;input<21;input++){
 Array.Clear(testValues,0,21);testValues[input]=1;
 XState result;int ok=Core.bg_report(testValues,21,out result);
 int expected=input<16?masks[input]:input==20?1024:0;
 Verify("isolated command "+input,ok==1&&result.bits==expected&&result.lt==(input==10?255:0)&&result.rt==(input==11?255:0)&&result.lx==(input==16?32767:0)&&result.ly==(input==17?-32767:0)&&result.rx==(input==18?32767:0)&&result.ry==(input==19?-32767:0));
 }
 Verify("no dead space match",HitInput(320,400)==-1);
 using(var bmp=new System.Drawing.Bitmap(450,420))
 using(var g=System.Drawing.Graphics.FromImage(bmp)){
 PaintSafely(g,()=>{throw new ArgumentException();},this,"render test");
 Verify("reported drawing error",issues.Any(z=>z.Contains("render test")));
 for(int k=0;k<32;k++)Issue("test"+k);
 Verify("bounded issue list",issues.Count==30);
 issues.Clear();
 for(int k=0;k<16;k++){
 var value=new XState{bits=masks[k],lt=(byte)(k==10?255:0),rt=(byte)(k==11?255:0)};
 foreach(bool second in new[]{false,true}){
 PaintController(g,0,second,value,true);
 var center=IconPoint(k,second);int yellow=0;
 for(int a=-6;a<=6;a++)for(int b=-5;b<=5;b++){
 var px=bmp.GetPixel(95+center.X+a+(k>=14?16:0),199+center.Y+b);if(px.R>230&&px.G>160&&px.B<40)yellow++;}
 Verify("button lit "+k+" "+second,yellow>8);g.Clear(System.Drawing.Color.White);
 }}}

 var rc=new RouteCheck();rc.Start();rc.Feed(true,true,true,12);Verify("wait for rest",rc.phase==1);
 rc.Feed(false,false,true,15);rc.Feed(true,false,true,45);rc.Feed(false,false,true,70);rc.Feed(false,true,true,110);Verify("wait for Xbox release",rc.phase==5);rc.Feed(false,false,true,160);rc.Feed(false,false,true,400);Verify("settle window",rc.phase==6);rc.Feed(false,false,true,420);Verify("trace changes",rc.events.Count==6);Verify("serial route proof",!rc.Running&&rc.result.Contains("XInput"));
 rc.Start();rc.Feed(false,false,true,0);rc.Feed(true,true,true,15);Verify("both active",!rc.Running&&!rc.result.Contains("XInput"));
 rc.Start();rc.Feed(false,false,true,25001);Verify("timeout",!rc.Running);
 rc.Start();rc.Feed(false,false,false,20);Verify("lost slot",!rc.Running);
 rc.Start();rc.Feed(false,false,true,0);rc.Feed(false,true,true,10);Verify("wrong order",!rc.Running);
 rc.Start();rc.Feed(false,false,true,0);rc.Feed(true,false,true,30);rc.Feed(false,false,true,40);rc.Feed(false,true,true,100);rc.Feed(false,false,true,120);rc.Feed(true,false,true,130);Verify("late cross",!rc.Running&&!rc.result.Contains("XInput"));
 Verify("invalid length",Quality(new string[12])<0);
 var profile=new[]{"Example","id"}.Concat(Enumerable.Range(0,20).Select(i=>(i<16?"b":"a")+i+";0;1")).ToArray();
 Verify("complete profile",Quality(profile)==20);
 profile[6]="a16;0;1";Verify("shared axis muted",Quality(profile)==19);
 profile[6]="b0;0;1";Verify("duplicate",Quality(profile)<0);
 profile[6]="b9;0;3";Verify("invalid direction",Quality(profile)<0);
 }
  void ProfileChecks(){
 Home();folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"),"Projects");Directory.CreateDirectory(folder);
 var valid=new[]{"Original",new string('a',32)}.Concat(Blank().Select(b=>b.ToString())).ToArray();
 string good=Path.Combine(folder,"valid.pad"),bad=Path.Combine(folder,"bad.pad");
 File.WriteAllLines(good,valid);File.WriteAllLines(bad,valid);
 using(var held=File.Open(bad,FileMode.Open,FileAccess.Read,FileShare.None)){Library();Verify("locked sibling isolated",files.Contains(good));}
 foreach(string row in new[]{"a0;0;1;trailing","x1;0;1","a2;32768;1","a3;0;0","aXYZ;0;1","h0.3;0;1","a1;0;2","a2;NaN;1","a2;-32769;1"}){
 valid[18]=row;File.WriteAllLines(bad,valid);Library();Verify("skip "+row,files.Count==1&&files[0]==good);
 Verify("preserve "+row,File.ReadAllLines(bad)[18]==row);}
 File.WriteAllBytes(bad,new byte[65537]);Library();Verify("size notice",files.Count==1&&status.Text.Length>0);
 File.WriteAllLines(bad,File.ReadAllLines(good).Take(22));Library();Verify("legacy readable",files.Count==2);
 }  void StaleSuite(){
 Home();folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"),"Projects");Directory.CreateDirectory(folder);
 string path=Path.Combine(folder,"save.pad");guid=new string('a',32);
 var data=new[]{"Original",guid}.Concat(Blank().Select(b=>b.ToString())).ToArray();
 File.WriteAllLines(path,data);LoadFile(path);
 var newer=data.ToArray();newer[2]="b8;0;1";File.WriteAllLines(path,newer);Save();
 Verify("preserve newer binding",File.ReadAllLines(path).SequenceEqual(newer));Verify("stale warning",warning!="");
 LoadFile(path);newer[0]="Other title";File.WriteAllLines(path,newer);Save();
 Verify("preserve rename",File.ReadLines(path).First()=="Other title");
 LoadFile(path);File.Move(path,path+".deleted");Save();Verify("never revive missing file",!File.Exists(path));
 path=Path.Combine(folder,"second.pad");File.WriteAllLines(path,data);LoadFile(path);map[0]=new Binding{k="b6"};Save();map[1]=new Binding{k="b7"};Save();
 Verify("own consecutive saves",warning==""&&File.ReadAllLines(path)[3]=="b7;0;1");
 LoadFile(path);using(EditLock(path)){map[0]=new Binding{k="b3"};Save();Verify("lock blocks parallel save",warning!=""&&File.ReadAllLines(path)[2]=="b6;0;1");}Save();Verify("lock released",warning==""&&!File.Exists(path+".editing")&&File.ReadAllLines(path)[2]=="b3;0;1");LoadFile(path);File.WriteAllText(path,"truncated");Save();Verify("preserve unreadable content",File.ReadAllText(path)=="truncated");
 Verify("no staging files",Directory.GetFiles(folder,"*.tmp").Length==0);
 }
 void Suite(){MouseChecks();
 testing=true;tick.Stop();en=false;folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"),"Projects");
 try{
 foreach(int center in new[]{-32768,-3400,0,360,32767})
 foreach(int sign0 in new[]{-1,1})foreach(int stick in new[]{0,1}){
 bool identical=true;
 for(int raw=-32768;raw<=32767;raw++){
 float delta=(raw-center)*sign0;
 float span=sign0*(delta<0?-1:1)>0?32767-center:32768+center;
 float reference=Math.Min(1,Math.Max(stick==1?-1:0,delta/Math.Max(1,span)));
 if(reference!=Core.bg_value(raw,center,sign0,stick)){identical=false;break;}
 }
 Verify("0.5.0 exact normalization "+center+"/"+sign0+"/"+stick,identical);}
 foreach(int axis in Enumerable.Range(0,6))foreach(int sign in new[]{-1,1})foreach(int amplitude in new[]{4500,11499,11500,18000,32767}){
 var f=new Frame();string k="a"+axis;f[k]=sign*amplitude;
 var r=Detect(new Frame(),f,16+axis%4);
 Verify("axis "+axis+" value "+f[k],amplitude<11500?r==null:r!=null&&r.k==k&&r.dir==sign);}
 for(int i=0;i<32;i++){var f=new Frame();string k="b"+i;f[k]=32767;
 var b=Detect(new Frame(),f,i%4);Verify("button "+i,b!=null&&b.k==k&&Detect(new Frame(),f,18)==null);}
 for(int i=0;i<4;i++){string k="h0."+(1<<i);var f=new Frame();f[k]=32767;f["a0"]=32767;Verify("prefer hat "+i,Detect(new Frame(),f,i+4).k==k);}
 for(int i=0;i<4;i++){map=Blank();var b=new Binding{k="a"+i};map[4]=b;Verify("shared dpad "+i,Shares(b,16+i)&&!Conflict(b,16+i));map[16+i]=b;Verify("duplicate stick "+i,Conflict(b,16+(i+1)%4));}
 for(int i=0;i<4;i++){var f=new Frame();f["a0"]=26000;f["a1"]=26000-i*1000;var r=Detect(new Frame(),f,16);Verify("diagonal margin "+i,i<3?r==null:r!=null&&r.k=="a0");}
 for(int t=0;t<2;t++)foreach(int sign in new[]{-1,1}){var b=new Binding{k="a"+t,zero=sign*32000,dir=-sign};var f=new Frame();f[b.k]=b.zero;bool ok=b.Value(f,10+t)==0;f[b.k]=-sign*32767;Verify("trigger "+t+" sign "+sign,ok&&b.Value(f,10+t)>.99);}
 var entry=new Model{title="Test 101",device=new string('a',32),shape="12/4/1",binds=Blank()};entry.binds[0]=new Binding{k="b0"};string txt=entry.Pack();
 Verify("roundtrip",Model.Parse(txt).Pack()==txt);
 foreach(string k in new[]{"b12","a4","h1.1","h0.3","b-1","A0","a1234","x123","not-an-input"}){bool safe=false;try{Model.Parse(txt.Replace("b0;",k+";"));}catch{safe=true;}Verify("reject "+k,safe);}
 foreach(int length in new[]{4096,4097}){bool read=true;try{ReadModel(new MemoryStream(new byte[length]));}catch{read=false;}Verify("input size "+length,read==(length==4096));}
 map=Blank();na=4;map[16]=new Binding{k="a2"};map[17]=new Binding{k="a3"};StartDrift();
 Verify("no duplicated raw axis pairs",driftAxis.Distinct().Count()==4);
 map=Blank();na=4;map[18]=new Binding{k="a0"};map[19]=new Binding{k="a1"};StartDrift();Verify("right reserved first",driftAxis.Distinct().Count()==4);
 map=Blank();na=2;map[10]=new Binding{k="a0"};StartDrift();Verify("exclude trigger axis",!usable.Any(x=>x));
 foreach(bool english in new[]{false,true}){en=english;Verify("label count "+english,labels.Length==targets.Length&&labels.Distinct().Count()==labels.Length);}
 #if DRIFT
 DriftSuite();LibrarySuite();
 using(var sample=new MemoryStream(new byte[]{1,2,3}))Verify("block unknown installer",!TrustedInstaller(sample));
 Verify("XInput layout",System.Runtime.InteropServices.Marshal.SizeOf(typeof(XState))==16);
 var receiver=new Echo();var neutralX=new XState{packet=7};var pressedX=new XState{packet=8,bits=4096};var upX=new XState{packet=9};
 receiver.Feed(0,true,pressedX,pressedX);Verify("no mid press",receiver.phase==0);
 receiver.Feed(0,true,neutralX,neutralX);receiver.Feed(0,true,neutralX,neutralX);Verify("idle not proof",receiver.phase==1);
 receiver.Feed(0,true,pressedX,pressedX);Verify("wait release",receiver.phase==2);
 receiver.Feed(0,true,upX,upX);Verify("full loop",receiver.phase==3);
 receiver.Feed(1,true,upX,upX);Verify("slot changed",receiver.phase==1);
 receiver.Feed(1,true,neutralX,pressedX);Verify("mismatch clears",receiver.phase==-2);
 receiver.Feed(1,false,neutralX,neutralX);Verify("read failure",receiver.phase==-1);
 foreach(int bad in new[]{-1,4,99}){receiver.Feed(bad,true,neutralX,neutralX);Verify("bad slot "+bad,receiver.phase==-1);}
 foreach(ushort mask in masks.Where(x=>x!=0)){var v=new XState{bits=mask};Verify("button mask "+mask,v.Active()&&!v.Near(neutralX));}
 foreach(var state in new[]{new XState{lt=255},new XState{rt=255},new XState{lx=-32768},new XState{rx=31000},new XState{ry=-32000},new XState{ly=20000}})Verify("analog difference",state.Active()&&!state.Near(neutralX));
 var outMap=Blank();Verify("no blank output",!Supported(outMap));outMap[24]=new Binding{k="b1"};Verify("paddle alone unsupported",!Supported(outMap));
 for(int n=0;n<=20;n++){outMap=Blank();outMap[n]=new Binding{k="b1"};Verify("output target "+n,Supported(outMap));}
 Verify("missing driver blocked",!CanStart(0));Verify("unknown driver blocked",!CanStart(-1));Verify("test output blocked",!CanStart(1));
 Verify("draft missing",!HasInstance(15,new uint[]{14,16}));
 Verify("draft invalid id",!HasInstance(0,new uint[]{0}));
 Verify("draft no scan",!HasInstance(15,null));
 Verify("draft empty",!HasInstance(15,new uint[0]));
 Verify("draft order",HasInstance(15,new uint[]{12,15}));
 Verify("empty devices",KeepSelected(new uint[0],0)==-1);
 Verify("one automatic",KeepSelected(new uint[]{15},0)==0);
 Verify("two explicit",KeepSelected(new uint[]{12,15},0)==-1);
 Verify("preserve reordered",KeepSelected(new uint[]{15,12},12)==1);
 Verify("removed controller",KeepSelected(new uint[]{12},15)==-1);
Verify("empty missing",NextMissing(new int[0],0)==-1);
Verify("single missing",NextMissing(new[]{5},5)==5);
for(int row=-1;row<27;row++)Verify("missing cycle "+row,NextMissing(new[]{3,8,26},row)==(row<3?3:row<8?8:row<26?26:3));
for(int i=16;i<20;i++){map[i]=new Binding{k="a"+i};frame["a"+i]=0;}
foreach(int dx in new[]{-32768,-16384,0,16384,32767})foreach(int dy in new[]{-32768,-16384,0,16384,32767}){frame["a16"]=dx;frame["a17"]=dy;int x=Dot(16),y=Dot(17);
 Verify("dot bounds "+dx+"/"+dy,x*x+y*y<=23*23);}
map=Blank();frame=new Frame();var visuals=new System.Collections.Generic.HashSet<long>();visuals.Add(Visual());
for(int q=0;q<20;q++){map[q]=new Binding{k="a"+q};frame["a"+q]=32767;Verify("visual distinct "+q,visuals.Add(Visual()));frame["a"+q]=0;}
for(int q=16;q<20;q++){frame["a"+q]=-32768;Verify("negative visual "+q,visuals.Add(Visual()));frame["a"+q]=0;}ProfileChecks();StaleSuite();foreach(string signal in new[]{"b0","b12","a2","h0.1"}){var f=new Frame();f[signal]=32767;Verify("analog button "+signal,(Detect(new Frame(),f,27)!=null)==signal.StartsWith("b"));}mode=2;step=-1;bool staleCaught=false;try{Next(new Binding{k="b0"});}catch(IndexOutOfRangeException){staleCaught=true;}Verify("ignore stale callbacks after review",!staleCaught);Verify("no instance",Match(new uint[0])==0);Verify("unique instance",Match(new uint[]{19})==19);Verify("two instances",Match(new uint[]{3,4})==0);
 #endif
 }catch(Exception e){Verify("unexpected "+e.ToString(),false);}
 File.WriteAllLines("cases.tsv",cases);
 }
}











partial class Studio {
    static void MouseChecks(){
        Check(SecondPointer.InputSize==(IntPtr.Size==8?40:28),"native mouse input size");
        var m=new PadMouse();
        string events="";
        m.Mouse=(f,x,y,d)=>events+=f+"/"+x+"/"+y+"/"+d+" ";
        m.Key=(k,down)=>events+=k+(down?"+":"-");
        var r=new XState{bits=16};
        m.Feed(r,.02);m.Feed(r,.02);Check(m.active,"start edge");
        r.bits=0;r.lx=3000;m.Feed(r,.02);Check(events=="","dead zone");
        r.lx=32767;m.Feed(r,.02);Check(events=="1/18/0/0 ","motion");
        events="";r.lx=0;r.lt=255;m.Feed(r,.02);m.Feed(r,.02);
        Check(events=="17+67+67-17-","copy once");
        events="";r.bits=64|4096|2;m.Feed(r,.02);r.bits=16;m.Feed(r,.02);
        Check(!m.active&&events=="17+40+2/0/0/0 17-40-4/0/0/0 ","release on stop");
        events="";m.Toggle();r.bits=0;r.ry=32767;r.rx=-32767;
        for(int i=0;i<5;i++)m.Feed(r,.05);
        Check(events.Contains("2048/0/0/120 ")&&events.Contains("2049/0/0/-120 "),"scroll and zoom");
        events="";r=new XState{bits=32};m.Feed(r,.02);m.Feed(r,.02);
        r.bits=128;m.Feed(r,.02);r.bits=0;r.ry=-25000;m.Feed(r,.02);
        r.bits=8192;m.Feed(r,.02);
        Check(events=="8/0/0/0 16/0/0/0 40+40-27+27-","keyboard and menu");
        events="";r=new XState{bits=128};m.Feed(r,.02);r.bits=0;m.Feed(r,.02);r.bits=128;m.Feed(r,.02);
        Check(events.EndsWith("27+27-"),"R3 dismiss");
        events="";r=new XState{lx=32767};m.Feed(r,.05);
        Check(events=="1/45/0/0 ","linear motion");
        events="";r=new XState{bits=32};m.Feed(r,.02);r.bits=0;m.Feed(r,.02);r.bits=32;m.Feed(r,.02);
        Check(events=="","no system keyboard shortcut");
        events="";r=new XState{bits=15};m.Feed(r,.02);m.Feed(r,.02);r.bits=0;m.Feed(r,.02);
        Check(events=="38+40+37+39+38-40-37-39-","four held arrows");
        events="";r=new XState{bits=128};m.Feed(r,.02);events="";
        r=new XState{lx=32767};m.Feed(r,.02);
        Check(events.StartsWith("1/"),"left stick recovers menu");
        using(var keys=new PadKeys(System.Windows.Forms.Screen.PrimaryScreen.WorkingArea)){
            m.Keyboard=()=>{if(m.panel==null)m.panel=keys;else m.LeaveKeys();};
            events="";m.Feed(new XState{bits=65},.02);m.Feed(new XState{bits=97},.02);
            Check(events=="17+38+17-38-"&&m.panel==keys,"release modifiers on keyboard entry");
            events="";r=new XState{lx=32000,ry=32000,rt=255};m.Feed(r,.02);
            Check(keys.Selected.Text=="j","keyboard right");
            m.Feed(r,.05);Check(keys.Selected.Text=="j","no early repeat");
            for(int i=0;i<6;i++)m.Feed(r,.05);
            Check(keys.Selected.Text=="k","held repeat");
            r.lx=0;r.ly=-30000;m.Feed(r,.02);r.ly=0;m.Feed(r,.02);
            r.ly=-30000;m.Feed(r,.02);Check(keys.Selected.Text=="Space","wide key");
            r.ly=0;r.lx=32000;m.Feed(r,.02);Check(keys.Selected.Text=="⌫","skip wide key");
            Check(events=="","keyboard consumes pointer, wheel and shortcuts");
            r.bits=8192;m.Feed(r,.02);r.bits=0;m.Feed(r,.05);
            Check(m.panel==null&&events=="","no movement on exit");
            m.Feed(new XState(),.02);m.Feed(r,.02);
            Check(events.StartsWith("1/"),"pointer resumes after centering");
        }
        using(var host=new System.Windows.Forms.Form{TopMost=true})
        using(var pointer=new SecondPointer()){
            string log="";
            host.MouseDown+=(s,e)=>log+="down";
            host.MouseUp+=(s,e)=>log+="up";
            host.Show();host.Hide();host.Show();host.BringToFront();pointer.Location=host.PointToScreen(new System.Drawing.Point(45,45));
            pointer.Show();System.Windows.Forms.Application.DoEvents();
            pointer.Dispatch(1,15,10,0);
            Check(pointer.IsOver(host.Handle),"pointer passes through");
            pointer.Dispatch(2,0,0,0);pointer.Dispatch(4,0,0,0);
            System.Windows.Forms.Application.DoEvents();
            Check(log=="downup","second pointer delivery");
            bool twice=false;host.MouseDoubleClick+=(s,e)=>twice=true;
            pointer.Dispatch(2,0,0,0);pointer.Dispatch(4,0,0,0);
            System.Windows.Forms.Application.DoEvents();Check(twice,"double click");
            var screen=System.Windows.Forms.Screen.FromControl(host).Bounds;
            pointer.Location=new System.Drawing.Point(screen.Left+50,screen.Bottom-65);
            pointer.Dispatch(1,0,64,0);
            Check(pointer.Top==screen.Bottom-1,"bottom pixel");
            foreach(var other in System.Windows.Forms.Screen.AllScreens){
                var b=other.Bounds;
                if(b.Right!=screen.Left||b.Top>screen.Top+50||b.Bottom<=screen.Top+50)continue;
                pointer.Location=new System.Drawing.Point(screen.Left+2,screen.Top+50);
                pointer.Dispatch(1,-5,0,0);
                Check(pointer.Left==screen.Left-3,"cross left monitor seam");
                pointer.Dispatch(1,5,0,0);
                Check(pointer.Left==screen.Left+2,"cross right monitor seam");
            }
            pointer.Location=new System.Drawing.Point(host.Right-115,host.Top+16);
            pointer.Dispatch(2,0,0,0);pointer.Dispatch(4,0,0,0);
            System.Windows.Forms.Application.DoEvents();
            Check(host.WindowState==System.Windows.Forms.FormWindowState.Minimized,"caption minimize");
            foreach(bool caption in new[]{true,false}){
                using(var app=new Studio{TopMost=true}){
                    app.tick.Stop();en=false;app.MousePicker();app.Show();app.BringToFront();
                    System.Windows.Forms.Application.DoEvents();
                    if(caption){
                        app.RunMouse(IntPtr.Zero);
                        var input=app.mouse;
                        input.Feed(new XState{bits=32},.02);
                        Check(!app.pointer.Visible&&app.keyboard.Visible,"keyboard owns pointer");
                        input.Feed(new XState{bits=256},.02);
                        Check(app.keyboard.Selected.Text=="H","keyboard shift");
                        for(int n=0;n<6;n++){
                            input.Feed(new XState(),.02);
                            input.Feed(new XState{lx=32000},.02);
                        }
                        Check(app.keyboard.Selected.Text=="×","reachable close key");
                        input.Feed(new XState{bits=4096},.02);
                        Check(app.keyboard==null&&app.pointer.Visible,"A activates selected key");
                        input.Feed(new XState(),.02);
                        input.Feed(new XState{bits=32},.02);
                        input.Feed(new XState{bits=8192},.02);
                        Check(app.keyboard==null&&app.pointer.Visible,"B restores pointer");
                        app.EndMouse();
                    }
                    var exit=app.Controls.OfType<System.Windows.Forms.Button>().Single(x=>x.Text=="Uygulamayı kapat");
                    pointer.Location=caption?new System.Drawing.Point(app.Right-24,app.Top+16):exit.PointToScreen(new System.Drawing.Point(30,18));
                    System.Windows.Forms.Application.DoEvents();
                    Check(pointer.IsOver(caption?app.Handle:exit.Handle),"close target");
                    pointer.Dispatch(2,0,0,0);pointer.CancelClick();pointer.Dispatch(4,0,0,0);
                    System.Windows.Forms.Application.DoEvents();Check(!app.IsDisposed,"cancel pending exit");
                    pointer.Dispatch(2,0,0,0);pointer.Dispatch(4,0,0,0);
                    System.Windows.Forms.Application.DoEvents();Check(app.IsDisposed,"close Studio "+caption);
                }
            }
        }
    }
}
