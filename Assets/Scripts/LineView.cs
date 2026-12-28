using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 float Climbing=>cue=="Climb"?fx:paragraph==109?1:0;
 float LineOrb {
  get{
   if(cue=="HatchFx"||cue=="GuideLightFx")return Ramp(fx,0,.61f);
   if(paragraph==112&&cue!="Hatch"||paragraph>112&&paragraph<119)return 1;
   if(paragraph==119)return 1-Ramp(timeInStep,.1f,1.4f);
   if(paragraph==125&&cue=="Read"||paragraph>=126&&paragraph<=135)return .89f;
   if(paragraph==136)return cue=="PlaqueFx"?1-Ramp(fx,0,.6f):cue=="Read"?0:.89f;
   return 0;
  }
 }
 float OpenSeal=>cue=="Seal"?Ramp(fx,.19f,.87f):hike.ArchOpen?1:0;
 float ReduceRock=>cue=="BoulderFx"?Ramp(fx,.13f,.78f):paragraph>=150||paragraph==149&&cue=="Read"?1:0;
 float ThrowRock=>cue=="TossFx"?Ramp(fx,.32f,.96f):hike.StoneCleared?1:0;
 bool WalkingHura=>OnFootway&&(hike.Walking||paragraph==149&&cue!="Dismount"||paragraph==150&&cue!="Read");
 static float Jumper(float value)=>Mathf.Sin(Mathf.PI*value);
 void LinePose(int i,ref Vector3 p,ref float yaw,ref float gait,ref float duck){
  if(hike.Walking&&!OnFootway)return;
  if(Rising){
   if(cue=="Climb")LadderPose(i,ref p,ref yaw,ref gait);
   else yaw=180;
   return;
  }
  // Keep feet at their actual positions in the ring and at the platform.
  // The voice-over and hand poses never move a party through a closed door.
  if(!InCar){
   if(InRing){
    yaw=paragraph<120?Quaternion.LookRotation(UnitBase-p).eulerAngles.y:
        cue=="Leave"||cue=="LeaveFx"?180:0;
    if(i==0&&paragraph==112)duck=.78f;
    if(i==1&&cue=="UnwrapFx")duck=Jumper(fx);
   }else if(paragraph>=136){
    yaw=90;
    if(i==2&&paragraph==136)duck=cue=="PlaqueFx"?Ramp(fx,0,.44f):cue=="Read"?1:0;
   }
   return;
  }
  Vector3 aboard=Deck+V(i==0?.43f:i==1?-1.27f:1.28f,.036f,i==0?1.36f:i==1?-1.13f:-1.98f);
  if(cue=="BoardFx"){
   float u=Ramp(fx,.139f*i,.72f+.139f*i);
   p=BoardPath(railStarts[i],aboard,u);
   yaw=90*(1-u);gait=23*Jumper(u);return;
  }
  if(WalkingHura&&i==1){
   if(hike.Walking)return;
   if(cue=="DismountFx"||cue=="RemountFx"){
    float u=fx;
    p=(cue=="DismountFx"?Vector3.Lerp(aboard,transferTo,u):Vector3.Lerp(transferFrom,aboard,u))
       +Vector3.up*(.78f*Jumper(u));
   }else p=World.Ground(side,z);
   yaw=cue=="DismountFx"?-76:cue.StartsWith("Remount")?99:59;
   duck=cue=="TossFx"?.87f*Jumper(Ramp(fx,0,.48f)):0;return;
  }
  p=aboard;float rock=.015f*TrainSpeed*Mathf.Sin(10*travelClock);
  duck=.1f+.1f*Mathf.Abs(rock);yaw=i==0?7:i==1?16:-16;
  if(OnFootway&&i!=1)yaw=-33;
  if(paragraph>=152)yaw=7;
 }
 void LineAtmosphere(){
  float vol=paused||overview?.11f:cue=="Read"?.57f:1;
  float s=InCar?7200+DistanceOnRail:ahead;
  float open=InRing?Ramp(Vector2.Distance(Here,new Vector2(0,8080)),19,25):
   AtLine?Ramp(s,7041,7069)*(1-Ramp(s,7210,7240))+Ramp(s,8364,8428):0;
  if(cue=="LeaveFx")open=Ramp(fx,.19f,.62f);
  float night=1-open;
  RenderSettings.ambientSkyColor=Color.Lerp(new Color(.23f,.28f,.36f),new Color(.624f,.68f,.735f),open);
  RenderSettings.ambientEquatorColor=RenderSettings.ambientSkyColor*.77f;
  RenderSettings.ambientGroundColor=RenderSettings.ambientSkyColor*.6f;
  RenderSettings.fogColor=cam.backgroundColor=Color.Lerp(new Color(.053f,.084f,.116f),new Color(.57f,.618f,.655f),open);
  RenderSettings.fogDensity=Mathf.Lerp(InRing?.0057f:.0036f,InCar?.013f:.022f,night);
  Shader.SetGlobalFloat("_Storm",.19f);Shader.SetGlobalFloat("_Night",night*.76f);
  Shader.SetGlobalColor("_Day",Color.Lerp(new Color(.65f,.74f,.82f),new Color(.94f,.947f,.968f),open));
  sun.intensity=.143f+open*.771f;sun.color=new Color(1,.872f,.718f);sun.transform.rotation=Quaternion.Euler(23,61,0);
  fill.intensity=.221f;cam.farClipPlane=InRing?730:AtLine?440:106;
  boughs.volume=gale.volume=drizzle.volume=fireSound.volume=waterSound.volume=0;
  lineAir.volume=vol*(Rising?.08f:InRing?.05f+.31f*open:.24f+.39f*TrainSpeed/21);
  traction.volume=InCar?vol*Levitation*(.17f+.5f*TrainSpeed/21):0;
  traction.pitch=.72f+.94f*TrainSpeed/21;
  if(turbines){
   turbines.volume=InRing?vol*.43f*(1-.91f*open):0;shaftWind.volume=0;
   turbines.pitch=InRing&&!hike.Powered?.834f+.07f*Mathf.Sin(4*travelClock):1;
  }
  if(rotor)rotor.volume=Rising?vol*(.45f-.22f*Climbing):0;
  var near=party[leader].root.position;
  guideLamp.enabled=railLamp.enabled=!direct;
  guideLamp.transform.position=near+V(1.74f,Rising?1.86f:3.19f,2.39f);
  guideLamp.intensity=1.46f+night;
  railLamp.transform.position=InCar?Deck+V(-1.27f,1.45f,3.31f):near+V(-2.17f,2.94f,-2.74f);
  railLamp.intensity=InCar?3.28f:1.89f;
  reach.caseGlow.enabled=false;
  reach.orb.intensity=orbLevel*(subdued?1.97f:3.64f);
  reach.orb.transform.position=mote+V(0,.14f,0);
 }
 void ViewLine(){
  LineAtmosphere();
  var h=party[1];var rey=party[0];var lens=Part("heat");
  var hand=reach["lens"];var bag=Part("carrier");
  bag.gameObject.SetActive(Rising);
  if(Rising){
   bag.position=h.root.TransformPoint(V(0,1.1f,.331f));bag.rotation=h.root.rotation;
  }
  if(cue=="Climb"){
   for(int i=0;i<3;i++){
    var a=party[i];float step=Mathf.Sin(6.57f*timeInStep+i*2.1f);
    a.left.localRotation=Quaternion.Euler(-18+18*step,0,0);
    a.right.localRotation=Quaternion.Euler(-18-18*step,0,0);
    a.armR.localRotation=Quaternion.Euler(-122+31*step,0,6);
    a.armL.localRotation=i==1?Quaternion.Euler(-55,32,-23):Quaternion.Euler(-122-31*step,0,-6);
    a.head.localRotation=Quaternion.Euler(i==1&&step<-.54f?24:-12,0,0);
   }
  }
  bool tool=cue=="UnwrapFx"||paragraph==113||paragraph==112&&cue=="Read"||paragraph==149&&!hike.Walking&&!cue.StartsWith("Dismount");
  if(tool)h.armL.localRotation=Quaternion.Euler(-72,0,-13);
  var pouch=reach["pouch"];pouch.position=h.root.TransformPoint(V(-.304f,.863f,.103f));pouch.rotation=h.root.rotation;pouch.localScale=Vector3.one*1.26f;
  hand.position=tool?Palm(h):h.root.TransformPoint(V(.32f,.83f,.113f));hand.rotation=h.root.rotation;
  for(int i=0;i<3;i++){
   var tag=reach.passes[i];var wearer=party[i].root;tag.gameObject.SetActive(true);
   tag.position=wearer.TransformPoint(V(0,1.244f,.226f));tag.rotation=wearer.rotation*Quaternion.Euler(-90,0,0);
  }
  if(InRing)RelayRepair();
  if(AtLine)TrainView();
  if(tool)hand.rotation=Quaternion.LookRotation(focusTreasure-hand.position);
  lens.gameObject.SetActive(Rising&&Climbing<.42f||AtLine&&ReduceRock>.63f);
  lens.position=hand.TransformPoint(V(.105f,.066f,.056f));lens.rotation=hand.rotation*Quaternion.Euler(0,-90,0);
  lens.localScale=Vector3.one*(Rising?1-Ramp(Climbing,.15f,.42f):.86f+.37f*Mathf.Sin(travelClock*16));
  if(lens.gameObject.activeSelf&&!Rising&&paragraph<151){
   reach.caseGlow.enabled=!direct;reach.caseGlow.transform.position=lens.position+Vector3.up*.094f;
   reach.caseGlow.color=new Color(1,.045f,.014f);reach.caseGlow.intensity=.64f*lens.localScale.x;
  }
  if(cue=="RefitFx"||cue=="Reboot"){
   reach.caseGlow.enabled=!direct;reach.caseGlow.color=new Color(1,.49f,.095f);
   reach.caseGlow.transform.position=UnitBase+Vector3.up*1.27f;
   reach.caseGlow.intensity=cue=="RefitFx"?Ramp(fx,.54f,.82f)*3.7f:3.7f*(1-Ramp(fx,.36f,1));
  }
  if(paragraph==115)h.armR.localRotation=Quaternion.Euler(-122,47,25);
  if(paragraph==117)rey.armL.localRotation=Quaternion.Euler(-75,-28,-32);
  if(paragraph==124)rey.armR.localRotation=Quaternion.Euler(-94,0,19+13*Mathf.Sin(timeInStep*4));
  if(paragraph==132)h.head.localRotation=Quaternion.Euler(28,0,0);
  if(cue=="PlaqueFx")party[2].armR.localRotation=Quaternion.Euler(-51,0,28*Mathf.Sin(fx*4));
  if(cue=="PanelFx"||paragraph==140)rey.armR.localRotation=Quaternion.Euler(-79,0,22);
 }
 void RelayRepair(){
  reach["grille"].position=Station(0,3.62f,16.1f);
  consoleLight.intensity=direct?0:hike.Powered?4.18f:1.83f+.223f*Mathf.Cos(travelClock*7);
  shaftLight.intensity=direct?0:2.09f;
  var lid=Part("lid");var cylinder=Part("core");var charge=Part("charge");var wrap=Part("wrap");
  float open=cue=="HatchFx"?Ramp(fx,.23f,.87f):paragraph>=113||paragraph==112&&cue!="Hatch"?1:0;
  float give=cue=="UnwrapFx"?Ramp(fx,.12f,.87f):paragraph>=113||paragraph==112&&cue=="Read"?1:0;
  float expandUnit=cue=="RefitFx"?Ramp(fx,.05f,.406f):hike.Powered?1:0;
  float sink=cue=="RefitFx"?Ramp(fx,.45f,.79f):hike.Powered?1:0;
  lid.rotation=Quaternion.Euler(-84*open*(1-(cue=="Reboot"?Ramp(fx,0,.74f):paragraph>=114?1:0)),0,0);
  var h=party[1];var a=party[2];var r=party[0];
  if(cue=="UnwrapFx")h.armR.localRotation=Quaternion.Euler(-71*Jumper(fx),0,21);
  if(paragraph==112&&open>.02f)a.armR.localRotation=Quaternion.Euler(-64,0,18);
  Vector3 pos=Vector3.Lerp(h.root.TransformPoint(V(-.22f,1.02f,.35f)),UnitBase,give)+Vector3.up*(.27f*Jumper(give)+.311f*Jumper(expandUnit)-2.57f*sink);
  bool visible=give>0&&sink<.992f;
  cylinder.gameObject.SetActive(visible);charge.gameObject.SetActive(visible);
  cylinder.position=charge.position=pos;cylinder.localScale=charge.localScale=Vector3.one*Mathf.Lerp(.115f,1,expandUnit);
  wrap.gameObject.SetActive(cue=="UnwrapFx"&&give<.94f);wrap.position=pos;
  wrap.localScale=V(1,1-Ramp(give,.39f,.94f),1);
  focusTreasure=pos+Vector3.up*(1.22f*cylinder.localScale.x);
  bool chart=paragraph==118&&cue!="Branch";
  var plan=reach["chart"];plan.gameObject.SetActive(chart);
  if(chart){
   plan.position=r.root.TransformPoint(V(0,1.11f,.61f));plan.rotation=r.root.rotation*Quaternion.Euler(-31,0,0);plan.localScale=Vector3.one*1.21f;
   r.armL.localRotation=Quaternion.Euler(-66,0,-14);r.armR.localRotation=Quaternion.Euler(-66,0,14);
  }
  Part("curtainA").position=Station(-2.63f*OpenSeal,0,96.71f);Part("curtainB").position=Station(2.63f*OpenSeal,0,96.71f);
  if(paragraph>=120){
   guideLamp.transform.position=Station(0,3.82f,92.97f);guideLamp.intensity=4.2f;
  }
 }
 void TrainView(){
  var handle=Part("lever");var idle=Part("idle");var rock=Part("block");
  PlaceCar();handle.position=Deck+V(.78f,1.119f,2.32f);
  handle.rotation=Quaternion.Euler(hike.HoldBrake?-32*Ramp(fx,0,.43f):cue=="Lift"?33*Ramp(fx,0,.63f):TrainSpeed*1.63f,0,0);
  idle.position=Deck+V(-2.482f,.106f,-.43f);
  idle.localScale=Vector3.one*(paragraph<141?.65f+.36f*Mathf.Sin(travelClock*4):1);
  if(InCar){
   party[0].armR.localRotation=Quaternion.Euler(-93-11*hike.Speed/21,0,12);
   if(paragraph>=146&&paragraph<=150)party[0].head.localRotation=Quaternion.Euler(13,-32,0);
  }
  float u=ThrowRock;
  var start=RailPoint(0,Mathf.Lerp(-.121f,-1.018f,ReduceRock),651.6f);
  if(cue=="TossFx")party[1].armR.localRotation=Quaternion.Euler(-111*Jumper(fx),0,26);
  var hand=party[1].armR.TransformPoint(V(0,-.61f,.05f));
  var collect=cue=="TossFx"?Ramp(fx,0,.32f):hike.StoneCleared?1:0;
  rock.localScale=Vector3.one*Mathf.Lerp(1,.054f,ReduceRock);
  rock.rotation=Quaternion.Euler(u*741,u*361,172*u);
  var origin=Vector3.Lerp(start,hand,collect)+Vector3.up*(.44f*Jumper(collect));
  rock.position=Vector3.Lerp(origin,RailPoint(6.72f,-1.29f,653.6f),u)+Vector3.up*(2.21f*Jumper(u));
  focusTreasure=rock.position;
 }
}
}
