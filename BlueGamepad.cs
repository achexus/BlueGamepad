using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Nefarius.ViGEm.Client;
using Nefarius.ViGEm.Client.Targets;
using B=Nefarius.ViGEm.Client.Targets.Xbox360.Xbox360Button;
using A=Nefarius.ViGEm.Client.Targets.Xbox360.Xbox360Axis;
using S=Nefarius.ViGEm.Client.Targets.Xbox360.Xbox360Slider;
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.0.0")]
partial class Studio:Form {
 class Model{public string title,device,shape;public Binding[] binds;
 public override string ToString(){return title;}
 public string Pack(){return string.Join("\n",new[]{"PADLAB/1",title,device,shape}.Concat(binds.Select(b=>b.Valid?b.ToString():";0;1")));}
 public static Model Parse(string data){if(data.Length>4096)throw new FormatException();string[] a=data.TrimEnd('\r','\n').Replace("\r","").Split('\n');if((a.Length!=31&&a.Length!=targets.Length+4)||a[0]!="PADLAB/1"||a[1].Trim().Length<2||a[1].Length>60||a[1].Any(char.IsControl)||!System.Text.RegularExpressions.Regex.IsMatch(a[2],"^[a-f0-9]{32}$")||!System.Text.RegularExpressions.Regex.IsMatch(a[3],"^[0-9]{1,3}/[0-9]{1,3}/[0-9]{1,3}$"))throw new FormatException();
 var result=new Model{title=a[1],device=a[2],shape=a[3],binds=Blank()};var size=a[3].Split('/').Select(int.Parse).ToArray();
 for(int i=0;i<a.Length-4;i++){string[] e=a[i+4].Split(';');if(e.Length!=3)throw new FormatException();var b=new Binding{k=e[0],zero=int.Parse(e[1]),dir=int.Parse(e[2])};
 if(b.k!=""){if(i==27&&!b.k.StartsWith("b"))throw new FormatException();if(!System.Text.RegularExpressions.Regex.IsMatch(b.k,@"^([ab][0-9]{1,3}|h[0-9]{1,3}\.[1248])$")||b.zero< -32768||b.zero>32767||Math.Abs(b.dir)!=1||Stick(i)&&b.k[0]!='a'||int.Parse(b.k.Substring(1).Split('.')[0])>=size["bah".IndexOf(b.k[0])])throw new FormatException();result.binds[i]=b;}}
 if(!result.binds.Any(x=>x.Valid))throw new FormatException();return result;}}
 string modelDir{get{return Path.Combine(Path.GetDirectoryName(folder),"Models");}}
 string Shape(){return nb+"/"+na+"/"+nh;}
 Model chosen;
 void StoreModel(Model m){Directory.CreateDirectory(modelDir);string path=Path.Combine(modelDir,Guid.NewGuid().ToString("N")+".padmodel");File.WriteAllText(path,m.Pack(),new UTF8Encoding(false));}
 string Ask(string prompt,string initial){using(var d=new Form{Text="PadLab",Font=Font,BackColor=paper,ClientSize=new Size(490,182),FormBorderStyle=FormBorderStyle.FixedDialog,StartPosition=FormStartPosition.CenterParent,MinimizeBox=false,MaximizeBox=false}){
 var t=new TextBox{Bounds=new Rectangle(25,63,440,36),Text=initial,AccessibleName=prompt,MaxLength=initial==""?60:1200};var ok=new KeyButton{Text=T("Devam","Continue"),Bounds=new Rectangle(275,115,190,46),DialogResult=DialogResult.OK,main=true};var cancel=new KeyButton{Text=T("İptal","Cancel"),Bounds=new Rectangle(25,115,166,46),DialogResult=DialogResult.Cancel};d.Controls.AddRange(new Control[]{t,new Label{Text=prompt,Bounds=new Rectangle(25,21,445,35)},ok,cancel});d.AcceptButton=ok;d.CancelButton=cancel;return d.ShowDialog(this)==DialogResult.OK?t.Text.Trim():null;}}
 void PublishLocal(){string name=Ask(T("Marka ve model kodu · Seri numarası yazma","Brand and model code · Do not enter a serial number"),"");if(name==null)return;
 try{var m=Model.Parse(new Model{title=name,device=guid,shape=Shape(),binds=Exclusive()}.Pack());using(var save=new SaveFileDialog{FileName="controller.padmodel",Filter="PadLab|*.padmodel"})if(save.ShowDialog()==DialogResult.OK){File.WriteAllText(save.FileName,m.Pack(),new UTF8Encoding(false));StoreModel(m);hint=T("Model kaydedildi.","Model saved.");}}
 catch{hint=T("Geçerli model adı ve eşleme gerekiyor.","A valid model name and mapping are required.");}UpdateText();}
 static string ReadModel(Stream st){using(st){byte[] b=new byte[4097];int p=0,n;while(p<b.Length&&(n=st.Read(b,p,b.Length-p))>0)p+=n;if(p>4096)throw new FormatException();return new UTF8Encoding(false,true).GetString(b,0,p);}}
 async void ImportModel(bool web){try{string data;if(web){string url=Ask(T("Doğrudan HTTPS model bağlantısı","Direct HTTPS model link"),"https://");if(url==null)return;
 var uri=new Uri(url);if(uri.Scheme!="https"||uri.IsLoopback||uri.UserInfo!="")throw new FormatException();
 status.Text=T("Model indiriliyor…","Downloading model…");Enabled=false;
 try{data=await System.Threading.Tasks.Task.Run(()=>{var req=(System.Net.HttpWebRequest)System.Net.WebRequest.Create(uri);req.AllowAutoRedirect=false;req.Timeout=req.ReadWriteTimeout=8000;using(var r=(System.Net.HttpWebResponse)req.GetResponse()){if(r.StatusCode!=System.Net.HttpStatusCode.OK)throw new FormatException();return ReadModel(r.GetResponseStream());}});}finally{Enabled=true;}}
 else{using(var dlg=new OpenFileDialog{Filter="PadLab|*.padmodel"}){if(dlg.ShowDialog()!=DialogResult.OK)return;data=ReadModel(File.OpenRead(dlg.FileName));}}
 var m=Model.Parse(data);status.Text="";if(MessageBox.Show(this,m.title+"\n"+T("Hazır modellere eklensin mi?","Add to local models?"),"PadLab",MessageBoxButtons.YesNo)==DialogResult.Yes){StoreModel(m);Catalog();}}
 catch{status.Text=T("Model alınamadı. Bağlantıyı veya dosyayı kontrol et.","Could not load model. Check the link or file.");}}
 void Catalog(){chosen=null;Page(4,T("Hazır modeller","Saved models"),Home);var lb=new ListBox{Bounds=new Rectangle(222,224,532,180),IntegralHeight=false,AccessibleName=T("Model listesi","Models")};StyleList(lb,44);Controls.Add(lb);
 try{if(Directory.Exists(modelDir))foreach(string p in Directory.GetFiles(modelDir,"*.padmodel").OrderByDescending(x=>File.GetLastWriteTime(x)))try{lb.Items.Add(Model.Parse(ReadModel(File.OpenRead(p))));}catch{} }catch{}
 if(lb.Items.Count>0)lb.SelectedIndex=0;else{lb.Visible=false;L(T("Henüz kayıtlı model yok.","No models saved yet."),242,265,492,66,19,muted).TextAlign=ContentAlignment.MiddleCenter;}
 Button imp=null;imp=Btn(T("İçe aktar   ⋯","Import   ⋯"),222,438,180,()=>{var menu=new ContextMenuStrip{Font=Font};menu.Items.Add(T("Dosyadan","From file"),null,(o,e)=>ImportModel(false));menu.Items.Add(T("Bağlantıdan","From link"),null,(o,e)=>ImportModel(true));menu.Closed+=(o,e)=>BeginInvoke((Action)(()=>menu.Dispose()));menu.Show(imp,new Point(0,imp.Height));});
 var use=Btn(T("Modeli kullan","Use model"),565,438,189,()=>{var choice=lb.SelectedItem as Model;if(choice!=null){Devices(null);chosen=choice;back=Catalog;}} ,true);use.Visible=lb.Items.Count>0;lb.MouseDoubleClick+=(o,e)=>{if(lb.IndexFromPoint(e.Location)>=0)use.PerformClick();};}
static bool en;
 static string T(string tr,string us){return en?us:tr;}
 static string langPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PadLab","language");
 void Language(){en=!en;try{Directory.CreateDirectory(Path.GetDirectoryName(langPath));File.WriteAllText(langPath,en?"en":"tr");}catch{MessageBox.Show(T("Dil kaydedilemedi.","Could not save language."));}Home();}
 static bool Stick(int i){return i>=16&&i<20;}
 static bool Dpad(int i){return i>=4&&i<=7;}
 static bool Shared(int i,int j){return Stick(i)&&Dpad(j)||Dpad(i)&&Stick(j);}
 bool Conflict(Binding b,int i){for(int j=0;j<map.Length;j++){Binding m=map[j];if(j==i||!m.Valid||b.k!=m.k||Shared(i,j))continue;if(b.dir!=m.dir&&b.k.StartsWith("a")&&!Stick(i)&&!Stick(j))continue;return true;}return false;}
 bool Shares(Binding b,int i){return map.Where((m,j)=>m.Valid&&m.k==b.k&&Shared(i,j)).Any();}

