using N=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void Ash(N center,float t){
  for(int i=0;i<(Quiet?22:49);i++){
   float u=Fract(t*(.103f+Rand(13+i)*.081f)+Rand(100+i));
   float a=t*.59f+i*2.49f;
   var p=center+new N(23*(Rand(i+923)-.5f)+u*4+Sin(a),5.7f*(1-u)+.27f*Cos(a),21*(Rand(i+423)-.5f)+.64f*Sin(a));
   Glow(p,.022f+.029f*Rand(i+73),i%13==0?Honey:new N(.79f,.75f,.72f),.55f*Sin(u*PI),.64f);
  }
 }
 public void Rift(N p,float t,int era,float rise){
  var color=era==0?Honey:era==1?new N(.57f,.99f,.47f):era==2?new N(.73f,.41f,1):era==3?new N(1,.56f,.19f):Ice;
  p+=Up*1.81f;
  float a=t*(Quiet?.31f:1.17f);
  for(int j=0;j<4;j++){
   float b=j*1.57f+a;
   Hoop(p,Rad(.06f*Sin(b)),Up,1.71f+.15f*Sin(a+j),b,4.6f,.024f,color,.92f,44);
   Hoop(p,Rad(0),Up,1.61f,b,1.47f,.144f,color,.31f,22);
  }
  for(int i=0;i<72;i++){
   float u=Fract(i*.6391f+t*.41f),b=a+9*u+i*3.23f;
   var d=(Rad(0)*Sin(b)+Up*Cos(b))*(1.73f-u*u*1.68f);
   Glow(p+d+Rad(PI*.5f)*(.31f*Sin(b*3)),.083f,color,Sin(u*PI));
  }
  Glow(p,3.7f,color,.23f+rise*.51f);
  Hoop(p-Up*1.73f,Rad(0),Rad(PI*.5f),2.25f,a,Tau,.028f,color,.66f);
 }
 public void Pyre(N p,float t){
  for(int i=0;i<30;i++){
   float o=Fract(t*.84f+i*.713f);var q=Rad(i*1.31f)*(.67f-o*.54f);
   Glow(p+q+Up*o*2.48f,.65f*(1-o)+.14f,i%3==0?Honey:new N(1,.21f,.04f),.92f*(1-o),1.91f);
  }
 }
}
}
