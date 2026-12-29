using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Windows.Forms;
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyInformationalVersion("1.0.0")]
class Reader {
 class Trial:Form{
 readonly uint slot;readonly bool en,auto;
 Timer timer=new Timer{Interval=16};int pos,age;bool lastRight,lastLeft,lastA,won,connected;
 public Trial(uint id,bool english,bool check){
 slot=id;en=english;auto=check;Text="Blue Gamepad  /  XInput";ClientSize=new Size(560,290);AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterScreen;MaximizeBox=false;FormBorderStyle=FormBorderStyle.FixedDialog;DoubleBuffered=true;BackColor=Color.FromArgb(241,246,255);
 if(auto){Opacity=0;ShowInTaskbar=false;}
 KeyDown+=(o,e)=>{if(e.KeyCode==Keys.Escape)Close();};FormClosed+=(o,e)=>timer.Dispose();
 timer.Tick+=(o,e)=>{State r;bool ok=XInputGetState(slot,out r)==0;
 if(!ok){connected=false;Invalidate();timer.Stop();if(auto)Close();return;}
 connected=true;
 if(age++==0&&auto){Console.WriteLine("READY");Console.Out.Flush();}
 bool right=(r.buttons&8)!=0||r.x>16000,left=(r.buttons&4)!=0||r.x< -16000,a=(r.buttons&4096)!=0;
 if(!won){if(right&&!lastRight&&pos<2)pos++;if(left&&!lastLeft&&pos>0)pos--;if(a&&!lastA&&pos==2)won=true;}
 else if(a&&!lastA&&!auto){pos=0;won=false;}
 lastRight=right;lastLeft=left;lastA=a;Invalidate();
 if(auto&&(age>500||won)){if(won){using(var bmp=new Bitmap(ClientSize.Width,ClientSize.Height)){using(var g=Graphics.FromImage(bmp)){g.Clear(BackColor);Draw(g);}bmp.Save("Game.png",System.Drawing.Imaging.ImageFormat.Png);}Environment.ExitCode=0;}Close();}};
 Shown+=(o,e)=>timer.Start();}
 void Draw(Graphics g){
 g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var big=new Font("Segoe UI",18,FontStyle.Bold))using(var small=new Font("Segoe UI",11))using(var blue=new SolidBrush(Color.FromArgb(26,93,211)))using(var dark=new SolidBrush(Color.FromArgb(22,43,78))){
 g.DrawString(!connected?(en?"Disconnected":"Bağlantı kesildi"):won?(en?"Target reached":"Hedefe ulaştın"):en?"Reach the ring":"Halkaya ulaş",big,dark,30,24);
 g.DrawString(won?(en?"A to play again   /   Esc to close":"A ile tekrar oyna   /   Esc ile kapat"):en?"Move right twice with D-pad or stick. Press A.":"Yön tuşu veya çubukla iki kez sağa git. A’ya bas.",small,dark,32,77);
 using(var line=new Pen(Color.FromArgb(189,207,237),6))g.DrawLine(line,98,171,462,171);
 for(int i=0;i<3;i++)g.FillEllipse(Brushes.White,68+182*i,141,60,60);
 using(var ring=new Pen(Color.SeaGreen,5))g.DrawEllipse(ring,432,141,60,60);
 g.FillEllipse(blue,77+pos*182,150,42,42);
 g.DrawString("XInput   /   "+(en?"Player ":"Oyuncu ")+(slot+1),small,dark,32,235);}}
 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);Draw(e.Graphics);}
 }

 [StructLayout(LayoutKind.Sequential)]struct State{public uint packet;public ushort buttons;public byte lt,rt;public short x,y,u,v;}
 [DllImport("xinput1_4.dll")][DefaultDllImportSearchPaths(DllImportSearchPath.System32)]static extern uint XInputGetState(uint index,out State s);
 [STAThread]static int Main(string[] a){uint slot;if(a.Length<2||!uint.TryParse(a[0],out slot)||slot>3)return 2;State s;
 if(a[1]=="play"||a[1]=="trial"){Application.EnableVisualStyles();Environment.ExitCode=a[1]=="trial"?3:0;Application.Run(new Trial(slot,a.Length>2&&a[2]=="en",a[1]=="trial"));return Environment.ExitCode;}
 for(int i=0;i<60;i++){uint err=XInputGetState(slot,out s);
 string value=err==1167?"absent":err!=0?"error":string.Join(",",s.buttons,s.lt,s.rt,s.x,s.y,s.u,s.v);
 if(value==a[1])return 0;
 if(i==59)Console.Error.WriteLine(value+" != "+a[1]);System.Threading.Thread.Sleep(20);}
 return 1;}
}