 void Extra(){ContextMenuStrip menu=new ContextMenuStrip{Font=Font};
 for(int i=20;i<27;i++){int j=i;menu.Items.Add(labels[i]+(map[i].Valid?"    ✓":""),null,(s,e)=>{editing=true;Go(j);});}
 menu.Closed+=(s,e)=>BeginInvoke((Action)(()=>menu.Dispose()));menu.Show(extraButton,new Point(extraButton.Width,0),ToolStripDropDownDirection.Right);}
 Button extraButton;
 string Axes(){return string.Join("   ",Enumerable.Range(0,Math.Min(na,6)).Select(i=>"A"+i+" "+(frame.Get("a"+i)/327.68).ToString("+0;-0;0")+"%"));}
 int[] driftAxis=new int[4];float[] maxDrift=new float[2];bool[] usable=new bool[2];
 readonly List<float>[] samples={new List<float>(),new List<float>()};
 readonly System.Diagnostics.Stopwatch driftClock=new System.Diagnostics.Stopwatch();
 string lastDrift="";
 static float Median(List<float> vals){
 return vals.Count==0?0:Core.bg_median(vals.ToArray(),vals.Count);}
 List<float>[] rawX={new List<float>(),new List<float>()},rawY={new List<float>(),new List<float>()};
 double lastTime,gap;string statistics="";
 bool[] moved=new bool[2],compare=new bool[2],readyCenter=new bool[2];
 float[] priorCenter=new float[4];string centerNote="",compactResult="";
 void ResetPair(){Array.Clear(moved,0,2);Array.Clear(compare,0,2);Array.Clear(readyCenter,0,2);centerNote="";}
 void TrackReturn(){
 if(lastDrift=="")return;
 for(int i=0;i<2;i++)if(!moved[i]&&usable[i]){
 int k=2*i;
 moved[i]=Math.Abs(frame.Get("a"+driftAxis[k]))>8192||Math.Abs(frame.Get("a"+driftAxis[k+1]))>8192;}}
 void SavePrior(){
 for(int i=0;i<2;i++){
 compare[i]=moved[i]&&StablePair(i);
 if(compare[i]){priorCenter[2*i]=Median(rawX[i]);priorCenter[2*i+1]=Median(rawY[i]);}
 moved[i]=readyCenter[i]=false;}centerNote="";}
 void ComparePair(){
 var states=new List<string>();
 for(int i=0;i<2;i++){
 string side=i==0?T("Sol","Left"):T("Sağ","Right");
 bool stable=StablePair(i);
 double dx=Median(rawX[i])-priorCenter[2*i],dy=Median(rawY[i])-priorCenter[2*i+1];
 readyCenter[i]=stable&&compare[i]&&dx*dx+dy*dy<=164*164;
 states.Add(side+(readyCenter[i]?T(" hazır"," ready"):!stable?T(" uygun değil"," unavailable"):compare[i]?T(" tutarsız"," inconsistent"):T(" tekrar ölç"," repeat")));}
 centerNote=string.Join("   ·   ",states);
 if(!readyCenter.Any(x=>x)&&!StablePair(0)&&!StablePair(1))centerNote=T("Çubukları bırakıp tekrar ölç. Ayrı eksen yoksa düzeltme yapılamaz.","Release and repeat. Correction requires independent axes.");if(readyCenter.Any(x=>x))centerNote+=T("   |   Merkez ayarı hazır","   |   Center setup ready");
 else if(StablePair(0)||StablePair(1))centerNote+=T("   |   Çubukları it, bırak ve yeniden ölç.","   |   Move sticks, release and retest.");}
 void StartDrift(){SavePrior();ClearCenter();Invalidate();lastTime=1;gap=0;statistics="";foreach(var a in rawX.Concat(rawY))a.Clear();
 var available=new SortedSet<int>(Enumerable.Range(0,na));
 for(int j=10;j<=11;j++){int axis;var b=map[j];if(b.Valid&&b.k.StartsWith("a")&&int.TryParse(b.k.Substring(1),out axis))available.Remove(axis);}
 for(int i=0;i<4;i++){int axis;var b=map[16+i];driftAxis[i]=-1;
 if(b.Valid&&b.k.StartsWith("a")&&int.TryParse(b.k.Substring(1),out axis)&&available.Remove(axis))driftAxis[i]=axis;}
 if(stage==0)for(int i=0;i<4;i++)if(!map[16+i].Valid&&available.Count!=0){driftAxis[i]=available.Min;available.Remove(driftAxis[i]);}
 for(int i=0;i<2;i++){usable[i]=driftAxis[2*i]>=0&&driftAxis[2*i+1]>=0;maxDrift[i]=0;samples[i].Clear();}
 lastDrift="";if(!usable.Any(x=>x)){hint=T("Eksen çifti yok. Sinyal ayrıntılarında çubuk hareketini kontrol et.","No axis pair. Check stick movement in Signal details.");measure=DateTime.MinValue;return;}
 driftClock.Restart();measure=DateTime.Now;hint=T("Çubukları bırak. Bir saniye sonra başlıyor.","Release both sticks. Starting in one second.");}
 string DriftLine(){return string.Join("\r\n",Enumerable.Range(0,2).Select(i=>{
 if(!usable[i])return (i==0?T("Sol","Left"):T("Sağ","Right"))+T(" ölçülemedi. Sinyal ayrıntılarında iki ekseni de kontrol et."," unavailable. Check both axes in Signal details.");
 string axis="A"+driftAxis[i*2]+"/A"+driftAxis[i*2+1];
 string label=map[16+2*i].Valid&&map[17+2*i].Valid?(i==0?T("Sol ","Left "):T("Sağ ","Right ")):"";
 return label+axis+"    "+T("Medyan ","Median ")+Median(samples[i]).ToString("P2")+"     "+T("Tepe ","Peak ")+maxDrift[i].ToString("P2");}));}
 void Drift(){DriftAt(driftClock.Elapsed.TotalSeconds);}
 void DriftAt(double seconds){
 if(seconds<1)return;gap=Math.Max(gap,seconds-lastTime);lastTime=seconds;
 if(seconds<=6)for(int i=0;i<2;i++)if(usable[i]){string a="a"+driftAxis[2*i],b="a"+driftAxis[2*i+1];if(!frame.ContainsKey(a)||!frame.ContainsKey(b))continue;
 double x=frame[a]/32768.0,y=frame[b]/32768.0;float radius=(float)Math.Sqrt(x*x+y*y);
 rawX[i].Add(frame[a]);rawY[i].Add(frame[b]);samples[i].Add(radius);maxDrift[i]=Math.Max(maxDrift[i],radius);}
 if(seconds<6){hint=T("Çubukları serbest bırak   ·   ","Keep sticks released   ·   ")+Math.Ceiling(6-seconds)+" s";return;}
 measure=DateTime.MinValue;driftClock.Stop();
 for(int i=0;i<2;i++)if(samples[i].Count<40)usable[i]=false;if(gap>0.5||!usable.Any(v=>v)){hint=T("Yeterli örnek yok. Ölçümü tekrarla.","Too few samples. Try again.");return;}
 statistics=string.Join("\r\n",Enumerable.Range(0,2).Where(i=>usable[i]).Select(DriftStats));lastDrift=DriftLine();if(Enumerable.Range(0,2).Where(i=>usable[i]).All(i=>maxDrift[i]==0))lastDrift+="\r\n"+T("Sıfır bildirildi. Donanım filtreliyor olabilir.","Zero reported. Hardware filtering is possible.");ComparePair();compactResult=string.Join("     ",Enumerable.Range(0,2).Select(i=>(i==0?T("Sol ","Left "):T("Sağ ","Right "))+(usable[i]?(map[16+i*2].Valid&&map[17+i*2].Valid?"":"~")+Median(samples[i]).ToString("P2"):T("ölçülemedi","unavailable"))))+"\r\n"+centerNote;hint=lastDrift;
 }
 string SourceName(string key){
 var names=labels;
 var matches=Enumerable.Range(0,27).Where(i=>i!=step&&map[i].Valid&&map[i].k==key).Select(i=>names[i]).ToArray();
 return matches.Length==0?key:string.Join(", ",matches)+" ("+key+")";}
 void SkipShared(){
 if(mode!=1||pending==null||!live||home)return;
 pending=null;if(editing)Review();else if(Dpad(step)&&!map[step].Valid)Next(new Binding{k="-"});else Go(step+1);}
 void Signal(){if(pending!=null||mode!=1||!Stick(step)||pressed!=null)return;string movement=string.Join("  ",frame.Where(x=>!x.Key.StartsWith("a")&&x.Value>0).Select(x=>SourceName(x.Key)));if(movement!="")hint=T("Düğme sinyali: ","Button signal: ")+movement+T(". Ayrı bir çubuk ekseni gelmedi.",". No separate stick axis detected.");}
const string dll="SDL3.dll";
 [StructLayout(LayoutKind.Sequential)]struct G{public ulong a,b;}
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_Init(uint flags);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern void SDL_Quit();
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_SetHint(string k,string v);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern void SDL_UpdateJoysticks();
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern IntPtr SDL_GetJoysticks(out int n);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern void SDL_free(IntPtr p);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern IntPtr SDL_GetJoystickNameForID(uint id);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern G SDL_GetJoystickGUIDForID(uint id);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern void SDL_GUIDToString(G g,StringBuilder b,int n);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern IntPtr SDL_OpenJoystick(uint id);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern void SDL_CloseJoystick(IntPtr p);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_JoystickConnected(IntPtr p);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern int SDL_GetNumJoystickButtons(IntPtr p);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern int SDL_GetNumJoystickAxes(IntPtr p);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern int SDL_GetNumJoystickHats(IntPtr p);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_GetJoystickButton(IntPtr p,int i);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern short SDL_GetJoystickAxis(IntPtr p,int i);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_GetJoystickHat(IntPtr p,int i);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern int SDL_AddGamepadMapping(byte[] text);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern uint SDL_AttachVirtualJoystick(byte[] d);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_SetJoystickVirtualButton(IntPtr p,int i,byte b);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_SetJoystickVirtualAxis(IntPtr p,int i,short v);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_SetJoystickVirtualHat(IntPtr p,int i,byte v);
 [DllImport(dll,CallingConvention=CallingConvention.Cdecl)]static extern byte SDL_DetachVirtualJoystick(uint id);
 static string Utf(IntPtr p){if(p==IntPtr.Zero)return "USB";int n=0;while(Marshal.ReadByte(p,n)!=0)n++;byte[] b=new byte[n];Marshal.Copy(p,b,0,n);return Encoding.UTF8.GetString(b);}
 static string GuidOf(uint i){var s=new StringBuilder(33);SDL_GUIDToString(SDL_GetJoystickGUIDForID(i),s,33);return s.ToString();}
 class Device{public uint id;public string guid,name;public override string ToString(){return name;}}
 class Frame:Dictionary<string,int>{public int Get(string k){int n;return TryGetValue(k,out n)?n:0;}}
 IntPtr pad;int nb,na,nh;
 Frame Read(){var f=new Frame();ReadInto(f);return f;}
 string[] inputKeys;
 void ReadInto(Frame f){
 if(inputKeys==null||inputKeys.Length!=nb+na+4*nh||cachedButtons!=nb||cachedAxes!=na){
 cachedButtons=nb;cachedAxes=na;inputKeys=Enumerable.Range(0,nb).Select(j=>"b"+j).Concat(Enumerable.Range(0,na).Select(j=>"a"+j)).Concat(Enumerable.Range(0,nh).SelectMany(h=>new[]{1,2,4,8}.Select(m=>"h"+h+"."+m))).ToArray();}
 int idx=0;for(int i=0;i<nb;i++)f[inputKeys[idx++]]=SDL_GetJoystickButton(pad,i)*32767;for(int i=0;i<na;i++)f[inputKeys[idx++]]=SDL_GetJoystickAxis(pad,i);for(int i=0;i<nh;i++){int m=SDL_GetJoystickHat(pad,i);for(int j=1;j<=8;j*=2)f[inputKeys[idx++]]=(m&j)==0?0:32767;}} int cachedButtons,cachedAxes;
 static string[] targets="a b x y dpup dpright dpdown dpleft leftshoulder rightshoulder lefttrigger righttrigger back start leftstick rightstick leftx lefty rightx righty guide misc1 touchpad paddle1 paddle2 paddle3 paddle4 misc2".Split();
 static string[] labels{get{return T("A  ·  Alt|B  ·  Sağ|X  ·  Sol|Y  ·  Üst|Yön · yukarı|Yön · sağ|Yön · aşağı|Yön · sol|Sol omuz|Sağ omuz|Sol tetik|Sağ tetik|Orta · sol|Orta · sağ|Sol çubuğa bas|Sağ çubuğa bas|Sol çubuk →|Sol çubuk ↓|Sağ çubuk →|Sağ çubuk ↓|Ana tuş / Guide|Paylaş / Capture|Dokunmatik tık|Arka 1|Arka 2|Arka 3|Arka 4|Analog / Mode","A  ·  Bottom|B  ·  Right|X  ·  Left|Y  ·  Top|D-pad · up|D-pad · right|D-pad · down|D-pad · left|Left bumper|Right bumper|Left trigger|Right trigger|Center · left|Center · right|Left stick click|Right stick click|Left stick →|Left stick ↓|Right stick →|Right stick ↓|Home / Guide|Share / Capture|Touchpad click|Paddle 1|Paddle 2|Paddle 3|Paddle 4|Analog / Mode").Split('|');}}
 class Binding{public string k="";public int zero,dir=1;public bool Valid{get{return k.Length>0&&k!="?"&&k!="-";}}
 public float Value(Frame f,int i){if(!Valid||!f.ContainsKey(k))return 0;return Core.bg_value(f[k],zero,dir,Stick(i)?1:0);}
 public string Code(int i){if(!k.StartsWith("a"))return k;if(i<16&&Math.Abs(zero)<16000)return (dir<0?"-":"+")+k;return k+(dir<0?"~":"");}
 public override string ToString(){return k+";"+zero+";"+dir;}}
 static Binding Detect(Frame rest,Frame f,int i){Binding r=null;int best=0,next=0;foreach(var e in f){if(i==27&&!e.Key.StartsWith("b"))continue;bool ax=e.Key.StartsWith("a");int z=rest.Get(e.Key),d=e.Value-z;int score=Core.bg_score(d,ax?1:0,e.Key.StartsWith("h")?1:0,i);if(score==0)continue;
 if(score>best){next=best;best=score;r=new Binding{k=e.Key,zero=z,dir=Math.Sign(d)};}else next=Math.Max(score,next);}return best-next<3000?null:r;}
 static Binding[] Blank(){return targets.Select(t=>new Binding()).ToArray();}
 Binding[] map=Blank();Frame frame=new Frame(),rest;Binding pressed,first;int step,stable;bool live,testing;string project,guid,file,hint="",warning="";
 string folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PadLab","Projects");
 string Mapping(){var m=guid+",PadLab Windows,";for(int i=0;i<map.Length;i++)if(map[i].Valid&&!MutedDirection(i))m+=targets[i]+":"+map[i].Code(i)+",";return m+"platform:Windows,";}
  string[] loadedLines;
 static FileStream EditLock(string path){
 return new FileStream(path+".editing",FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None,1,FileOptions.DeleteOnClose);
 }
 void Save(){
 try{
 Directory.CreateDirectory(folder);
 using(EditLock(file)){
 if(loadedLines!=null){
 if(!File.Exists(file)||!ReadProfile(file).SequenceEqual(loadedLines)){
 warning=T("Proje değişti veya taşındı. Kaydetmeden önce yeniden aç.","Project changed or moved. Reopen it before saving.");return;}
 if((loadedLines.Length==22||loadedLines.Length==29)&&!File.Exists(file+".v1.bak"))File.Copy(file,file+".v1.bak");
 }
 var next=new[]{project,guid}.Concat(map.Select(x=>x.ToString())).ToArray();
 string tmp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");
 File.WriteAllLines(tmp,next);
 if(loadedLines!=null)File.Replace(tmp,file,null);else File.Move(tmp,file);
 loadedLines=next;warning="";
 }
 }catch(FormatException){warning=T("Kayıt okunamadı. Özgün dosya korundu.","Unreadable project. Original kept.");}
 catch{warning=T("Kayıt yapılamadı. Dosyayı ve izinleri kontrol et.","Could not save. Check file and permissions.");}
 }void LoadFile(string path){string[] a=ReadProfile(path);if((a.Length!=22&&a.Length!=29&&a.Length!=targets.Length+2)||a[1]!=guid)throw new Exception();var m=Blank();for(int i=0;i<a.Length-2;i++){var t=a[i+2].Split(';');m[i]=new Binding{k=t[0],zero=int.Parse(t[1]),dir=int.Parse(t[2])};if(m[i].Valid&&Stick(i)&&!t[0].StartsWith("a")||live&&m[i].Valid&&!frame.ContainsKey(t[0])||Math.Abs(m[i].zero)>32768||Math.Abs(m[i].dir)!=1)throw new Exception();}map=m;file=path;project=a[0];loadedLines=a;}
 ViGEmClient bus;IXbox360Controller xbox;
 static B[] keys={B.A,B.B,B.X,B.Y,B.Up,B.Right,B.Down,B.Left,B.LeftShoulder,B.RightShoulder,null,null,B.Back,B.Start,B.LeftThumb,B.RightThumb};
 [StructLayout(LayoutKind.Sequential)]
 struct XState{public uint packet;public ushort bits;public byte lt,rt;public short lx,ly,rx,ry;
 public bool Active(){return (bits&0xf3ff)!=0||lt>64||rt>64||Math.Abs((int)lx)>10000||Math.Abs((int)ly)>10000||Math.Abs((int)rx)>10000||Math.Abs((int)ry)>10000;}
 public bool Near(XState x){return ((bits^x.bits)&0xf3ff)==0&&lt==x.lt&&rt==x.rt&&lx==x.lx&&ly==x.ly&&rx==x.rx&&ry==x.ry;}}
 [DllImport("xinput1_4.dll",EntryPoint="XInputGetState",ExactSpelling=true)]
 [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
 static extern uint ReadXbox(uint slot,out XState state);
 static readonly ushort[] masks={4096,8192,16384,32768,1,8,2,4,256,512,0,0,32,16,64,128};
 XState Expected(){
 var r=new XState();for(int i=0;i<16;i++)if(V(i)>.5)r.bits|=masks[i];
 r.lt=(byte)(255*V(10));r.rt=(byte)(255*V(11));r.lx=(short)(32767*Output(16));r.ly=(short)(-32767*Output(17));r.rx=(short)(32767*Output(18));r.ry=(short)(-32767*Output(19));return r;}
 class Echo{
 public int phase,slot=-1;uint packet;
 public void Reset(){phase=0;slot=-1;}
 public void Feed(int id,bool read,XState expected,XState actual){
 if(id!=slot)Reset();
 if(!read||id<0||id>3){Reset();phase=-1;return;}slot=id;
 if(!expected.Near(actual)){phase=-2;return;}
 if(phase<0)phase=0;
 if(phase==0&&!actual.Active()){packet=actual.packet;phase=1;}
 else if(phase==1&&actual.Active()&&packet!=actual.packet){packet=actual.packet;phase=2;}
 else if(phase==2&&!actual.Active()&&packet!=actual.packet)phase=3;
 }}
 Echo echo=new Echo();bool noApi;
 readonly System.Diagnostics.Stopwatch echoClock=new System.Diagnostics.Stopwatch();
 void VerifyXbox(){
 if(noApi||echoClock.IsRunning&&echoClock.ElapsedMilliseconds<80)return;
 echoClock.Restart();
 try{int id=xbox.UserIndex;XState state=new XState();bool read=id>=0&&id<4&&ReadXbox((uint)id,out state)==0;echo.Feed(id,read,Expected(),state);}
 catch(DllNotFoundException){noApi=true;echo.phase=-1;}catch(EntryPointNotFoundException){noApi=true;echo.phase=-1;}catch(Exception){echo.Reset();echo.phase=-1;}}
 string EchoNote(){switch(echo.phase){
 case 3:return T("XInput · Hareket ve dönüş eşleşti","XInput · Input and return matched");
 case 2:return T("XInput · Şimdi serbest bırak","XInput · Release now");
 case 1:return T("XInput · Bir tuşa basılı tut","XInput · Hold a button");
 case -1:return T("XInput okunamadı","XInput unavailable");
 case -2:return T("XInput · Değerler eşleşmedi","XInput · Values differ");
 default:return T("XInput · Girişleri serbest bırak","XInput · Release controls");}}
 void Stop(){LeaveSession();if(pulse!=null){pulse.Dispose();pulse=null;}DropPeer();sent=false;primed=false;echo.Reset();echoClock.Reset();noApi=false;try{if(xbox!=null)xbox.Disconnect();}catch{}xbox=null;if(bus!=null){try{bus.Dispose();}catch{}bus=null;}ReleaseOutput();}
 bool primed; void Push(){if(xbox==null)return;try{if(!primed){xbox.SetAxisValue(A.LeftThumbX,1);xbox.SubmitReport();primed=true;}var report=BuildReport();
 if(sent&&report.bits==previousSent.bits&&report.Near(previousSent)){VerifyXbox();return;}
 for(int i=0;i<16;i++)if(keys[i]!=null)xbox.SetButtonState(keys[i],(report.bits&masks[i])!=0);
 xbox.SetButtonState(B.Guide,(report.bits&1024)!=0);xbox.SetSliderValue(S.LeftTrigger,report.lt);xbox.SetSliderValue(S.RightTrigger,report.rt);
 xbox.SetAxisValue(A.LeftThumbX,report.lx);xbox.SetAxisValue(A.LeftThumbY,report.ly);xbox.SetAxisValue(A.RightThumbX,report.rx);xbox.SetAxisValue(A.RightThumbY,report.ry);xbox.SubmitReport();previousSent=report;sent=true;submissions++;VerifyXbox();}catch{Stop();hint=T("Sanal çıkış durdu.","Virtual output stopped.");Issue(hint);}}
 Binding[] adjusted=new Binding[4];
 bool Adjusted(){return adjusted.Any(x=>x!=null);}
 void ClearCenter(){Array.Clear(adjusted,0,4);}
 float Output(int i){return Stick(i)&&adjusted[i-16]!=null?adjusted[i-16].Value(frame,i):V(i);}
 bool StablePair(int side){
 int j=side*2;
 if(lastDrift==""||!usable[side]||samples[side].Count<40||maxDrift[side]>.08f)return false;
 for(int k=j;k<j+2;k++)if(!map[16+k].Valid||map[16+k].k!="a"+driftAxis[k]||Ambiguous(16+k))return false;
 foreach(var values in new[]{rawX[side],rawY[side]})if(values.Count<40||values.Max()-values.Min()>490)return false;
 return true;}
 void Center(){
 if(Adjusted()){ClearCenter();hint=T("Merkez düzeltmesi kapatıldı.","Center correction off.");}
 else{
 for(int i=0;i<2;i++)if(readyCenter[i]&&StablePair(i))for(int k=2*i;k<2*i+2;k++){
 var src=map[k+16];adjusted[k]=new Binding{k=src.k,dir=src.dir,zero=(int)Math.Round((priorCenter[k]+Median(k%2==0?rawX[i]:rawY[i]))/2)};}
 hint=Adjusted()?T("Oturumluk düzeltme: ","Session correction: ")+CenterNames()+T(". Ham veri korunur.",". Raw data unchanged."):T("İki tutarlı ölçüm gerekli. Arada çubukları itip bırak.","Two consistent readings required. Move and release the sticks between runs.");}
 Invalidate();UpdateText();}
 string CenterNames(){return string.Join(" / ",Enumerable.Range(0,2).Where(i=>adjusted[2*i]!=null).Select(i=>i==0?T("Sol","Left"):T("Sağ","Right")));}
 bool MutedDirection(int i){return Dpad(i)&&Ambiguous(i);}
 Binding[] Exclusive(){
 var copy=(Binding[])map.Clone();
 for(int j=4;j<=7;j++)if(MutedDirection(j))copy[j]=new Binding{k="-"};
 return copy;}
 float V(int i){return MutedDirection(i)?0:map[i].Value(frame,i);}
 static int DriverState(){
 try{using(var key=Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\ViGEmBus"))return key==null?0:1;}catch{return -1;}}
 static bool Supported(Binding[] bindings){return bindings.Take(21).Any(x=>x.Valid);}
 bool CanStart(int state){return state==1&&live&&pad!=IntPtr.Zero&&Supported(map)&&!testing;}
 string DriverNote(int state){return state==0?T("ViGEmBus kaydı bulunamadı. Sanal çıkış kullanılamıyor.","ViGEmBus registration missing. Virtual output unavailable."):state<0?T("Sürücü durumu okunamadı.","Cannot read driver status."):T("ViGEmBus kaydı mevcut. Bağlantı başlatırken sınanacak.","ViGEmBus registered. Connection will be tested on start.");}
 const string driverUrl="https://github.com/nefarius/ViGEmBus/releases/download/v1.22.0/ViGEmBus_1.22.0_x64_x86_arm64.exe";
 static bool TrustedInstaller(Stream input){
 using(var sha=System.Security.Cryptography.SHA256.Create())return BitConverter.ToString(sha.ComputeHash(input)).Replace("-","")=="89220A7865076B342892F98865F3499FB7C4CFD673159E89D352C360FD014C6A";}
 void ManageDriver(int state){
 if(testing||xbox!=null)return;
 try{
 if(state==1){
 if(MessageBox.Show(this,T("ViGEmBus başka uygulamalar tarafından da kullanılabilir. Kaldırmak için Windows'ta Nefarius Virtual Gamepad Emulation Bus öğesini seç. Uygulamalar açılsın mı?","Other apps may depend on ViGEmBus. Select Nefarius Virtual Gamepad Emulation Bus in Windows to uninstall. Open Apps?"),"Blue Gamepad",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)System.Diagnostics.Process.Start("ms-settings:appsfeatures");return;}
 if(state!=0){hint=T("Sürücü kaydı okunamadı.","Driver registration unavailable.");return;}
 using(var pick=new OpenFileDialog{Title=T("Resmî ViGEmBus 1.22.0 paketini seç","Select official ViGEmBus 1.22.0 installer"),Filter="ViGEmBus 1.22.0|*.exe",CheckFileExists=true}){
 if(pick.ShowDialog(this)!=DialogResult.OK)return;
 using(var stream=new FileStream(pick.FileName,FileMode.Open,FileAccess.Read,FileShare.Read)){
 if(!TrustedInstaller(stream)){hint=T("Dosya resmî paketle eşleşmedi. Kurulum engellendi.","Installer mismatch. Installation blocked.");return;}
 if(MessageBox.Show(this,T("ViGEmBus 1.22.0 doğrulandı. Proje artık güncelleme almıyor. Windows kurucusunu açmak istiyor musun?","ViGEmBus 1.22.0 verified. This project is retired. Launch Windows setup?"),"Blue Gamepad",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 using(var installer=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(pick.FileName){UseShellExecute=true,Verb="runas"})){}
 hint=T("Kurulumdan sonra Sanal Xbox kolu ekranını yeniden aç.","Reopen Virtual Xbox pad after setup.");}}
 }catch(System.ComponentModel.Win32Exception e){hint=e.NativeErrorCode==1223?T("Kurulum iptal edildi.","Setup canceled."):T("Windows işlemi başlatamadı.","Windows could not start the action.");}
 catch(Exception){hint=T("Kurucu okunamadı. Resmî dosyayı seç.","Could not read installer. Select the official file.");}}
 bool OutputPanel(){
 int state=DriverState();
 using(var d=new Form{Text=T("Sanal Xbox kolu","Virtual Xbox pad"),Font=Font,BackColor=paper,ForeColor=ink,ClientSize=new Size(640,398),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false}){
 var allow=new KeyButton{Text=T("Başlat","Start"),main=true,Bounds=new Rectangle(460,328,150,42),Enabled=CanStart(state),DialogResult=DialogResult.OK};
 var close=new KeyButton{Text=T("Kapat","Close"),Bounds=new Rectangle(311,328,137,42),DialogResult=DialogResult.Cancel};
 var export=new KeyButton{Text=T("Profili kaydet…","Save profile…"),Bounds=new Rectangle(27,328,221,42),Enabled=live&&Supported(map),DialogResult=DialogResult.Yes};
 d.Controls.AddRange(new Control[]{
 new Label{Bounds=new Rectangle(30,24,580,40),Text=T("Xbox 360 çıkışı","Xbox 360 output"),Font=new Font("Segoe UI",16,FontStyle.Bold)},
 new Label{Bounds=new Rectangle(30,78,580,36),Text=map.Take(21).Count(x=>x.Valid)+T(" uyumlu giriş eşlendi."," compatible inputs mapped.")},
 new Label{Bounds=new Rectangle(30,118,580,52),ForeColor=state==1?blue:Color.FromArgb(153,60,20),Text=DriverNote(state)},
 new Label{Bounds=new Rectangle(30,178,580,60),Text=T("Başlatınca bir tuşa basıp bırak. Windows yanıtı XInput ile karşılaştırılır. İki kol seçiliyse çift komut oluşabilir.","After starting, press and release a button to check Windows input via XInput. Two controllers may cause double input.")},
 new Label{Bounds=new Rectangle(30,248,580,66),Text=T("Profil yalnızca eşlemeleri taşır. Sürücü kurmaz. Tekrar kullanmak için Hazır modeller → İçe aktar → Dosyadan yolunu izle.","A profile stores mappings only. It does not install a driver. Reuse it via Saved models → Import → From file.")},export,close,allow});
 var manage=new KeyButton{Text=state==1?T("Kaldırma ayarları…","Uninstall settings…"):T("Paketi kur…","Run installer…"),Bounds=new Rectangle(383,22,227,42),Enabled=state>=0,DialogResult=DialogResult.Retry};
 d.Controls[0].Width=335;d.Controls.Add(manage);manage.BringToFront();
 if(state==0){var link=new LinkLabel{Text=T("Resmî paketi indir","Download official installer"),Bounds=new Rectangle(378,83,230,30)};link.LinkClicked+=(o,e)=>{if(!testing)try{System.Diagnostics.Process.Start(driverUrl);}catch{link.Text=T("Tarayıcı açılamadı","Browser unavailable");}};foreach(Control item in d.Controls)if(item.Top==78)item.Width=335;d.Controls.Add(link);link.BringToFront();}
 d.CancelButton=close;
 if(testing)d.Shown+=(o,e)=>{using(var bmp=new Bitmap(d.Width,d.Height)){d.DrawToBitmap(bmp,new Rectangle(0,0,d.Width,d.Height));bmp.Save("Output.png",System.Drawing.Imaging.ImageFormat.Png);}close.PerformClick();};
 var result=d.ShowDialog(this);if(!live||home||mode!=2)return false;
 if(result==DialogResult.Retry){ManageDriver(state);return false;}if(result==DialogResult.Yes){PublishLocal();return false;}return result==DialogResult.OK&&CanStart(state)&&SDL_JoystickConnected(pad)!=0;}}
 void OpenBus(){if(NativePad())throw new InvalidOperationException();AcquireOutput();AttachTarget();if(peer!=null)peer.AttachTarget();
 if(!testing&&!home&&IsHandleCreated)pulse=new Pulse(this);}
 void AttachTarget(){bus=new ViGEmClient();xbox=bus.CreateXbox360Controller();xbox.AutoSubmitReport=false;xbox.Connect();Push();if(xbox==null)throw new IOException();}
 void Toggle(){if(xbox==null&&NativePad()){hint=T("Bu kol zaten XInput kullanıyor. USB projesini aç ve İki oyuncu seç.","This pad already uses XInput. Open your USB project and select Two players.");UpdateText();return;}if(xbox==null&&!OutputPanel())return;measure=DateTime.MinValue;if(xbox!=null){Stop();hint=T("Xbox çıkışı kapatıldı.","Xbox output stopped.");}else try{OpenBus();if(xbox!=null)hint=T("Oyunda dene ile kontrol et. Oynarken bu pencereyi açık tut.","Select Try in game. Keep this window open while playing.");}catch(InvalidOperationException){Stop();hint=T("Çıkış meşgul. Bildirim alanını kontrol et.","Output busy. Check the system tray.");}catch(Exception){Stop();hint=T("Xbox bağlantısı kurulamadı. Sürücüyü ve boş Xbox yuvasını kontrol et.","Xbox output unavailable. A compatible ViGEmBus is required. Save an SDL profile under More options.");}LayoutPage();}
static Color ink=Theme.TextPrimary,muted=Theme.TextMuted,blue=Theme.AccentBlue,paper=Theme.BgPrimary,green=Theme.StatusOk;
 ListBox list=new ListBox();TextBox title=new TextBox();ListBox projects=new ListBox{SelectionMode=SelectionMode.MultiExtended};List<string> files=new List<string>();Timer tick=new Timer();
 Label heading,sub,status;Button start;bool editing=false;bool home=true;int mode;DateTime measure;
 Label L(string s,int x,int y,int w,int h,int sz,Color c,bool bold=false){Label a=new Label{Bounds=new Rectangle(x,y,w,h),Text=s,Font=new Font("Segoe UI",sz,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),ForeColor=c,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};Controls.Add(a);return a;}
class KeyButton:Button{
 public bool main;bool hover;
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override void OnPaint(PaintEventArgs e){
 if(Parent==null||IsDisposed||Width<24||Height<24)return;
 PaintSafely(e.Graphics,()=>PaintButton(e),FindForm() as Studio,"Button");}
 void PaintButton(PaintEventArgs e){
 var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent.BackColor);
 using(var p=new GraphicsPath()){int w=Width-3,h=Height-3;int r=20;p.AddArc(1,1,r,r,180,90);p.AddArc(w-r,1,r,r,270,90);p.AddArc(w-r,h-r,r,r,0,90);p.AddArc(1,h-r,r,r,90,90);p.CloseFigure();
 if(main&&!Enabled){using(var fill=new SolidBrush(Color.FromArgb(226,232,242)))g.FillPath(fill,p);}else if(main&&Enabled){using(var b=new LinearGradientBrush(ClientRectangle,hover?Color.FromArgb(19,86,209):Color.FromArgb(47,115,242),Color.FromArgb(21,77,185),90f))g.FillPath(b,p);}
 else if(hover&&Enabled||Height>50||Height==34||Width>=290||Top==550){using(var b=new SolidBrush(hover&&Enabled?Color.FromArgb(218,231,253):Enabled?Color.White:paper))g.FillPath(b,p);}
 if(Focused&&ShowFocusCues)using(var pen=new Pen(main?Color.Gold:blue,3))g.DrawPath(pen,p);}
 TextRenderer.DrawText(g,Text,Font,ClientRectangle,!Enabled?muted:main?Color.White:ForeColor,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);}
 }
 Button Btn(string s,int x,int y,int w,Action fn,bool primary=false){var b=new KeyButton{ForeColor=ink,main=primary,Text=s,Bounds=new Rectangle(x,y,w,40),Font=new Font(primary?"Segoe UI":"Segoe UI",16,FontStyle.Regular,GraphicsUnit.Pixel),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,TabIndex=Controls.Count};b.Click+=(o,e)=>fn();Controls.Add(b);return b;}
 void Clear(){EndMouse();AcceptButton=null;mappingList=null;editButton=null;missingRows=new int[0];foreach(Control c in Controls.Cast<Control>().ToArray()){Controls.Remove(c);if(c!=list&&c!=title&&c!=projects)c.Dispose();}}
 int page;Action back;string selectedFile;
 void StyleList(ListBox box,int size){box.DrawMode=DrawMode.OwnerDrawFixed;box.ItemHeight=size;box.BorderStyle=BorderStyle.None;box.DrawItem+=(s,e)=>PaintSafely(e.Graphics,()=>{if(box.IsDisposed||e.Bounds.Width<1||e.Bounds.Height<10||e.Index<0||e.Index>=box.Items.Count)return;bool sel=(e.State&DrawItemState.Selected)!=0;using(var b=new SolidBrush(sel?Color.FromArgb(222,235,255):Color.White))e.Graphics.FillRectangle(b,e.Bounds);var r=e.Bounds;r.X+=12;r.Width-=20;var parts=box.Items[e.Index].ToString().Split('\t');if(parts.Length==2){var badge=new Rectangle(e.Bounds.Right-108,r.Y+4,98,r.Height-8);bool ok=parts[1]==T("Doğrulandı","Cycled");Round(e.Graphics,ok?Color.FromArgb(222,246,238):paper,badge.X,badge.Y,badge.Width,badge.Height,9);TextRenderer.DrawText(e.Graphics,parts[1],Font,badge,ok?Color.FromArgb(15,100,79):ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);r.Width-=108;}TextRenderer.DrawText(e.Graphics,parts[0],e.Font,r,sel?blue:ink,TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);e.DrawFocusRectangle();},this,"List");}
 void PlayTrial(){
 try{if(xbox==null)return;int slot=xbox.UserIndex;if(slot<0||slot>3)throw new InvalidOperationException();
 using(var proc=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"GamepadTester.exe"),slot+" play "+(en?"en":"tr")){UseShellExecute=false,CreateNoWindow=true})){}
 }catch{hint=T("XInput yuvası veya GamepadTester.exe bulunamadı.","XInput slot or GamepadTester.exe unavailable.");}}
 void Options(Button b){var m=new ContextMenuStrip{Font=Font};m.Items.Add(T("İki oyuncu…","Two players…"),null,(s,e)=>PairDialog()).Enabled=xbox==null&&live&&Supported(map);m.Items.Add(T("Arka planda çalıştır…","Run in background…"),null,(s,e)=>LaunchBackground()).Enabled=xbox==null&&live&&!NativePad()&&Supported(map)&&DriverState()==1&&!testing;if(xbox!=null)m.Items.Add(T("Test sonuçları","Test results"),null,(s,e)=>ShowResults());m.Items.Add(Adjusted()?T("Merkez düzeltmesini kapat","Disable center correction"):T("Merkezi düzelt (bu oturum)","Correct center (this session)"),null,(s,e)=>Center()).Enabled=live&&measure==DateTime.MinValue;m.Items.Add(T("Model olarak kaydet","Save as model"),null,(s,e)=>PublishLocal()).Enabled=live&&map.Any(x=>x.Valid);m.Items.Add(T("Test raporunu kaydet","Save test report"),null,(s,e)=>Report());m.Items.Add(T("SDL profilini kaydet","Save SDL profile"),null,(s,e)=>Export()).Enabled=map.Any(x=>x.Valid);m.Closed+=(s,e)=>BeginInvoke((Action)(()=>m.Dispose()));m.Show(b,new Point(0,0),ToolStripDropDownDirection.AboveRight);}

 void Home(){returnInput=-1;stage=0;ResetEvidence();pending=null;lostShape=null;lastDrift="";editing=false;Stop();if(pad!=IntPtr.Zero)SDL_CloseJoystick(pad);pad=IntPtr.Zero;home=true;live=false;measure=DateTime.MinValue;Clear();Text="Blue Gamepad  ·  1.0.0";warning="";page=0;back=null;title.Clear();
 MainMenu();}
 void Page(int n,string caption,Action prev){Clear();page=n;back=prev;Btn(T("‹   Geri","‹   Back"),36,30,110,()=>back());
 var l=L(caption,160,128,656,65,28,ink,true);l.TextAlign=ContentAlignment.MiddleCenter;
 status=L("",138,511,700,70,17,Color.FromArgb(154,58,23),true);status.TextAlign=ContentAlignment.MiddleCenter;Invalidate();}
 void Devices(string path,bool explicitPick=false,bool mouse=false){chosen=null;selectedFile=path;Page(1,mouse?T("Fare modu   ·   Kol seç","Mouse mode   ·   Select controller"):T("Cihaz seç","Choose a device"),path==null?(Action)Home:Library);
 list.Bounds=new Rectangle(243,251,490,104);list.AccessibleName=T("Oyun kolu","Controller");list.TabIndex=1;Controls.Add(list);
 Btn(T("Yenile","Refresh"),241,mouse?405:390,159,Scan);start=Btn(T("Devam et","Continue"),412,390,323,DeviceNext,true);AcceptButton=start;requirePick=explicitPick;
 emptyMsg=L("",214,255,548,69,18,muted);emptyMsg.TextAlign=ContentAlignment.MiddleCenter;
 deviceState=L("",240,194,496,36,15,blue,true);deviceState.TextAlign=ContentAlignment.MiddleCenter;
 Scan();ActiveControl=list;}
 readonly System.Diagnostics.Stopwatch scanClock=new System.Diagnostics.Stopwatch();
 bool updatingDevices,scanFailed,requirePick;Label deviceState;
 static int KeepSelected(uint[] ids,uint prior){return prior!=0?Array.IndexOf(ids,prior):ids.Length==1?0:-1;}
 Device draftDevice;Label draftStatus;Button draftAction;bool draftLost;
 static bool HasInstance(uint id,uint[] ids){return id!=0&&ids!=null&&Array.IndexOf(ids,id)>=0;}
 void AutoScan(){if(!home||scanClock.ElapsedMilliseconds<750)return;if(page==1)ScanDevices(false);else if(page==2&&!draftLost)CheckDraft();}
 void PickAgain(){var keep=chosen;Devices(null,true);chosen=keep;}
 void LoseDraftDevice(){
 draftLost=true;draftStatus.ForeColor=Color.FromArgb(163,61,24);
 draftStatus.Text=T("Kol ayrıldı. Proje adı korunuyor.","Controller disconnected. Name retained.");
 draftAction.Text=T("Yeniden kol seç","Choose controller again");status.Text="";
 }
 bool CheckDraft(){
 if(page!=2||!home||draftLost||draftDevice==null)return false;
 scanClock.Restart();SDL_UpdateJoysticks();int n;var ptr=SDL_GetJoysticks(out n);
 try{if(ptr!=IntPtr.Zero&&n>0){var ids=new uint[n];for(int i=0;i<n;i++)ids[i]=(uint)Marshal.ReadInt32(ptr,i*4);
 if(HasInstance(draftDevice.id,ids)&&list.SelectedItem==draftDevice)return true;}}
 finally{if(ptr!=IntPtr.Zero)SDL_free(ptr);}
 LoseDraftDevice();return false;}
 void Scan(){ScanDevices(true);}
 void ScanDevices(bool force){
 if(updatingDevices)return;updatingDevices=true;scanClock.Restart();
 try{
 SDL_UpdateJoysticks();int n;IntPtr ptr=SDL_GetJoysticks(out n);
 uint[] ids;
 try{
 if(ptr==IntPtr.Zero||n<0){scanFailed=true;list.Items.Clear();list.Visible=false;start.Enabled=false;emptyMsg.Visible=true;emptyMsg.Text=T("Cihazlar okunamadı. Yenile’yi dene.","Cannot read devices. Select Refresh.");deviceState.Text="";return;}
 ids=new uint[n];for(int i=0;i<n;i++)ids[i]=(uint)Marshal.ReadInt32(ptr,i*4);
 }finally{if(ptr!=IntPtr.Zero)SDL_free(ptr);}
 if(!force&&!scanFailed&&ids.SequenceEqual(list.Items.Cast<Device>().Select(x=>x.id)))return;
 scanFailed=false;var previous=list.SelectedItem as Device;
 int pick=KeepSelected(ids,previous==null?0:previous.id);if(previous!=null&&pick<0)requirePick=true;if(requirePick)pick=-1;
 list.BeginUpdate();try{list.Items.Clear();
 for(int i=0;i<n;i++){uint no=ids[i];list.Items.Add(new Device{id=no,guid=GuidOf(no),name=DeviceCaption(no,i+1)});}
 list.SelectedIndex=pick;}finally{list.EndUpdate();}
 list.Height=n>1?104:52;list.Top=oy+(n>1?239:265);list.Visible=n>0;start.Enabled=pick>=0;
 emptyMsg.Visible=n==0;emptyMsg.Text=T("Kolu bağla. Otomatik algılanacak.","Connect a controller. It will appear automatically.");
 deviceState.Text=n==0?T("Bağlantı bekleniyor","Waiting for connection"):n+T(" kol bağlı"," connected");
 status.Text=requirePick&&n>0?T("Seçtiğin kol ayrıldı. Devam etmek için bir kol seç.","Selected device disconnected. Choose another controller."):"";
 }finally{updatingDevices=false;}}
 Label emptyMsg;
 void DeviceNext(){var d=list.SelectedItem as Device;if(d==null){Scan();return;}if(selectedFile!=null){ResumeProject();return;}draftDevice=d;draftLost=false;Page(2,T("Projeye isim ver","Name your project"),PickAgain);
 draftStatus=L(d.name,200,199,576,44,16,blue,true);draftStatus.TextAlign=ContentAlignment.MiddleCenter;title.Bounds=new Rectangle(282,275,412,38);title.AccessibleName=T("Proje adı","Project name");title.TabIndex=1;Controls.Add(title);AcceptButton=draftAction=Btn(chosen==null?T("Kurulumu başlat","Start setup"):T("Modeli uygula","Apply model"),268,362,440,()=>{if(draftLost)PickAgain();else Begin();},true);ActiveControl=title;title.SelectionStart=title.TextLength;title.SelectionLength=0;CheckDraft();}
  static string[] ReadProfile(string path){
 byte[] bytes=new byte[16385];int length=0;
 using(var f=File.OpenRead(path)){int count;while(length<bytes.Length&&(count=f.Read(bytes,length,bytes.Length-length))>0)length+=count;}
 if(length>=bytes.Length)throw new FormatException();
 var lines=new List<string>();
 using(var r=new StringReader(new UTF8Encoding(false,true).GetString(bytes,0,length).TrimStart('\ufeff'))){string line;while((line=r.ReadLine())!=null)lines.Add(line);}
 var a=lines.ToArray();
 if((a.Length!=22&&a.Length!=29&&a.Length!=targets.Length+2)||string.IsNullOrWhiteSpace(a[0])||a[0].Length>38||a[0].Any(char.IsControl)||!System.Text.RegularExpressions.Regex.IsMatch(a[1],"^[a-fA-F0-9]{32}$"))throw new FormatException();
 for(int i=2;i<a.Length;i++){
 var t=a[i].Split(';');int zero,dir;
 if(t.Length!=3||!int.TryParse(t[1],out zero)||zero< -32768||zero>32767||!int.TryParse(t[2],out dir)||(dir!=-1&&dir!=1))throw new FormatException();
 string k=t[0];if(k==""||k=="?"||k=="-")continue;if(i==29&&!k.StartsWith("b"))throw new FormatException();
 if(!System.Text.RegularExpressions.Regex.IsMatch(k,@"^([ab][0-9]{1,3}|h[0-9]{1,3}\.[1248])$")||(Stick(i-2)&&k[0]!='a'))throw new FormatException();}
 return a;}
 void Reload(){
 files.Clear();projects.Items.Clear();int skipped=0;
 try{if(Directory.Exists(folder))foreach(string p in Directory.GetFiles(folder,"*.pad").OrderByDescending(x=>File.GetLastWriteTime(x))){
 try{var a=ReadProfile(p);files.Add(p);projects.Items.Add(a[0]);}
 catch(IOException){skipped++;}catch(UnauthorizedAccessException){skipped++;}catch(FormatException){skipped++;}catch(DecoderFallbackException){skipped++;}
 }}catch{status.Text=T("Kayıtlar okunamadı.","Could not read projects.");return;}
 status.Text=skipped==0?"":T("Okunamayan proje sayısı: ","Unreadable projects: ")+skipped+T(". Dosyalar korundu.",". Files kept unchanged.");
 if(files.Count>0)projects.SelectedIndex=0;}string trash{get{return Path.Combine(folder,"Trash");}}
 bool HasDeleted(){try{return Directory.Exists(trash)&&Directory.EnumerateFiles(trash,"*.pad").Any();}catch{return false;}} string ActiveFile(){return projects.SelectedIndex<0?null:files[projects.SelectedIndex];}
 void SelectFile(string path){int index=files.IndexOf(path);if(index>=0){projects.ClearSelected();projects.SelectedIndex=index;}}
 string StoreAs(string path,string name,bool duplicate){using(EditLock(path))return StoreLocked(path,name,duplicate);} string StoreLocked(string path,string name,bool duplicate){
 name=name.Trim();if(name.Length==0||name.Length>38||name.Any(char.IsControl))throw new ArgumentException();
 for(int i=0;i<files.Count;i++)if((duplicate||files[i]!=path)&&string.Equals(projects.Items[i].ToString(),name,StringComparison.OrdinalIgnoreCase))throw new ArgumentException();
 var data=ReadProfile(path);if(data.Length!=22&&data.Length!=29&&data.Length!=targets.Length+2)throw new FormatException();
 data[0]=name;string dest=duplicate?Path.Combine(folder,Guid.NewGuid().ToString("N")+".pad"):path;
 string tmp=Path.Combine(folder,Guid.NewGuid().ToString("N")+".tmp");File.WriteAllLines(tmp,data);
 if(duplicate)File.Move(tmp,dest);else File.Replace(tmp,path,null);return dest;}
 void EditTitle(bool duplicate){if(projects.SelectedIndices.Count!=1)return;var path=ActiveFile();if(path==null)return;string old=projects.SelectedItem.ToString();string value=Ask(duplicate?T("Kopyanın adı","Name this copy"):T("Yeni proje adı","Rename project"),duplicate?old.Substring(0,Math.Min(29,old.Length))+T(" kopyası"," copy"):old);if(value==null)return;
 try{var dest=StoreAs(path,value,duplicate);Library();SelectFile(dest);}catch(ArgumentException){status.Text=T("Benzersiz bir ad seç. En fazla 38 karakter.","Use a unique name up to 38 characters.");}catch{status.Text=T("Kayıt değiştirilemedi.","Could not update project.");}}
 string ArchiveFile(string path){using(EditLock(path))return ArchiveLocked(path);} string ArchiveLocked(string path){Directory.CreateDirectory(trash);string dest=Path.Combine(trash,DateTime.UtcNow.Ticks+"_"+Path.GetFileName(path));File.Move(path,dest);return dest;}
 int ArchiveBatch(string[] paths){int failed=0;foreach(string path in paths)try{ArchiveFile(path);}catch{failed++;}return failed;}
 void Archive(){var paths=projects.SelectedIndices.Cast<int>().Select(i=>files[i]).ToArray();if(paths.Length==0)return;
 string name=paths.Length==1?projects.SelectedItem.ToString():paths.Length+T(" proje"," projects");
 if(MessageBox.Show(this,name+T(" çöpe taşınsın mı?"," — move to trash?"),"Blue Gamepad",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 int failed=ArchiveBatch(paths);Library();status.Text=(paths.Length-failed)+T(" proje çöpe taşındı."," moved to trash.")+(failed==0?"":" "+failed+T(" taşınamadı."," failed."));}
 string Restore(string p){string dest=Path.Combine(folder,Guid.NewGuid().ToString("N")+".pad");var data=ReadProfile(p);
 if(data.Length!=22&&data.Length!=29&&data.Length!=targets.Length+2)throw new FormatException();
 if(projects.Items.Cast<string>().Any(n=>string.Equals(n,data[0],StringComparison.OrdinalIgnoreCase)))throw new ArgumentException();
 File.Move(p,dest);return dest;}
 string SizeOfFile(long n){return n<1024?n+" B":n<1048576?(n/1024d).ToString("0.##")+" KB":(n/1048576d).ToString("0.##")+" MB";}
 bool SafeTrash(string path){
 return Path.GetDirectoryName(Path.GetFullPath(path))==Path.GetFullPath(trash)&&Path.GetExtension(path)==".pad"&&
 !new DirectoryInfo(folder).Attributes.HasFlag(FileAttributes.ReparsePoint)&&!new DirectoryInfo(trash).Attributes.HasFlag(FileAttributes.ReparsePoint)&&
 !File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint);}
 long Purge(FileInfo entry){
 string path=entry.FullName;
 if(!SafeTrash(path))throw new IOException();
 using(EditLock(path)){
 var current=new FileInfo(path);
 if(current.Length!=entry.Length||current.LastWriteTimeUtc!=entry.LastWriteTimeUtc)throw new IOException();
 long bytes=current.Length;File.Delete(path);if(File.Exists(path))throw new IOException();return bytes;}}
 void Deleted(){Page(5,T("Silinenler","Deleted projects"),Library);
 var lb=new ListBox{Bounds=new Rectangle(160,228,656,180),IntegralHeight=false,Font=Font,AccessibleName=T("Silinenler","Deleted projects")};StyleList(lb,45);Controls.Add(lb);
 var entries=new List<FileInfo>();int errors=0;
 try{foreach(string path in Directory.GetFiles(trash,"*.pad").OrderByDescending(x=>x)){
 try{if(!SafeTrash(path))throw new IOException();var f=new FileInfo(path);string n=ReadProfile(path).First();
 lb.Items.Add(n+"   ·   "+SizeOfFile(f.Length));entries.Add(f);}catch{errors++;}}}catch{errors++;}
 if(errors>0)status.Text=T("Bazı dosyalar okunamadı ve işlem dışında bırakıldı.","Unreadable files were excluded.");
 bool any=entries.Count>0;if(any)lb.SelectedIndex=0;
 L(entries.Count+T(" proje   ·   "," projects   ·   ")+SizeOfFile(entries.Sum(f=>f.Length)),160,194,656,32,15,muted).TextAlign=ContentAlignment.MiddleCenter;
 Action<bool> remove=all=>{
 if(lb.SelectedIndex<0)return;var items=all?entries.ToArray():new[]{entries[lb.SelectedIndex]};
 string caption=all?items.Length+T(" proje"," projects"):lb.SelectedItem.ToString();
 if(MessageBox.Show(this,caption+T(" kalıcı olarak silinsin mi?\nBu işlem geri alınamaz."," — permanently delete?\nThis cannot be undone."),"Blue Gamepad",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 long total=0;int failed=0;foreach(var f in items)try{total+=Purge(f);}catch{failed++;}
 Deleted();status.Text=(items.Length-failed)+T(" proje silindi   ·   "," deleted   ·   ")+SizeOfFile(total)+(failed==0?"":"    "+failed+T(" silinemedi."," failed."));status.ForeColor=failed==0?muted:Color.Firebrick;};
 var empty=Btn(T("Çöpü boşalt","Empty trash"),160,432,180,()=>remove(true));empty.Enabled=any&&errors==0;empty.ForeColor=Color.Firebrick;
 var single=Btn(T("Kalıcı olarak sil","Delete permanently"),355,432,215,()=>remove(false));single.Enabled=any;single.ForeColor=Color.Firebrick;
 Btn(T("Geri yükle","Restore"),594,432,222,()=>{if(lb.SelectedIndex<0)return;try{var dest=Restore(entries[lb.SelectedIndex].FullName);Library();SelectFile(dest);}catch{status.Text=T("Geri yüklenemedi. Aynı adlı proje olup olmadığını kontrol et.","Restore failed. Check for duplicate names.");}},true).Enabled=any;}
 void Library(){Page(3,pairRequested?T("İlk oyuncunun projesi","Player one project"):T("Projeler","Projects"),pairRequested?(Action)TwoPads:Home);Reload();if(HasDeleted())Btn(T("Silinenler","Deleted"),786,30,154,Deleted);
 if(files.Count==0){var lbl=L(status.Text==""?T("Henüz kayıtlı projen yok.","No saved projects yet."):T("Açılabilir proje yok.","No readable projects."),222,245,532,58,20,muted);lbl.TextAlign=ContentAlignment.MiddleCenter;AcceptButton=Btn(T("Yeni proje","New project"),309,353,358,()=>Devices(null),true);return;}
 projects.Bounds=new Rectangle(164,212,648,180);projects.AccessibleName=T("Kayıtlı projeler","Saved projects");projects.TabIndex=1;Controls.Add(projects);
 Btn(T("Ad değiştir","Rename"),162,421,129,()=>EditTitle(false));Btn(T("Çoğalt","Duplicate"),294,421,110,()=>EditTitle(true));Btn(T("Çöpe at","Trash"),407,421,82,Archive).ForeColor=Color.FromArgb(172,40,51);
 Btn(T("İncele","Preview"),490,421,105,()=>Choose(true));AcceptButton=Btn(T("Projeyi aç","Open project"),599,421,215,()=>Choose(false),true);ActiveControl=projects;
 L(T("Birden çok proje seçmek için Ctrl veya Shift kullan.","Use Ctrl or Shift to select multiple projects."),164,466,648,32,14,muted);
 SelectionChanged();}
 void SelectionChanged(){if(!home||page!=3||!Controls.Contains(projects))return;
 foreach(var b in Controls.OfType<Button>().Where(x=>x.Top==oy+421))b.Enabled=b.Left==ox+407?projects.SelectedIndices.Count>0:projects.SelectedIndices.Count==1;}
 void Choose(bool offline){if(projects.SelectedIndices.Count!=1)return;selectedFile=files[projects.SelectedIndex];if(offline){list.Items.Clear();ResumeProject();return;}
 try{string g=ReadProfile(selectedFile)[1];Devices(selectedFile);var matching=list.Items.Cast<Device>().Where(d=>d.guid==g).ToArray();if(matching.Length==1&&(list.Items.Count==1||pairRequested&&NativeSlot(matching[0].id)<0)){list.SelectedItem=matching[0];ResumeProject();}else if(matching.Length==0){Library();status.Text=T("Eşleşen kol bağlı değil. Çevrimdışı açmak için İncele’yi seç.","Matching device not connected. Select Preview to open offline.");}}catch{Library();status.Text=T("Proje açılamadı.","Could not open project.");}}
   static int NextMissing(int[] indices,int current){if(indices.Length==0)return -1;foreach(int k in indices)if(k>current)return k;return indices[0];}
 int[] missingRows=new int[0];
 void JumpMissing(){int i=NextMissing(missingRows,mappingList.SelectedIndex);if(i<0)return;mappingList.SelectedIndex=i;ActiveControl=mappingList;}
 int returnInput=-1;
 ListBox mappingList;bool refreshingRow;
 Button editButton;
 protected override bool ProcessCmdKey(ref Message m,Keys k){if(session){if(k==Keys.Escape){EndSession();return true;}return base.ProcessCmdKey(ref m,k);}
 if(home&&page==3&&projects.Focused&&k==(Keys.Control|Keys.A)){for(int i=0;i<projects.Items.Count;i++)projects.SetSelected(i,true);return true;}if(!home&&mode==2&&stage==0&&k==Keys.F6&&missingRows.Length>0){JumpMissing();return true;}if(!home&&mode==2&&live&&k==Keys.Enter&&mappingList!=null&&ActiveControl==mappingList&&editButton!=null&&editButton.Enabled){editButton.PerformClick();return true;}
 if(k==Keys.F1&&home&&page==0){Problems();return true;}if(k==Keys.Escape&&!home&&stage>0){if(stage==1)Review();else Guide(stage-1);return true;}if(k==Keys.Escape&&editing&&!home&&mode==1){Review();return true;}
 if(k==Keys.Escape){if(home&&back!=null)back();else if(!home)Home();return true;}return base.ProcessCmdKey(ref m,k);}
 bool Connect(){Device d=list.SelectedItem as Device;if(d==null)return false;pad=SDL_OpenJoystick(d.id);if(pad==IntPtr.Zero){status.Text=T("Cihaz açılamadı. Yenile’yi dene.","Could not open device. Try Refresh.");return false;}guid=d.guid;nb=SDL_GetNumJoystickButtons(pad);na=SDL_GetNumJoystickAxes(pad);nh=SDL_GetNumJoystickHats(pad);SDL_UpdateJoysticks();frame=Read();live=true;return true;}
 void Begin(){if(!CheckDraft())return;Reload();string name=title.Text.Trim();if(name.Length==0){status.Text=T("Proje adını yaz.","Enter a project name.");title.Focus();return;}if(projects.Items.Cast<string>().Any(x=>string.Equals(x,name,StringComparison.OrdinalIgnoreCase))){status.Text=T("Bu isim zaten kullanılıyor.","This name is already in use.");title.Focus();return;}if(!Connect()){CheckDraft();return;}if(SDL_JoystickConnected(pad)==0){SDL_CloseJoystick(pad);pad=IntPtr.Zero;live=false;LoseDraftDevice();return;}if(chosen!=null&&(chosen.device!=guid||chosen.shape!=Shape())){SDL_CloseJoystick(pad);pad=IntPtr.Zero;live=false;status.Text=T("Model ile cihazın giriş düzeni uyuşmuyor.","Model and device layout do not match.");return;}project=name;loadedLines=null;file=Path.Combine(folder,Guid.NewGuid().ToString("N")+".pad");map=chosen==null?Blank():chosen.binds;Save();if(warning!=""){SDL_CloseJoystick(pad);pad=IntPtr.Zero;live=false;status.Text=warning;return;}if(chosen==null)Go(0);else Review();}
 void ResumeProject(){try{var path=selectedFile;string g=ReadProfile(path)[1];var d=list.SelectedItem as Device;live=false;if(d!=null&&d.guid!=g){status.Text=T("Bu kol projeyle eşleşmiyor.","Controller does not match the project.");return;}if(d!=null&&d.guid==g){if(!Connect())return;}else{guid=g;frame=new Frame();}LoadFile(path);int i=Array.FindIndex(map,0,20,x=>x.k=="");bool startPair=pairRequested&&live;pairRequested=false;
 if(live&&i>=0)Go(i);else{Review();if(startPair)PairDialog();}}catch{Home();Library();status.Text=T("Proje veya cihaz düzeni uyumsuz. Kayıt değiştirilmedi.","Incompatible project or device layout. No changes made.");}}
 void Go(int i){stage=0;Array.Clear(phase,0,phase.Length);if(editing)returnInput=i;Stop();measure=DateTime.MinValue;if(i>=20&&!editing){Guide(1);return;}home=false;mode=1;step=i;ResetLearn();LayoutPage();}
 Frame previous;
 Binding pending;int generation;void ResetLearn(){bool held=pending!=null;pending=null;if(held&&mode==1&&!home)LayoutPage();previous=null;stable=0;rest=null;first=pressed=null;hint=T("Tuşları bırak.","Release all controls.");}
 void Next(Binding b){if(b==null||mode!=1||step<0||step>=map.Length||home||!live)return;pending=null;var old=map;map=(Binding[])map.Clone();
 if(b.Valid)for(int j=0;j<map.Length;j++)if(Shared(step,j)&&map[j].k==b.k)map[j]=new Binding{k="-"};
 map[step]=b;Save();if(warning!=""){map=old;Issue(warning);ResetLearn();return;}ResetEvidence();lastDrift="";if(editing){editing=false;Review();}else Go(step+1);}
 void Learn(){if(pending!=null||mode!=1||step<0||step>=map.Length)return;if(rest==null){if(previous!=null&&frame.Any(q=>Math.Abs(previous.Get(q.Key)-q.Value)>4500))stable=0;previous=frame;if(++stable==18){rest=frame;hint=T("İlk hareketi bekliyorum","Waiting for first input");}return;}
 if(pressed==null){var b=Detect(rest,frame,step);if(b==null)return;
 if(Conflict(b,step)){hint=T("Bu giriş başka bir tuşa atanmış. Farklı bir giriş dene.","This input is assigned to another control.");return;}
 pressed=b;hint=T("Algılandı. Şimdi bırak.","Detected. Release now.");return;}
 if(Math.Abs(frame.Get(pressed.k)-pressed.zero)>6500)return;
 if(first==null){first=pressed;pressed=null;hint=T("Bir kez daha","Once more");return;}
 if(first.k!=pressed.k||first.dir!=pressed.dir){ResetLearn();hint=T("İki giriş farklı. Bırakıp yeniden dene.","Different inputs. Release and retry.");return;}if(Shares(first,step)||Dpad(step)&&first.k.StartsWith("a")){pending=first;hint=!Shares(first,step)?T("Bu ekseni yön tuşuna ayırmak istiyor musun?","Reserve this axis for the D-pad?"):T("Bu girişi seçersen önceki atama kaldırılır.","Choosing this input removes the previous assignment.");LayoutPage();return;}Next(first);}
 void Review(){stage=0;pending=null;editing=false;Stop();home=false;mode=2;measure=DateTime.MinValue;step=-1;hint=live?T("Çizimdeki tuşa tıklayarak listeden seçebilirsin.","Click a button on the controller to select its row."):"";LayoutPage();}
 static void Round(Graphics g,Color c,int x,int y,int w,int h,int r){using(var p=new GraphicsPath()){int d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();using(var b=new SolidBrush(c))g.FillPath(b,p);}}
 int stage;
 Button action,nextGuide;
 void Guide(int value){
 if(!live)return;
 Stop();stage=value;mode=2;home=false;step=-1;editing=false;pending=null;
 measure=DateTime.MinValue;driftClock.Stop();hint="";
 mappingList=null;editButton=null;
 LayoutPage();}
 void GuidePage(){
 string name=stage==1?T("Giriş testi","Input test"):stage==2?T("Çubuk sapması","Stick drift"):T("Merkez ayarı","Center correction");
 L(name,604,130,340,52,24,ink,true);
 string help=stage==1?T("Tuşlara basıp bırak. Çubukları oynat. Yalnız seçtiğin kolu izle.","Press and release buttons. Move the sticks. Watch the selected pad."):
 stage==2?T("Çubukları bırak ve ölç. Sonra ikisini de itip bırak ve tekrar ölç.","Release the sticks and measure. Move both sticks, release and repeat."):
 T("Düzeltme bu oturumda yalnızca sanal Xbox çıkışına uygulanır.","Correction applies only to virtual Xbox output for this session.");
 L(help,605,189,330,85,16,muted);
 sub=L("",605,279,330,114,15,blue,true);
 if(stage==1)action=Btn(T("Sinyal ayrıntıları","Signal details"),603,410,337,Details);
 else if(stage==2)action=Btn(T("Ölçümü başlat","Measure"),603,410,337,()=>{StartDrift();UpdateText();},true);
 else action=Btn("",603,410,337,Center,true);
 status=L("",605,455,332,65,14,muted);
 Btn(stage==1?T("Eşlemeleri düzenle","Edit mappings"):T("Geri","Back"),36,551,215,()=>{if(stage==1)Review();else Guide(stage-1);});
 var forward=Btn(stage==1?T("Sapmayı ölç →","Check drift →"):stage==2?T("Merkez ayarı →","Center setup →"):T("Sonucu gör","View summary"),695,551,245,()=>{
 if(stage==3)Review();else Guide(stage+1);},stage!=2);nextGuide=forward;
 UpdateText();Invalidate();}
 void GuideText(){
 status.Text=warning;
 if(stage==1){
 var active=Enumerable.Range(0,27).Where(i=>map[i].Valid&&Math.Abs(V(i))>.35).Select(i=>labels[i]).ToArray();
 sub.Text=active.Length>0?string.Join("  ·  ",active):T("Denenen girişler   ","Tested inputs   ")+cycles.Count(c=>c>0)+" / "+map.Take(27).Count(b=>b.Valid);
 if(Enumerable.Range(4,4).Any(MutedDirection))status.Text=T("Ortak eksen bulundu. Çubuk etkin, aynı eksendeki yönler kapalı.","Shared axis. Stick active, matching directions muted.");
 return;}
 if(stage==2){
 bool running=measure!=DateTime.MinValue;
 nextGuide.Enabled=action.Enabled=!running;
 action.Text=running?T("Ölçülüyor…","Measuring…"):lastDrift==""?T("Ölçümü başlat","Measure"):T("Tekrar ölç","Measure again");
 sub.Text=lastDrift!=""?compactResult.Split('\n')[0]:hint!=""?hint:T("Her ölçüm 6 saniye sürer.","Each reading takes 6 seconds.");
 if(lastDrift!="")status.Text=readyCenter.Any(x=>x)?T("Merkez ayarı hazır.","Center correction ready."):T("Tutarlılık için it, bırak ve tekrar ölç.","Move, release and repeat to check consistency.");
 return;}
 action.Enabled=Adjusted()||readyCenter.Any(x=>x);
 action.Text=Adjusted()?T("Düzeltmeyi kaldır","Remove correction"):T("Merkezi düzelt","Correct center");
 sub.Text=Adjusted()?T("Düzeltme açık · ","Correction on · ")+CenterNames():action.Enabled?T("Hazır · ","Ready · ")+string.Join(" / ",Enumerable.Range(0,2).Where(j=>readyCenter[j]).Select(j=>j==0?T("Sol","Left"):T("Sağ","Right"))):T("İki tutarlı ölçüm yok. Geri dönüp ölç veya düzeltmeden devam et.","Two consistent readings needed. Go back or continue without correction.");
 }
 void LayoutPage(){int token=++generation;lastVisual=-1;Clear();Text="Blue Gamepad  ·  1.0.0   /   "+project;Btn(T("‹   Ana sayfa","‹   Home"),36,28,137,Home);L(project,190,28,370,40,17,ink,true);L(live?T("●  Bağlı","●  Connected"):T("○  Çevrimdışı","○  Offline"),746,28,190,40,14,live?blue:muted,true).TextAlign=ContentAlignment.MiddleRight;
 if(stage>0&&mode==2){GuidePage();return;}
 if(mode==1){

 heading=L(labels[step],604,160,340,55,26,ink,true);
 L(pending!=null&&!Shares(pending,step)?T("Kol bir çubuk ekseni gönderdi. Çubuğu kullanacaksan bu yönü atla.","The pad sent an axis. Skip this direction to use the stick."):pending!=null?SourceName(pending.k)+T(" ile aynı ekseni kullanıyor. İki hareketi ayıramıyorum."," uses this same axis. The two inputs cannot be distinguished."):Stick(step)?T("Ok yönünde iki kez it. Her seferinde merkeze bırak.","Move twice in the arrow direction. Return to center each time."):step==27?T("Analog tuşuna iki kez basıp bırak. Bazı kollar yalnızca mod değiştirir.","Press Analog twice. Some controllers only switch modes."):step>=20?T("Ek düğmeye iki kez basıp bırak.","Press and release the extra button twice."):T("İşaretli tuşa iki kez basıp bırak.","Press and release the highlighted button twice."),605,220,330,74,16,muted);
 sub=L("",605,318,332,72,15,blue,true);
 if(pending!=null){
 Btn(!Shares(pending,step)?T("Yön olarak kullan","Use as direction"):T("Yalnız bu girişte kullan","Use only here"),603,399,337,()=>{if(generation!=token||pending==null)return;var input=pending;pending=null;Next(input);},true);
 Btn(editing?T("Mevcut eşlemeyi koru","Keep current mapping"):T("Bu girişi şimdilik atla","Skip this input for now"),603,451,337,()=>{if(generation==token)SkipShared();});
 }else{
 Btn(T("Bastım, yanıt gelmedi","Pressed, no response"),603,399,337,()=>{if(token==generation)Next(new Binding{k="?"});});
 Btn(T("Kolumda bu giriş yok","Not on my controller"),603,451,337,()=>{if(token==generation)Next(new Binding{k="-"});});}
 if(editing)Btn(T("İptal","Cancel"),36,551,152,Review);if(step>0&&!editing)Btn(T("‹   Önceki","‹   Previous"),36,551,152,()=>Go(step-1));Btn(T("Yeniden dene","Retry"),step>0||editing?200:36,551,180,ResetLearn);Btn(T("Özeti gör","Summary"),756,551,184,Review,false);}
 else{L(T("Eşlemeler","Mappings"),40,76,145,36,19,ink,true);if(xbox==null)Btn(T("Test sonuçları","Test results"),190,74,172,ShowResults,true);else Btn(T("Oyunda dene","Try in game"),190,74,172,PlayTrial,true);extraButton=Btn(T("+ Ek düğme","+ Add button"),368,74,184,Extra);extraButton.Enabled=live;if(!live&&lostShape!=null){extraButton.Dispose();Btn(T("Yeniden bağla","Reconnect"),368,74,184,Reconnect,true);}var rows=new List<int>();var report=new ListBox{Bounds=new Rectangle(606,92,330,367),BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",11),AccessibleName=T("Girişler ve sonuçları","Controls and results")};StyleList(report,34);Controls.Add(report);
 for(int j=0;j<map.Length;j++){var m=map[j];if(j==27||j>=20&&m.k=="")continue;rows.Add(j);report.Items.Add(labels[j]+"\t"+(m.Valid?(Ambiguous(j)?(Dpad(j)?T("Sessiz","Muted"):T("Öncelikli","Priority")):cycles[j]>0?T("Doğrulandı","Cycled"):T("Eşlendi","Mapped")):m.k=="?"?T("Yanıt yok","No response"):m.k=="-"?T("Yok","Absent"):T("Bekliyor","Pending")));}
  mappingList=report;int focusedRow=-1;report.SelectedIndexChanged+=(o,e)=>{if(!refreshingRow&&focusedRow!=report.SelectedIndex){focusedRow=report.SelectedIndex;Invalidate(new Rectangle(ox+36,oy+112,550,374));}};report.TabIndex=5;
  missingRows=Enumerable.Range(0,rows.Count).Where(r=>map[rows[r]].k==""||map[rows[r]].k=="?").ToArray();
 if(missingRows.Length>0){
 report.Bounds=new Rectangle(ox+606,oy+145,330,310);
 var jump=Btn(T("Sonraki eksik","Next missing")+"   ·   "+missingRows.Length+"    F6",606,90,330,JumpMissing);
 jump.TabIndex=4;extraButton.TabIndex=3;}
 int chosenRow=rows.IndexOf(returnInput);
 for(int axis=0;axis<4;axis++){
 int number=16+axis;
 var pick=Btn(new[]{"LX","LY","RX","RY"}[axis],174+axis*64,427,60,()=>{report.SelectedIndex=number;report.Focus();});
 pick.AccessibleName=labels[number];pick.Height=34;pick.Font=new Font("Segoe UI",14,FontStyle.Bold,GraphicsUnit.Pixel);
 pick.ForeColor=map[number].Valid?blue:muted;
 }
 report.SelectedIndex=chosenRow>=0?chosenRow:Math.Max(0,rows.FindIndex(j=>map[j].k=="?"||map[j].k==""));
 editButton=Btn(T("Seçili girişi yeniden öğret","Remap selected input"),606,468,330,()=>{if(report.SelectedIndex>=0){editing=true;Go(rows[report.SelectedIndex]);}},true);editButton.Enabled=live;report.MouseDoubleClick+=(o,e)=>{if(report.IndexFromPoint(e.Location)>=0&&live)editButton.PerformClick();};report.KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Enter&&live){e.SuppressKeyPress=true;editButton.PerformClick();}};editButton.TabIndex=6;ActiveControl=report;if(mode==2&&stage==0&&live&&xbox==null)Btn(T("Fare modu","Mouse mode"),565,28,160,MousePanel);
 sub=L("",40,476,545,55,14,muted);Btn(T("Giriş testi","Input test"),40,550,210,()=>Guide(1)).Enabled=live;
 Btn(xbox==null?T("Sanal Xbox kolu…","Virtual Xbox pad…"):peer!=null?T("İkisini durdur","Stop both"):T("Xbox çıkışını kapat","Stop Xbox output"),496,550,210,Toggle).Enabled=live;
 Button opt=null;opt=Btn(T("Diğer işlemler   ⋯","More options   ⋯"),724,550,212,()=>Options(opt));Btn(T("Sapma ve ayar","Drift & setup"),268,550,210,()=>Guide(2)).Enabled=live;}
 status=mode==1?L("",391,540,355,60,13,muted):L("",607,510,328,20,12,muted);UpdateText();Invalidate();}
 bool probing;
 string ProbeResult(HashSet<string> buttons,HashSet<string> axes){
 if(buttons.Count>0)return string.Join(", ",buttons.Select(k=>{int j=Array.FindIndex(map,m=>m.k==k);return j>=0?labels[j]+" ("+k+")":k;}))+T(" düğme sinyali geldi. Aynı kodu gönderen hareketler ayrılamaz."," button signal detected. Inputs sending the same code cannot be separated.");
 if(axes.Count>=2)return string.Join(", ",axes)+T(" hareket etti. Sağ çubuğun iki yönünü yeniden öğret."," moved. Remap both right stick axes.");
 return T("İki eksen algılanmadı. Tam daire çizerek tekrar sına.","Two axes not detected. Retest with a full circle.");}
 void Details(){using(var d=new Form{Text=T("Sinyal ayrıntıları","Signal details"),Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(810,570),BackColor=paper,MinimizeBox=false,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog})
 using(var timer=new Timer{Interval=70}){
 var table=new ListView{Bounds=new Rectangle(20,78,770,470),View=View.Details,FullRowSelect=true,GridLines=true,MultiSelect=false,AccessibleName=T("Canlı SDL sinyalleri","Live SDL signals")};
 table.Columns.Add(T("Giriş","Input"),255);table.Columns.Add(T("SDL kodu","SDL code"),110);table.Columns.Add(T("Bit / ham değer","Bit / raw value"),155);table.Columns.Add(T("Durum","State"),218);
 var info=new Label{Bounds=new Rectangle(22,10,550,60),TextAlign=ContentAlignment.MiddleLeft,ForeColor=ink};
 var test=new Button{Text=T("Sağ çubuğu sına","Test right stick"),Bounds=new Rectangle(588,20,202,38),Enabled=live};
 d.Controls.AddRange(new Control[]{table,info,test});
 var names=labels;var codes=live?frame.Keys.ToArray():map.Take(27).Where(m=>m.Valid).Select(m=>m.k).Distinct().ToArray();
 foreach(string key in codes){string title=string.Join(" / ",Enumerable.Range(0,27).Where(i=>map[i].k==key).Select(i=>names[i]));table.Items.Add(new ListViewItem(new[]{title==""?T("Atanmamış","Unassigned"):title,key,"",""}));}
 info.Text=T("Düğme: 1 basılı, 0 serbest. Eksenlerde ham SDL değeri gösterilir.","Buttons: 1 pressed, 0 released. Axes show raw SDL values.");
 var buttons=new HashSet<string>();var axes=new HashSet<string>();Frame baseline=null;var watch=new System.Diagnostics.Stopwatch();
 test.Click+=(o,e)=>{if(!live)return;Stop();measure=DateTime.MinValue;buttons.Clear();axes.Clear();baseline=frame;probing=true;test.Enabled=false;watch.Restart();info.Text=T("Yalnız sağ çubuğu 5 saniye boyunca daire çizerek çevir. Sanal çıkış kapalı.","Rotate only the right stick for 5 seconds. Virtual output is off.");};
 Action refresh=()=>{
 if(!live){info.Text=T("Çevrimdışı. Canlı değer yok.","Offline. No live readings.");test.Enabled=false;probing=false;}
 for(int n=0;n<codes.Length;n++){string key=codes[n];var row=table.Items[n];int v=frame.Get(key);bool axis=key.StartsWith("a");bool active=live&&(axis?Math.Abs(v)>4000:v!=0);
 string value=!live?"—":axis?v.ToString():v!=0?"1":"0";
 string state=!live?"—":axis?(v/32768d).ToString("P1"):v!=0?T("Basılı","Pressed"):T("Serbest","Released");
 if(row.SubItems[2].Text!=value){row.SubItems[2].Text=value;row.SubItems[3].Text=state;row.BackColor=active?Color.FromArgb(214,236,255):Color.White;}
 if(probing&&Math.Abs(v-baseline.Get(key))>10000){if(axis)axes.Add(key);else buttons.Add(key);}}
 if(probing&&watch.Elapsed.TotalSeconds>=5){probing=false;test.Enabled=true;info.Text=ProbeResult(buttons,axes);}};
 refresh();timer.Tick+=(s,e)=>refresh();timer.Start();d.KeyPreview=true;d.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)d.Close();};
 if(testing)d.Shown+=(o,e)=>{using(var pic=new Bitmap(d.Width,d.Height)){d.DrawToBitmap(pic,new Rectangle(0,0,d.Width,d.Height));pic.Save("Signals.png",System.Drawing.Imaging.ImageFormat.Png);}test.PerformClick();Check(probing,"probe start");
 var untouched=frame;frame=Read();frame["b2"]=32767;refresh();Check(buttons.Contains("b2")&&ProbeResult(buttons,axes).Contains("X"),"digital stick warning");
 buttons.Clear();frame=Read();frame["a2"]=23000;frame["a3"]=-21000;refresh();Check(axes.Count>=2&&ProbeResult(buttons,axes).Contains("a2"),"analog probe");frame=untouched;d.Close();};
 try{d.ShowDialog(this);}finally{timer.Stop();probing=false;if(live&&mode==2)LayoutPage();}}}
 void UpdateText(){if(warning!="")Issue(warning);if(session){SessionText();return;}if(stage>0){GuideText();return;}sub.Text=mode==2&&lastDrift!=""&&hint==lastDrift&&centerNote!=""?compactResult:hint;status.Text=warning!=""?warning:mode==1?(Stick(step)&&pending==null?Axes():""):xbox!=null?EchoNote():map.Any(m=>m.k=="?")?T("Yanıt yok kaydı tek başına arıza kanıtı değildir.","No response alone does not prove a hardware fault."):"";}
 string Bits(){return string.Concat(Enumerable.Range(0,Math.Min(nb,32)).Reverse().Select(i=>frame.Get("b"+i)>0?"1":"0"));}
 string DriftStats(int i){
 var sorted=samples[i].OrderBy(v=>v).ToArray();
 float p95=sorted[(int)Math.Ceiling(sorted.Length*.95)-1];
 string meaning=maxDrift[i]==0?T("Sıfır bildirildi. Cihaz filtreliyor olabilir.","Reported zero. Device filtering is possible."):
 maxDrift[i]-p95>.04?T("Kısa sıçrama görüldü. Dokunmadan tekrarla.","Brief spike. Repeat without touching."):
 Median(samples[i])>.02?T("Merkezden uzaklık belirgin. Serbest bırakıp tekrar ölç.","Offset detected. Release and repeat."):T("Ölçülen uzaklık küçük. Oyundaki ölü bölgeyle karşılaştır.","Small offset. Compare with the game's dead zone.");
 return "A"+driftAxis[2*i]+"/A"+driftAxis[2*i+1]+"   n="+sorted.Length+"   P95 "+p95.ToString("P2")+"   "+T("Ham medyan X/Y ","Raw median X/Y ")+Median(rawX[i])+" / "+Median(rawY[i])+"\r\n"+meaning;
 }
 int[] cycles=new int[28],phase=new int[28];float[] low=new float[28],high=new float[28];bool[] seen=new bool[28];
 void ResetEvidence(){ResetPair();ClearCenter();foreach(Array a in new Array[]{cycles,phase,low,high,seen})Array.Clear(a,0,a.Length);statistics="";}
 bool Ambiguous(int i){return map[i].Valid&&map[i].k.StartsWith("a")&&Shares(map[i],i);}
 void Observe(){for(int i=0;i<map.Length;i++){
 if(!map[i].Valid||!frame.ContainsKey(map[i].k))continue;
 float v=V(i);if(!seen[i])low[i]=high[i]=v;seen[i]=true;
 low[i]=Math.Min(low[i],v);high[i]=Math.Max(high[i],v);
 if(Math.Abs(v)<.2){if(phase[i]==2&&!Ambiguous(i)&&++cycles[i]==1&&mode==2&&mappingList!=null&&!mappingList.IsDisposed){
 int row=Enumerable.Range(0,i).Count(j=>j<20||map[j].k!="");
 if(row<mappingList.Items.Count){
 int oldRow=mappingList.SelectedIndex,scroll=mappingList.TopIndex;
 refreshingRow=true;
 try{mappingList.Items[row]=labels[i]+"\t"+T("Doğrulandı","Cycled");mappingList.SelectedIndex=oldRow;mappingList.TopIndex=scroll;}
 finally{refreshingRow=false;}}}phase[i]=1;}
 else if(Math.Abs(v)>.55&&phase[i]==1)phase[i]=2;
 }}
 string Evidence(int i){
 var m=map[i];if(!m.Valid)return m.k=="?"?T("Yanıt yok (kullanıcı bildirimi)","No response (user report)"):m.k=="-"?T("Kolda yok","Absent"):T("Öğretilmedi","Unmapped");
 string source=m.k.StartsWith("a")?T("Eksen ","Axis "):m.k.StartsWith("h")?T("Yön anahtarı ","Hat "):T("Düğme ","Button ");
 string info=source+m.k.Substring(1)+" ["+m.Code(i)+"]";
 if(Ambiguous(i))return info+T(" · Ortak eksen, ayrı doğrulanamaz"," · Shared axis, cannot verify independently");
 if(!seen[i])return info+T(" · Test edilmedi"," · Not tested");
 string result=cycles[i]>0?T("Hareket sayısı: ","Input cycles: ")+cycles[i]:T("Tamamlanan hareket yok","No cycle observed");
 if(phase[i]==2)result+=T(" · Bırakma bekleniyor"," · Release pending");
 if(m.k.StartsWith("a"))result+=T(" · Aralık "," · Range ")+low[i].ToString("P1")+" … "+high[i].ToString("P1");
 return info+" · "+result;
 }
 string Checklist(){
 var r=new StringBuilder();
 var names=labels;
 var ids=Enumerable.Range(0,27).Where(i=>i<20||map[i].k!="").ToArray();
 var groups=new[]{
 ids.Where(i=>Ambiguous(i)),ids.Where(i=>map[i].k=="?"),ids.Where(i=>map[i].k==""),
 ids.Where(i=>map[i].Valid&&!Ambiguous(i)&&phase[i]==2),
 ids.Where(i=>map[i].Valid&&!Ambiguous(i)&&phase[i]!=2&&cycles[i]==0)};
 var actions=new[]{
 T("Ortak eksen kullanılıyor. Yön komutu kapalı. Ayırmak için yeniden eşle.","Shared axis. D-pad muted. Remap to separate."),
 T("Yanıt alınamadı. Bağlantıyı kontrol edip yeniden öğret.","No response reported. Check the connection and remap."),
 T("Henüz eşlenmedi. Listede çift tıklayarak öğret.","Unmapped. Double-click the entry to teach it."),
 T("Bırakma bekleniyor. Girişi serbest bırak.","Release pending. Let go of the control."),
 T("Kol testinde basıp bırak veya hareket ettirip merkeze getir.","In Controller test, press and release or move and recenter.")};
 for(int n=0;n<groups.Length;n++){
 var items=groups[n].Select(i=>names[i]).ToArray();if(items.Length==0)continue;
 r.AppendLine(actions[n]);
 foreach(var group in groups[n].GroupBy(i=>i<4?0:i<8?1:i<12?2:i<16?3:i<20?4:5)){
 var line=group.Select(i=>names[i]).ToArray();for(int k=0;k<line.Length;k+=4)r.AppendLine("  •  "+string.Join("    |    ",line.Skip(k).Take(4)));}r.AppendLine();}
 if(r.Length==0)r.AppendLine(map.Any(m=>m.Valid)?T("Eşlenen tüm girişlerde hareket ve dönüş görüldü.","All mapped inputs completed a cycle."):T("Test edilecek eşleme yok.","No mapped inputs."));
 return r.ToString();}
 string Advice(){
 if(!live)return T("Kolu bağlayıp projeyi aç. Bu görünümde yalnız kayıtlı eşlemeler var.","Connect the controller and reopen this project for live testing.");
 if(measure!=DateTime.MinValue)return T("Çubukları bırak. Ölçüm bitince sonuçları yeniden aç.","Release both sticks. Reopen results when measurement finishes.");
 if(centerNote!=""&&!Adjusted()&&(StablePair(0)||StablePair(1)))return centerNote;
 if(lastDrift!=""&&(!usable[1]||!usable[0]))return T("Eksik ölçüm var. Sinyal ayrıntılarında eksenleri kontrol et.","Incomplete test. Check stick movement in Signal details.");
 if(lastDrift!=""&&Enumerable.Range(0,2).Any(i=>Median(samples[i])>.02))return T("Çubukları bırakıp sapmayı yeniden ölç. Aynı sonuç çıkarsa oyunun ölü bölge ayarını kontrol et.","Release the sticks and repeat. If the offset persists, check the game dead zone.");
 if(lastDrift=="")return T("Çubuklara dokunmadan Sapma ölç seçeneğini çalıştır.","Run Drift test without touching the sticks.");
 return T("Çubuklar oyunda kendi kendine hareket ederse ölçümü tekrarla.","Run the test again if the sticks move on their own in a game.");}
 string Results(){int a,b;return Results(out a,out b);}
 string Results(out int center,out int inputs){
 int total=map.Take(27).Count(m=>m.Valid);var r=new StringBuilder();
 r.AppendLine("Blue Gamepad 1.0.0   /   "+project+"   /   "+DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
 r.AppendLine(live?T("Bağlı","Connected"):T("Çevrimdışı","Offline"));
 if(xbox!=null)r.AppendLine(EchoNote());if(Adjusted())r.AppendLine(T("Düzeltilmiş çıkış: ","Corrected output: ")+CenterNames()+T(" · Ölçümler ham veridir."," · Measurements are raw."));r.AppendLine(T("Eşlenen giriş: ","Mapped: ")+total+T("    Basılıp bırakılan veya hareket ettirilen: ","    Cycled: ")+cycles.Take(27).Count(x=>x>0));
 r.AppendLine();r.AppendLine(T("KONTROL LİSTESİ","CHECKLIST"));r.AppendLine(Advice());r.AppendLine();r.AppendLine(Checklist());
 r.AppendLine(T("Bir hareket = %20 altından %55 üstüne çıkış ve geri dönüş. Yanıt yoksa arıza kesinleşmez.","Cycle = below 20%, above 55%, then back. No response does not prove a fault."));
 r.AppendLine(T("Yeniden eşleme veya ana sayfaya dönüş oturum sayacını sıfırlar.","Remapping or returning home resets the session counts."));
 center=r.Length;r.AppendLine();r.AppendLine(T("MERKEZ SAPMASI","CENTER DRIFT"));
 if(lastDrift=="")r.AppendLine(measure!=DateTime.MinValue?T("Ölçüm sürüyor.","Measuring."):T("Tamamlanmış ölçüm yok.","No completed measurement."));
 else{r.AppendLine(centerNote);r.AppendLine(lastDrift);r.AppendLine(statistics);
 r.AppendLine(T("5 sn · P95: örneklerin %95'inin aşmadığı uzaklık. X/Y ham SDL birimi.","5 s · P95: distance not exceeded by 95% of samples. X/Y in raw SDL units."));
 r.AppendLine(T("Etiketsiz eksen çiftleri tahminidir. %2 uzaklık ve 4 puanlık sıçrama yalnızca inceleme eşiğidir.","Unlabelled pairs are inferred. 2% offset and 4-point spikes are review cues only."));}
 inputs=r.Length;r.AppendLine();r.AppendLine(T("GİRİŞLER","INPUTS"));
 var names=labels;
 foreach(int i in Enumerable.Range(0,27).Where(i=>i<20||map[i].k!="").OrderBy(i=>map[i].k=="-"?3:Ambiguous(i)||map[i].k=="?"?0:cycles[i]==0?1:2))r.AppendLine(names[i]+"   —   "+Evidence(i));
 return r.ToString();}
 bool testSave;void ShowResults(){using(var d=new Form{Text=T("Test sonuçları","Test results"),StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(800,540),Font=Font,BackColor=paper,MinimizeBox=false,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog}){
 var box=new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,BackColor=paper,ForeColor=ink,Bounds=new Rectangle(24,20,750,450)};
 var close=new Button{Text=T("Kapat","Close"),DialogResult=DialogResult.OK,Bounds=new Rectangle(620,484,154,37)};
 var save=new Button{Text=T("TXT kaydet","Save TXT"),Bounds=new Rectangle(24,484,154,37),DialogResult=DialogResult.Yes};
 int center,inputs;string snapshot=Results(out center,out inputs);
 var tabs=new TabControl{Bounds=new Rectangle(20,17,760,451),Padding=new Point(20,7)};
 var titles=new[]{T("Kontrol listesi","Checklist"),T("Sapma","Drift"),T("Girişler","Inputs")};
 var sections=new[]{Advice()+"\r\n\r\n"+Checklist(),snapshot.Substring(center,inputs-center).Trim(),snapshot.Substring(inputs).Trim()};
 for(int i=0;i<3;i++){var tab=new TabPage(titles[i]){BackColor=Color.White,Padding=new Padding(16)};
 var body=i==0?box:new TextBox{ReadOnly=true,Multiline=true,ScrollBars=ScrollBars.Vertical,BorderStyle=BorderStyle.None,ForeColor=ink};
 body.BackColor=Color.White;body.Dock=DockStyle.Fill;body.Text=sections[i];body.AccessibleName=titles[i];tab.Controls.Add(body);tabs.TabPages.Add(tab);}
 d.Controls.AddRange(new Control[]{tabs,close,save});d.CancelButton=close;d.Shown+=(o,e)=>box.Select(0,0);
 if(testing){d.Shown+=(o,e)=>{for(int n=2;n>=0;n--){tabs.SelectedIndex=n;Check(tabs.SelectedTab.Controls[0].Text==sections[n],"result tab");}using(var bmp=new Bitmap(d.Width,d.Height)){d.DrawToBitmap(bmp,new Rectangle(0,0,d.Width,d.Height));bmp.Save("Results.png",System.Drawing.Imaging.ImageFormat.Png);}if(testSave)save.PerformClick();else close.PerformClick();};}
 if(d.ShowDialog(this)==DialogResult.Yes){if(testing)WriteText("Example.txt",snapshot);else Write("test.txt",snapshot);}}}
 void Report(){Write("test.txt",Results());}
 void Export(){var m=Mapping();if(SDL_AddGamepadMapping(Encoding.UTF8.GetBytes(m+"\0"))<0){hint=T("SDL profili kabul etmedi.","SDL rejected this mapping.");return;}Write("gamecontrollerdb.txt",m+"\r\n");}
 static void WriteText(string path,string text){File.WriteAllText(path,text,new UTF8Encoding(false));} void Write(string name,string text){using(var dlg=new SaveFileDialog{FileName=name,Filter=T("Metin|*.txt","Text|*.txt")})if(dlg.ShowDialog()==DialogResult.OK)try{WriteText(dlg.FileName,text);hint=T("Dosya kaydedildi.","File saved.");}catch{hint=T("Dosya kaydedilemedi.","File could not be saved.");}UpdateText();}
 void Probe(){tick.Stop();Show();Application.DoEvents();Devices(null);Check(list.Items.Count>0,"physical device");int n=0;foreach(string p in Directory.GetFiles(folder,"*.pad")){var rows=File.ReadAllLines(p);if(rows.Length!=22&&rows.Length!=29&&rows.Length!=30)continue;var dev=list.Items.Cast<Device>().FirstOrDefault(d=>d.guid==rows[1]);if(dev==null)continue;list.SelectedItem=dev;Check(Connect(),"physical");LoadFile(p);Check(frame.ContainsKey("a3")&&frame.ContainsKey("h0.1"),"four axes and hat");SDL_CloseJoystick(pad);pad=IntPtr.Zero;live=false;n++;}
 File.WriteAllText("probe.txt",n+" profiles / "+Shape());Close();}
  int interrupted=-1;bool singleEdit;string lostShape;
 static uint Match(uint[] ids){return ids.Length==1?ids[0]:0;}
 void Reconnect(){
 if(live||home||lostShape==null)return;
 SDL_UpdateJoysticks();int n;var p=SDL_GetJoysticks(out n);var same=new List<uint>();
 try{if(p!=IntPtr.Zero)for(int j=0;j<n;j++){var id=(uint)Marshal.ReadInt32(p,j*4);if(GuidOf(id)==guid)same.Add(id);}}finally{SDL_free(p);}
 uint candidate=Match(same.ToArray());
 if(candidate==0){hint=same.Count==0?T("Kolu bağlayıp tekrar dene.","Connect the controller and retry."):T("Aynı modelden birden fazla kol var. Yalnızca birini bağlı bırak.","Multiple matches. Leave just one matching controller connected.");UpdateText();return;}
 var handle=SDL_OpenJoystick(candidate);
 if(handle==IntPtr.Zero){hint=T("Cihaz açılamadı. Tekrar dene.","Could not open device. Try again.");UpdateText();return;}
 string shape=SDL_GetNumJoystickButtons(handle)+"/"+SDL_GetNumJoystickAxes(handle)+"/"+SDL_GetNumJoystickHats(handle);
 if(shape!=lostShape||SDL_JoystickConnected(handle)==0){SDL_CloseJoystick(handle);hint=T("Giriş düzeni değişti. Önceki moda dön.","Layout changed. Restore the previous mode.");UpdateText();return;}
 pad=handle;live=true;lostShape=null;frame=Read();
 if(interrupted>=0){editing=singleEdit;Go(interrupted);}else Review();
 }
  long lastVisual=-1;
  int Dot(int i){
 double a=Output(i),b=Output(i^1);
 return (int)Math.Round(22*a/Math.Max(1.0,Math.Sqrt(a*a+b*b)));
 }
 string AxisLabel(int j){
 string name=j==16?T("Sol","Left"):T("Sağ","Right");
 if(!live)return name+"  —";
 bool x=map[j].Valid,y=map[j+1].Valid;
 if(x&&y)return name+(adjusted[j-16]!=null?T(" · Düzeltilmiş"," · Corrected"):"");
 if(x||y)return name+" · "+(x?"X":"Y");
 return name+T(" · Atanmadı"," · Unmapped");
 }
 long Visual(){
 long key=0;
 for(int i=0;i<16;i++)if(V(i)>.5)key|=1L<<i;
 for(int i=16;i<20;i++)key|=(long)(Dot(i)+22)<<(16+6*(i-16));
 return key;
 }
 void RefreshDiagram(){
 if(mode!=2)return;
 long next=Visual();if(next==lastVisual)return;lastVisual=next;
 Invalidate(new Rectangle(ox+36,oy+112,550,374));
 }
 bool polling;void Poll(){if(polling)return;polling=true;try{PollCore();}finally{polling=false;}}void PollCore(){if(mouse!=null){PollMouse();return;}if(session){if(Visible)SessionText();return;}if(home){AutoScan();return;}if(!live)return;SDL_UpdateJoysticks();if(SDL_JoystickConnected(pad)==0){ResetPair();ClearCenter();lastDrift="";Array.Clear(phase,0,phase.Length);interrupted=mode==1?step:-1;singleEdit=editing;lostShape=Shape();SDL_CloseJoystick(pad);pad=IntPtr.Zero;live=false;frame=new Frame();Review();hint=T("Bağlantı kesildi.","Controller disconnected.");Issue(hint);UpdateText();return;}frame=Read();if(probing)return;if(mode==1){Learn();if(mode==1)Signal();}else{Observe();Push();if(measure!=DateTime.MinValue)Drift();else TrackReturn();}UpdateText();RefreshDiagram();}
static Bitmap LoadArt(){
 var bitmap=new Bitmap(480,320,System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
 using(var stream=typeof(Studio).Assembly.GetManifestResourceStream("Controller.png"))
 using(var asset=new Bitmap(stream))
 using(var g=Graphics.FromImage(bitmap)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(asset,new Rectangle(0,0,480,320));}
 return bitmap;}
 readonly Bitmap controllerArt=LoadArt();
 static int[] xs={422,455,389,422,174,201,174,147,165,435,165,435,275,325,236,364};
 static int[] ys={281,248,248,215,220,248,276,248,172,172,131,131,254,254,325,325};
 protected override void OnPaint(PaintEventArgs e){
 if(IsDisposed||Disposing||ClientSize.Width<1||ClientSize.Height<1)return;
 PaintSafely(e.Graphics,()=>PaintPage(e),this,"UI "+page+"/"+mode+"/"+stage);}
 void PaintPage(PaintEventArgs e){base.OnPaint(e);var g=e.Graphics;g.TranslateTransform(ox,oy);g.SmoothingMode=SmoothingMode.AntiAlias;if(home){if(page!=0){using(var divider=new Pen(Color.FromArgb(216,226,242)))g.DrawLine(divider,40,88,936,88);}if(page==2)Round(g,Color.White,268,260,440,57,14);if(page==0)Welcome(g);return;}
 if(session){DrawSession(g);return;}
 using(var sep=new Pen(Color.FromArgb(221,230,245))){if(mode==1)g.DrawLine(sep,38,99,938,99);g.DrawLine(sep,38,532,938,532);}
 var state=g.Save();g.InterpolationMode=InterpolationMode.HighQualityBicubic;
 g.DrawImageUnscaled(controllerArt,60,154);
 using(var centered=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
 using(var glyph=new Font("Segoe UI",16,FontStyle.Bold,GraphicsUnit.Pixel))
 using(var small=new Font("Segoe UI",13,FontStyle.Bold,GraphicsUnit.Pixel)){
 for(int i=0;i<16;i++){
 int x=xs[i],y=ys[i]+(mode==2&&(i==10||i==11)?16:0);bool target=step==i||i>=14&&step>=16&&step<20&&14+(step-16)/2==i;
 bool on=target||mode==2&&V(i)>.5;
 var gold=Color.FromArgb(255,201,63);
 if(mode==2&&stage==0&&mappingList!=null&&!mappingList.IsDisposed){
 int selected=mappingList.SelectedIndex;
 if(selected==i||selected>=16&&selected<20&&i==14+(selected-16)/2){
 int r=i>=14?34:i<4?21:14;
 using(var focus=new Pen(Color.FromArgb(87,221,255),2))g.DrawEllipse(focus,x-r,y-r,r*2,r*2);
 }}
 if(i==10||i==11){Round(g,Color.FromArgb(16,33,68),x-33,y-12,66,29,12);for(int k=0;k<6;k++)Round(g,on?gold:Color.FromArgb(104-k*14,139-k*16,193-k*17),x-32+k,y-14+k,64-2*k,26-k,11-k);using(var pen=new Pen(Color.FromArgb(135,Color.White)))g.DrawLine(pen,x-19,y-12,x+19,y-12);}
 else if(on){int r=i>=14?36:i<4?20:i<8?14:17;
 using(var p=new Pen(gold,4))g.DrawEllipse(p,x-r,y-r,2*r,2*r);
 if(i<14)using(var b=new SolidBrush(Color.FromArgb(190,gold)))g.FillEllipse(b,x-r+1,y-r+1,2*r-2,2*r-2);}
 string name=legends[i];
 if(i<14||mode!=2&&!target)using(var color=new SolidBrush(on&&i<14?ink:Color.White))g.DrawString(name,i<8?glyph:small,color,new RectangleF(x-22,y-12,44,24),centered);
 if(i>=14&&mode==2){int j=i==14?16:18;
 using(var color=new SolidBrush(ink))g.DrawString(AxisLabel(j),small,color,new RectangleF(x-62,398,124,26),centered);
 if(live&&(map[j].Valid||map[j+1].Valid)){
 using(var p=new Pen(Color.FromArgb(155,194,231)))g.DrawEllipse(p,x-24,y-24,48,48);
 g.FillEllipse(Brushes.Cyan,x-6+Dot(j),y-6+Dot(j+1),12,12);
 }else using(var p=new Pen(Color.White,2))g.DrawLine(p,x-6,y,x+6,y);}
 }
 if(step>=0&&step<20){int physical=step<16?step:14+(step-16)/2;int x=xs[physical],y=ys[physical];using(var p=new Pen(Color.FromArgb(255,201,63),4))using(var cap=new AdjustableArrowCap(4,5)){
 p.CustomEndCap=cap;if(step>=16)g.DrawLine(p,x,y,x+(step%2==0?51:0),y+(step%2==1?51:0));
 else if(step<8){int dx=step<4?1:-1;int dy=step==0||step==6?1:-1;g.DrawLine(p,x+dx*57,y+dy*52,x+dx*20,y+dy*18);}
 }}}
 g.Restore(state);}
 int ox,oy;
 protected override void OnControlAdded(ControlEventArgs e){base.OnControlAdded(e);e.Control.Left+=ox;e.Control.Top+=oy;}
 protected override void OnResize(EventArgs e){
 base.OnResize(e);if(WindowState==FormWindowState.Minimized)return;
 int x=Math.Max(0,(ClientSize.Width-976)/2),y=Math.Max(0,(ClientSize.Height-608)/2);
 SuspendLayout();foreach(Control c in Controls){c.Left+=x-ox;c.Top+=y-oy;}ox=x;oy=y;ResumeLayout(false);Invalidate();}
 Studio(){try{en=File.ReadAllText(langPath)=="en";}catch{}AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(976,608);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MinimumSize=SizeFromClientSize(new Size(976,608));MaximizeBox=false;BackColor=paper;ForeColor=ink;Font=new Font("Segoe UI",15,FontStyle.Regular,GraphicsUnit.Pixel);DoubleBuffered=true;list.SelectedIndexChanged+=(o,e)=>{if(!updatingDevices&&home&&page==1&&start!=null&&!start.IsDisposed){start.Enabled=list.SelectedIndex>=0;if(start.Enabled){requirePick=false;status.Text="";}}};StyleList(list,52);list.IntegralHeight=false;title.MaxLength=38;title.TextChanged+=(s,e)=>{if(home&&page==2&&status!=null&&!status.IsDisposed)status.Text="";};title.Font=new Font("Segoe UI",13);title.BorderStyle=BorderStyle.None;projects.Font=new Font("Segoe UI",12);list.Font=new Font("Segoe UI",11);StyleList(projects,45);projects.IntegralHeight=false;projects.SelectedIndexChanged+=(s,e)=>SelectionChanged();projects.DoubleClick+=(s,e)=>Choose(false);Home();tick.Interval=15;tick.Tick+=(s,e)=>Poll();tick.Start();FormClosed+=(s,e)=>{tick.Stop();EndMouse();controllerArt.Dispose();Stop();if(pad!=IntPtr.Zero)SDL_CloseJoystick(pad);};}
 void Shot(string name){foreach(Control a in Controls)if(a.Visible){Check(ClientRectangle.Contains(a.Bounds),"bounds "+name+a.Text);foreach(Control b in Controls)if(b!=a&&b.Visible)Check(!a.Bounds.IntersectsWith(b.Bounds),"overlap "+name+a.Text+b.Text);}using(var b=new Bitmap(Width,Height)){DrawToBitmap(b,ClientRectangleWithBorder());b.Save(name+".png",System.Drawing.Imaging.ImageFormat.Png);}}
 Rectangle ClientRectangleWithBorder(){return new Rectangle(0,0,Width,Height);}
 static void Check(bool ok,string s){if(!ok)throw new Exception(s);}
 bool busTest;
 void External(int id,string expected){
 var info=new System.Diagnostics.ProcessStartInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"GamepadTester.exe"),id+" "+expected){UseShellExecute=false,CreateNoWindow=true,RedirectStandardError=true};
 using(var process=System.Diagnostics.Process.Start(info)){if(!process.WaitForExit(5000))throw new Exception("Reader timeout");
 Check(process.ExitCode==0,"External XInput "+process.StandardError.ReadToEnd());}
 File.AppendAllText("XInput.txt","PASS "+expected+Environment.NewLine);}
 void TrialTest(int id){
 var startInfo=new System.Diagnostics.ProcessStartInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"GamepadTester.exe"),id+" trial"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
 using(var proc=System.Diagnostics.Process.Start(startInfo)){
 var ready=proc.StandardOutput.ReadLineAsync();Check(ready.Wait(5000)&&ready.Result=="READY","game startup");
 Action sync=()=>{SDL_UpdateJoysticks();frame=Read();Push();System.Threading.Thread.Sleep(180);};
 SDL_SetJoystickVirtualHat(pad,0,2);sync();SDL_SetJoystickVirtualHat(pad,0,0);sync();
 SDL_SetJoystickVirtualAxis(pad,0,31000);sync();SDL_SetJoystickVirtualAxis(pad,0,0);sync();
 SDL_SetJoystickVirtualButton(pad,0,1);sync();SDL_SetJoystickVirtualButton(pad,0,0);sync();
 Check(proc.WaitForExit(12000)&&proc.ExitCode==0,"XInput game");File.AppendAllText("XInput.txt","PASS game: D-pad + stick + A"+Environment.NewLine);}}
 void MixedTest(){
    if(BeforeSlots().Length!=0){MixedTestCore();return;}
    using(var client=new ViGEmClient()){
        var standby=client.CreateXbox360Controller();
        standby.AutoSubmitReport=false;
        try{
            standby.Connect();standby.SetAxisValue(A.LeftThumbX,1);standby.SubmitReport();
            standby.SetAxisValue(A.LeftThumbX,0);standby.SubmitReport();
            for(int i=0;i<70;i++){
                System.Threading.Thread.Sleep(50);SDL_UpdateJoysticks();
                if(BeforeSlots().Length==1&&i>=25)break;
            }
            File.AppendAllText("XInput.txt","Mixed test uses simulated existing XInput device"+Environment.NewLine);
            MixedTestCore();
        }finally{standby.Disconnect();}
    }
 }
 void MixedTestCore(){
    Review();Devices(null);
    var sources=list.Items.Cast<Device>().Where(d=>NativeSlot(d.id)>=0).ToArray();
    int[] occupied=BeforeSlots();
    if(occupied.Length!=1||sources.Length!=1){File.AppendAllText("XInput.txt","SKIP mixed: need one direct controller"+Environment.NewLine);Review();return;}
    int native=occupied[0];XState baseline=new XState(),after=new XState();
    Check(ReadXbox((uint)native,out baseline)==0,"native read");
    try{
        var originalID=SDL_GetJoystickID(pad);string expectedName=project;
        Home();MixedPicker();
        var src=Controls.OfType<ComboBox>().Single(x=>x.AccessibleName=="USB");
        src.SelectedIndex=src.Items.Cast<Device>().ToList().FindIndex(d=>d.id==originalID);
        var options=Controls.OfType<ListBox>().Single();
        options.SelectedIndex=options.Items.Cast<string>().ToList().FindIndex(x=>x.Split('\t')[0]==expectedName);
        Check(options.SelectedIndex>=0&&((Button)AcceptButton).Enabled,"matched route project");
        Shot("Routes");((Button)AcceptButton).PerformClick();Check(session&&SDL_GetJoystickID(pad)==originalID,"mixed picker starts correct source");
        for(int k=0;k<60&&echo.slot<0;k++){Sample();System.Threading.Thread.Sleep(25);}
        Check(echo.slot>=0&&echo.slot!=direct&&BeforeSlots().Length==2,"exactly two slots");
        int output=echo.slot;
        SessionText();testButton.PerformClick();Sample();Check(checkRoutes.phase==2,"ready for USB");
        SDL_SetJoystickVirtualButton(pad,0,1);Sample();External(output,"4096,0,0,0,0,0,0");
        Check(ReadXbox((uint)native,out after)==0&&!Different(baseline,after),"physical input changed");
        Sample();SessionText();Check(checkRoutes.phase==3,"USB detected");Shot("Mixed");
        SDL_SetJoystickVirtualButton(pad,0,0);Sample();System.Threading.Thread.Sleep(30);Sample();Check(checkRoutes.phase==4,"release seen");testButton.PerformClick();
        SDL_SetJoystickVirtualButton(pad,0,0);SDL_SetJoystickVirtualHat(pad,0,2);Sample();External(output,"8,0,0,0,0,0,0");
        Check(ReadXbox((uint)native,out after)==0&&!Different(baseline,after),"physical hat changed");
        SDL_SetJoystickVirtualHat(pad,0,0);SDL_SetJoystickVirtualAxis(pad,0,32767);Sample();External(output,"0,0,0,32767,0,0,0");
        Check(ReadXbox((uint)native,out after)==0&&!Different(baseline,after),"physical axis changed");
        SDL_SetJoystickVirtualAxis(pad,0,0);Sample();External(output,"0,0,0,0,0,0,0");
        EndSession();External(output,"absent");
        Check(BeforeSlots().SequenceEqual(occupied),"native survives");
        File.AppendAllText("XInput.txt","PASS direct "+native+" preserved, only one virtual "+output+Environment.NewLine);
    }finally{Review();}
 }
 void LiveBus(){
 File.WriteAllText("XInput.txt","SDL to ViGEmBus to XInput"+Environment.NewLine);int id=-1;
 try{XState tmp;var existing=Enumerable.Range(0,4).Where(i=>ReadXbox((uint)i,out tmp)==0).ToArray();File.AppendAllText("XInput.txt","existing="+string.Join(",",existing)+Environment.NewLine);OpenBus();for(int z=0;z<60;z++){try{id=xbox.UserIndex;break;}catch(Nefarius.ViGEm.Client.Targets.Xbox360.Exceptions.Xbox360UserIndexNotReportedException){System.Threading.Thread.Sleep(100);}}
 File.AppendAllText("XInput.txt","id="+id+Environment.NewLine);Check(id>=0&&id<4&&!existing.Contains(id),"slot");string idle="0,0,0,0,0,0,0";
 Action<string> send=value=>{SDL_UpdateJoysticks();frame=Read();Push();External(id,value);System.Threading.Thread.Sleep(100);VerifyXbox();};
 send(idle);
 byte[] extraDesc=new byte[136];extraDesc[0]=136;extraDesc[12]=6;extraDesc[14]=13;extraDesc[18]=1;
 uint foreignId=SDL_AttachVirtualJoystick(extraDesc);var foreign=SDL_OpenJoystick(foreignId);
 try{
 Check(foreign!=IntPtr.Zero&&foreign!=pad,"isolated source");
 SDL_SetJoystickVirtualHat(foreign,0,2);SDL_SetJoystickVirtualAxis(foreign,0,32767);
 SDL_SetJoystickVirtualButton(foreign,0,1);send(idle);
 Check(SDL_GetJoystickHat(foreign,0)==2,"second source active");
 SDL_SetJoystickVirtualAxis(pad,0,32767);send("0,0,0,32767,0,0,0");
 SDL_SetJoystickVirtualAxis(pad,0,0);send(idle);
 }finally{SDL_CloseJoystick(foreign);SDL_DetachVirtualJoystick(foreignId);}
 SDL_SetJoystickVirtualButton(pad,0,1);send("4096,0,0,0,0,0,0");SDL_SetJoystickVirtualButton(pad,0,0);send(idle);Check(echo.phase==3,"echo "+echo.phase);hint=T("Oyunda dene ile kontrol et. Oynarken bu pencereyi açık tut.","Select Try in game. Keep this window open while playing.");LayoutPage();Shot("GameReady");
 SDL_SetJoystickVirtualHat(pad,0,2);send("8,0,0,0,0,0,0");SDL_SetJoystickVirtualHat(pad,0,0);
 for(int i=0;i<6;i++)SDL_SetJoystickVirtualAxis(pad,i,32767);
 send("0,255,255,32767,-32767,32767,-32767");
 for(int i=0;i<6;i++)SDL_SetJoystickVirtualAxis(pad,i,0);send(idle);TrialTest(id);send(idle);
 }finally{Stop();LayoutPage();}External(id,"absent");}
 void Test(){testing=true;Check(SlotOf("XInput#0")==0&&SlotOf("XInput#3")==3&&SlotOf("XInput#4")==-1&&SlotOf("HID#USB")==-1,"route types");en=false;tick.Stop();folder=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"),"Projects");Home();Show();Application.DoEvents();Check(Controls.Count==8,"home");Shot("Home");
 Controls.OfType<Button>().Single(b=>b.Text=="Hatalar").PerformClick();Check(page==13,"diagnostics");Shot("Issues");back();
 Controls.OfType<Button>().Single(b=>b.Text=="Fare modu").PerformClick();Shot("MousePicker");back();Controls.OfType<Button>().Single(b=>b.Text=="İki kol kullan").PerformClick();Shot("TwoPadsMenu");Controls.OfType<Button>().Single(b=>b.Text=="İki USB kolu").PerformClick();Check(pairRequested,"two usb");back();Controls.OfType<Button>().Single(b=>b.Text=="USB + Xbox").PerformClick();Check(page==12&&!((Button)AcceptButton).Enabled,"picker empty");Shot("NoProfiles");back();back();Controls.OfType<Button>().Single(x=>x.Text==T("Proje aç","Open project")).PerformClick();Check(page==3,"library button");Check(files.Count==0,"empty");Shot("Empty");back();Check(page==0,"back");Controls.OfType<Button>().Single(x=>x.Text==T("Yeni proje","New project")).PerformClick();Check(page==1,"new button");Shot("Device");byte[] desc=new byte[136];desc[0]=136;desc[12]=6;desc[14]=13;desc[18]=1;uint id=SDL_AttachVirtualJoystick(desc);Check(id>0,"attach");System.Threading.Thread.Sleep(780);Poll();
 Check(list.Items.Cast<Device>().Any(x=>x.id==id),"auto detect");
 Home();MousePicker();list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(x=>x.id==id);Check(start.Enabled&&Controls.OfType<ComboBox>().Single().SelectedIndex>=0,"mouse source");Shot("MouseSource");Home();Devices(null);
 list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(d=>d.id==id);
 uint hotDevice=SDL_AttachVirtualJoystick(desc);Check(hotDevice>0,"hotDevice attach");ScanDevices(false);Check(((Device)list.SelectedItem).id==id,"keep selected");Shot("TwoPads");
 list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(d=>d.id==hotDevice);Scan();Check(((Device)list.SelectedItem).id==hotDevice,"manual refresh keeps hotDevice");
 SDL_DetachVirtualJoystick(hotDevice);System.Threading.Thread.Sleep(780);Poll();Check(!start.Enabled&&list.SelectedIndex<0,"no silent replacement");Shot("Removed");Scan();Check(!start.Enabled,"no refresh replacement");
 list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(d=>d.id==id);Shot("Connected");start.PerformClick();Check(page==2,"next button");
 title.Text="Öykü · USB";uint replacement=SDL_AttachVirtualJoystick(desc);Check(replacement!=0,"backup device");
 SDL_DetachVirtualJoystick(id);System.Threading.Thread.Sleep(780);Poll();
 Check(draftLost&&page==2&&title.Text=="Öykü · USB"&&!live,"loss during naming");Shot("DraftLost");
 title.AppendText(" 2");Check(draftStatus.Text.Contains("korunuyor"),"persistent notice");
 Begin();Check(!live&&file==null,"stale begin blocked");draftAction.PerformClick();
 Check(page==1&&!start.Enabled&&list.SelectedIndex==-1,"no automatic substitute");Scan();Check(!start.Enabled,"explicit after scan");
 list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(x=>x.id==replacement);start.PerformClick();
 Check(!draftLost&&title.Text=="Öykü · USB 2"&&draftDevice.id==replacement,"resume draft");Shot("DraftBack");
 SDL_DetachVirtualJoystick(replacement);Begin();Check(!live&&draftLost,"loss before next tick");
 en=true;draftAction.PerformClick();id=SDL_AttachVirtualJoystick(desc);Scan();list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(x=>x.id==id);start.PerformClick();
 Check(title.Text=="Öykü · USB 2"&&page==2&&!draftLost,"english resume");Shot("DraftEnglish");en=false;back();list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(x=>x.id==id);start.PerformClick();
 title.Text=" ";Begin();Check(!live&&status.Text.Length>0,"blank");title.Text="Atölye testi";Check(status.Text=="","stale");Shot("Name");AcceptButton.PerformClick();Check(live&&nb==13,"open");Shot("Learn");var initial=File.ReadAllLines(file);var revised=initial.ToArray();revised[0]="Other";File.WriteAllLines(file,revised);Next(new Binding{k="b0"});UpdateText();Check(step==0&&map[0].k==""&&warning!=""&&File.ReadLines(file).First()=="Other","stale rollback");Shot("Conflict");File.WriteAllLines(file,initial);LoadFile(file);warning="";
 for(int i=0;i<20;i++){for(int n=0;n<20;n++)Poll();Check(step==i,"step "+i);
 using(var tile=new Bitmap(976,608))using(var gfx=Graphics.FromImage(tile)){
 OnPaint(new PaintEventArgs(gfx,new Rectangle(0,0,976,608)));var sample=tile.GetPixel(306,227);Check(sample.B>sample.R+40,"controller visible "+i);}
 if(i==0){Shot("Ready");ClientSize=new Size(1152,740);Shot("Wide");ClientSize=new Size(976,608);Check(ox==0&&oy==0,"resize back");}if(i==7)Shot("Direction");if(i==14){en=true;LayoutPage();Shot("EnglishStep");en=false;LayoutPage();}if(i==18){Shot("Right");}if(i==1){SDL_SetJoystickVirtualButton(pad,0,1);Poll();Check(pressed==null&&hint.Contains("başka"),"duplicate");SDL_SetJoystickVirtualButton(pad,0,0);Poll();}
 for(int r=0;r<2;r++)for(int down=1;down>=0;down--){if(i>=16||i==10||i==11)SDL_SetJoystickVirtualAxis(pad,i>=16?i-16:i-6,(short)(down*30000));else if(i>=4&&i<8)SDL_SetJoystickVirtualHat(pad,0,(byte)(down<<(i-4)));else SDL_SetJoystickVirtualButton(pad,i<4?i:i<10?i-4:i-6,(byte)down);Poll();}
 Check(map[i].Valid,"learn "+i);}
 Check(mode==2&&stage==1,"test page");Shot("InputTest");
 uint otherId=SDL_AttachVirtualJoystick(desc);
 var other=SDL_OpenJoystick(otherId);
 try{
 Check(other!=IntPtr.Zero&&other!=pad,"second controller");
 SDL_SetJoystickVirtualHat(other,0,2);SDL_SetJoystickVirtualAxis(other,0,32000);Poll();
 Check(SDL_GetJoystickHat(other,0)==2&&BuildReport().bits==0&&BuildReport().lx==0,"other controller isolated");
 SDL_SetJoystickVirtualAxis(pad,0,32000);Poll();
 Check(BuildReport().bits==0&&BuildReport().lx>30000,"source stick only");
 var keepDir=map[5];map[5]=new Binding{k="a0",dir=1};
 Check(V(5)==0&&BuildReport().bits==0&&BuildReport().lx>30000&&!Exclusive()[5].Valid,"legacy isolation");
 map[5]=keepDir;SDL_SetJoystickVirtualAxis(pad,0,0);Poll();
 }finally{SDL_CloseJoystick(other);SDL_DetachVirtualJoystick(otherId);}
 Action<string> clickGuide=t=>Controls.OfType<Button>().Single(x=>x.Text==t).PerformClick();
 clickGuide("Sapmayı ölç →");Check(stage==2,"measure page");Shot("MeasurePage");
 for(int pass=0;pass<2;pass++){
 action.PerformClick();for(int q=0;q<100;q++)DriftAt(1+q*.05);DriftAt(6.01);UpdateText();
 if(pass==0){frame["a0"]=frame["a2"]=22000;TrackReturn();frame=Read();}}
 clickGuide("Merkez ayarı →");Check(stage==3&&action.Enabled,"calibration page");Shot("CenterPage");
 action.PerformClick();Check(Adjusted(),"apply");action.PerformClick();Check(!Adjusted(),"disable");
 clickGuide("Sonucu gör");Check(stage==0&&mode==2,"review");Shot("Review");
 for(int pos=0;pos<16;pos++){
 OnMouseClick(new MouseEventArgs(MouseButtons.Left,1,xs[pos]+ox,ys[pos]+oy+((pos==10||pos==11)?16:0),0));
 Check(mappingList.SelectedIndex==pos,"diagram click "+pos);}
 for(int axis=0;axis<4;axis++){
 Controls.OfType<Button>().Single(b=>b.Text==new[]{"LX","LY","RX","RY"}[axis]).PerformClick();
 Check(mappingList.SelectedIndex==16+axis,"axis target "+axis);}
 mappingList.SelectedIndex=0;
StartDrift();for(int j=0;j<100;j++)DriftAt(1+j*.05);DriftAt(6.01);UpdateText();Check(lastDrift.Contains("Sıfır"),"zero hint");Shot("Zero");var origX=map[18];var origY=map[19];map[18]=new Binding();map[19]=new Binding();Review();Shot("Unmapped");
var jumpKey=Message.Create(Handle,0x100,(IntPtr)Keys.F6,IntPtr.Zero);
for(int axis=0;axis<4;axis++){
 Controls.OfType<Button>().Single(b=>b.Text==new[]{"LX","LY","RX","RY"}[axis]).PerformClick();
 Check(mappingList.SelectedIndex==16+axis,"axis target "+axis);}
 mappingList.SelectedIndex=0;var savedBefore=Mapping();
Check(ProcessCmdKey(ref jumpKey,Keys.F6)&&mappingList.SelectedIndex==18,"jump to missing");Check(ProcessCmdKey(ref jumpKey,Keys.F6)&&mappingList.SelectedIndex==19,"next missing");
Check(ProcessCmdKey(ref jumpKey,Keys.F6)&&mappingList.SelectedIndex==18,"wrap missing");Check(Mapping()==savedBefore,"jump never writes");
Check(ProcessCmdKey(ref jumpKey,Keys.Enter)&&step==18,"jump and edit");Check(ProcessCmdKey(ref jumpKey,Keys.Escape)&&mode==2,"cancel jump");Check(AxisLabel(18).Contains("Atanmadı"),"unmapped label");
map[18]=origX;Check(AxisLabel(18).EndsWith("X"),"partial X");map[19]=origY;Review();
SDL_SetJoystickVirtualAxis(pad,2,32767);SDL_SetJoystickVirtualAxis(pad,3,32767);Poll();Check(V(18)>.99&&V(19)>.99,"diagonal raw");Shot("Diagonal");SDL_SetJoystickVirtualAxis(pad,2,0);SDL_SetJoystickVirtualAxis(pad,3,0);
Poll();int redraws=0;InvalidateEventHandler count=(o,e)=>{if(e.InvalidRect==new Rectangle(ox+36,oy+112,550,374))redraws++;};Invalidated+=count;
for(int i=0;i<1000;i++)Poll();int idle=redraws;
SDL_SetJoystickVirtualButton(pad,0,1);Poll();Check(V(0)>0,"button down");Check((Expected().bits&4096)!=0,"A mask");
SDL_SetJoystickVirtualButton(pad,0,0);Poll();Check(V(0)==0,"button up");Check((Expected().bits&4096)==0,"A up mask");
SDL_SetJoystickVirtualAxis(pad,2,23000);Poll();Check(V(18)>.6,"right moved");Check(Expected().rx>19000,"right output");Shot("Motion");
SDL_SetJoystickVirtualAxis(pad,2,0);Poll();int moving=redraws-idle;
for(int i=0;i<100;i++){SDL_SetJoystickVirtualAxis(pad,2,(short)(i%2==0?80:-80));Poll();}
Check(frame["a2"]==-80,"raw jitter preserved");
int jitter=redraws-moving-idle;Invalidated-=count;
File.WriteAllText("render.txt","idle="+idle+" transitions="+moving+" jitter="+jitter);
SDL_SetJoystickVirtualAxis(pad,2,0);Poll();Check(idle==0&&moving==4&&jitter==0,"render requests");
foreach(bool lang in new[]{false,true}){
 en=lang;Review();var view=Controls.OfType<ListBox>().Single();view.SelectedIndex=18;var preserved=Mapping();
 var key=Message.Create(Handle,0x100,(IntPtr)Keys.Enter,IntPtr.Zero);
 ActiveControl=view;Check(ProcessCmdKey(ref key,Keys.Enter)&&step==18&&editing,"Enter on selected mapping");
 Check(ProcessCmdKey(ref key,Keys.Escape)&&mode==2&&!home&&!editing&&live,"Escape should return to summary");
 var after=Controls.OfType<ListBox>().Single();Check(ActiveControl==after&&after.SelectedIndex==18,"preserved selection");Check(Mapping()==preserved,"unchanged mapping");
 Check(SelectNextControl(after,true,true,true,true)&&ActiveControl.Text==T("Seçili girişi yeniden öğret","Remap selected input"),"tab order");
 Check(SelectNextControl(ActiveControl,false,true,true,true)&&ActiveControl==after,"reverse tab");Shot(en?"EnglishKeyboard":"Keyboard");}
 en=false;Review();StartDrift();for(int k=0;k<100;k++){frame["a3"]=-3400;frame["a1"]=k==30?24000:400;DriftAt(1+k*.05);}DriftAt(6.1);UpdateText();Shot("Drift");Center();Check(!Adjusted(),"reject spike and large offset");StartDrift();
 ResetPair();for(int q=0;q<100;q++){frame["a0"]=360;frame["a1"]=0;frame["a2"]=0;frame["a3"]=-420;DriftAt(1+q*.05);}DriftAt(6.1);var unmodified=Mapping();UpdateText();Shot("Repeat");Center();Check(!Adjusted(),"single sample blocked");
 frame["a0"]=19000;frame["a2"]=18000;TrackReturn();frame["a0"]=360;frame["a2"]=0;
 StartDrift();for(int q=0;q<100;q++)DriftAt(1+q*.05);DriftAt(6.1);UpdateText();Shot("Matched");Center();
 Check(Adjusted()&&Output(16)==0&&Output(19)==0&&frame["a0"]==360&&Mapping()==unmodified,"session adjustment");Shot("Centered");Center();Check(!Adjusted()&&Output(16)==V(16),"undo");
 StartDrift();for(int q=0;q<100;q++){frame["a0"]=0;frame["a3"]=-3400;frame["a1"]=q==30?24000:400;DriftAt(1+q*.05);}DriftAt(6.1);Details();Check(!probing,"probe exit");Check(Results().Contains("P95")&&Results().Contains("sıçrama"),"report stats");Controls.OfType<Button>().Single(b=>b.Text=="Test sonuçları").PerformClick();Check(File.Exists("Results.png"),"open and close report");en=true;ShowResults();en=false;testSave=true;Controls.OfType<Button>().Single(b=>b.Text=="Test sonuçları").PerformClick();testSave=false;Check(File.ReadAllText("Example.txt").Contains("Ham medyan")&&File.ReadAllText("Example.txt").Contains("Düğme 0"),"report save");
 var saved=map;map=Blank();
 editing=true;Go(5);
 for(int r=0;r<2;r++){for(int i=0;i<20;i++)Poll();SDL_SetJoystickVirtualAxis(pad,0,31000);Poll();SDL_SetJoystickVirtualAxis(pad,0,0);Poll();}
 Check(pending!=null&&!map[5].Valid,"axis cannot auto-bind direction");Shot("DirectionApproval");SkipShared();
 map[5]=new Binding{k="a0"};editing=true;Go(16);
 for(int r=0;r<2;r++){for(int i=0;i<20;i++)Poll();SDL_SetJoystickVirtualAxis(pad,0,31000);Poll();SDL_SetJoystickVirtualAxis(pad,0,0);Poll();}
 int tokenNow=generation;for(int i=0;i<1000;i++)Poll();Check(pending!=null&&generation==tokenNow&&step==16,"shared decision not repeated");Shot("Shared");
 var untouchedProfile=File.ReadAllBytes(file);
 Check(Controls.OfType<Label>().Any(x=>x.Text.Contains("a0")&&x.Text.Contains("sağ")),"shared names");
 Controls.OfType<Button>().Single(b=>b.Text=="Mevcut eşlemeyi koru").PerformClick();
 Check(mode==2&&File.ReadAllBytes(file).SequenceEqual(untouchedProfile),"keep existing profile");
 editing=false;Go(16);pending=new Binding{k="a0"};LayoutPage();
 Controls.OfType<Button>().Single(b=>b.Text=="Bu girişi şimdilik atla").PerformClick();
 Check(step==17&&map[5].k=="a0"&&!map[16].Valid&&File.ReadAllBytes(file).SequenceEqual(untouchedProfile),"skip without writing");
 editing=true;Go(16);pending=new Binding{k="a0"};LayoutPage();
 Controls.OfType<Button>().Single(b=>b.Text=="Yeniden dene").PerformClick();
 Check(pending==null&&step==16&&!map[16].Valid,"retry shared");
 for(int r=0;r<2;r++){for(int i=0;i<20;i++)Poll();SDL_SetJoystickVirtualAxis(pad,0,31000);Poll();SDL_SetJoystickVirtualAxis(pad,0,0);Poll();}Check(pending!=null,"second decision");
 Controls.OfType<Button>().Single(b=>b.Text=="Yalnız bu girişte kullan").PerformClick();Check(mode==2&&map[16].Valid&&!map[5].Valid,"exclusive confirm");Next(null);Next(new Binding{k="?"});Check(step==-1&&map[16].Valid,"ignore late callback");map=saved;Save();map=Blank();map[4]=new Binding{k="a1",dir=-1};map[5]=new Binding{k="a0"};map[6]=new Binding{k="a1"};map[7]=new Binding{k="a0",dir=-1};
 Check(!Conflict(new Binding{k="a0"},16)&&Shares(new Binding{k="a0"},16),"axis coexist");var neutral=Read();var combo=Read();combo["a0"]=31000;combo["h0.2"]=32767;Check(Detect(neutral,combo,5).k=="h0.2"&&Detect(neutral,combo,16).k=="a0","prefer hat");combo["a2"]=23000;combo["a0"]=12000;Check(Detect(neutral,combo,18).k=="a2","right");StartDrift();frame=combo;DriftAt(1.1);Check(maxDrift[1]>.6,"raw drift");frame=Read();map=saved;
 en=true;editing=true;Go(26);Shot("ExtraEdit");en=false;Review();editing=true;Go(27);for(int k=0;k<20;k++)Poll();Shot("Analog");
SDL_SetJoystickVirtualAxis(pad,2,30000);Poll();SDL_SetJoystickVirtualAxis(pad,2,0);Poll();Check(pressed==null&&!map[27].Valid,"mode not axis");
for(int r=0;r<2;r++){SDL_SetJoystickVirtualButton(pad,12,1);Poll();SDL_SetJoystickVirtualButton(pad,12,0);Poll();}
Check(mode==2&&map[27].k=="b12"&&Mapping().Contains("misc2:b12,"),"mode learned");
LoadFile(file);Check(map[27].k=="b12","mode saved");
var mOld=new Model{title="demo",device=guid,shape=Shape(),binds=map}.Pack();
if(busTest){LiveBus();DualTest();MixedTest();}Check(!OutputPanel()&&xbox==null,"driver panel no auto start");var portablePath=Path.Combine(Path.GetDirectoryName(folder),"sample.padmodel");WriteText(portablePath,mOld);var portable=Model.Parse(ReadModel(File.OpenRead(portablePath)));Check(portable.device==guid&&portable.shape==Shape()&&portable.Pack()==mOld,"portable profile round trip");
 Check(Model.Parse(mOld).binds[27].k=="b12","mode model");Check(Model.Parse(string.Join("\n",mOld.Split('\n').Take(31))).binds[27].k=="","old model");
File.WriteAllLines(file,File.ReadAllLines(file).Take(29));LoadFile(file);Check(map[19].Valid&&!map[27].Valid,"old profile");
var model=Model.Parse(new Model{title="Lab 200",device=guid,shape=Shape(),binds=map}.Pack());Check(model.binds[19].Valid,"model read");bool rejected=false;try{Model.Parse(model.Pack().Replace("b0;","b999;"));}catch{rejected=true;}Check(rejected,"model bounds");StoreModel(model);
 var originalFile=file;var selectedDevice=id;
 File.WriteAllLines(file,File.ReadAllLines(file).Take(22));LoadFile(file);Check(map[19].Valid&&map.Length==28,"legacy");
 Home();Catalog();Controls.OfType<Button>().Single(x=>x.Text=="Modeli kullan").PerformClick();Check(chosen!=null&&page==1,"catalog choice");list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(d=>d.id==selectedDevice);DeviceNext();title.Text="Copy";string oldShape=chosen.shape;chosen.shape="0/0/0";Begin();Check(!live&&status.Text.Length>0,"mismatch");chosen.shape=oldShape;Begin();Check(mode==2&&live&&map[19].Valid&&file!=originalFile,"model use");Home();Library();SelectFile(originalFile);
 Action reopenTest=()=>{Choose(false);if(home&&page==1){list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(d=>d.id==selectedDevice);DeviceNext();}Check(live&&SDL_GetJoystickID(pad)==selectedDevice,"pinned test source");};
 reopenTest();Check(live,"original");

 editing=true;Go(20);Shot("Extra");Next(new Binding{k="-"});Check(mode==2,"extra");
 en=true;Review();Shot("EnglishReview");en=false;
 Check(SDL_AddGamepadMapping(Encoding.UTF8.GetBytes(Mapping()+"\0"))>=0,"export");var old=Mapping();Home();Library();Shot("Library");var unreadable=Path.Combine(folder,"broken.pad");File.WriteAllText(unreadable,"Invalid");Library();Check(status.Text.Length>0,"invalid warning");Shot("Unreadable");File.Move(unreadable,unreadable+".sample");Library();int originalCount=files.Count;var path0=ActiveFile();var alias=StoreAs(path0,"A second setup",true);Library();SelectFile(alias);Check(files.Count==originalCount+1,"duplicate");
 projects.SetSelected(files.IndexOf(path0),true);Check(projects.SelectedIndices.Count==2&&!((Button)AcceptButton).Enabled,"batch selection");Shot("Batch");SelectFile(alias);Check(((Button)AcceptButton).Enabled,"single selection");StoreAs(alias,"Blue",false);Library();SelectFile(alias);Check(projects.SelectedItem.ToString()=="Blue","rename");var trashed=ArchiveFile(alias);Library();Check(files.Count==originalCount,"archive");Deleted();Shot("Deleted");var restored=Restore(trashed);Library();Check(files.Count==originalCount+1,"restore");ArchiveFile(restored);Library();SelectFile(path0);Choose(true);Check(!live&&mode==2,"offline");Home();Library();reopenTest();Check(Mapping()==old&&live,"reload");Home();Devices(null);list.SelectedIndex=list.Items.Cast<Device>().ToList().FindIndex(d=>d.id==id);DeviceNext();title.Text="Atölye testi";Begin();Check(!live&&status.Text.Length>0,"duplicate name");Home();Library();reopenTest();editing=true;Go(0);Next(map[0]);Check(mode==2,"edit");Go(0);Next(new Binding{k="?"});Next(new Binding{k="-"});Check(map[0].k=="?"&&map[1].k=="-","skip");SDL_DetachVirtualJoystick(id);Poll();Check(!live&&mode==2,"detach");
var retry=Controls.OfType<Button>().FirstOrDefault(x=>x.Text=="Yeniden bağla");
Check(retry!=null,"reconnect missing");Shot("Disconnect");var before=File.ReadAllBytes(file);retry.PerformClick();Check(!live,"missing stays offline");
uint next=SDL_AttachVirtualJoystick(desc);Check(next!=0&&next!=id,"new instance");
uint second=SDL_AttachVirtualJoystick(desc);retry.PerformClick();Check(!live,"ambiguous");SDL_DetachVirtualJoystick(second);
string expected=lostShape;lostShape="0/0/0";retry.PerformClick();Check(!live,"shape mismatch");lostShape=expected;retry.PerformClick();Check(live&&mode==1&&step==2,"resume at correct step");Check(File.ReadAllBytes(file).SequenceEqual(before),"no project writes");Check(xbox==null,"no output auto restart");
SDL_DetachVirtualJoystick(next);Poll();Check(!live,"second disconnect");Home();Library();Choose(false);Check(page==3&&status.Text.Length>0,"missing device");Choose(true);Check(map[0].k=="?"&&map[1].k=="-","offline saved");Home();Catalog();Shot("Catalog");en=true;Home();Shot("EnglishHome");Close();}
 [STAThread]static int Main(string[] args){UsePhysicalPixels();Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);Application.EnableVisualStyles();SDL_SetHint("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS","1");if(SDL_Init(0x2000)==0)return 1;try{using(var w=new Studio()){if(Core.bg_version()!=1)return 4;if(args.Contains("--background"))return w.Background(args.Contains("--simulate"));w.busTest=args.Contains("--verify-bus");if(args.Contains("--test"))w.Test();else if(args.Contains("--probe"))w.Probe();else{if(args.Length==2&&args[0]=="--mixed")w.Shown+=(o,e)=>w.BeginInvoke((Action)(()=>w.QuickMixed(args[1])));Application.Run(w);}}return 0;}catch(Exception ex){File.WriteAllText("error.log",ex.ToString());return 2;}finally{SDL_Quit();}}
}
