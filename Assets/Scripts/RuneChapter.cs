using N=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void PassageFlow(N orb,N gate,float amount,float t,float clock){
  for(int j=0;j<44;j++){
   float f=Fract(clock*(.4f+Rand(j)*.73f)+Rand(j+13));
   float a=j*2.4f+clock*.45f;
   N d=X*Cos(a)+Up*Sin(a);
   N q=gate+d*(1.46f+.124f*f);
   float wind=Envelope(t,6.2f,7.3f,8.15f,8.8f);
   q=N.Lerp(q,orb,f*wind);
   Glow(q,.046f+.037f*wind,Ice,Sin(f*PI)*(.81f+wind*.46f));
  }
  float open=Envelope(t,8.1f,8.58f,8.62f,9.86f);
  if(amount>.025f){
   Glow(orb,1.24f*amount,Blue,.54f*amount);
   Light(orb,Blue,2.14f*amount,3.45f);
  }
  Hoop(gate,X,Up,1.42f,0,Tau,.039f,Ice,.38f+open);
  Star(gate,1.56f,open*.75f,Ice);
  if(t>=8.24f)Sparks(gate,t-8.24f,2.2f,open,51,Ice);
 }
 public void Embers(N basePoint,float t,float weight){
  for(int i=0;i<44;i++){
   float f=Fract(t*(.62f+Rand(i)*.93f)+Rand(i+16));
   N p=basePoint+Rad(i*2.4f+f)*(.48f*(1-f))+Up*(.23f+f*(.53f+Rand(i)*.71f)*weight);
   Glow(p,.17f*(1-f)+.015f,Honey,(1-f)*weight,1.9f);
   if(i%2==0)Glow(p+Up*f*1.81f,.031f,Honey,Sin(f*PI)*weight);
  }
  Glow(basePoint+Up*.71f,1.61f,new N(1,.26f,.034f),.22f*weight);
 }
 public void Cinder(N p,float t){
  for(int i=0;i<65;i++){
   float u=Clip(t*.63f-Rand(i)*.54f);
   N q=p+Jitter(i+377)*u+Up*(u*.74f)+X*(u*u*1.24f);
   if(u>0&&u<1)Soot(q,.017f,1-u);
  }
 }
 void Soot(N p,float r,float e){
  var c=new N(.029f,.014f,.054f);N x=right*r,y=vertical*r;
  Mark(new InkVertex(p-x-y,c,e,-1,4),new InkVertex(p+x-y,c,e,1,4),
    new InkVertex(p+x+y,c,e,1,5),new InkVertex(p-x+y,c,e,-1,5));
 }
 public void Breath(N from,N to,float t){
  float travel=S(t,.36f,3.32f);
  N dest=N.Lerp(from,to,travel);
  Glow(from,.75f,Lilac,.74f);
  for(int i=0;i<99;i++){
   float f=Fract(Rand(i)+t*1.29f);
   N p=N.Lerp(from,dest,f)+Jitter(i+331)*(.16f+.65f*f);
   Soot(p,.21f+f*.33f,.86f);
   if(i%4==0)Glow(p,.074f,Lilac,.62f);
  }
  for(int i=0;i<3;i++)Bolt(from,dest,314+i,t,.042f,.97f,.72f,false);
 }
 public void Sword(N source,N grip,N end,N scar,float t,float e,bool trace,bool cut){
  if(trace){
   N point=N.Lerp(source,grip,S(t,0,1.27f));
   point.Y-=.66f*Sin(PI*S(t,0,1.27f));
   for(int i=0;i<4;i++)Bolt(source,point,541+i,t,.052f,.23f,.76f,false);
   Star(point,.55f,.71f,Honey);
   Stroke(source,point,.126f,new N(1,.38f,.037f),.94f);
  }
  if(e<.01f)return;
  Stroke(grip,end,.139f,Honey,e);
  for(int j=0;j<11;j++)Glow(N.Lerp(grip,end,j*.1f),.31f,new N(1,.39f,.06f),.39f*e);
  if(cut){
   Stroke(end,scar,.078f,Honey,e);
   for(int i=0;i<9;i++){
    N dir=Jitter(i+78)*2.2f;dir.Z*=.23f;
    Move(scar);
    for(int j=1;j<=6;j++)To(scar+dir*(j/6f)+Jitter(40*i+j)*.155f,.036f*(1-j/7f),Honey,e);
   }
   Star(scar,.86f,e*.77f,Honey);
  }
  Light(end,Honey,2.04f*e,3.8f);
 }
 public void Strike(N p,float t){Sparks(p,t,1.45f,1-S(t,.28f,1.02f),47,Honey);Star(p,.54f,1-S(t,0,.46f),Honey);}
 public void Wyrm(N r,N l,N mouth,float energy,bool breathing){
  if(energy<.001f)return;
  var aura=new N(.85f,.065f,1);
  for(int sign=-1;sign<=1;sign+=2){
   N eyePoint=sign==1?r:l;
   Glow(eyePoint,.57f,aura,.26f*energy);
   Glow(eyePoint,.19f,new N(1,.41f,.96f),.57f*energy);
  }
  Glow(mouth,breathing?.91f:.37f,aura,energy*(breathing?.28f:.071f));
  Light((r+l)*.5f-Up*.226f,aura,energy*1.31f,2.93f);
 }
 public void Marker(N p,float clock){
  float r=.43f+.061f*Sin(clock*4.13f);
  Ring(p+Up*.061f,r,.028f,Honey,.83f,40);
  N q=p+Up*(1.67f+.08f*Sin(clock*3));
  Glow(q,.24f,Honey,.46f);
  var a=Up*.159f;var b=right*.11f;
  Move(q+a);To(q+b,.033f,Honey,.87f);To(q-a,.033f,Honey,.87f);To(q-b,.033f,Honey,.87f);To(q+a,.033f,Honey,.87f);
 }
}
}
