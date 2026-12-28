using System;
namespace Eteria {
[Serializable] public class TrailBeat {
 public string action,text,speaker;
 public int line,at;
 public float duration;
 public string narration;
}
[Serializable] public class TrailBook {
 public TrailBeat[] steps;
 public string[] manuscript;
}
public sealed partial class Journey {
 public enum Input { Next, Use, Spell, Reach }
 public readonly TrailBook Book;
 public int Index {get; private set;}
 public float Age {get; private set;}
 public TrailBeat Page=>Book.steps[Index];
 public bool Walking=>Page.action=="Go";
 public int Chapter=>Page.line<26?5:Page.line<50?6:Page.line<76?7:Page.line<108?8:Page.line<128?9:10;
 public bool Returning=>Page.line>=105&&Page.line<=107;
 public bool CellPacked=>Returning||Page.line>=108&&Page.line<112||Page.line==112&&Page.action!="Read"||Page.line==104&&Page.action=="Read";
 public bool Released=>Page.line>101||Page.line==101&&Page.action=="Read";
 public bool LeftOpen=>Released||Page.line==101&&(Page.at==5692||Page.action.StartsWith("Starboard"));
 public void BeginEight(){Index=First(76);Age=0;}
 public float Progress=>Page.duration==0?0:Math.Min(1,Age/Page.duration);
 public int First(int line)=>Array.FindIndex(Book.steps,p=>p.line==line);
 public Journey(TrailBook book){Book=book;}
 // Only explicitly suspended walking legs may resume on these dialogue pages.
 public bool RestoreOpenLeg(int index){
  if(index<0||index>=Book.steps.Length)return false;
  var p=Book.steps[index];
  if(p.action=="End"&&p.line==153){Index=index;Age=0;ResetDrive();return true;}
  if(p.action=="End"&&p.line==153){Index=index;Age=0;ResetDrive();return true;}
  if(p.action=="Go")return Restore(index);
  if(p.action!="Read"||(p.line!=60&&p.line!=76&&p.line!=108&&p.line!=110&&p.line!=128))return false;
  Index=index;Age=0;ResetDrive();return true;
 }
 public bool Restore(int index){
  if(index<0||index>=Book.steps.Length||Book.steps[index].action!="Go"&&Book.steps[index].action!="Drive")return false;
  Index=index;Age=0;ResetDrive();return true;
 }
 public void BeginSix(){Index=First(27);Age=0;}
 public void BeginSeven(){Index=First(50);Age=0;}
 public bool ScanReset {get;private set;}
 public bool Unlocked=>Page.line>55||Page.line==55&&Page.action=="Read";
 public bool Circuit=>Page.line>65||(Page.action=="Boot"&&Progress>.58f)||(Page.line==65&&Page.action=="Read");
 public bool ShaftMarked=>Page.line>72||Page.line==72&&(Page.action=="Read"||Page.action=="PlanFx"&&Progress>.67f);
 public bool AtTarget(float x,float s){
  if(Chapter>=9)return Walking&&Crossing.Reached(Page.at,x,s);
  if(Chapter==8)return Walking&&ServiceRoute.Reached(Page.at,Returning,x,s);
  if(!Walking||s<Page.at)return false;
  switch(Page.at){
   case 4099:return Math.Abs(x)<2.15f&&s<=4101.5f;
   case 4957:return Math.Abs(x)<10&&s<=4975;
   case 4988:return Math.Abs(x)<10&&s<=5006;
   case 5054:return Math.Abs(x)<2.5f&&s<=5057.5f;
   case 5069:return Math.Abs(x)<12&&s<=5075;
   case 5076:return Math.Abs(x)<2.35f&&s<=5078.55f;
   case 5093:return Math.Abs(x)<2.26f&&s<=5095.9f;
   default:return true;
  }
 }
 bool Advance(){if(Index>=Book.steps.Length-1)return false;Index++;Age=0;if(Driving)ResetDrive();return true;}
 public bool Tick(float dt,bool moving=false){
  if(Driving||(Page.action=="Rungs"||Page.action=="Climb"||HoldBrake)&&!moving)return false;
  ScanReset=Page.action=="Still"&&moving;
  if(ScanReset){Age=0;return false;}
  Age+=Math.Max(0,dt);return Page.duration>0&&Age>=Page.duration&&Advance();}
 public bool Press(Input input,float north=0,float x=0,int actor=-1){
  int required=CharacterRole.Performer(Page.action);
  if(required>=0&&actor!=required)return false;
  if(Driving||Page.duration>0||Page.action=="End")return false;
  if(Walking)return input==Input.Reach&&AtTarget(x,north)&&Advance();
  if(Page.action=="Read")return input==Input.Next&&Advance();
  if(CastKey)return input==Input.Spell&&Advance();
  return input==Input.Use&&Advance();
 }
}
// The surface sampled by the character shares its vertices and triangle diagonal with the rendered ground.
public static class Profile {
 public const float Origin=3000;
 public const int Length=3100,Stride=44,Last=5240;
 static int limit=Length;
 public static void Extend(byte[] tail){
  if(!Ready||tail.Length!=(Last-Length)*Stride*4)throw new Exception("Invalid relay profile");
  Array.Resize(ref table,(Last+1)*Stride);
  Buffer.BlockCopy(tail,0,table,(Length+1)*Stride*4,tail.Length);
 }
 public static void UseBasin(bool enabled){
  if(enabled&&table.Length!=(Last+1)*Stride)throw new Exception("Missing relay profile");
  limit=enabled?Last:Length;
 }
 static float[] table;
 public static bool Ready=>table!=null;
 public static void Load(byte[] data){
  if(data.Length!=(Length+1)*Stride*4)throw new Exception("Invalid terrain profile");
  limit=Length;table=new float[data.Length/4];Buffer.BlockCopy(data,0,table,0,data.Length);
 }
 static float At(float s,int col){
  s=Math.Max(0,Math.Min(limit,s));int a=Math.Min(limit-1,(int)s),i=a*Stride+col;
  return table[i]+(s-a)*(table[i+Stride]-table[i]);
 }
 public static float Center(float s)=>s>=5400?ServiceRoute.Center(s):At(s,0);
 public static float Width(float s)=>s>=5400?ServiceRoute.Width(s):Math.Max(2.65f,At(s,1));
 public static float Widen(float x,float s){
  if(s<2||s>=3100)return x;
  float w=At(s,1),c=Center(s);
  if(w>=2.65f||w<.001f)return x;
  return x+Math.Clamp((x-c)/w,-1f,1f)*(2.65f-w);
 }
 public static float Spur(float s)=>At(s,2);
 public static float Height(float x,float s){
  if(s>=6000)return Crossing.Height(x,s);
  if(s>=5400&&s<5400.84f&&Math.Abs(x)<=2.15f)return 0;
  if(s>=5400)return ServiceRoute.Valid(x,s)?0:float.NaN;
  if(!Ready||s<0||s>limit)return float.NaN;
  if(s>=5096&&s<=5107&&Math.Abs(x)<1.91f)return float.NaN;
  float w=Width(s),dx=x-Center(s);
  if(Math.Abs(dx)>w-.12f)return float.NaN;
  int z=Math.Min((int)s,limit-1),i=z*Stride;
  if(s>=2340&&s<2790)return table[i+23]+.2f*Math.Max(0,Math.Min(1,(s-z-.84f)/.15f));
  float v=20+dx*20/w,t=s-z;
  int j=Math.Min(39,Math.Max(0,(int)v));int a=i+3+j;
  float lo=table[a],hi=table[a+Stride+1];
  // The diagonal runs from (j+1,z) to (j,z+1).
  float f=(v-j)*w;
  if(f<=table[i+1]*(1-t))return lo+t*(table[a+Stride]-lo)+(f/table[i+1])*(table[a+1]-lo);
  return hi+(1-t)*(table[a+1]-hi)+((w-f)/table[i+Stride+1])*(table[a+Stride]-hi);
 }
 public static float Guide(float s,float side,float next){
  float a=Center(s),b=Spur(s);
  return Center(next)+(Math.Abs(b)>1&&Math.Abs(side-a-b)<Math.Abs(side-a)?Spur(next):0);
 }
}
}
