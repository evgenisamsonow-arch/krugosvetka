using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 Vector3 mote,focusTreasure;
 float orbLevel;
 Vector3 CampPoint=>Reach.At(45);
 Vector3 Hoard=>Reach.At(2304,0,.879f);
 Vector3 Table=>Reach.At(2848,2.59f,.84f);
 Vector3 CenterNode=>Station(0,12,0);
 bool InPocket=>paragraph>=22&&paragraph<34;
 bool Working=>cue=="GemsFx"||cue=="BarsFx"||cue=="SealsFx"||cue=="StowFx"||cue=="ExpandFx";
 void NorthSky(){
  float s=ahead;
  float morning=1-Ramp(s,33,802),inside=Ramp(s,2203,2238)*(1-Ramp(s,2801,2829));
  float cold=Ramp(s,2806,2835);
  Sky(false,0,0);
  float volume=paused||overview?.16f:cue=="Read"?.67f:1;
  float waterfall=Ramp(s,1810,2185)*(1-.91f*Ramp(s,2204,2213))*(1-Ramp(s,2224,2450));
  waterSound.volume=volume*waterfall*.59f;waterSound.pitch=1-.24f*Ramp(s,2204,2220);
  boughs.volume=volume*.21f*morning;gale.volume=volume*(.17f+cold*.14f)*(1-inside*.938f);
  fireSound.volume=(paragraph==1?(cue=="PackFx"?1-fx:1):0)*.33f*volume;
  Shader.SetGlobalFloat("_Night",inside*.95f);Shader.SetGlobalFloat("_Dusk",morning*.27f);Shader.SetGlobalFloat("_Storm",cold*.85f);
  Shader.SetGlobalColor("_Day",Color.Lerp(Color.white,new Color(.58f,.63f,.79f),inside));
  float angle=Ramp(s,0,1820);
  sun.transform.rotation=Quaternion.Euler(18+40*angle,148-172*angle,0);
  sun.color=Color.Lerp(new Color(1,.827f,.59f),new Color(.82f,.89f,1),angle);
  sun.intensity=(1.13f-.36f*cold)*(1-inside*.956f);
  fill.enabled=!direct;fill.intensity=.245f-.182f*inside;
  var shade=new Color(.126f,.149f,.21f);
  RenderSettings.ambientSkyColor=Color.Lerp(new Color(.69f,.77f,.87f),shade,inside);
  RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.52f,.55f,.63f),shade*.72f,inside);
  RenderSettings.ambientGroundColor=Color.Lerp(new Color(.32f,.284f,.252f),shade*.54f,inside);
  Color sky=Color.Lerp(new Color(.773f,.843f,.91f),new Color(.461f,.497f,.536f),cold);
  cam.backgroundColor=RenderSettings.fogColor=Color.Lerp(sky,new Color(.029f,.032f,.059f),inside);
  RenderSettings.fog=!direct;
  RenderSettings.fogDensity=.00099f+morning*.00237f+.012f*inside+.003f*Ramp(s,1810,2100)*(1-Ramp(s,2180,2240));
  float horizon=Ramp(s,2795,2825);
  RenderSettings.fogDensity=Mathf.Lerp(RenderSettings.fogDensity,.0004f,horizon);
  cam.farClipPlane=inside>.95f?205:Mathf.Lerp(1550,2700,horizon);
  reach.orb.enabled=reach.caseGlow.enabled=!direct;
  reach.caseGlow.transform.position=paragraph<26?Hoard+V(0,1.46f,-.62f):Table+V(0,1.32f,-.25f);
  reach.caseGlow.intensity=paragraph<26?2.77f+.11f*Mathf.Sin(travelClock*2.41f):.68f;
 }
 void Walkers(){
  bool camp=paragraph==1,treasury=!hike.Walking&&paragraph>=13&&paragraph<=24,
   ledge=!hike.Walking&&paragraph>=34&&paragraph<49;
  for(int i=0;i<3;i++){
   int slot=(i-leader+3)%3;
   var q=slot==0?Here:escorts[slot];
   Vector3 pos=World.Ground(q.x,q.y);float yaw=heading,duck=slot==0?crouch:0;
   float walk=paused||overview||!hike.Walking?0:slot==0?stride:locomotion[slot];
   if(slot==0)pos.y+=altitude;
   if(!hike.Walking){
    if(camp){pos=CampPoint+V((i-1)*1.34f,0,i==1?-1.78f:-1.06f);duck=cue=="PackFx"?Mathf.Sin(Mathf.PI*fx):.54f;}
    if(treasury||ledge){
     Vector3 point=treasury?Hoard:Table;
     float offset=i==0?.79f:i==1?-.79f:1.9f;
     if(treasury)offset+=i==1?-1.34f:i==0?1.37f:2;
     pos=World.Ground(point.x+offset,point.z-(treasury?2.91f:1.72f));
     yaw=treasury?(i==1?27:i==0?7:-43):(i==1?24:i==0?-23:-48);
     if(i==0&&(paragraph==19||paragraph==20||paragraph==21||paragraph==38))duck=.85f;
    }
   }
   if(Beyond)LinePose(i,ref pos,ref yaw,ref walk,ref duck);
   if(Eight)ServicePose(i,ref pos,ref yaw,ref walk,ref duck);
   if(Seven)RelayPose(i,ref pos,ref yaw,ref walk,ref duck);
   var h=party[i];h.root.gameObject.SetActive(true);h.root.position=pos;h.root.rotation=Quaternion.Euler(0,yaw,0);
   h.Pose(hike.Walking?phase+i:travelClock*7+i,walk,duck,slot==0?altitude:0,slot==0&&hike.Walking?SwingPose:0,cue=="Read"&&beat.speaker==names[i],false);
   h.armR.Find("gear").gameObject.SetActive(i==0&&(hike.Walking&&!OnFootway||!Beyond&&!Eight&&!treasury&&!ledge&&!camp&&!Seven));
  }
  var sorcerer=party[2];
  orbLevel=ManaOn?(cue=="ManaFx"?Ramp(timeInStep,0,1.3f):paragraph==33?1-Ramp(timeInStep,0,1.48f):1):0;
  if(Beyond)orbLevel=LineOrb;
  if(Eight)orbLevel=paragraph>=80||paragraph==79&&cue=="Read"?1:cue=="LanternFx"?Ramp(fx,0,.75f):0;
  if(Seven)RelayHands();
  if(ManaOn||orbLevel>0){
   sorcerer.armL.localRotation=Quaternion.Euler(-84,0,-15);if(!Seven||cue!="TraceFx")sorcerer.armR.localRotation=Quaternion.Euler(-84,0,15);
  }
  mote=sorcerer.root.TransformPoint(V(0,1.32f+.051f*Mathf.Sin(travelClock*3),.83f));
  reach.orb.transform.position=mote+Vector3.up*.24f;
  reach.orb.intensity=orbLevel*(subdued?2.75f:5.4f);
  if(paragraph==17&&cue=="ManaFx")reach.orb.transform.position=Vector3.Lerp(mote,Reach.At(2333,0,3.12f),Ramp(timeInStep,1.45f,2.7f));
 }
 void ObjectsNorth(){
  var h=party[1];var rey=party[0];
  var lens=reach["lens"];var pouch=reach["pouch"];
  bool tool=paragraph==16||paragraph==21||paragraph==36;
  pouch.position=h.root.TransformPoint(V(-.304f,.863f,.103f));pouch.rotation=h.root.rotation;
  pouch.localScale=Vector3.one*(paragraph>16?1.26f:1);
  if(paragraph==45&&cue=="WearFx"){
   for(int k=0;k<3;k++){
    var wearer=party[k];float arc=Mathf.Sin(Mathf.PI*Ramp(fx,.215f*k,.48f+.215f*k));
    wearer.armL.localRotation=Quaternion.Euler(-119*arc,0,-17*arc);
    wearer.armR.localRotation=Quaternion.Euler(-119*arc,0,17*arc);
    wearer.head.localRotation=Quaternion.Euler(17*arc,0,0);
   }
  }
  if(tool)h.armL.localRotation=Quaternion.Euler(-74,0,-13);
  lens.position=tool?Palm(h):h.root.TransformPoint(V(.32f,.83f,.113f));
  lens.rotation=h.root.rotation;
  bool packing=cue=="PackFx";
  reach["bread"].gameObject.SetActive(paragraph==1);
  reach["bread"].localScale=Vector3.one*(packing?1-Ramp(fx,.39f,.9f):1);
  reach["arrow"].gameObject.SetActive(paragraph>=18||cue=="ManaFx"&&fx>.49f);
  var letter=reach["chart"];
  for(int i=0;i<3;i++){
   var item=reach.relic[i];string key=i==0?"Bars":i==1?"Gems":"Seals";
   bool effect=cue==key+"Fx";
   bool done=hike.Index>System.Array.FindIndex(trailBook.steps,a=>a.action==key+"Fx");
   item.gameObject.SetActive(!done);
   var p=Hoard+V(-3.05f+i*1.621f,.032f,-.43f);
   float k=effect?Ramp(fx,.56f,1):0;
   item.position=Vector3.Lerp(p,pouch.position,k)+Vector3.up*(.49f*Mathf.Sin(Mathf.PI*k));
   item.localScale=Vector3.one*(effect?Mathf.Lerp(1,.065f,Ramp(fx,.039f,.52f)):1);
   if(cue==key||effect)focusTreasure=item.position+Vector3.up*.103f;
  }
  var box=reach["case"];var lid=reach["lid"];
  bool stow=cue=="StowFx",grow=cue=="ExpandFx";
  bool kept=paragraph>=46;
  box.gameObject.SetActive(!InPocket&&!(paragraph==34&&hike.Walking));
  float scale=stow?1-.921f*Ramp(fx,.06f,.51f):grow?.079f+.921f*Ramp(fx,.075f,.65f):paragraph==34||paragraph==35||cue=="Expand"?.079f:1;
  box.localScale=Vector3.one*scale;
  var chest=rey.root.TransformPoint(V(.16f,1.214f,.145f));
  Vector3 closed=Hoard+V(2.19f,.015f,-.86f);
  box.position=paragraph<34?closed:Table;
  if(stow)box.position=Vector3.Lerp(closed,chest,Ramp(fx,.54f,.99f));
  if(paragraph==34&&!hike.Walking&&hike.Index==hike.First(34)+1)box.position=Vector3.Lerp(chest,Table,Ramp(timeInStep,0,1.25f));
  if(paragraph==19&&cue=="DustFx"){
   rey.armL.localRotation=Quaternion.Euler(-72,0,-25+48*fx);
  }
  float lidOpen=cue=="Unlock"?Ramp(fx,.28f,.89f):paragraph>=38?1:0;
  lid.localRotation=Quaternion.Euler(97*lidOpen,0,0);
  reach["led"].gameObject.SetActive(paragraph>=36||cue!="DustFx"||Mathf.Sin(fx*4*Mathf.PI)>0);
  if(paragraph==19||paragraph==20||paragraph==21||paragraph>=34)focusTreasure=box.position+Vector3.up*.13f;
  if(tool&&(focusTreasure-lens.position).sqrMagnitude>.0001f)lens.LookAt(focusTreasure);
  float paper=cue=="MapFx"?Ramp(fx,.05f,.96f):CarryMap?1:0;
  letter.gameObject.SetActive(lidOpen>.1f&&!kept);
  letter.localScale=Vector3.one*(.33f+paper*.96f);
  letter.position=Vector3.Lerp(Table+V(.292f,.271f,-.014f),Table+V(.32f,.694f,-.29f),paper);
  letter.rotation=Quaternion.Euler(-39*paper,0,0);
  for(int i=0;i<3;i++){
   var badge=reach.passes[i];badge.gameObject.SetActive(lidOpen>.1f);
   var wearer=party[i].root;
   float t=cue=="WearFx"?Ramp(fx,.215f*i,.48f+.215f*i):kept?1:0;
   Vector3 home=Table+V(-.341f+i*.155f,.276f,-.079f);
   badge.position=Vector3.Lerp(home,wearer.TransformPoint(V(0,1.244f,.23f)),t)+Vector3.up*(.306f*Mathf.Sin(Mathf.PI*t));
   badge.rotation=Quaternion.Slerp(Quaternion.identity,wearer.rotation*Quaternion.Euler(-90,0,0),t);
  }
 }
 void TrailCamera(ref Vector3 eye,ref Vector3 aim,ref float lens){
  var focus=World.Ground(side,z);
  // Follow the slope here. The feet still follow individual treads.
  if(ahead>=2340&&ahead<2790)focus.y=78.025f+.2f*(ahead-2340);
  Orbit(focus,ref eye,ref aim);
  if(surveying){
   float a=.24f*Mathf.Sin(.25f*surveyAge);
   float u=ViewSpot(lookout);
   if(lookout==3){
    eye=Reach.Pos(u+5*a,3492,9);aim=V(-125,69,Profile.Origin+3412);lens=48;
   }else if(lookout==4){
    eye=Reach.Pos(u+3*a,4320,3.62f);aim=V(32,22,Profile.Origin+4342);lens=59;
   }else if(lookout==5){
    eye=Reach.Pos(u+11*a,4710,69);aim=Station(0,5,0);lens=26;
   }else if(lookout==0){
    aim=Reach.Pos(u+8,346,1.3f);eye=Reach.Pos(u+4+3*a,338,2.23f);lens=49;
   }else if(lookout==1){
    aim=Reach.Pos(u+3.5f,983,1.63f);eye=Reach.Pos(u-4+2*a,976,3.69f);lens=53;
   }else{
    aim=reach["tower"].position+V(1,13,0);eye=Reach.Pos(u+6*a,1495,29);lens=21;
   }
   return;
  }
  if(Seven){RelayCamera(ref eye,ref aim,ref lens);return;}
  if(hike.Walking)return;
  if(paragraph==1){
   aim=CampPoint+V(-2,1,-4);eye=CampPoint+V(3.73f,2.4f,3.06f);lens=56;
  }else if(paragraph==7){
   aim=reach["tower"].position+V(2,13,0);eye=Reach.At(1751,12,5);lens=53;
  }else if(paragraph>=9&&paragraph<=11){
   aim=Reach.At(2203,0,5.5f)+Vector3.right*4;eye=Reach.At(2172,1,2.59f);lens=64;
  }else if(paragraph>=13&&paragraph<=24){
   aim=Hoard+V(0,.319f,0);eye=aim+V(-4.88f,3.67f,-6.18f);lens=55;
   if(paragraph==16||paragraph==19||paragraph==20||paragraph==21){
    var p=paragraph==16?focusTreasure:Hoard+V(2.19f,.25f,-.86f);
    aim=p;eye=p+V(.72f,1.39f,-1.83f);lens=48;
   }
   if(paragraph==17||paragraph==18){
    float k=paragraph==18?1:Ramp(fx,.31f,1);
    aim=Vector3.Lerp(mote,Reach.At(2337,0,4),k);eye=Vector3.Lerp(mote+V(-2.38f,1,-2.1f),Reach.At(2324,0,2.84f),k);
    lens=48;
   }
  }else if(paragraph>=30&&paragraph<=33||cue=="Sweep"||cue=="End"){
   aim=CenterNode;eye=Reach.At(cue=="End"?3044:2857,0,4.46f);
   lens=cue=="Sweep"?38:51;
  }else if(paragraph>=34&&paragraph<=48){
   aim=Table+V(0,.289f,0);eye=aim+V(-.33f,1.32f,-1.31f);lens=46;
   if(paragraph==36||paragraph==45||paragraph>=46){
    aim=Table+V(0,.251f,-.59f);eye=aim+V(3.49f,1.96f,-3.53f);lens=49;
   }
  }
 }
 void ViewJourney(){
  NorthSky();Walkers();if(Beyond)ViewLine();else if(Eight)ViewService();else ObjectsNorth();if(Seven)ViewRelay();
  Vector3 eye=Vector3.zero,aim=Vector3.forward;float lens=61;
  if(Beyond)LineCamera(ref eye,ref aim,ref lens);else if(Eight)ServiceCamera(ref eye,ref aim,ref lens);else TrailCamera(ref eye,ref aim,ref lens);
  if(Weaving){CastPose();RitualCamera(RitualOrigin,ref eye,ref aim,ref lens);}
  cam.fieldOfView=lens;cam.transform.position=eye;cam.transform.LookAt(aim);fill.transform.rotation=cam.transform.rotation;
  for(int i=0;i<3;i++)Shader.SetGlobalVector(i==0?"_FeetA":i==1?"_FeetB":"_FeetC",party[i].root.position);
  var hero=party[leader].root.position;
  dome.gameObject.SetActive(false);
  DrawInk(FreeMarch&&!surveying,hero);
 }
 void NorthInk(){
  if(Weaving)return;
  if(hike.Walking&&!surveying)ink.Marker(Num(World.Ground(destination.x,destination.y)),travelClock);
  if(Beyond){LineInk();return;}
  if(Eight){ServiceInk();return;}
  if(Seven){RelayInk();return;}
  if(ahead<600)ink.Mist(Num(World.Ground(side,z)),travelClock,false);
  if(ahead>2110&&ahead<2238)ink.Mist(Num(Reach.At(2203,0,.08f)),travelClock,true);
  if(orbLevel>0)ink.Globe(Num(mote),travelClock,orbLevel);
  if(cue=="Sweep"||cue=="Pulse")ink.Beacon(Num(CenterNode),travelClock);
  if(Working)ink.LensBeam(Num(reach["lens"].TransformPoint(Vector3.forward*.224f)),Num(focusTreasure),timeInStep);
  if(paragraph==1)ink.Embers(Num(CampPoint),travelClock,cue=="PackFx"?1-fx:.39f);
  if(paragraph>44)ink.Beacon(Num(CenterNode),travelClock);
  if(cue=="Sweep"){
   float a=fx<.46f?Mathf.Lerp(-1.16f,0,Ramp(fx,0,.46f)):Mathf.Lerp(0,1.16f,Ramp(fx,.59f,1));
   var target=CenterNode+V(774*Mathf.Sin(a),112,-770*Mathf.Cos(a));
   ink.Scan(Num(CenterNode),Num(target),timeInStep);
  }
  if(cue=="Pulse")foreach(var badge in reach.passes)ink.Globe(Num(badge.position),timeInStep,.57f*Mathf.Sin(fx*Mathf.PI));
 }
}
}
