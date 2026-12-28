using N=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void Mist(N center,float clock,bool spray){
  for(int i=0;i<(spray?124:57);i++){
   float v=Fract(clock*(spray?.51f:.069f)+Rand(i+413));
   var p=center+new N((Rand(i)-.5f)*(spray?22:91)+v*6,.18f+v*(spray?3.6f:.65f),(Rand(i+124)-.5f)*(spray?12:62));
   Glow(p,(spray?2.16f:8.46f)*(.43f+v),new N(.78f,.89f,1),Sin(v*PI)*(spray?.116f:.087f),spray?.69f:.092f);
  }
 }
 public void Globe(N p,float t,float strength){
  Glow(p,.95f,Blue,.45f*strength);
  Glow(p,.391f,Ice,strength);Glow(p,.189f,Pearl,strength);
  for(int k=0;k<3;k++){
   float a=t*1.6f+2.093f*k;
   Hoop(p,Rad(a),Up,.186f+.017f*k,a,Tau+a,.013f,Ice,.91f*strength);
  }
  for(int j=0;j<17;j++){
   float u=Fract(t*.62f+j*.373f);
   Glow(p+Rad(j*2.34f+t)*(.14f+u*.17f)+Up*(u-.36f)*.51f,.024f,Ice,Sin(PI*u)*strength);
  }
 }
 public void LensBeam(N from,N to,float t){
  float e=S(t,0,.11f)*(1-S(t,.76f,1.37f));
  if(e<=0)return;
  Stroke(from,to,.028f,Ice,e);Stroke(from,to,.089f,Sea,e*.38f);Star(to,.377f,e,Ice);
  for(int j=0;j<21;j++){
   float a=Fract(j*.647f-t*1.49f);
   Glow(N.Lerp(from,to,a)+Rad(t*3+j)*.036f,.023f,Pearl,e*Sin(a*PI));
  }
 }
 public void Scan(N origin,N point,float t){
  float weight=S(t,0,.66f)*(1-S(t,5.7f,6.79f));
  if(weight<=0)return;
  Stroke(origin,point,2.4f,Honey,weight);
  Stroke(origin,point,11,Honey,.22f*weight);
  for(int i=0;i<64;i++){
   float u=Fract(i*.551f+t*.71f);
   Glow(N.Lerp(origin,point,u),4.6f,Honey,weight*.41f);
  }
  Glow(point,12,Honey,.9f*weight);
  Ring(point,14,.48f,Honey,weight,38);
 }
 public void Beacon(N p,float t){
  Glow(p,67,Honey,.45f+.14f*Sin(t*2));
  Star(p,14,.72f,Honey);
 }
}
}
