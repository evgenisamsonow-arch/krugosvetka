using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 static Vector3 Caretaker=>Tunnel(-2.49f,1.54f,267.46f);
 static Vector3 Socket=>Tunnel(2.5f,.432f,291);
 bool OnLadder=>cue=="Rungs";
 bool AtPanel=>paragraph==101&&!hike.Walking||paragraph>=102&&paragraph<=104;
 bool AtKeeper=>!hike.Walking&&(paragraph>=84&&paragraph<=96||paragraph>=105&&cue!="End");
 float Descent=>cue=="Rungs"?fx:0;
 float Wake=>paragraph<85?0:paragraph>85||cue=="Read"?1:cue=="InspectFx"?Ramp(fx,.24f,.52f):0;
 float Stow=>hike.CellPacked?1:cue=="BundleFx"?Ramp(fx,.43f,.96f):0;
 float Compress=>paragraph>103||paragraph==103&&cue=="Read"?1:cue=="ReduceFx"?Ramp(fx,.14f,.84f):0;
 bool ShowingToken=>paragraph>=90&&paragraph<=96&&cue!="PassKey";
 float TokenDraw=>ShowingToken?(cue=="PassKeyFx"?Ramp(fx,0,.66f):1):0;
 Vector3 ClampAt(int sign)=>Socket+V(sign*1.46f,.798f,0);
 void ServicePose(int i,ref Vector3 p,ref float yaw,ref float gait,ref float duck){
  if(hike.Walking)return;
  if(OnLadder){LadderPose(i,ref p,ref yaw,ref gait);return;}
  if(paragraph<78){yaw=90;return;}
  if(AtKeeper){
   if(i==0&&ShowingToken)duck=TokenDraw*.9f;
   yaw=Quaternion.LookRotation(Caretaker-p).eulerAngles.y;
  }else if(AtPanel){
   yaw=Quaternion.LookRotation(Socket+Vector3.up-p).eulerAngles.y;
   if(i==1&&cue=="BundleFx")duck=.9f*Jumper(fx);
  }else if(paragraph>=97)yaw=0;
 }
 void ViewService(){
  float t=travelClock,vol=paused||overview?.14f:cue=="Read"?.6f:1;
  float descent=OnLadder?Descent:1;
  waterSound.volume=fireSound.volume=drizzle.volume=boughs.volume=gale.volume=0;
  drain.volume=.38f*vol*descent*(1-.81f*Ramp(Chainage,250,275));
  rotor.volume=vol*(.07f+.26f*descent+.24f*Ramp(Chainage,249,281));
  rotor.pitch=.8f+.19f*descent+.06f*Ramp(Chainage,248,281)-.18f*Compress;
  Shader.SetGlobalFloat("_Night",.77f);Shader.SetGlobalFloat("_Storm",0);
  Shader.SetGlobalColor("_Day",new Color(.69f,.76f,.87f));
  RenderSettings.ambientSkyColor=new Color(.26f,.32f,.4f);
  RenderSettings.ambientEquatorColor=new Color(.19f,.214f,.265f);
  RenderSettings.ambientGroundColor=new Color(.14f,.15f,.19f);
  cam.backgroundColor=RenderSettings.fogColor=new Color(.043f,.072f,.09f);
  RenderSettings.fogDensity=.036f;cam.farClipPlane=98;
  sun.intensity=.12f;fill.intensity=.21f;
  for(int i=0;i<vault.Length;i++){
   var lamp=vault[i];
   if(i==14)lamp.transform.position=party[0].root.position+V(.86f,2.3f,1.04f);
   lamp.enabled=!direct&&(i!=14||OnLadder)&&Mathf.Abs(lamp.transform.position.z-z)<37;
   lamp.intensity=(i<8?3.34f:i==14?2.2f:2.51f)*(.96f+.03f*Mathf.Sin(t*6+i));
  }
  if(OnLadder)for(int i=0;i<3;i++){
   var a=party[i];
   float amp=1-Ramp(Descent,.822f+.079f*i,.925f+.034f*i);
   float beatArm=Mathf.Sin(timeInStep*8.45f+i*.713f);
   a.armL.localRotation=Quaternion.Euler((-118+37*beatArm)*amp,0,-9*amp);
   a.armR.localRotation=Quaternion.Euler((-118-37*beatArm)*amp,0,9*amp);
   a.left.localRotation=Quaternion.Euler((-17-16*beatArm)*amp,0,0);
   a.right.localRotation=Quaternion.Euler((-17+16*beatArm)*amp,0,0);
   a.head.localRotation=Quaternion.Euler(17*amp,0,0);
  }
  if(paragraph==83)party[0].armR.localRotation=Quaternion.Euler(-117,0,20);
  if(cue=="Farewell")party[0].head.localRotation=Quaternion.Euler(24*Mathf.Sin(Mathf.PI*Ramp(fx,.39f,.87f)),0,0);
  var lens=reach["lens"];var h=party[1];var pouch=reach["pouch"];
  pouch.position=h.root.TransformPoint(V(-.304f,.863f,.103f));pouch.rotation=h.root.rotation;
  pouch.localScale=Vector3.one*1.26f;
  bool tool=paragraph==103||paragraph==104&&cue!="Read"&&(!AtPanel||fx<.22f);
  if(tool)h.armL.localRotation=Quaternion.Euler(-79,0,-13);
  lens.position=tool?Palm(h):h.root.TransformPoint(V(.32f,.83f,.113f));lens.rotation=h.root.rotation;
  if(ShowingToken)party[0].armL.localRotation=Quaternion.Euler(-92*TokenDraw,0,-16*TokenDraw);
  for(int i=0;i<3;i++){
   var badge=reach.passes[i];var wearer=party[i].root;
   badge.gameObject.SetActive(true);
   var chest=wearer.TransformPoint(V(0,1.248f,.229f));
   badge.position=i!=0?chest:Vector3.Lerp(chest,Palm(party[0])+Vector3.up*.107f,TokenDraw);
   badge.rotation=wearer.rotation*Quaternion.Euler(-90,0,0);
  }
  float inspect=cue=="InspectFx"?Ramp(fx,0,.41f)*(1-Ramp(fx,.75f,1)):0;
  mote=Vector3.Lerp(mote,Caretaker+V(-.46f,.11f,-.56f),inspect);
  reach.orb.transform.position=mote+V(0,.13f,0);reach.orb.intensity=orbLevel*(subdued?2.31f:3.83f);
  WardenPose();CorePose();
 }
 void WardenPose(){
  float t=travelClock;
  var head=reach["srv.head"];var eye=reach["srv.eye"];
  float point=paragraph==96?Ramp(timeInStep,0,.86f):0;
  float off=paragraph>=107?(cue=="Farewell"?Ramp(fx,.72f,.94f):1):0;
  float talk=cue=="Read"&&beat.speaker=="Смотритель"?Mathf.Sin(t*12)*2.2f:0;
  float snap=cue=="InspectFx"?-13*Mathf.Sin(Mathf.PI*Ramp(fx,.26f,.61f)):0;
  head.rotation=Quaternion.Euler(-29*(1-Wake)+snap+talk-8*off,-21*Wake+4*Mathf.Sin(t)*Wake-34*point,7*(1-Wake));
  eye.position=head.TransformPoint(V(-.103f,.191f,-.325f));eye.rotation=head.rotation;
  float pulse=.54f+.35f*Wake+.09f*Mathf.Sin(t*5.3f);
  if(cue=="Farewell")pulse=fx<.16f||fx>.32f&&fx<.5f?.13f:1;
  eye.localScale=Vector3.one*Mathf.Lerp(pulse,.17f,off);
  reach["srv.right"].rotation=Quaternion.Euler(3*Wake-28*point,-109*point,12*point);
  reach.caseGlow.color=new Color(.09f,.91f,1);
  reach.caseGlow.transform.position=eye.position+head.forward*-.19f;
  reach.caseGlow.intensity=eye.localScale.x*.44f;
 }
 void CorePose(){
  float t=travelClock;
  for(int i=0;i<2;i++){
   int sign=i==0?-1:1;
   Transform bar=reach[i==0?"srv.left":"srv.rightClamp"];
   bool busy=i==0?cue=="PortFx":cue=="StarboardFx";
   float release=busy?Ramp(fx,.23f,.84f):(i==0?hike.LeftOpen:hike.Released)?1:0;
   bar.rotation=Quaternion.Euler(-78*release,0,-sign*18*release);
   bar.position=ClampAt(sign)+V(sign*.32f,-.26f,0)*release;
   if(busy){
    var hero=party[i+1];
    hero.armR.localRotation=Quaternion.Euler(-98+42*release,0,16);
    hero.armL.localRotation=Quaternion.Euler(-84+39*release,0,-12);
    hero.head.localRotation=Quaternion.Euler(17,0,0);
   }
  }
  var core=reach["srv.core"];var led=reach["srv.charge"];
  var wrap=reach["srv.wrap"];var heat=reach["srv.heat"];
  var h=party[1];var lens=reach["lens"];
  bool bundling=cue=="BundleFx";
  if(bundling){
   h.armR.localRotation=Quaternion.Euler(-91+104*Stow,0,35);
   h.head.localRotation=Quaternion.Euler(28*(1-Stow),-14,0);
  }
  float reachHand=bundling?Ramp(fx,.26f,.48f):0;
  float shrunk=Compress,sz=Mathf.Lerp(1,.115f,shrunk);
  Vector3 rest=Socket+V(0,hike.Released?.063f:0,0);
  if(cue=="ReduceFx")rest+=V(Mathf.Sin(91*t),Mathf.Cos(97*t),0)*(.018f*Mathf.Sin(fx*Mathf.PI));
  var hand=h.armR.TransformPoint(V(.02f,-.653f,.05f));
  var pack=h.root.TransformPoint(V(0,1,-.265f));
  var anchor=Vector3.Lerp(rest,hand,reachHand)+Vector3.up*(.34f*Mathf.Sin(reachHand*Mathf.PI));
  anchor=Vector3.Lerp(anchor,pack,Stow)+V(0,.88f*Mathf.Sin(Stow*Mathf.PI),0);
  core.position=anchor;core.localScale=Vector3.one*sz;
  led.position=anchor+Vector3.up*(sz*.059f*Mathf.Sin(t*2));led.localScale=core.localScale;
  focusTreasure=anchor+Vector3.up*(1.2f*sz);
  core.gameObject.SetActive(!hike.CellPacked);led.gameObject.SetActive(!hike.CellPacked);
  wrap.gameObject.SetActive(bundling);wrap.position=anchor;
  wrap.localScale=V(1,Ramp(fx,.23f,.57f),1);
  heat.gameObject.SetActive(cue=="ReduceFx"&&fx>.7f||paragraph==103&&cue=="Read"||bundling&&fx<.53f);
  heat.position=lens.TransformPoint(V(.104f,.064f,.052f));heat.rotation=lens.rotation*Quaternion.Euler(0,-90,0);
  heat.localScale=Vector3.one*(.67f+.43f*Mathf.Sin(t*22));
  if(cue=="ReduceFx"){
   lens.rotation=Quaternion.LookRotation(focusTreasure-lens.position);
   heat.position=lens.TransformPoint(V(.104f,.064f,.052f));heat.rotation=lens.rotation*Quaternion.Euler(0,-90,0);
  }
  if(heat.gameObject.activeSelf){
   reach.caseGlow.transform.position=heat.position+lens.right*.086f;
   reach.caseGlow.color=new Color(1,.044f,.016f);
   reach.caseGlow.intensity=.48f*heat.localScale.x;
  }
 }
 void ServiceCamera(ref Vector3 eye,ref Vector3 aim,ref float lens){
  lens=64;
  if(hike.Walking){
   Orbit(World.Ground(side,z),ref eye,ref aim);
   return;
  }
  lens=55;
  if(paragraph<78&&!OnLadder){
   eye=Station(2.75f,2.4f,12.4f);aim=party[leader].root.position+Vector3.up;
  }else if(OnLadder){
   aim=party[leader].root.position+V(.03f,1.05f,0);
   eye=Tunnel(2.27f,aim.y-ServiceRoute.Floor+1.12f,3.41f);
  }else if(cue=="End"){
   eye=Tunnel(-1.88f,1.77f,7.84f);aim=Tunnel(-1.6f,1.2f,2.41f);
  }else if(AtKeeper){
   float close=cue=="InspectFx"||beat.speaker=="Смотритель"||paragraph==107?1:0;
   eye=Vector3.Lerp(Tunnel(-2.06f,2.32f,263.89f),Tunnel(-2.21f,1.79f,265.71f),close);
   aim=Caretaker+V(.37f*(1-close),.18f*close,-.19f);
   if(ShowingToken&&paragraph<=91){eye=Tunnel(-2.18f,1.67f,266.86f);aim=party[0].root.position+V(-.48f,1.11f,.18f);}
   if(paragraph==96){eye=Tunnel(-2.59f,2.44f,264.25f);aim=Tunnel(-.06f,1.67f,268.56f);lens=70;}
  }else if(AtPanel){
   eye=Tunnel(-.33f,2.63f,286.48f);aim=Socket+V(0,1.34f,0);
   if(cue=="Port"||cue=="PortFx"||cue=="Starboard"||cue=="StarboardFx"){
    int sign=cue.StartsWith("Port")?-1:1;
    aim=ClampAt(sign)+V(.43f*sign,.19f,0);eye=aim+V(.64f*sign,.48f,-2.42f);
   }else if(paragraph>=103){
    float close=cue=="BundleFx"?Ramp(fx,0,.49f):0;
    eye=Vector3.Lerp(eye,Tunnel(-1.61f,2.02f,289.47f),close);
    aim=Vector3.Lerp(Socket+V(0,1.3f,0),Vector3.Lerp(party[1].root.position+V(0,1.44f,0),focusTreasure,.56f),Compress);
    lens=55-13*Compress+12*close;
    if(cue=="ReduceFx"||paragraph==103&&cue=="Read"){
     float detail=cue=="Read"?1:Ramp(fx,.76f,.97f);
     var device=reach["lens"];
     var overShoulder=device.position+device.right*.92f+Vector3.up*.35f+device.forward*.44f;
     eye=Vector3.Lerp(eye,overShoulder,detail);aim=Vector3.Lerp(aim,device.position+Vector3.up*.071f,detail);
     lens=Mathf.Lerp(lens,47,detail);
    }
   }
  }else if(paragraph>=97){
   eye=Tunnel(2.49f,1.76f,269.16f);aim=Socket+V(0,1.53f,0);lens=39;
  }else if(paragraph>=81){
   eye=Tunnel(.64f,2.12f,246.39f);aim=Tunnel(-1.67f,1.68f,261.6f);
  }else{
   eye=Tunnel(1.94f,1.84f,15.16f);aim=Tunnel(0,1.49f,12.82f);
  }
 }
 void ServiceInk(){
  if(orbLevel>0)ink.Globe(Num(mote),travelClock,orbLevel);
  if(cue=="ReduceFx")ink.LensBeam(Num(reach["lens"].TransformPoint(Vector3.forward*.224f)),Num(focusTreasure),fx*1.37f);
  if(cue=="InspectFx")ink.LensBeam(Num(mote),Num(reach["srv.eye"].position),fx*1.37f);
  foreach(var d in ServiceRoute.Breaks){
   if(Mathf.Abs(d-Chainage)>22)continue;
   ink.Frayed(Num(Tunnel(ServiceRoute.Center(5400+d)+.73f,.29f,d)),travelClock+d);
  }
 }
}
}
