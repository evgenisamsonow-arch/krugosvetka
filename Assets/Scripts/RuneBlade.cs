using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void EdgeRibbon(V a,V b,V c,V d,float start,float end,bool infused){
  V tint=infused?Honey:new V(.76f,.84f,.9f);
  float gain=Quiet?.075f:.21f;
  float p=gain*Clip(start),q=gain*Clip(end);
  Mark(new InkVertex(a,tint,0,0,3),new InkVertex(b,tint,p,0,3),
       new InkVertex(d,tint,q,0,3),new InkVertex(c,tint,0,0,3));
  if((d-b).LengthSquared()>.00003f)Stroke(b,d,.008f,tint,q*1.9f);
 }
 public void SightMark(V center){
  for(int i=-1;i<=1;i+=2){
   V side=center+right*(i*.118f);
   V inset=center+right*(i*.071f);
   Stroke(side,inset+vertical*.059f,.009f,Pearl,.94f);
   Stroke(side,inset-vertical*.059f,.009f,Pearl,.94f);
  }
 }
 public void ContactDust(V p,float age,bool strong,bool fatal){
  if(age<0||age>=.31f)return;
  float gain=(Quiet?.33f:1)*(1-S(age,.017f,.31f));
  var iron=new V(1,.64f,.32f);
  Glow(p,strong?.43f:.28f,Pearl,gain*1.2f*(1-S(age,0,.1f)));
  int n=Quiet?5:fatal?22:strong?16:9;
  for(int i=0;i<n;i++){
   V speed=Jitter(91+i)*(strong?7:5)+Up*1.4f;
   V a=p+age*speed-Up*(5.7f*age*age);
   Stroke(a,a+(speed-Up*11.4f*age)*.021f,.008f,i%3==0?Pearl:iron,gain);
  }
 }
}
}
