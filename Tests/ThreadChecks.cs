using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Eteria;
using V=System.Numerics.Vector3;
static class ThreadChecks {
 static void Check(bool ok,string s){if(!ok)throw new Exception(s);}
 public static void Run(){
  var opt=new JsonSerializerOptions{IncludeFields=true};
  var jobs=JsonSerializer.Deserialize<Errands>(File.ReadAllText("Assets/Resources/errands.json"),opt).jobs;
  Check(jobs.Length==9,"jobs");
  string[] keys={"132","312","231","321","213","123","123","132","231"};
  int n=0;
  for(int i=0;i<jobs.Length;i++)for(int j=0;j<jobs[i].steps.Length;j++)for(int u=0;u<3;u++){
   for(int freq=24;freq<=144;freq+=24){
    int hit=0;
    for(int f=0;f<freq*3;f++)if(Threads.Tuned(i,j,u,Threads.Needle((float)f/freq),0))hit++;
    Check(hit>1,"no window");
   }
  }
  Console.WriteLine("Timing windows sampled at 24, 48, 72, 96, 120 and 144 Hz.");
  for(int start=4;start<=7;start++){
   var log=new Threads();log.Check(jobs);
   void Turn(int i){
    int k=log.progress[i];string action=jobs[i].steps[k].action;
    Check(!log.TurnIn(jobs,i,k+1,keys[i]),"skip");
    if(action.StartsWith("pin"))Check(!log.TurnIn(jobs,i,k,"333"),"wrong key");
    int actor=CharacterRole.Performer(action);
    int expected=action=="mana"||action=="spurMana"?2:action=="shrink"||action=="unfold"?1:-1;
    Check(actor==expected,"side quest role");
    if(actor>=0)for(int current=-1;current<3;current++)if(current!=actor)
     Check(!log.TurnIn(jobs,i,k,keys[i],current)&&log.progress[i]==k,"side quest bypass "+action);
    Check(log.TurnIn(jobs,i,k,keys[i],actor),"blocked "+i+"."+k);
    Check(!log.TurnIn(jobs,i,k,keys[i]),"double claim");
    log=JsonSerializer.Deserialize<Threads>(JsonSerializer.Serialize(log,opt),opt);
    log.Check(jobs);
    Check(log.progress[i]==k+1&&log.selected==i,"persistence");n++;
   }
   for(int i=0;i<4;i++)while(!log.Done(jobs,i))Turn(i);
   for(int i=0;i<2;i++){log.Jump(3);Check(!log.Ready(jobs,8),"early warning");}
   log.Jump(1);Turn(8);
   for(int k=0;k<4;k++){
    Check(!log.Ready(jobs,8),"missing artefact");
    int id=4+(start-4+k)%4;
    log.Jump(id-4);
    while(!log.Done(jobs,id))Turn(id);
   }
   Check(log.visits==15&&log.Ready(jobs,8),"four periods");
   while(!log.Done(jobs,8))Turn(8);
   Check(!log.Ready(jobs,8)&&!log.TurnIn(jobs,8,0,"231"),"restore");
  }
  Console.WriteLine($"9 chains, {n/4} stages, {n} persistence checks, 4 era orders, 9 puzzle keys, restricted task actors, no skips, duplicates or early finale.");
  var ink=new RuneInk();int max=0;
  for(int k=0;k<240;k++){
   ink.Begin(new V(0,3,-9),V.UnitX,V.UnitY,k%2==0);
   float t=k*.0625f;
   for(int j=0;j<6;j++)ink.Rift(new V(j*4,0,5),t,j%5,.73f);
   for(int j=0;j<5;j++)ink.Globe(new V(j*3,2,-3),t,1);
   ink.LensBeam(V.Zero,V.One,t%1.4f);ink.Ash(V.One,t);ink.Pyre(V.One,t);
   Check(!ink.Clipped&&ink.Count>0,"ink clipped");max=Math.Max(max,ink.Count);
   for(int j=0;j<ink.Count;j++)Check(float.IsFinite(ink.Vertices[j].Position.LengthSquared()+ink.Vertices[j].Energy),"VFX");
  }
  Console.WriteLine($"240 frames of portal/ash/reactor effects. Peak {max}/{RuneInk.Capacity} vertices.");
  Profile.Load(File.ReadAllBytes("Assets/Resources/profile.bytes"));Profile.Extend(File.ReadAllBytes("Assets/Resources/relay_profile.bytes"));Profile.UseBasin(true);
  for(int branch=0;branch<2;branch++){
   float oldY=Profile.Height(Profile.Center(2845),2845);
   for(int j=2845*10;j<=4099*10;j++){
    float s=j*.1f,x=Profile.Center(s)+branch*Profile.Spur(s);float y=Profile.Height(x,s);
    Check(float.IsFinite(y)&&Math.Abs(y-oldY)<.29f,"height gap "+s);oldY=y;
   }
  }
  Console.WriteLine("Continuous height from case to drone in 0.1 m increments on both paths.");
 }
}
