using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 Vector3 flashPoint;
 Vector3 EyeMark=>valley["headD"].TransformPoint(V(.616f,.217f,-1.382f));
 Vector3 FireMark=>Floor4(-1.88f,151.46f);
 float dragonPulse;
 float defeat=>act=="Fall"?blend4:line4>=30?1:0;
 void Dragon4(){
  var d=valley.dragon;
  float fall=defeat;
  float drop=act=="Land"?1-Ramp(elapsed,0,2.23f):0;
  float beat=act=="Land"?1-Ramp(elapsed,1.66f,2.58f):0;
  float rear=act=="Brand"?Ramp(elapsed,.84f,1.47f):line4>=26&&line4<=29?1-fall:0;
  float recoil=act=="Brand"?Mathf.Sin(Mathf.PI*Ramp(elapsed,.87f,1.49f)):0;
  float life=act=="Last"?1-blend4:line4>=33?0:1;
  float drift=life*Mathf.Sin(2.37f*northTime);
  float draw=act=="Cover"?Ramp(elapsed,.01f,.67f):act=="Roll"?1-Ramp(elapsed,.52f,.86f):0;
  float yaw=act=="Lure"?Mathf.Clamp(-side*5.12f,-39,39):
    act=="Throw"||act=="Brand"?-22*(1-rear):0;
  float roll=fall*23;
  float hit=act=="Land"?Mathf.Sin(Mathf.PI*Ramp(elapsed,2.1f,2.84f)):0;
  d.position=beastPos+V(.83f*fall,drop*14-.83f*fall+.11f*rear-.16f*hit+.018f*drift,3.4f*drop);
  d.rotation=Quaternion.Euler(rear*6+beat*8,yaw,roll);
  float wing=beat*Mathf.Sin(7.1f*elapsed)*33+(act=="Thrust"?Mathf.Sin(elapsed*4.56f)*19:0);
  float spread=8+wing+rear*9+drift*1.87f-7*hit;
  // In the last beat, let the wing roots follow the body while the tips settle on the turf.
  for(int sign=-1;sign<=1;sign+=2){
   var wingBone=valley[sign<0?"wing-1":"wing1"];
   float fold=Ramp(fall,sign<0?.05f:.13f,.98f);
   var open=Quaternion.Euler(beat*8,-sign*(beat*14+rear*9),sign*spread);
   var rest=Quaternion.Euler(0,0,-roll)*Quaternion.Euler(2,-sign*41,sign*(sign<0?10:2));
   wingBone.localRotation=Quaternion.Slerp(open,rest,fold);
  }
  valley["tail"].localRotation=Quaternion.Euler(0,0,-roll)*Quaternion.Euler(-7*beat-3*fall,
     life*6.6f*Mathf.Sin(1.63f*northTime+.76f)+yaw*.45f,0);
  var neck=valley["neck"];
  float gaze=line4==31?Mathf.Sin(elapsed*1.38f)*6:0;
  neck.localRotation=Quaternion.Euler(2*drift-31*fall-6*draw+rear*5+recoil*9,drift*3+draw*13+gaze,-roll*.3f);
  var head=valley["headD"];
  head.localPosition=neck.localPosition+neck.localRotation*V(0,1.13f,-2.19f);
  head.localRotation=Quaternion.Euler(-11-4*fall+rear*14+recoil*11-27*draw+drift*2,drift*5+gaze+draw*17,-roll*.82f-recoil*18);
  float openJaw=act=="Cover"?.26f+.53f*Ramp(elapsed,.08f,.9f):act=="Roll"?.77f-.59f*blend4:
    line4==31?.16f+.25f*Mathf.Abs(Mathf.Sin(elapsed*8)):act=="Brand"?.26f+.54f*recoil:
    act=="Land"?.29f+.45f*hit:line4==20?.32f:.11f;
  valley["jaw"].localRotation=Quaternion.Euler(-42*openJaw,0,0);
  var eyes=valley["eyes"];
  eyes.gameObject.SetActive(life>0);
  eyes.localScale=V(1,life,1);eyes.localPosition=V(0,.224f*(1-life),0);
  dragonPulse=life*(.84f+.055f*drift+.29f*draw+.34f*recoil);
  world.Paint(135).SetFloat("_Glow",dragonPulse*(subdued?.66f:1.47f));
  valley["scar"].gameObject.SetActive(rear>.28f);
  breathTip=head.TransformPoint(V(0,-.42f-.54f*openJaw,-2.14f));
  flashPoint=valley["scar"].TransformPoint(V(.01f,2.04f,-2.135f));
 }
 void Battle4(ref Vector3 eye,ref Vector3 aim,ref float lens){
  var tower=beastPos;
  Vector3 lead=Floor4(-1.5f,155.37f);
  var shelter=Floor4(-4,149);
  float jump=act=="Thrust"?blend4:act=="Wave"||act=="Rift"?1:0;
  if(act=="Steel"||act=="Lure"||act=="Leap")lead=World.Ground(side,z)+Vector3.up*altitude;
  if(line4<23)lead=Floor4(-1.34f,144.84f);
  if(act=="Deflect")lead=Vector3.Lerp(lead,FireMark,Ramp(elapsed,.62f,1.22f));
  if(act=="Cover"||act=="Roll"||line4==24)lead=FireMark;
  if(act=="Roll"||line4==24){
   float evade=act=="Roll"?blend4:1;
   lead=Vector3.Lerp(lead,shelter,evade)+Vector3.right*(1.19f*Mathf.Sin(evade*Mathf.PI));
  }
  if(act=="Throw"||act=="Brand"||act=="Charge"||act=="Gold"||line4==27)lead=Floor4(4.5f,153);
  if(jump>0||act=="Thrust")lead=Vector3.Lerp(shelter,Floor4(-.38f,154.74f)+Vector3.up*.61f,jump)+Vector3.up*(1.3f*Mathf.Sin(jump*Mathf.PI));
  if(line4>=29)lead=Vector3.Lerp(Floor4(-.38f,154.74f)+Vector3.up*.61f,Floor4(-1.48f,152.42f),defeat);
  float angle=act=="Roll"?0:Mathf.Atan2(-lead.x,tower.z-lead.z)*Mathf.Rad2Deg;
  Pose4(0,lead,angle,four.Free?stride:0,0,act=="Deflect"?Mathf.Sin(blend4*Mathf.PI):0);
  if(act=="Roll"){
   float a=blend4*Mathf.PI*2;
   party[0].root.rotation=Quaternion.Euler(-360*blend4,0,0);
   party[0].root.position=lead+V(0,.82f*(1-Mathf.Cos(a))+.34f*Mathf.Sin(a*.5f),.55f*Mathf.Sin(a));
  }
  float approach=line4>=29?defeat:0;
  Pose4(1,Vector3.Lerp(Floor4(1.44f,144.1f),Floor4(.37f,151.42f),approach),-7);
  Pose4(2,Vector3.Lerp(Floor4(-1.84f,145.46f),Floor4(-3.44f,146.55f),approach),8);
  party[1].armR.Find("gear").gameObject.SetActive(false);party[2].armR.Find("gear").gameObject.SetActive(false);
  if(act=="Throw"||act=="Brand"){
   var stick=valley["torch"];stick.gameObject.SetActive(true);
   float u=act=="Brand"?Ramp(elapsed,0,.96f):0;
   party[1].armR.localRotation=Quaternion.Euler(-148+114*u,0,12);
   var hand=party[1].armR.TransformPoint(V(0,-.63f,0));
   stick.position=Vector3.Lerp(hand,EyeMark,u)+Vector3.up*(3*Mathf.Sin(u*Mathf.PI));
   stick.rotation=Quaternion.Euler(-78+u*720,-6,0);
   if(u>=1)stick.gameObject.SetActive(false);
  }
  if(line4>=24&&line4<=28){
   var a=party[2];
   float power=act=="Gold"||act=="Rift"?1-Ramp(elapsed,.02f,.31f):1;
   a.armR.localRotation=Quaternion.Euler(-25-68*power,0,8);a.armL.localRotation=Quaternion.Euler(-25-68*power,0,-8);
  }
  if(jump>0)party[0].armR.localRotation=Quaternion.Euler(-31*jump,0,7);
  var blade=party[0].armR.Find("gear");
  swordBase=blade.TransformPoint(V(0,0,.14f));swordTip=blade.TransformPoint(V(0,0,1.21f));
  if(four.Free)return;
  lens=57;aim=tower+V(0,2.31f,-.73f);
  eye=tower+V(-6.4f,3.12f,-15.82f);
  switch(act){
   case "Land":
    float shake=Mathf.Sin(elapsed*76)*.137f*(1-Ramp(elapsed,2.25f,2.94f))*Ramp(elapsed,2.02f,2.18f);
    aim+=Vector3.up*(shake+5*(1-Ramp(elapsed,0,2.22f)));break;
   case "Deflect":aim=lead+V(0,.8f,.66f);eye=lead+V(-2.8f,1.73f,-2.03f);break;
   case "Cover":case "Roll":
    eye=Floor4(-9,147)+V(0,3.44f,0);aim=Floor4(-1,154)+V(0,1.65f,0);break;
   case "Throw":case "Brand":
    eye=firePos+V(4.2f,2.93f,-2);aim=beastPos+V(0,2.67f,-2);break;
   case "Charge":case "Gold":case "Wave":
    eye=firePos+V(-4.35f,2.5f,-.82f);aim=Floor4(.2f,151)+Vector3.up*1.51f;break;
   case "Thrust":case "Rift":
    eye=lead+V(-3.51f,1.74f,-2.89f);aim=Vector3.Lerp(lead+Vector3.up,flashPoint,.54f);break;
   case "Last":case "Fall":eye=beastPos+V(6.43f,2.56f,-9.17f);aim=beastPos+V(0,1.72f,-1);break;
  }
  if(line4==20){
   aim=valley["headD"].position+V(0,.36f,-.71f);
   eye=aim+V(8.65f,.36f,-5.77f);lens=38;
  }
  if(line4==30||line4==31){
   aim=valley["headD"].position+V(0,0,-.92f);
   eye=aim+V(4.75f,.59f,-3.95f);lens=47;
  }
  if(act=="Read"&&line4!=20&&line4<30){
   int idx=System.Array.IndexOf(names,four.Current.speaker);
   if(idx>=0){
    var h=party[idx];aim=h.head.position-Vector3.up*.19f;
    eye=aim+h.root.forward*2.34f+h.root.right*1.32f;
   }
  }
 }
}
}
