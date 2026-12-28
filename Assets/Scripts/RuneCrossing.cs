using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void LineCross(V p,float power){
  Stroke(p-X*.143f,p+X*.143f,.019f,Honey,power);
  Stroke(p-Up*.143f,p+Up*.143f,.019f,Honey,power);
  Glow(p,.52f,Honey,.38f*power);
 }
 public void PulseFloor(V p,float f){
  float k=Sin(f*PI);
  for(int j=0;j<3;j++){
   float r=1.35f+(18+j*.66f)*f;
   Hoop(p+Up*.05f,X,Z,r,0,Tau,.065f+.04f*j,Honey,k*(1-.26f*j),96);
  }
  for(int j=0;j<94;j++){
   var n=Rad(j*2.38f);
   Glow(p+n*(1.8f+f*(11+Rand(j)*8))+Up*(.08f+.53f*Rand(79+j)*k),.093f,Honey,k);
  }
  Light(p+Up*1.08f,Honey,4.87f*k,11);
 }
 public void BranchTrace(V p,float t,float f){
  float u=Envelope(f,.04f,.26f,.73f,.99f);
  for(int i=0;i<4;i++){
   var a=p+X*i*.228f+Up*i*.092f;
   var b=a+X*.228f+Up*.092f;
   Stroke(a,b,.013f,Sea,u);Glow(b,.087f,Ice,u);
  }
  var point=p+X*.912f+Up*.368f;
  Star(point,.12f,u,Sea);
  for(int i=0;i<11;i++)Sign(p+X*(i*.124f-.661f)-Up*.43f,X*.037f,Up*.041f,i+(int)(t*3),.005f,Honey,.78f*u);
 }
 public void SandGate(V p,float t,float f){
  for(int i=0;i<269;i++){
   float a=Fract(Rand(i)+t*.087f),r=.03f+Rand(i+757)*.106f;
   float x=(i%2==0?1:-1)*(2.26f*Rand(i+124)+f*2.46f);
   var q=p+X*(x+.09f*Sin(a*11))+Up*a*4.59f-Z*(.12f+.7f*Rand(i*4));
   Glow(q,r,new V(.97f,.76f,.51f),.49f*Sin(PI*a)*(1-f));
   if(i%6==0)Glow(q,.68f,Honey,.116f*(1-f));
  }
 }
 public void DashLine(V p,float t,float rail,bool cleared,bool alarm){
  var a=new V(0,.38f,.924f);
  Stroke(p-X*.59f,p+X*.59f,.009f,Sea,.81f);
  for(int j=0;j<3;j++){
   var q=p+X*(j-1)*.59f;
   var tint=j==1&&!cleared?(alarm?new V(1,.042f,.013f):Honey):j<2?new V(.24f,1,.41f):Ice;
   float power=j==1&&!cleared?.7f+.28f*Sin(7*t):1;
   Glow(q,.105f,tint,power);Hoop(q,X,a,.054f,0,Tau,.008f,tint,power,24);
  }
  var current=p+X*(rail/1300f-.5f)*1.18f;
  Stroke(current-a*.078f,current+a*.078f,.015f,Pearl,1);
  for(int j=0;j<18;j++){
   var tick=p+X*(j-8.5f)*.066f-a*.161f;
   Stroke(tick,tick-a*(j%3==0?.065f:.026f),.006f,Sea,.6f);
  }
 }
 public void HoverDust(V p,float t,float motion){
  for(int i=0;i<126;i++){
   float u=Fract(Rand(i)+t*(.34f+.012f*motion));
   float a=(i%2==0?1:-1);
   var q=p+X*a*(2.31f+u*1.1f)+Up*(u*Rand(i+33)*1.22f-.53f)+Z*(3.9f-11*u);
   Glow(q,.021f+.025f*Rand(i+83),i%5==1?Ice:Pearl,.54f*Sin(PI*u));
  }
  Glow(p-Up*.83f-Z*3.9f,2.09f,Ice,.39f,.23f);
 }
 public void CampSmoke(V p,float t){
  for(int c=0;c<5;c++){
   var pos=p+X*(c-2)*8;
   for(int j=0;j<23;j++){
    float u=Fract(t*.048f+j/23f+c*.21f);
    var q=pos+Up*(u*(24+6*Rand(c)))+X*(u*u*12+u*Sin(12*u+c*3.7f)*1.56f);
    Glow(q,1.04f+u*5.16f,new V(.61f,.66f,.72f),.127f*(1-u)*S(u,0,.08f),1.69f);
   }
  }
 }
}
}
