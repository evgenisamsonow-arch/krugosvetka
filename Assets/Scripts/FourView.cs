using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 Vector3 firePos=>Floor4(0,144);
 Vector3 beastPos=>Floor4(0,158);
 Vector3 rockPos=>Floor4(-4,151);
 Vector3 swordBase,swordTip,breathTip;
 float pitchDark;
 void Weather4(){
  float dusk=line4<8?1:0;
  float deep=line4>=10&&act!="Camp"?1:four.Fed?Ramp(z-Valley.Origin,109,142):0;
  pitchDark=deep;
  float still=act=="Ash"?Ramp(elapsed,.28f,.95f):line4>=19&&line4<32?1:act=="Last"?1-Ramp(elapsed,1,2.85f):0;
  Shader.SetGlobalFloat("_Still",still);
  Shader.SetGlobalFloat("_Flatten",act=="Land"?Ramp(elapsed,0,.4f):line4>=20?still:0);
  Sky(false,dusk,0);
  if(dusk>0){Shader.SetGlobalFloat("_Dusk",1);Shader.SetGlobalColor("_Day",Color.white);}
  else {
   Shader.SetGlobalFloat("_Dusk",0);Shader.SetGlobalFloat("_Night",deep*.74f);
   Shader.SetGlobalColor("_Day",Color.Lerp(new Color(1,.98f,.91f),new Color(.61f,.73f,.94f),deep));
   var mist=Color.Lerp(new Color(.72f,.837f,.94f),new Color(.048f,.075f,.158f),deep);
   RenderSettings.fog=!direct;cam.backgroundColor=RenderSettings.fogColor=mist;
   RenderSettings.fogDensity=.008f+.0024f*deep;
   sun.intensity=1.06f-.56f*deep;sun.color=Color.Lerp(new Color(1,.92f,.77f),new Color(.61f,.76f,1),deep);
   sun.transform.rotation=Quaternion.Euler(44-18*deep,-33,0);
   RenderSettings.ambientSkyColor=Color.Lerp(new Color(.7f,.78f,.89f),new Color(.27f,.39f,.65f),deep);
   RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.61f,.61f,.53f),new Color(.23f,.24f,.34f),deep);
   RenderSettings.ambientGroundColor=Color.Lerp(new Color(.35f,.32f,.21f),new Color(.16f,.096f,.085f),deep);
   fill.enabled=!direct;fill.intensity=.27f+.092f*deep;
  }
  float focus=paused?.08f:act=="Read"?.58f:1;
  boughs.volume=(line4<8?0:.132f*(1-deep*.76f))*focus;
  gale.volume=.095f*(1-still)*focus;
  fireSound.volume=(line4>=10&&act!="Camp"?.45f:0)*focus;
  bool lit=line4>=10&&act!="Camp";
  valley["fire"].gameObject.SetActive(lit);
  valley.flame.intensity=(2.86f+.23f*Mathf.Sin(northTime*21)+.09f*Mathf.Sin(northTime*36))*(line4>=32&&line4<44?.62f:1);
  valley.flame.enabled=lit&&!direct;
 }
 void Pose4(int i,Vector3 point,float facing,float walk=0,float duck=0,float swing=0){
  var h=party[i];h.root.gameObject.SetActive(true);
  h.root.position=point;h.root.rotation=Quaternion.Euler(0,facing,0);
  h.Pose(four.Free?phase+i:northTime*12+i,walk,duck,0,swing,act=="Read"&&four.Current.speaker==names[i],false);
  h.armR.Find("gear").gameObject.SetActive(i==0);
 }
 void Team4(){
  for(int i=0;i<3;i++){
   int slot=(i-leader+3)%3;
   Vector2 q=slot==0?Here:escorts[slot];
   Vector3 p=World.Ground(q.x,q.y);
   float yaw=slot==0||locomotion[slot]>.5f?heading:Mathf.Atan2(side-q.x,z-q.y)*Mathf.Rad2Deg;
   Pose4(i,p+Vector3.up*(slot==0?altitude:0),yaw,paused?0:slot==0?stride:locomotion[slot],slot==0?crouch:0,slot==0&&four.Roam?SwingPose:0);
  }
 }
 void Bridge4(ref Vector3 eye,ref Vector3 aim,ref float lens){
  bool walking=act=="Bridge",casting=act=="Cast",crossing=act=="Cross";
  if(walking)Team4();
  else{
   Pose4(0,World.Ground(1.08f,660.54f),-12);
   Pose4(1,World.Ground(-1.21f,660.68f),15);
   Pose4(2,Passage.Base,0);
   aim=Passage.Base+V(0,1.16f,2);eye=Passage.Base+V(2.41f,2.75f,-4.4f);
   if(!casting&&!crossing&&line4>=4){
    var h=party[line4==4?1:2].root;
    aim=h.position+Vector3.up*1.44f;eye=aim+h.forward*2.31f+h.right*.71f;lens=43;
   }
  }
  passage.Draw(casting?elapsed:crossing?10:0,casting,subdued,ref eye,ref aim,ref lens);
  party[2].armR.Find("gear").gameObject.SetActive(false);
  if(crossing){
   for(int i=0;i<3;i++){
    int order=i==0?0:i==2?1:2;
    float u=Ramp(elapsed-.82f*order,0,2.73f);
    float x=(i==0?1.08f:i==1?-1.21f:0)*(1-u);
    float depth=Mathf.Lerp(i==2?661.6f:660.54f,667.66f,u);
    Pose4(i,World.Ground(x,depth),0,u>0&&u<1?28:0);
    party[i].root.gameObject.SetActive(depth<666.4f);
   }
   aim=passage.Gate;eye=Vector3.Lerp(Passage.Base+V(2.02f,2.06f,-2.42f),aim-V(0,0,.67f),Ramp(elapsed,1.6f,4.59f));
  }
 }
 void Farms4(ref Vector3 eye,ref Vector3 aim){
  Team4();
  float dt=paused?0:Time.deltaTime;
  for(int i=0;i<3;i++){
   var f=valley.farmers[i];
   f.Pose(northTime*2,0,0,0,0,false,false);
   if(Vector3.Distance(f.root.position,party[leader].root.position)<12){
    f.root.LookAt(party[leader].root.position);
    f.armL.localRotation=Quaternion.Euler(-63,0,-121+Mathf.Sin(northTime*6)*18);
   }
   var sheep=valley["sheep"+i];
   bool found=(four.Sheep&(1<<i))!=0;
   if(found){
    float a=heading*Mathf.Deg2Rad;
    Vector2 dest=Here-new Vector2(Mathf.Sin(a),Mathf.Cos(a))*(2.05f+i*.74f)+new Vector2((i-1)*.88f,0);
    Vector3 wanted=four.Fed?Floor4(3+i*1.51f,109.88f):World.Ground(dest.x,dest.y);
    if(!four.Fed&&Vector3.Distance(wanted,sheep.position)>18)sheep.position=party[leader].root.position;
    var q=Vector3.MoveTowards(sheep.position,wanted,(four.Fed?9:7.9f)*dt);
    if((q-sheep.position).sqrMagnitude>.0001f)sheep.rotation=Quaternion.LookRotation(q-sheep.position);
    sheep.position=q;
   }else sheep.rotation=Quaternion.Euler(0,139+41*i+Mathf.Sin(northTime*2+i)*18,0);
  }
  float haul=act=="Haul"?blend4:act=="Cart"||!valley.root.gameObject.activeSelf||line4<9||act=="Read"&&line4==9?0:1;
  var cart=valley["cart"];
  cart.position=Vector3.Lerp(Floor4(4.25f,25)-Vector3.up*.25f,Floor4(1.11f,26.74f),haul);
  cart.rotation=Quaternion.Euler(0,-21*(1-haul),19*(1-haul));
  float fix=act=="Repair"?blend4:act=="Herd"||four.Fed?1:0;
  valley["dam"].rotation=Quaternion.Euler(0,0,-24*(1-fix));
  valley["wheel"].Rotate(0,0,-42*fix*dt,Space.Self);
  if(act=="Haul"||act=="Repair"){
   bool haulCart=act=="Haul";
   aim=(haulCart?cart.position:valley["dam"].position)+Vector3.up*.76f;
   eye=aim+V(3.44f,1.65f,-4.45f);
   for(int i=0;i<3;i++){
    Vector3 pos=haulCart?cart.position+V((i-1)*.73f,0,-2.32f):Floor4(-6.37f+.75f*i,58.26f);
    Pose4(i,World.Ground(pos.x,pos.z),0,10,.32f);
    party[i].armL.localRotation=Quaternion.Euler(-84,0,-7);
    party[i].armR.localRotation=Quaternion.Euler(-87,0,7);
    party[i].armR.Find("gear").gameObject.SetActive(false);
   }
  }
  if(act=="Gift"){aim=Floor4(3.38f,108.66f)+Vector3.up;eye=aim+V(4.7f,1.9f,-5);}
  if(act=="Read"){aim=Floor4(.8f,10)+Vector3.up;eye=Floor4(-3.65f,-5)+V(0,4.38f,0);}
 }
 void Camp4(ref Vector3 eye,ref Vector3 aim){
  bool late=line4>=33;
  bool watch=act=="Watch"||act=="End";
  bool seated=line4<19||line4>=45;
  for(int i=0;i<3;i++){
   Vector3 off=i==0?V(-1.65f,0,-.92f):i==1?V(1.57f,0,-.73f):V(.21f,0,1.83f);
   if(late&&i==2)off=V(.09f,0,3.64f);
   if(late&&i==1&&line4<=37)off=V(-2.07f,0,-1.81f);
   float yaw=i==2&&late?line4==40?161:0:Mathf.Atan2(-off.x,-off.z)*Mathf.Rad2Deg;
   float duck=seated&&!(late&&i==2)?1:0;
   Pose4(i,firePos+off,yaw,0,duck);
   var h=party[i];
   h.armR.Find("gear").gameObject.SetActive(false);
   if(duck>.1f){
    h.left.localRotation=Quaternion.Euler(-69,0,-11);h.right.localRotation=Quaternion.Euler(-57,0,14);
    h.armL.localRotation=Quaternion.Euler(-49,0,0);h.armR.localRotation=Quaternion.Euler(-58,0,0);
   }
  }
  if(line4>=11&&line4<=18){
   if(line4<15){
    var twig=valley["torch"];twig.gameObject.SetActive(true);
    twig.localScale=V(.39f,.39f,.44f);
    twig.position=Palm(party[1]);
    twig.rotation=Quaternion.Euler(20+14*Mathf.Sin(northTime*3),northTime*50,0);
   }
   var holder=party[line4<17?2:1];
   holder.armL.localRotation=Quaternion.Euler(-79,0,-12);
   holder.armR.localRotation=Quaternion.Euler(-79,0,12);
  }
  aim=firePos+V(0,1,0);eye=aim+V(1.19f,1.18f,-5.36f);
  if(!watch&&act=="Read"){
   int i=System.Array.IndexOf(names,four.Current.speaker);
   if(i>=0){
    var h=party[i];aim=h.head.position-Vector3.up*.18f;
    eye=aim+h.root.forward*2.24f+h.root.right*.96f+Vector3.up*.21f;
   }
  }
  if(line4==39||watch){
   aim=Floor4(0,172)+Vector3.up*6;
   eye=firePos+V(3.7f,3.12f,-4.9f);
  }
 }
 void FourthView(){
  Weather4();
  Vector3 focus=World.Ground(side,z),eye=focus+V(0,2,-5),aim=focus+Vector3.up;
  float lens=60;
  if(four.Free)Orbit(focus,ref eye,ref aim);
  if(line4<8)Bridge4(ref eye,ref aim,ref lens);
  else{
   for(int i=0;i<3;i++)valley["slab"+i].gameObject.SetActive(false);
   valley["torch"].gameObject.SetActive(false);
   valley.dragon.gameObject.SetActive(line4>=19);
   if(line4<10||act=="Camp")Farms4(ref eye,ref aim);
   else{
    if(line4>=19)Dragon4();
    if(line4<19||line4>=33)Camp4(ref eye,ref aim);
    else Battle4(ref eye,ref aim,ref lens);
   }
  }
  if(Weaving){
   CastPose();
   RitualCamera(RitualOrigin,ref eye,ref aim,ref lens);
  }
  for(int i=0;i<3;i++)Shader.SetGlobalVector(i==0?"_FeetA":i==1?"_FeetB":"_FeetC",party[i].root.position);
  cam.fieldOfView=lens;cam.transform.position=eye;cam.transform.LookAt(aim);fill.transform.rotation=cam.transform.rotation;
  dome.gameObject.SetActive(false);
  DrawInk(four.Roam,party[leader].root.position);
 }
}
}
