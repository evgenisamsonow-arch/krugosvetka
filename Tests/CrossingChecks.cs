using System;
using System.Linq;
using Eteria;
using V=System.Numerics.Vector3;
static class CrossingChecks {
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
 public static void Run(TrailBook book){
  var j=new Journey(book);
  j.BeginCrossing(9);Check(j.Page.line==108&&!j.Powered&&j.CellPacked,"chapter IX shortcut");
  j.BeginCrossing(10);Check(j.Page.line==128&&j.Marked&&j.Powered&&!j.CellPacked&&j.ArchOpen&&!j.StoneCleared,"chapter X shortcut");
  Check(book.steps.Single(q=>q.action=="Climb").duration==2*book.steps.Single(q=>q.action=="Rungs").duration,"length of ascent");
  int drives=0,walks=0,peak=0;
  foreach(var beat in book.steps.Where(b=>b.line>=108)){
   int index=Array.IndexOf(book.steps,beat);
   if(beat.action=="Go"){
    Check(j.Restore(index),"cannot restore walk");
    Crossing.Spawn(beat.at,out var x,out var s);
    Check(Crossing.Valid(beat.at,x,s)&&!j.AtTarget(x,s),"spawn "+beat.at);
    Check(!j.AtTarget(1000,beat.at)&&!j.AtTarget(0,float.NaN),"lateral / invalid bypass");
    Check(j.AtTarget(Crossing.X(beat.at),beat.at),"walking target "+beat.at);
    if(beat.at==7849||beat.at==7840)Check(j.StoneCleared==(beat.at==7840),"wrong obstacle on footway");
    if(beat.at==5183)Check(j.ArchOpen,"closed gate");
    if(beat.at>=5062&&beat.at!=5084)Check(j.Powered&&j.Marked&&!j.CellPacked,"power or branch lost");
    walks++;
   }
   if(beat.action!="Drive")continue;
   drives++;
   foreach(int fps in new[]{20,30,60,144}){
    float dt=1f/fps;
    Check(j.Restore(index)&&!j.Tick(300,true)&&!j.Drive(dt,false,false),"drive bypass");
    float start=beat.at==630?0:640;
    Check(j.Rail==start&&j.StoneCleared==(beat.at>630),"wrong drive state");
    for(int k=0;k<fps*8;k++)Check(!j.Drive(dt,true,false),"early transition");
    float previous=j.Speed;
    for(int k=0;k<fps*4;k++)j.Drive(dt,false,true);
    Check(previous>0&&j.Speed==0,"brake");
    float saved=j.Rail;
    var loaded=new Journey(book);
    loaded.Restore(index);loaded.ResetDrive(saved);
    Check(saved==loaded.Rail&&loaded.Speed==0&&loaded.StoneCleared==j.StoneCleared,"rail resume");
    loaded.ResetDrive(float.NaN);Check(loaded.Rail==start,"invalid restore");
    int n=0;
    while(!j.Drive(dt,true,false)){
     Check(++n<fps*100&&j.Rail>=saved&&j.Rail<beat.at&&j.Speed<=21.001f,"drive bounds");
     if(beat.at-j.Rail<1)Check(j.Speed<8,"braking zone");
    }
    Check(j.Rail==beat.at&&j.Index==index+1,"stopped at wrong mark");
   }
  }
  var ink=new RuneInk();
  for(int n=0;n<=100;n++){
   float t=n*.072f,p=n/100f;
   ink.Begin(-V.UnitZ,V.UnitX,V.UnitY,n%2==0);
   ink.Worlds(V.One,t,n<50);ink.LineCross(V.One,1);ink.PulseFloor(V.Zero,p);ink.BranchTrace(V.One,t,p);
   ink.SandGate(V.One,t,p);ink.Readout(V.One,t,1);
   for(int i=0;i<3;i++)ink.Token(V.UnitX*i,.75f,t);
   ink.DashLine(V.Zero,t,1300*p,n>50,n==50);ink.HoverDust(V.Zero,t,20);ink.CampSmoke(V.Zero,t);
   Check(!ink.Clipped&&ink.Count>100,"ink capacity");
   peak=Math.Max(peak,ink.Count);
   foreach(var v in ink.Vertices.AsSpan(0,ink.Count))Check(float.IsFinite(v.Position.LengthSquared()+v.Energy),"ink not finite");
  }
  Check(drives==2&&walks==12,"legs count "+walks);
  Console.WriteLine($"IX/X: {walks} walking segments, {drives} drive segments x 4 frame rates. Resume, brakes, story gates and VFX ({peak}/{RuneInk.Capacity}) passed.");
 }
}
