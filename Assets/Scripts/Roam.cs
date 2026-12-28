using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 float heading,tilt,zoom=5.5f;
 Vector2 destination,lastSafe;
 readonly Vector2[] trail=new Vector2[65];
 readonly Vector2[] escorts=new Vector2[3];
 readonly float[] locomotion=new float[3];
 int cursor;
 Vector2 Here=>new Vector2(side,z);
 void Regroup(){
  cursor=0;lastSafe=Here;
  for(int i=0;i<trail.Length;i++)trail[i]=Here;
  escorts[0]=Here;
  escorts[1]=Here+new Vector2(-1.24f,-1.47f);
  escorts[2]=Here+new Vector2(1.34f,-2.05f);
  for(int i=1;i<3;i++)if(!world.Clear(escorts[i].x,escorts[i].y))escorts[i]=Here;
 }
 bool At(float x,float depth,float radius){
  destination=new Vector2(x,depth);
  return (destination-Here).sqrMagnitude<radius*radius;
 }
 void Compass(){
  var delta=destination-Here;
  float angle=Mathf.DeltaAngle(turn,Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg);
  Vector2 pivot=new Vector2(1196,75);
  var previous=GUI.matrix;
  GUI.matrix=previous*Matrix4x4.Translate(pivot)*Matrix4x4.Rotate(Quaternion.Euler(0,0,angle))*Matrix4x4.Translate(-pivot);
  GUI.color=new Color(.45f,1,.88f);
  GUI.DrawTexture(new Rect(1194,50,4,35),Texture2D.whiteTexture);
  for(int i=0;i<10;i++)GUI.DrawTexture(new Rect(1195-i,46+i,2+2*i,1.5f),Texture2D.whiteTexture);
  GUI.color=Color.white;GUI.matrix=previous;
  GUI.Label(new Rect(1167,104,104,35),Mathf.RoundToInt(delta.magnitude)+" м",small);
 }
 void Track(float dt){
  if((trail[cursor]-Here).sqrMagnitude>.0225f){
   cursor=(cursor+1)%trail.Length;trail[cursor]=Here;
  }
  escorts[0]=Here;
  var axis=new Vector2(Mathf.Sin(heading*Mathf.Deg2Rad),Mathf.Cos(heading*Mathf.Deg2Rad));
  var right=new Vector2(axis.y,-axis.x);
  for(int i=1;i<=2;i++){
   var old=escorts[i];
   int companion=(leader+i)%3;
   float depth=leader==0?(companion==1?-1.45f:-3.25f):leader==1?(companion==0?1.92f:-2.45f):(companion==0?3.7f:1.65f);
   var wanted=Here+axis*depth+right*(i==1?-1.24f:1.34f);
   var next=old;
   float step=dt*Mathf.Clamp((old-wanted).magnitude*4,2,12);
   if((Here-old).sqrMagnitude>64)next=trail[(cursor+65-8*i)%65];
   else {
    for(int j=-1;j<18;j++){
     if(j<0&&Vector2.Distance(old,wanted)<.02f)break;
     var goal=j<0?wanted:trail[(cursor+65-j)%65];
     var test=Vector2.MoveTowards(old,goal,step);
     if(!world.Clear(test.x,test.y))continue;
     if(j<0&&(old-Here).sqrMagnitude>25&&Vector2.Distance(test,Here)>Vector2.Distance(old,Here))continue;
     next=test;break;
    }
   }
   locomotion[i]=Mathf.Min(32,(next-old).magnitude*4/Mathf.Max(dt,.0001f));
   escorts[i]=next;
  }
 }
 void Orbit(Vector3 focus,ref Vector3 eye,ref Vector3 target){
  Vector3 aim=Quaternion.Euler(0,turn,0)*Vector3.forward;
  float close=1-Ramp(zoom,1.25f,3.1f);
  target=focus+Vector3.up*(1.28f+altitude*.5f+.185f*close)+aim*(.53f-.49f*close);
  var offset=Quaternion.Euler(tilt,turn,0)*V(.23f*close,1.64f-1.46f*close,-zoom);
  FrameDuel(ref target,ref offset);
  if(Physics.SphereCast(target,.18f,offset.normalized,out var hit,offset.magnitude,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))
   offset=offset.normalized*Mathf.Max(.42f,hit.distance-.12f);
  eye=target+offset;
 }
 float endTime;
 void Finale(ref Vector3 eye,ref Vector3 target){
  endTime+=Time.deltaTime;
  float t=Mathf.SmoothStep(0,1,endTime/7);
  eye=Vector3.Lerp(V(-3.7f,2.3f,641),V(-8.6f,5.7f,646),t);
  target=V(-3.1f,3.54f,657);
 }
}
}
