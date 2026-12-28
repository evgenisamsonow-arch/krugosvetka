using V=System.Numerics.Vector3;
using static System.MathF;
namespace Eteria {
 public sealed partial class RuneInk {
  public void StormArc(V target,float t,int index){
   float v=(t-RuneCast.Burst)/1.34f;
   if(v<0||v>=1)return;
   float e=(Quiet?.57f:1)*(1-v);
   Bolt(target+Up*4.35f,target,701+index,t,.107f,1.25f,e);
   Star(target,.82f,e,Ice);
  }
  public void Technique(int id,V origin,V end,float t){
   V color=id%3==0?Honey:id%3==1?Sea:Lilac;
   float e=(Quiet?.56f:1)*(1-Clip(t));
   if(id==0){
    for(int k=0;k<3;k++)Hoop(origin+Up*(.53f+k*.24f),X,Z,.5f+3.5f*S(t,0,.64f),t*7+k*2,4.6f,.09f,color,e,36,true);
   }else if(id==4){
    for(int k=0;k<3;k++)Hoop(origin+Up*.12f,X,Z,3,k*Tau/3+t*12,1.84f,.045f,color,e,24);
    Hoop(origin+Up*.1f,X,Z,2.92f,t*5,Tau,.022f,color,e,6);
   }else if(id==5){
    for(int k=0;k<4;k++)Hoop(origin+Up,Rad(k*PI/4+t*5),Up,1.28f,0,PI,.039f,Ice,e,32);
    Hoop(origin+Up*.94f,X,Z,1.28f,0,Tau,.04f,color,e,44);
   }else{
    Move(origin);
    for(int k=1;k<=14;k++){
     float a=k/14f;
     V jump=id==2?Rad(k*5+Floor(t*15))*.28f:id==1?Up*(.115f*Sin(k*1.8f-t*24)):V.Zero;
     To(V.Lerp(origin,end,a)+jump*Sin(PI*a),id==3?.12f:.048f,color,e);
    }
    Star(end,.34f,e,color);
   }
  }
 }
}