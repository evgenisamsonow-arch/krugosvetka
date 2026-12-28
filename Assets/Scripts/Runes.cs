using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public const float Release=.21f,Hit=.38f,Duration=8.4f;
 public static float Lift(float t)=>.54f*Envelope(t,3.72f,6.27f,6.57f,7.87f);
 public static float Opening(float t)=>Envelope(t,.04f,.93f,6.72f,7.96f);
 public static float Reach(float t)=>Envelope(t,1.13f,2.21f,6.44f,7.7f);
 void Sparks(V p,float t,float radius,float e,int n,V color){
  if(e<.003f||t<0)return;
  for(int j=0;j<n;j++){
   float f=Clip(t*(.79f+.85f*Rand(j+39)));
   float r=(.26f+.74f*Rand(j+118))*radius;
   V d=Unit(Jitter(j+1143));
   float k=1-(1-f)*(1-f);
   V q=p+r*(k*d+Up*(.28f*f-.35f*f*f));
   Glow(q,.033f*r+.029f,color,e*(1-f));
   Stroke(q,q-d*(.16f*r*(1-f)),.018f*r,color,e*(1-f));
  }
 }
 public void Spark(V hand,V launch,V target,float t){
  if(t<0||t>1.39f)return;
  float charge=1-S(t,.18f,.32f);
  var dir=Unit(target-launch);
  V a=Unit(V.Cross(dir,Up));if(a.LengthSquared()<.1f)a=X;
  V b=V.Cross(a,dir);
  if(charge>.01f){
   Gem(hand,.108f*S(t,0,.09f),t*3,charge);
   Star(hand,.32f,.68f*charge,Blue);
   for(int i=0;i<5;i++){
    float q=Tau*i/5+t*13;
    Bolt(hand,hand+(.12f+.19f*charge)*(a*Cos(q)+b*Sin(q)),i*33,t,.019f,.16f,charge,false);
   }
   Hoop(hand,a,b,.38f*S(t,0,.19f),0,Tau,.016f,Ice,.73f*charge,32);
   Light(hand,Ice,1.42f*charge,2.75f);
  }
  if(t>=Release&&t<Hit+.24f){
   float progress=Clip((t-Release)/(Hit-Release));
   float pulse=1-S(t,Hit,Hit+.23f);
   V end=V.Lerp(launch,target,progress);
   var start=V.Lerp(launch,end,S(t,Hit-.01f,Hit+.23f));
   Bolt(start,end,97,t,.052f,.34f,pulse);
   for(int j=0;j<3;j++){
    Move(start);
    for(int i=1;i<=36;i++){
     float f=i/36f,angle=f*13+j*Tau/3-t*22;
     var offset=(a*Cos(angle)+b*Sin(angle))*(.18f*Sin(f*PI));
     To(V.Lerp(start,end,f)+offset,.025f*Sin(f*PI),j==0?Lilac:Blue,pulse);
    }
   }
   Star(end,.4f,pulse,Ice);Light(end,Ice,2.34f*pulse,4);
  }
  if(t<Hit)return;
  float u=t-Hit,e=1-S(u,.04f,.58f);
  float r=.16f+1.14f*(1-(1-u)*(1-u));
  Star(target,.78f,e*(1-S(u,0,.3f)),Blue);
  Hoop(target,a,b,r,0,Tau,.039f,Ice,e);
  Hoop(target,a,b,r*1.09f,8*u,4.7f,.026f,Blue,e,48,true);
  Ring(target,r*1.32f,.022f,Lilac,e);
  for(int j=0;j<6;j++)Bolt(target,target+Unit(Jitter(j+364))*r,j+4,t,.033f,.27f,e*.7f,false);
  Sparks(target,u,1.57f,1-u,41,Ice);Light(target,Blue,3.36f*e,4.25f);
 }
 public void Ward(V hero,float t){
  if(t<0||t>4)return;
  float k=S(t,0,.34f);
  float fade=1-S(t,3.45f,4),e=k*fade;
  float pulse=Envelope(t,.05f,.28f,.38f,1.24f);
  V mid=hero+Up*.94f;
  var cap=hero+Up*(1.36f+1.36f*k-.47f*(1-fade));
  Ring(cap,1.21f*k,.038f,Blue,e);
  Ring(cap,.87f*k,.015f,Ice,e);
  Script(cap,1.04f*k,24,t*.91f,.054f,t,e,false);
  for(int j=0;j<3;j++){
   float a=t*3+j*Tau/3;
   Hoop(cap,X,Z,1.28f*k,a,2.29f,.064f,Ice,e,23,true);
   Hoop(mid,X,Z,1.6f*k,a*.8f,1.69f,.035f,Ice,e*.79f,23,true,.19f);
   if(pulse>.003f)Bolt(hero+Rad(a)*1.3f+Up*.04f,cap+Rad(a)*.91f,4+j,t,.034f,.73f,pulse);
  }
  Script(mid,1.61f*k,16,-t,.057f,t,e*.82f,true);
  Glow(cap,1.51f,Blue,(.18f+pulse*.52f)*e);
  Ring(hero+Up*.04f,2.9f*S(t,.08f,1),.032f,Blue,pulse);
  Light(cap,Blue,e*(1.6f+1.62f*pulse),4.75f);
 }
 public void Parry(V point,float t){
  if(t<0||t>1)return;
  float e=1-S(t,.05f,.56f);
  Star(point,.73f,e,Ice);Light(point,Ice,3.2f*e,3.46f);
  Hoop(point,right,vertical,1.02f*S(t,0,.6f),0,Tau,.042f,Ice,e);
  Sparks(point,t,1.36f,1-t,38,Lilac);
  for(int i=0;i<6;i++)Bolt(point,point+Unit(Jitter(i+54))*.83f,i,t,.026f,.35f,e,false);
 }
 public void Mend(V hero,float t){
  if(t<0||t>2.9f)return;
  float e=Envelope(t,0,.24f,1.63f,2.9f);
  float k=S(t,0,.43f);
  V p=hero+Up*.06f;
  float h=S(t,.16f,1.6f);
  Ring(p,1.28f*k,.029f,Sea,e);
  Script(p,1.05f*k,18,-t*.61f,.057f,t,e,false);
  for(int i=0;i<4;i++){
   float a=i*Tau/4+t*3.4f;
   Move(p+Rad(a)*1.17f*k);
   for(int j=1;j<=61;j++){
    float f=j/61f;
    float b=a+f*6.8f;
    To(p+Rad(b)*k*(1.17f-.98f*f)+Up*(f*(.41f+2.04f*h)),.056f*Sin(f*PI),
       i%2==0?Sea:Ice,.82f*e);
   }
  }
  for(int i=0;i<57;i++){
   float f=Fract(Rand(i)+t*(.35f+Rand(i+56)*.39f));
   float a=i*2.4f+t*1.7f;
   V q=p+Rad(a)*(.32f+Rand(61+i)*.85f)*(1-.32f*f)+Up*(2.67f*f);
   float gain=Sin(PI*f)*e;
   V tint=i%3==1?Honey:Sea;
   Glow(q,.115f,tint,gain*.65f);
   Stroke(q,q+Up*.091f,.018f,tint,gain);
   if(i%4==0)Stroke(q+right*.04f+Up*.045f,q-right*.04f+Up*.045f,.017f,Pearl,gain);
  }
  var center=hero+Up*(.34f+h*1.92f);
  Star(center,.73f,.55f*e,Sea);Light(center,Sea,2.61f*e,3.38f);
 }
 void Seal(V c,float r,float phase,float t,float e){
  if(e<.004f||r<.1f)return;
  Ring(c,r,.032f,Ice,e,144);Ring(c,r*.977f,.015f,Blue,.82f*e,144);
  Ring(c,r*.814f,.026f,Ice,e,124);Ring(c,r*.788f,.012f,Blue,e,112);
  Script(c,r*.9f,46,phase*.45f,r*.024f,t,e,false);
  Script(c,r*.579f,27,-phase*.69f,r*.021f,t,e*.86f,false);
  Ring(c,r*.52f,.021f,Ice,e);Ring(c,r*.622f,.012f,Lilac,e);
  for(int i=0;i<8;i++){
   float a=phase+i*Tau/8;
   var p=c+r*.801f*Rad(a);
   var q=c+r*.801f*Rad(a+Tau/4);
   Stroke(p,q,.036f,Blue,e*.91f);
   Glow(p,.37f,Ice,e*.83f);
   Hoop(p,X,Z,.14f,0,Tau,.019f,Ice,e,14);
   Hoop(c,X,Z,r*.741f,a,.6f,.013f,Ice,.75f*e,16);
   for(int j=0;j<7;j++){
    var d=Rad(a+j*Tau/56);
    Stroke(c+r*.683f*d,c+r*(j%3==0?.724f:.702f)*d,.015f,Ice,e);
   }
  }
 }
 public void Ritual(V feet,V hand,float t){
  if(t<0||t>=Duration)return;
  float gather=Envelope(t,.04f,.42f,1.34f,2.29f);
  float lift=S(t,1.12f,2.4f);
  float burst=Envelope(t,6.18f,6.61f,6.63f,7.13f);
  float charge=Envelope(t,1.1f,2.68f,6.62f,7.16f);
  float spread=S(t,1.31f,4.8f),squeeze=S(t,6.31f,6.85f);
  float spin=t*.63f+2.8f*squeeze;
  Dim=.56f*Envelope(t,.38f,2.56f,6.72f,8.22f);
  V center=feet+Up*.052f;
  V cup=hand+Up*.207f;
  V top=feet+Up*(2.95f+.96f*spread+.086f*Sin(t*2.41f));
  V stone=V.Lerp(cup,top-Up*.72f,lift);
  float alpha=Envelope(t,.05f,.49f,6.55f,6.9f);
  Gem(stone,(.113f+.102f*lift)*alpha,t,alpha);
  float ignition=Envelope(t,.2f,.33f,.33f,.61f);
  Star(stone,.53f+ignition*.31f,ignition*.74f+alpha*(.054f+.29f*lift),Ice);
  Light(stone,Ice,(1.6f+ignition)*gather+charge*3,2.3f+4.2f*lift);
  for(int i=0;i<3;i++){
   float a=t*6.7f+i*Tau/3;
   var side=Unit(Z+Up*Sin(t*4+i)*.47f);
   Hoop(stone-Up*.036f,X,side,.196f+.031f*Sin(a),a,3.49f,.024f,Ice,alpha,24,true,.112f);
   Bolt(hand+Rad(a)*.097f,stone,67+i,t,.014f+.019f*lift,.16f+.54f*lift,gather);
  }
  if(t<.036f)return;
  for(int j=0;j<51;j++){
   float f=Fract(Rand(j+79)+t*.72f);
   V p=cup+Unit(Jitter(j+163))*(.18f+.61f*f*f);
   Glow(p,.008f+.021f*Rand(j+37),j%4==0?Lilac:Ice,gather*Sin(f*PI));
  }
  if(t<1.08f)return;
  // Interrupted rings on different axes give the stroke a leading edge.
  float ground=Envelope(t,1.09f,1.85f,6.74f,7.95f);
  float orbit=Envelope(t,1.54f,2.73f,6.46f,7.18f);
  float r=(1.51f+3.68f*spread)*(1-.73f*squeeze);
  V low=feet+Up*(2.48f+Lift(t)+.08f*Sin(t*4));
  Seal(top,r,spin,t,charge);
  // Layer the blue aura behind the strokes, using local, depth-tested lights.
  Glow(top,1.71f*r,new V(.052f,.23f,1),.33f*charge,.62f);
  Glow(low,5.8f,Blue,.24f*orbit);
  for(int i=0;i<12;i++){
   var haze=top+Rad(i*Tau/12+spin*.5f)*(r*.82f);
   Glow(haze,r*.71f,new V(.045f,.24f,1),charge*.174f,.51f);
   var drift=center+Rad(i*Tau/12-spin*.67f)*(1.73f+.18f*Sin(i+t));
   Glow(drift+Up*.69f,1.87f,Blue,orbit*.145f,.83f);
  }
  Ring(center,1.49f*lift,.032f,Ice,ground);
  Ring(center,1.55f*lift,.012f,Blue,ground);
  Script(center,1.28f*lift,21,-spin,.058f,t,ground,false);
  for(int i=0;i<4;i++){
   float f=i*.25f,a=6.6f*t+f*Tau;
   float speed=1.6f+f*2.11f;
   var p=low+(top-low)*f;
   float circle=(.77f+f*f*2.75f)*(1-.4f*squeeze);
   Hoop(p,X,Z,circle,a,4.46f,.125f+f*.065f,Ice,charge,66,true,.14f);
   Hoop(p+Up*.084f,X,Z,circle+.13f,a-.57f,3.56f,.019f,Blue,charge,55,true);
   Hoop(top,X,Z,r+.25f,-speed*t+i,2.4f,.087f,i%2==0?Ice:Lilac,charge,55,true);
   Glow(p,circle*1.09f,Blue,charge*.29f);
   if(orbit>.01f){
    float angle=i*Tau/4+spin*1.21f;
    V strike=top+Rad(angle)*r*.89f;
    Bolt(low+Rad(angle+.84f)*.73f,strike,i+351,t,.089f,r*.32f,orbit);
    float flash=.55f+.45f*Cos(t*6.65f+i*5);
    if(i%2==0&&!Quiet)Bolt(strike,center+Rad(angle)*2.09f,93+i,t,.076f,1.38f,orbit*flash);
   }
  }
  float belt=1.93f+.29f*spread+.15f*Sin(t*3.87f);
  Script(feet+Up*(.78f+.26f*Sin(t*3.5f)),belt,32,-spin*1.9f,.083f,t,orbit,true);
  for(int i=0;i<3;i++){
   float q=Fract(t*.74f+i/3f);
   Hoop(center+Up*(q*2.87f),X,Z,belt-.67f*q,t*4+i*1.47f,4.58f,.071f,Blue,Sin(q*PI)*orbit,68,true,.99f);
  }
  // A rising vortex of glints, torn fragments and thin needles.
  for(int i=0;i<164;i++){
   float f=Fract(Rand(i+11)+t*(.18f+.15f*Rand(i)));
   float a=2.4f*i-t*(1.33f+1.61f*Rand(i+97));
   float distance=(.68f+Rand(i+224)*2.5f)*(1+.35f*f);
   V q=center+Rad(a)*distance+Up*(4.6f*f*f);
   float bright=Sin(f*PI)*orbit;
   V shade=i%4==0?Lilac:Ice;
   Glow(q,.056f+Rand(i+114)*.072f,shade,.72f*bright);
   Stroke(q,q+Rad(a+PI/2)*(.022f+.18f*Rand(i))+Up*.034f,i%5==0?.058f:.018f,shade,.86f*bright);
  }
  if(burst>0){
   float u=S(t,6.28f,7.18f);
   Ring(low,8*u,.116f,Ice,burst);
   Ring(center,6.8f*u,.13f,Lilac,burst);
   Star(low,2.13f,burst,Ice);
   Light(low,Ice,4.7f*burst,7.5f);
  }
  if(t>=6.56f){
   Sparks(low,(t-6.56f)*.65f,5.42f,1-S(t,7.33f,8.21f),116,Ice);
   for(int i=0;i<58;i++){
    float u=Clip((t-6.56f)*(.36f+.55f*Rand(i+7)));
    var p=center+Rad(i*2.4f)*(.79f+Rand(i+575)*1.8f)+Up*(.3f+u*3.9f);
    Glow(p,.075f,i%3==0?Honey:Ice,(1-u)*(1-S(t,7.87f,8.39f)));
   }
  }
 }
}
}
