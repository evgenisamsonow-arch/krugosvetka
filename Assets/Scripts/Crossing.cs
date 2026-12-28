using System;
namespace Eteria {
// Coordinates in metres in the northern profile. The track's zero is the boarding gate.
public static class Crossing {
 public const float Axis=6.5f,Platform=7200,Stop=640,End=1300;
 public static float X(int at){
  switch(at){case 7080:case 7199:return 2.4f;case 7849:case 7840:return 2.78f;default:return 0;}
 }
 public static float Height(float x,float s){
  if(s>=6000&&s<7060&&Math.Abs(x)<=3.09f)return 0;
  if(s>=7060&&s<=7221&&x>=-18.35f&&x<=3.09f)return 0;
  if(s>=7834&&s<=7854&&x>=-1.35f&&x<=3.64f)return -.09f;
  return float.NaN;
 }
 public static bool Valid(int at,float x,float s){
  if(float.IsNaN(x)||float.IsNaN(s))return false;
  if(at==5084||at==5062)return x*x+(s-5080)*(s-5080)<21.56f*21.56f;
  if(at==5171||at==5174||at==5183){
   float r=x*x+(s-5080)*(s-5080);
   return r>22.35f*22.35f&&(r<97.55f*97.55f||Math.Abs(x)<2.21f&&s>=5176&&s<=5190);
  }
  if(at==7849||at==7840)return s>7833&&!float.IsNaN(Height(x,s));
  return s<=7221&&!float.IsNaN(Height(x,s));
 }
 public static bool Reached(int at,float x,float s){
  if(!Valid(at,x,s))return false;
  if(at==6402||at==6780||at==7066)return s>=at;
  if(at==5183)return s>=at&&Math.Abs(x)<2.17f;
  float dx=x-X(at),dz=s-at;
  float r=at==5174?1.19f:at==7849||at==7840?1.22f:at==7199||at==7080?1.56f:2.32f;
  return dx*dx+dz*dz<=r*r;
 }
 public static void Spawn(int at,out float x,out float s){
  x=0;
  switch(at){
   case 5084:s=5093;break;
   case 5062:s=5084;break;
   case 5171:s=5052;break;
   case 5174:s=5170;break;
   case 5183:s=5174;break;
   case 6402:s=6006;break;
   case 6780:s=6402;break;
   case 7066:s=6780;break;
   case 7080:s=7066;break;
   case 7199:s=7080;x=2.4f;break;
   case 7849:s=7840;x=2.78f;break;
   case 7840:s=7849;x=2.78f;break;
   default:throw new ArgumentOutOfRangeException(nameof(at));
  }
 }
}
public sealed partial class Journey {
 public bool Driving=>Page.action=="Drive";
 public bool CanSave=>Walking||Driving;
 public bool Powered=>Page.line>=114||Page.line==113&&Page.action=="Read"||Page.action=="RefitFx"&&Progress>=.84f;
 public bool Marked=>Page.line>=119||Page.line==118&&(Page.action=="Read"||Page.action=="BranchFx"&&Progress>.45f);
 public bool ArchOpen=>Page.line>121||Page.line==121&&Page.action=="Read";
 public bool StoneCleared=>Page.line>150||Page.line==150&&(Page.action=="Go"||Page.action=="Remount"||Page.action=="RemountFx"||Page.action=="Read");
 public bool HoldBrake=>Page.action=="Brake"||Page.action=="Dock";
 public bool CastKey=>Page.action=="Hatch"||Page.action=="GuideLight"||Page.action=="Mana"||Page.action=="Light"||Page.action=="Lantern"||Page.action=="Inspect";
 public void BeginCrossing(int chapter){Index=First(chapter==9?108:128);Age=0;ResetDrive();}
 public float Rail {get;private set;}
 public float Speed {get;private set;}
 public void ResetDrive(float saved=-1){
  Speed=0;
  float start=Page.line==151?Crossing.Stop:0;
  Rail=Driving&&saved>=start&&saved<Page.at?saved:start;
 }
 public bool Drive(float dt,bool traction,bool brake){
  if(!Driving||!(dt>0))return false;
  float remaining=Page.at-Rail;
  float max=Page.line==145?15:21;
  float limit=Math.Min(max,MathF.Sqrt(41+6*remaining));
  float target=brake?0:traction?limit:Math.Min(6,Speed);
  float dv=(brake?6.8f:3.3f)*dt;
  float next=Speed+Math.Max(-dv,Math.Min(dv,target-Speed));
  Rail=Math.Min(Page.at,Rail+dt*(Speed+next)*.5f);
  Speed=next;
  if(Rail<Page.at)return false;
  Speed=0;return Advance();
 }
}
}
