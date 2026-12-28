using N=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void LightWave(N from,N to,float t){
  if(t<0||t>.74f)return;
  float v=S(t,.03f,.34f),e=1-S(t,.31f,.74f);
  var d=Unit(to-from);var lateral=Unit(N.Cross(Up,d));
  var p=N.Lerp(from,to,v);
  for(int i=0;i<5;i++){
   float span=(.24f+v*1.48f)*(1-i*.093f);Move(p);
   for(int j=0;j<=34;j++){
    float u=j/17f-1;
    var q=p+lateral*(span*u)+Up*(u*u*.38f+i*.035f)-d*(.74f*u*u+i*.13f);
    To(q,.048f*(1-i*.11f),i==0?Pearl:Ice,e*(1-.83f*u*u));
    if((j+i)%4==0)Glow(q,.145f,Blue,e*.62f);
   }
  }
  Glow(p,.68f,Ice,e*.43f);
  Light(p,Ice,e*2.65f,4.2f);
 }
}
}
