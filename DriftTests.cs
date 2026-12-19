using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
partial class Studio{
 void DriftSuite(){
 for(int a=0;a<4;a++)for(int b=0;b<4;b++)if(a!=b)for(int k=16;k<=18;k+=2){
 map=Blank();na=4;map[k]=new Binding{k="a"+a};map[k+1]=new Binding{k="a"+b};StartDrift();
 Verify("reserved axes "+k+" "+a+"/"+b,driftAxis.Distinct().Count()==4&&driftAxis[k-16]==a&&driftAxis[k-15]==b);}
 map=Blank();na=4;frame=new Frame();for(int i=0;i<4;i++)frame["a"+i]=0;
 StartDrift();frame["a0"]=32767;DriftAt(.999);Verify("settle excluded",samples[0].Count==0);
 frame["a0"]=0;frame["a3"]=-4096;for(int i=0;i<100;i++){frame["a0"]=i==80?30000:0;DriftAt(1+i*.05);}DriftAt(6.02);
 Verify("peak preserved",maxDrift[0]>.9);Verify("spike not persistent",Median(samples[0])==0);Verify("constant drift",Median(samples[1])==.125f);Verify("measurement finished",lastDrift.Length>0&&measure==DateTime.MinValue);
 Verify("even median",Median(new List<float>{3,1,4,2})==2.5f);Verify("odd median",Median(new List<float>{7,2,3})==3);
 StartDrift();DriftAt(6.5);Verify("sleep gap",lastDrift==""&&measure==DateTime.MinValue);
 StartDrift();Verify("reset",maxDrift.All(x=>x==0)&&samples.All(x=>x.Count==0));
 map[10]=new Binding{k="a1"};map[11]=new Binding{k="a3"};StartDrift();Verify("two triggers",usable[0]&&!usable[1]&&driftAxis[0]==0&&driftAxis[1]==2);
 
 map=Blank();na=4;StartDrift();for(int j=0;j<80;j++)DriftAt(1+j*.03);DriftAt(6.01);Verify("reject partial window",lastDrift=="");
 en=false;map=Blank();frame=new Frame();ResetEvidence();
 for(int i=0;i<28;i++){
 var key=Stick(i)?"a"+i:"b"+i;map[i]=new Binding{k=key};
 Verify("unseen "+i,Evidence(i).Contains("Test edilmedi"));
 frame[key]=32767;Observe();frame[key]=0;Observe();Verify("held on entry "+i,cycles[i]==0);
 frame[key]=Stick(i)?-30000:32767;for(int j=0;j<10;j++)Observe();
 Verify("held "+i,cycles[i]==0&&Evidence(i).Contains("Bırakma"));
 frame[key]=0;Observe();Observe();Verify("release "+i,cycles[i]==1);
 }
 Verify("extras in report",!Results().Contains("Analog / Mode")&&Results().Contains("Arka 4"));
 en=true;Verify("english report",Results().Contains("Cycled: 27")&&Results().Contains("Range"));
 ResetEvidence();Verify("reset all inputs",cycles.All(n=>n==0)&&seen.All(x=>!x));
 map[2]=new Binding{k="?"};map[3]=new Binding{k="-"};
 Verify("distinguish missing and absent",Evidence(2).Contains("user report")&&Evidence(3)=="Absent");
 en=false;map=Blank();frame=new Frame();
 map[4]=new Binding{k="a0",dir=-1};map[6]=new Binding{k="a0"};map[17]=new Binding{k="a0"};
 foreach(int v in new[]{0,-32000,0,32000,0}){frame["a0"]=v;Observe();}
 foreach(int j in new[]{4,6,17})Verify("shared never verified "+j,cycles[j]==0&&Evidence(j).Contains("Ortak eksen"));
 step=17;Verify("both directions identified",SourceName("a0").Contains("yukarı")&&SourceName("a0").Contains("aşağı"));
 en=true;Verify("shared advice english",Checklist().Contains("Shared axis")&&!Checklist().Contains("ANALOG"));en=false;step=-1;
 Verify("shared action",Checklist().Contains("Ortak eksen")&&!Checklist().Contains("ANALOG / MODE"));
 map[17]=new Binding{k="a1"};ResetEvidence();
 foreach(int v in new[]{0,32000,0}){frame["a0"]=v;Observe();}
 Verify("opposite directions distinct",cycles[4]==0&&cycles[6]==1);
 Verify("independent stick",!Ambiguous(17)&&cycles[17]==0);
 map[3]=new Binding{k="?"};map[7]=new Binding{k="-"};
 Verify("retry user report",Checklist().Contains(labels[3]));
 Verify("exclude absent",!Checklist().Contains(labels[7]));
 en=true;Verify("english checklist",Results().Contains("CHECKLIST")&&Checklist().Contains("remap"));
 en=false;ResetEvidence();map=Blank();frame=new Frame();
 na=4;frame["a0"]=360;frame["a1"]=0;StartDrift();for(int n=0;n<100;n++)DriftAt(1+n*.05);DriftAt(6.05);
 Verify("missing right preserves left",usable[0]&&!usable[1]&&lastDrift.Contains("Sağ ölçülemedi")&&Math.Abs(Median(samples[0])-.011)<.0001);
 frame["a2"]=0;frame["a3"]=0;StartDrift();for(int n=0;n<100;n++)DriftAt(1+n*.05);DriftAt(6.05);
 Verify("right zero differs from missing",usable[1]&&Median(samples[1])==0&&!lastDrift.Contains("ölçülemedi"));
 for(int i=0;i<4;i++)map[16+i]=new Binding{k="a"+i,dir=i%2==0?1:-1};
 Verify("stable mapped axis",StablePair(0));
 map[5]=new Binding{k="a0"};Verify("no shared correction",!StablePair(0));map[5]=new Binding();
 rawX[0][0]=1400;Verify("unstable center rejected",!StablePair(0));rawX[0][0]=360;
 for(int k=0;k<4;k++){int j=k+16;string key=map[j].k;adjusted[k]=new Binding{k=key,zero=360,dir=map[j].dir};
 foreach(int x in new[]{-32768,360,32767}){frame[key]=x;Verify("corrected endpoints "+j+" "+x,Output(j)==Math.Sign(x-360)*map[j].dir&&frame[key]==x);}}
 StartDrift();Verify("new run clears center",!Adjusted());
 ResetPair();lastDrift="";frame["a1"]=frame["a2"]=frame["a3"]=0;
 Action<int> run=x=>{StartDrift();frame["a0"]=x;for(int q=0;q<100;q++)DriftAt(1+q*.05);DriftAt(6.1);};
 run(360);Verify("first blocked",!readyCenter.Any(x=>x));run(360);Verify("no movement blocked",!readyCenter.Any(x=>x));
 frame["a0"]=18000;TrackReturn();run(524);Verify("boundary accepted",readyCenter[0]&&!readyCenter[1]);
 frame["a0"]=18000;frame["a3"]=-21000;TrackReturn();frame["a3"]=0;run(689);Verify("independent rejection",!readyCenter[0]&&readyCenter[1]);
 frame["a0"]=18000;TrackReturn();run(-689);Verify("opposite offset rejected",!readyCenter[0]);
 ResetEvidence();Verify("no retained approvals",!readyCenter.Any(x=>x)&&!moved.Any(x=>x));
 Home();Directory.CreateDirectory(folder);var batch=new[]{Path.Combine(folder,"first.pad"),Path.Combine(folder,"second.pad")};
 foreach(var f in batch)File.WriteAllText(f,"temporary");
 Verify("move two to trash",ArchiveBatch(batch)==0&&batch.All(f=>!File.Exists(f)));
 foreach(var f in Directory.GetFiles(trash,"*.pad"))if(batch.Any(b=>f.EndsWith("_"+Path.GetFileName(b))))Purge(new FileInfo(f));
 
 }
}

