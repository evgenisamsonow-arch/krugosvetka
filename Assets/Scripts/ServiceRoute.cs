using System;
namespace Eteria {
// Station numbers share the existing north save format. The shaft is the origin of the tunnel.
public static class ServiceRoute {
 public const int Start=5400;
 // Story chainage still starts at 5400. The actual gallery begins directly below the relay grille.
 public const float Mouth=8096,Floor=-15,Delta=Mouth-8400;
 public static bool Underground;
 public static float South(float chainage)=>Mouth+(chainage-Start);
 public static readonly int[] Breaks={63,145,215};
 public static float Center(float s){
  float d=s-Start;
  if(d>=269)return 2.5f;
  if(d<=25||d>=245)return 0;
  return (float)(8*(1-Math.Cos((d-25)*Math.PI/55))*(d<135?1:-1));
 }
 public static float Width(float s){
  float d=s-Start;
  if(d<250)return 2.15f;
  if(d<269)return 6.03f;
  if(d<271)return 2.08f;
  if(d<282)return 3.35f;
  return MathF.Sqrt(Math.Max(0,9.36f*9.36f-(d-291)*(d-291)));
 }
 public static bool Valid(float x,float s){
  float d=s-Start;
  if(!(d>=.84f&&d<300.36f&&Math.Abs(x-Center(s))<=Width(s)))return false;
  if(d>268.46f&&d<269&&Math.Abs(x-2.5f)>2.08f)return false;
  if(d>266.24f&&d<268.6f&&x> -3.47f&&x< -1.57f)return false;
  if(d>265.62f&&d<266.88f&&x> -1.8f&&x< -.51f)return false;
  if(d>281&&((x-2.5f)*(x-2.5f)+(d-291)*(d-291)<2.13f*2.13f))return false;
  return true;
 }
 public static float GoalX(int at,bool back){
  switch(at){
   case 5664:return back?.18f:-2.46f;
   case 5668:case 5684:return 2.5f;
   case 5691:return .09f;
   case 5692:return 4.91f;
   default:return Center(at);
  }
 }
 public static int GoalS(int at)=>at==5692?5691:at;
 public static bool Reached(int at,bool back,float x,float s){
  if(!Valid(x,s))return false;
  if(at==5404)return s<=5404;
  if(at==5648||at==5413)return Math.Abs(s-at)<1.68f;
  float dx=x-GoalX(at,back),dz=s-GoalS(at);
  float r=at>=5691?.88f:at==5668?1.08f:1.61f;
  return dx*dx+dz*dz<=r*r;
 }
 public static bool Wire(float x,float s){
  if(x<Center(s)+.42f)return false;
  foreach(var d in Breaks)if(Math.Abs(s-Start-d)<1.27f)return true;
  return false;
 }
 public static void Fallback(int at,bool back,out float x,out float s){
  switch(at){
   case 5404:s=5663;x=0;return;
   case 5648:s=5413;break;
   case 5664:s=back?5687:5648;break;
   case 5668:s=5663;break;
   case 5684:s=5672;break;
   case 5691:s=5684;break;
   case 5692:s=5691;x=.09f;return;
   default:s=5402;break;
  }
  x=Center(s);
 }
}
}
