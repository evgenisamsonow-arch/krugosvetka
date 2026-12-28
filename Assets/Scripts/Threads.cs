using System;
namespace Eteria {
[Serializable] public sealed class TaskPoint {
 public float x,z;
 public string title,talk,action;
}
[Serializable] public sealed class Errand {
 public string title,zone,prize;
 public TaskPoint[] steps;
}
[Serializable] public sealed class Errands { public Errand[] jobs; }
// Only this log advances side objectives. It has no access to story progression.
[Serializable] public sealed class Threads {
 public int[] progress=new int[9];
 public int selected=-1,jumps,visits;
 public bool sheepSaved;
 public float sheepX,sheepZ;
 public void Check(Errand[] jobs){
  if(progress==null||progress.Length!=jobs.Length)progress=new int[jobs.Length];
  for(int i=0;i<jobs.Length;i++)progress[i]=Math.Min(jobs[i].steps.Length,Math.Max(0,progress[i]));
  if(selected>=jobs.Length||selected< -1)selected=-1;
  jumps=Math.Max(0,Math.Min(9999,jumps));visits&=15;
 }
 public bool Done(Errand[] jobs,int i)=>progress[i]>=jobs[i].steps.Length;
 public bool Ready(Errand[] jobs,int i){
  if(Done(jobs,i))return false;
  if(i!=8)return true;
  if(progress[i]==0)return jumps>=3;
  for(int k=4;k<8;k++)if(!Done(jobs,k))return false;
  return true;
 }
 public bool TurnIn(Errand[] jobs,int i,int index,string entry,int actor=-1){
  if(!Ready(jobs,i)||progress[i]!=index)return false;
  string kind=jobs[i].steps[index].action;
  int required=CharacterRole.Performer(kind);
  if(required>=0&&actor!=required)return false;
  if(kind.StartsWith("pin")&&entry!=kind.Substring(3))return false;
  progress[i]++;selected=i;return true;
 }
 public static float Match(int job,int stage,int step)=>.18f+.64f*((job*7+stage*5+step*11)%17)/16;
 public static float Needle(float time)=>(float)(.5-.5*Math.Cos(time*2.35));
 public static float Width(int misses)=>Math.Min(.51f,.142f+.091f*misses);
 public static bool Tuned(int job,int stage,int step,float value,int errors)=>Math.Abs(Match(job,stage,step)-value)<=Width(errors);
 public void Jump(int era){
  if(era<0||era>3)throw new ArgumentOutOfRangeException();
  if(jumps<9999)jumps++;visits|=1<<era;
 }
}
}
