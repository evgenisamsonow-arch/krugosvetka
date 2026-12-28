using System;
using Eteria;
using System.Numerics;
static class MasteryChecks {
 public static void Run(){
  void Check(bool b){if(!b)throw new Exception("Mastery");}
  var m=new Mastery();
  Check(Mastery.Stage(1,0,0,0)==0&&Mastery.Stage(2,3,0,0)==1&&Mastery.Stage(2,3,1,0)==2&&Mastery.Stage(3,3,0,3)==3);
  for(int i=4;i<=10;i++)Check(Mastery.Stage(i,3,0,0)==Math.Min(i-1,6));
  for(int mask=0;mask<512;mask++){
   m.excluded=mask;
   Check(m.Rank(0,mask,false)==0&&m.Rank(0,mask,true)==6);
   Check(m.Rank(0,mask|1,false)==1-(mask&1));
  }
  m.excluded=0;
  Check(m.Rank(4,1,false)==5&&m.Rank(4,1,false)==5&&m.Rank(4,3,false)==6);
  var ink=new RuneInk();
  for(int i=0;i<6;i++){
   int actor=i%3;var kit=new Spells();
   if(!Mastery.Enabled(i)){Check(actor==1&&!m.Ready(i,actor,6)&&!m.Use(i,actor,6,kit)&&m.left[i]==0&&kit.Mana==100);continue;}
   Check(!m.Use(i,actor,i,kit)&&!m.Use(i,(actor+1)%3,6,kit)&&kit.Mana==100);
   Check(m.Use(i,actor,i+1,kit)&&!m.Use(i,actor,6,kit));
   Check(kit.Heat==0&&kit.Gold==0&&kit.Mana==(i==2?78:i==5?74:100));
   
   if(i==5)Check(m.Reflect()&&!m.Reflect());
   m.Tick(Mastery.Recharge[i]-.1f);Check(!m.Ready(i,actor,6));m.Tick(.2f);Check(m.Ready(i,actor,6));
   for(int k=0;k<40;k++){
    ink.Begin(new Vector3(0,3,-5),Vector3.UnitX,Vector3.UnitY,k%2==0);
    ink.Technique(i,Vector3.Zero,Vector3.UnitZ*4,k/40f);
    Check(!ink.Clipped&&ink.Count>0);
    for(int j=0;j<ink.Count;j++)Check(float.IsFinite(ink.Vertices[j].Position.LengthSquared()));
   }
  }
  Check(!Mastery.Reach(0,4.1f,0,0,true)&&Mastery.Reach(0,4,-1,0,true)&&!Mastery.Reach(2,4,0,0,false));
  Check(!Mastery.Reach(3,1,-1,0,true)&&Mastery.Reach(3,5,5,1,true)&&!Mastery.Reach(3,5,5,2,true));
  Check(!RuneCast.InRange(5.01f,true)&&!RuneCast.InRange(4,false)&&RuneCast.InRange(5,true));
  var caster=new Spells();
  Check(!m.Use(6,2,3,caster)&&!m.Use(6,0,6,caster)&&m.Use(6,2,4,caster)&&caster.Mana==60&&!m.Use(6,2,6,caster));
  int peak=0;
  foreach(int fps in new[]{20,30,60,90,144}){
   var cast=new RuneCast();cast.Begin();int pulses=0;
   while(cast.Active){
    if(cast.Step(1f/fps)){Check(cast.Time>=RuneCast.Burst&&cast.Time<RuneCast.Burst+3.01f/fps);pulses++;}
    ink.Begin(new Vector3(0,3,-5),Vector3.UnitX,Vector3.UnitY,false);
    ink.Ritual(Vector3.Zero,Vector3.UnitY,cast.Time);
    for(int k=0;k<6;k++){
     ink.StormArc(new Vector3(k-3,1,2),cast.Time,k);
     ink.Warning(Vector3.UnitY,new Vector3(k,0,2),.7f,.4f,true);
    }
    ink.Technique(5,Vector3.Zero,Vector3.One,.25f);
    if(ink.Clipped)throw new Exception("Vortex capacity "+ink.Count+" at "+cast.Time);
    peak=Math.Max(peak,ink.Count);
   }
   Check(pulses==1);
   cast.Begin();cast.Step(.7f);cast.Stop();Check(!cast.Step(2));
  }
  Console.WriteLine("PASS: rune vortex at 20-144 FPS, range, interruption, mana and 1 burst. Peak "+peak);
  Console.WriteLine("PASS mastery: canon roles, five allowed techniques incl. vortex, Hura legacy Z/Y disabled, 512 quest masks");
 }
}