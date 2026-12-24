using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
using System.IO;
using System.Collections.Generic;

partial class Studio {
    static readonly string[] legends={"A","B","X","Y","↑","→","↓","←","LB","RB","LT","RT","‹","›","L","R"};
    static readonly int[] altX={186,204,168,186,89,101,89,77,52,182,52,182,101,133,49,143};
    static readonly int[] altY={71,53,53,35,83,95,107,95,21,21,8,8,54,54,54,96};
    static Point IconPoint(int i,bool second){
        if(second)return new Point(altX[i],altY[i]);
        return new Point((int)Math.Round((xs[i]-60)*.4875),i==10||i==11?-3:(int)Math.Round((ys[i]-154)*.4875));
    }
    static void Disk(Graphics g,Color top,Color bottom,int x,int y,int radius){
        var r=new Rectangle(x-radius,y-radius,2*radius,2*radius);
        using(var b=new LinearGradientBrush(r,top,bottom,90f))g.FillEllipse(b,r);
    }
    static void Shell(Graphics g){
        using(var shape=new GraphicsPath()){
            shape.AddBezier(16,66,23,24,38,16,65,19);
            shape.AddBezier(65,19,96,25,138,25,169,19);
            shape.AddBezier(169,19,196,16,211,24,218,66);
            shape.AddBezier(218,66,240,152,218,170,190,133);
            shape.AddBezier(190,133,183,124,177,112,164,112);
            shape.AddLine(164,112,70,112);
            shape.AddBezier(70,112,57,112,51,124,44,133);
            shape.AddBezier(44,133,16,170,-6,152,16,66);
            shape.CloseFigure();
            using(var p=new Pen(Color.FromArgb(35,27,43,68),6))g.DrawPath(p,shape);
            using(var b=new LinearGradientBrush(new Rectangle(0,17,234,142),Color.FromArgb(99,116,137),Color.FromArgb(14,21,35),90f)){
                b.InterpolationColors=new ColorBlend{Positions=new float[]{0,.18f,.65f,1},Colors=new[]{Color.FromArgb(112,124,147),Color.FromArgb(56,67,84),Color.FromArgb(34,42,59),Color.FromArgb(16,23,35)}};
                g.FillPath(b,shape);
            }
            using(var p=new Pen(Color.FromArgb(22,31,46),2))g.DrawPath(p,shape);
            using(var p=new Pen(Color.FromArgb(95,149,177,205),1)){
                g.DrawBezier(p,18,67,25,24,38,18,64,21);
                g.DrawBezier(p,216,67,209,24,196,18,170,21);
            }
        }
        Disk(g,Color.FromArgb(19,25,37),Color.SlateGray,89,95,24);
        Round(g,ink,82,76,14,38,4);Round(g,ink,70,88,38,14,4);
        for(int i=14;i<=15;i++){
            int x=altX[i],y=altY[i];
            Disk(g,Color.Black,Color.SlateGray,x,y,24);
            Disk(g,Color.FromArgb(16,24,41),Color.Black,x,y,21);
            Disk(g,Color.SlateGray,Color.FromArgb(21,28,44),x,y,16);
            Disk(g,Color.FromArgb(21,31,44),Color.FromArgb(58,70,90),x,y,13);
        }
        Round(g,Color.FromArgb(116,230,228),109,32,16,3,1);
    }
    void PaintController(Graphics g,int left,bool second,XState value,bool connected){
        var saved=g.Save();
        try{
            g.TranslateTransform(left+95,199);
            if(second)Shell(g);else g.DrawImage(controllerArt,0,0,234,156);
            using(var f=new Font("Segoe UI",10,FontStyle.Bold,GraphicsUnit.Pixel))
            using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
                for(int i=0;i<16;i++){
                    var pt=IconPoint(i,second);int x=pt.X,y=pt.Y;
                    bool on=connected&&((value.bits&masks[i])!=0||i==10&&value.lt>45||i==11&&value.rt>45);
                    if(i>=14){
                        if(on)using(var p=new Pen(Color.Gold,3))g.DrawEllipse(p,x-16,y-16,32,32);
                        if(connected){
                            float dx=(i==14?value.lx:value.rx)/32768f,dy=-(i==14?value.ly:value.ry)/32768f;
                            float scale=11/(float)Math.Max(1,Math.Sqrt(dx*dx+dy*dy));
                            g.FillEllipse(Brushes.Cyan,x-3+scale*dx,y-3+scale*dy,6,6);
                        }
                        continue;
                    }
                    if(i>=8&&i<=11)Round(g,on?Color.Gold:Color.FromArgb(28,42,64),x-15,y-6,30,12,5);
                    else if(on)g.FillEllipse(Brushes.Gold,x-8,y-8,16,16);
                    else if(second&&(i<4||i>=12))Disk(g,Color.FromArgb(35,43,58),Color.Black,x,y,i<4?10:7);
                    g.DrawString(legends[i],f,on?Brushes.Black:Brushes.White,new RectangleF(x-15,y-9,30,18),format);
                }
            }
        }finally{g.Restore(saved);}
    }

    static int HitInput(int x,int y){
        for(int j=0;j<16;j++){
            int dx=x-xs[j],dy=y-ys[j]-(j==10||j==11?16:0);
            if(j>=8&&j<=11){if(Math.Abs(dx)<=30&&Math.Abs(dy)<=12)return j;continue;}
            int r=j>=14?30:j>=12?11:j<4?19:13;
            if(dx*dx+dy*dy<=r*r)return j;
        }
        return -1;
    }
    protected override void OnMouseClick(MouseEventArgs e){
        base.OnMouseClick(e);
        if(home||session||mode!=2||stage!=0||mappingList==null||mappingList.IsDisposed||e.Button!=MouseButtons.Left)return;
        int index=HitInput(e.X-ox,e.Y-oy);
        if(index>=0&&index<mappingList.Items.Count){mappingList.SelectedIndex=index;mappingList.Focus();}
    }
    const int MaxIssues=30;
    readonly List<string> issues=new List<string>();
    string lastIssue="";
    void Issue(string detail){
        if(string.IsNullOrWhiteSpace(detail)||detail==lastIssue)return;
        lastIssue=detail;issues.Insert(0,DateTime.Now.ToString("HH:mm:ss")+"    "+detail);
        if(issues.Count>MaxIssues)issues.RemoveAt(MaxIssues);
    }
    void Problems(){
        Clear();page=13;back=Home;
        Btn(T("‹   Geri","‹   Back"),38,31,146,Home);
        L(T("Hatalar ve tanılama","Issues and diagnostics"),100,96,710,48,28,ink,true);
        L(T("Bu oturum","This session"),101,163,770,32,17,blue,true);
        var box=new TextBox{Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=Theme.SurfaceCard,ForeColor=Theme.TextPrimary,BorderStyle=BorderStyle.None,Font=Theme.CreateMonoFont(10.5f),Bounds=new Rectangle(103,206,770,132),AccessibleName=T("Hata kayıtları","Issue log")};
        box.Text=issues.Count==0?T("Bu oturumda kaydedilen hata yok.","No issues recorded in this session."):string.Join("\r\n",issues);
        Controls.Add(box);
        L(T("Sık karşılaşılan sorunlar","Troubleshooting"),101,358,770,32,17,blue,true);
        L(T("Çift giriş   ·   USB + Xbox ekranında Girişleri sına’yı çalıştır.","Double input   ·   Run Test inputs on the USB + Xbox screen."),102,402,770,36,16,ink);
        L(T("Eksik yönler   ·   Sonuç ekranında yönü seçip ayrı bir sinyal öğret.","Missing directions   ·   Select the direction in Summary and remap it."),102,442,770,36,16,ink);
        L(T("Kol görünmüyor   ·   Bağlantıyı kontrol et ve cihaz listesini yenile.","Missing controller   ·   Check the cable and refresh the device list."),102,482,770,36,16,ink);
        Btn(T("Kaydı kaydet","Save log"),627,544,246,()=>{
            using(var d=new SaveFileDialog{Filter="TXT|*.txt",FileName="BlueGamepad-log.txt"})
            if(d.ShowDialog(this)==DialogResult.OK)try{File.WriteAllText(d.FileName,box.Text,System.Text.Encoding.UTF8);}catch(Exception){MessageBox.Show(T("Dosya yazılamadı.","Could not save log."));}
        },true).Enabled=issues.Count>0;
        Invalidate();
    }
    static void PaintSafely(Graphics g,Action action,Studio owner,string area){
        var state=g.Save();
        try{action();}
        catch(Exception ex){
            if(owner!=null)owner.Issue(area+" · "+ex.GetType().Name+" · "+(ex.TargetSite==null?"":ex.TargetSite.Name));
            g.ResetTransform();g.Clear(paper);
            g.DrawString(T("Görünüm yenilenemedi","Could not redraw"),SystemFonts.MessageBoxFont,Brushes.DarkSlateBlue,4,4);
        }finally{g.Restore(state);}
    }
}
