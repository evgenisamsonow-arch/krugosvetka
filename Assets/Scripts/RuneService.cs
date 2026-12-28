using N=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void Frayed(N p,float t){
  float cycle=Fract(t*.796f);
  float strength=Quiet?.2f:1;
  Glow(p,.23f,Ice,.57f*strength);
  if(cycle>.24f)return;
  for(int i=0;i<9;i++){
   float u=Fract(cycle*4+Rand(i)*.32f);
   var axis=Rad(Rand(87+i)*Tau);
   var a=p+axis*.35f*u+Up*(.67f*u-1.04f*u*u);
   Stroke(a,a+axis*.066f+Up*(.083f-u*.14f),.011f,Honey,(1-u)*strength);
  }
  float flicker=(.61f+.34f*Sin(t*83))*strength;
  var mid=p+new N(-.12f,.09f*Sin(106*t),.17f);
  Stroke(p,mid,.013f,Pearl,flicker);
  Stroke(mid,p+new N(.094f,-.219f,.36f),.01f,Ice,flicker);
  Glow(p,.86f,Ice,flicker*.76f);
 }
}
}
