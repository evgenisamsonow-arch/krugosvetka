using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
public sealed partial class RuneInk {
 public void Debris(V p,float t,bool moving){
  V pale=new V(.88f,.76f,.63f);
  for(int i=0;i<139;i++){
   float u=Fract(t*(.086f+.18f*Rand(i+179))+Rand(i+7));
   V q=p+new V(21*(Rand(i*9)-.5f)+u*2.1f,(1-u)*9,23*Rand(i*13)-5);
   Glow(q,.021f+.036f*Rand(i+3),pale,.39f*Sin(PI*u),1.17f);
  }
  if(moving)for(int i=0;i<14;i++){
   float u=Fract(1.57f*t+Rand(i*13));
   Glow(p+new V((Rand(i)-.5f)*.61f,.02f+u*.19f,-u*.91f),.16f+.29f*u,pale,.21f*Sin(PI*u),.61f);
  }
 }
 public void Optic(V lens,V target,float t,bool locked){
  var red=new V(1,.04f,.018f);
  Glow(lens,.69f,red,.44f,.38f);Glow(lens,.138f,red,1.24f,.25f);
  Glow(lens,.046f,Pearl,.8f,.42f);
  if(locked){
   V dst=target+Up*(.057f*Sin(t*4));
   Stroke(lens,dst,.004f,red,.34f);
   Glow(dst,.071f,red,.56f);
  }
 }
 public void Token(V p,float power,float t){
  if(power<=.01f)return;
  Glow(p,.544f,Sea,power*.64f);Glow(p,.263f,Ice,power*1.36f);
  Glow(p,.065f,Pearl,power,.9f);
  Hoop(p,X,Up,.115f+.026f*Sin(t*4),0,Tau,.005f,Sea,power,28);
  Light(p+Z*.19f,Ice,2.72f*power,1.39f);
 }
 public void Worlds(V p,float t,bool failing=false){
  V amber=new V(1,.49f,.113f);
  for(int side=-1;side<=1;side+=2){
   var c=p+X*side*1.14f;
   float a=.171f*t*side;
   Glow(c,.91f,amber,.075f);
   for(int i=0;i<7;i++)Hoop(c,Rad(a+i*PI/7),Up,.588f,0,Tau,.0052f,amber,.52f,46);
   for(int j=-4;j<=4;j++){
    float h=j*.122f;
    Hoop(c+Up*h,X,Z,Sqrt(.588f*.588f-h*h),0,Tau,.0049f,amber,.37f,44);
   }
   Hoop(c,X,Up,.593f,0,Tau,.008f,Honey,.84f);
   for(int j=0;j<19;j++){
    float h=.995f*(Rand(j)-.5f);
    var spot=c+Up*h+Rad(a+j*2.37f)*Sqrt(.588f*.588f-h*h);
    Glow(spot,.023f,Honey,.89f);
   }
  }
  if(failing){
   for(int k=-7;k<7;k++)if(Sin(t*11+k*13.43f)>.13f)
    Stroke(p+X*k*.08f,p+X*(k*.08f+.054f),.01f,amber,.41f);
   for(int k=0;k<24;k++){
    V q=p+X*(Rand(k+34)-.5f)+Up*(Fract(Rand(k+76)+t*.81f)-.5f)*.39f;
    Stroke(q,q+X*.067f,.008f,new V(.61f,.64f,.69f),.26f);
   }
   if(Sin(t*6)>.29f)LineCross(p,.46f);return;
  }
  Stroke(p-X*.56f,p+X*.56f,.0096f,Honey,.92f);
  Stroke(p,p-Up*1.32f,.006f,amber,.27f);
  float pulse=.48f+.42f*Cos(4.17f*t);
  Hoop(p,X,Up,.106f+pulse*.019f,0,Tau,.011f,amber,pulse,34);
  Star(p,.091f,pulse,Honey);
  for(int j=0;j<5;j++)Glow(p+X*(Fract(.36f*t+.2f*j)-.5f),.042f,amber,.93f);
 }
 public void Readout(V p,float t,float stage){
  var down=new V(0,.262f,.965f);
  for(int i=-5;i<=5;i++){
   var v=p+down*(i*.106f);
   Stroke(v-X*.947f,v+X*.947f,.0034f,Ice,.22f);
  }
  if(stage<=0)return;
  if(stage<.58f){
   for(int j=0;j<9;j++){
    float y=Fract(t*.94f+j/9f);
    for(int i=0;i<18;i++){
     int n=(int)(t*7)+j*29+i;
     if(Rand(n)>.71f)continue;
     Sign(p+X*(-.88f+i*.093f)+down*(.5f-y),X*.017f,down*.016f,n,.0042f,Ice,.61f*Sin(y*PI));
    }
   }
   return;
  }
  V lime=new V(.18f,1,.36f);
  V basePt=p-X*.36f-down*.088f;
  Hoop(basePt,X,down,.29f,0,Tau,.007f,Ice,.61f,36);
  for(int j=0;j<3;j++){
   V contact=basePt+X*(j-1)*.125f+down*(j==1?.077f:-.046f);
   Glow(contact,.098f,lime,.99f);Glow(contact,.031f,lime,1.23f);
  }
  V remote=p+X*.81f+down*.38f;
  float wave=Fract(t*.91f);
  Hoop(remote,X,down,.15f*wave,0,Tau,.008f,Honey,1-wave,28);
  Glow(remote,.132f,Honey,1.22f);Glow(remote,.053f,Pearl,.78f);
  for(int j=0;j<11;j++){
   Sign(p+X*(.096f+.074f*j)-down*.22f,X*.018f,down*.024f,j+14,.005f,Honey,.73f);
  }
 }
 public void MapNode(V p,float t){Glow(p,.069f,Sea,1.12f);Star(p,.059f,.61f+.29f*Cos(t*6),Ice);}
 public void Vent(V p,float t,float power){
  float a=S(power,.18f,.84f);
  for(int j=0;j<63;j++){
   float u=Fract(t*.63f+Rand(j*27));
   V q=p+X*(Rand(j)*2.9f-1.45f)-Z*(u*4)+Up*(u*u+Rand(j+7)*.47f);
   Glow(q,j%3==0?.79f:.026f,Ice,(j%3==0?.074f:.4f)*Sin(u*PI)*a,.49f);
  }
 }
}
}
