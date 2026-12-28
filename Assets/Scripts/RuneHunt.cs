using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void Warning(V from,V point,float warm,float flight,bool ranged){
  var gold=new V(1,.29f,.073f);
  float alpha=Quiet?.42f:.74f;
  var at=point+Up*.086f;
  float size=ranged?1.56f:.82f;
  for(int i=0;i<3;i++)
   Hoop(at,X,Z,size,i*Tau/3+warm*.62f,1.82f,.027f,gold,alpha,23);
  Hoop(at+Up*.028f,X,Z,size*.84f,0,warm*Tau,.022f,new V(1,.78f,.43f),alpha,41);
  if(!ranged)return;
  var hit=point+Up*.56f;
  Glow(from,.41f*warm,gold,alpha);
  if(flight<=0)return;
  for(int j=0;j<8;j++){
   float u=Max(0,flight-j*.018f);
   Glow(V.Lerp(from,hit,u),.22f-.019f*j,gold,alpha*(1-j*.119f));
  }
  Glow(V.Lerp(from,hit,flight),.094f,Pearl,alpha);
 }
}
}
