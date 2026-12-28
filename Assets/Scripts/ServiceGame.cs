using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 bool Eight=>hike!=null&&hike.Chapter==8;
 static Vector3 Tunnel(float x,float y,float d)=>V(x,ServiceRoute.Floor+y,ServiceRoute.Mouth+d);
 float Chainage=>ahead-ServiceRoute.Start;
 Vector2 ServiceGoal=>new Vector2(ServiceRoute.GoalX(beat.at,hike.Returning),ServiceRoute.South(ServiceRoute.GoalS(beat.at)));
 float ServiceProgress=>hike.Returning?.5f+.5f*(291-Chainage)/287:.5f*Chainage/291;
 AudioClip stepSteel,servo,staticVoice,unbolt,shortCircuit,overheat;
 AudioSource drain,rotor;
 Light[] vault;
 float nextRung,repelUntil;
 void LoadService(bool active){
  reach.Service(world,active);
  if(active&&!drain){
   drain=TrackAudio("seepage",true);rotor=TrackAudio("turbines",true);
   stepSteel=Sample("rung");servo=Sample("servos");staticVoice=Sample("speaker");
   unbolt=Sample("coupling");shortCircuit=Sample("insulator");overheat=Sample("overload");
   vault=new Light[15];
   for(int i=0;i<vault.Length;i++){
    int d=13+30*i;
    var pos=i<8?Tunnel(ServiceRoute.Center(5400+d),3.12f,d):
     i==8?Tunnel(-3.9f,2.68f,266.1f):i==9?Tunnel(1.7f,3.54f,265):
     i==10?Tunnel(2.5f,2.83f,276):i==11?Tunnel(-1,4,290):
     i==12?Tunnel(5.21f,4.46f,289):i==13?Tunnel(2,4.94f,296):Tunnel(0,2,2.5f);
    vault[i]=LampRelay(reach.service,pos,(i==8||i==11||i==13||i==14)?new Color(.18f,.67f,1):new Color(1,.52f,.19f),i<8?13:i==14?6:11);
   }
  }
  if(drain)drain.volume=rotor.volume=0;
  if(!active)reach.caseGlow.color=new Color(1,.53f,.14f);
  nextRung=repelUntil=0;
 }
 void StartServiceLeg(){
  leader=paragraph==81?2:paragraph==101?(beat.at==5692?2:1):0;
  turn=heading=hike.Returning?180:0;
  zoom=3.69f;tilt=-4;Regroup();
  if(hike.Returning){
   for(int i=1;i<3;i++){
    var p=Here+new Vector2(i==1?1.12f:-1.12f,1.55f);
    if(world.Clear(p.x,p.y))escorts[i]=p;
   }
  }
 }
 // The landing is in the hall, immediately before the original grille.
 static readonly Vector2 ShaftGate=new Vector2(0,8095.35f);
 Vector2 ladderStart;
 Vector3 ladderFoot;
 void StartShaftMove(){
  ladderStart=Here;ladderFoot=World.Ground(side,z);
 }
 void MoveOnShaft(bool down,float progress){
  // Walk out through the window, climb with held input, then step off.
  // The party's actual X/Z and the rendered feet use the very same path.
  var high=down?ladderStart:ShaftGate;
  var low=down?new Vector2(0,ServiceRoute.Mouth+2):ladderStart;
  var top=V(high.x,4.025f,high.y);
  var bottom=V(low.x,ServiceRoute.Floor+.025f,low.y);
  float t=down?progress:1-progress;
  var inside=Tunnel(0,19.025f,.17f);
  var first=Tunnel(0,19.025f,.94f);var last=Tunnel(0,.025f,.94f);
  ladderFoot=t<.09f?Vector3.Lerp(top,inside,t/.09f):
             t<.16f?Vector3.Lerp(inside,first,(t-.09f)/.07f):
             t<.93f?Vector3.Lerp(first,last,(t-.16f)/.77f):
                     Vector3.Lerp(last,bottom,(t-.93f)/.07f);
  side=ladderFoot.x;z=ladderFoot.z;
  if(progress>=1){ServiceRoute.Underground=down;lastSafe=Here;Regroup();}
 }
 void LadderPose(int i,ref Vector3 p,ref float yaw,ref float gait){
  if(cue!="Rungs"&&cue!="Climb")return;
  float t=cue=="Rungs"?fx:1-fx;
  float onLadder=Ramp(t,.09f,.16f)*(1-Ramp(t,.93f,1));
  float offset=i==leader?0:(i-leader+3)%3==1?-1:1;
  p=ladderFoot+V(offset*onLadder,0,.89f*offset*(1-onLadder));
  yaw=Mathf.Lerp(cue=="Rungs"?90:-90,180,onLadder);
  gait=12*(1-onLadder);
 }
 void ServiceCue(){
  if(paragraph==76){
   LoadRelay(false);LoadService(true);Physics.SyncTransforms();RequireOpenLeg(ShaftGate.x,ShaftGate.y);StartServiceLeg();
  }
  if(hike.Walking){
   if(beat.at==5413)RequireOpenLeg(0,Tunnel(0,0,2).z);
   if(beat.at==5413||beat.at==5648||beat.at==5664||beat.at==5684||beat.at==5404)StartServiceLeg();
   if(beat.at==5668){turn=heading=49;}
   if(beat.at==5692){leader=2;turn=heading=123;Regroup();}
  }
  switch(cue){
   case "Rungs":StartShaftMove();break;
   case "LanternFx":audioFx.PlayOneShot(tones[2],.64f);break;
   case "InspectFx":audioFx.PlayOneShot(servo,.89f);break;
   case "PassKeyFx":audioFx.PlayOneShot(cloth,.8f);break;
   case "PortFx":case "StarboardFx":audioFx.PlayOneShot(unbolt,.84f);break;
   case "ReduceFx":audioFx.PlayOneShot(squeeze,.64f);audioFx.PlayOneShot(overheat,.84f);break;
   case "BundleFx":audioFx.PlayOneShot(cloth,.9f);break;
   case "Farewell":audioFx.PlayOneShot(servo,.34f);break;
   case "Read":
    if(beat.speaker=="Смотритель"||paragraph==92)audioFx.PlayOneShot(staticVoice,.73f);
    break;
  }
 }
 bool Descending(){
  if(cue!="Rungs"||!(Held(KeyCode.W)||Held(KeyCode.S)||Held(KeyCode.DownArrow)))return false;
  if(timeInStep>=nextRung){
   nextRung=timeInStep+.37f;audioFx.PlayOneShot(stepSteel,.48f+.1f*Mathf.Sin(timeInStep*4));
  }
  return true;
 }
 void ServiceGuide(){
  var goal=ServiceGoal;
  float d=Chainage,target=goal.y-ServiceRoute.Mouth;
  if(d<250||target<250&&d<264){
   float s=Mathf.MoveTowards(ahead,goal.y-ServiceRoute.Mouth+ServiceRoute.Start,6.8f);
   float x=ServiceRoute.Center(s);
   if(s<5650)foreach(int cut in ServiceRoute.Breaks)
    if(Mathf.Abs(s-5400-cut)<10)x-=.98f;
   destination=new Vector2(x,ServiceRoute.South(s));
   if(Mathf.Abs(target-d)<6.8f)destination=goal;
   return;
  }
  if(d>263&&d<265.75f&&side<-.56f&&target>=268){
   destination=new Vector2(.86f,ServiceRoute.Mouth+264.98f);return;
  }
  if(d<269&&target>270||d>270&&target<269){
   destination=new Vector2(2.5f,ServiceRoute.Mouth+(target<269?268:271));return;
  }
  if(d>=269&&d<=271){destination=new Vector2(2.5f,ServiceRoute.Mouth+(target<269?266:273));return;}
  if(d>287.9f&&target<=291&&(side-2.5f)*(goal.x-2.5f)<0){
   destination=new Vector2(side<2.5f?.12f:4.88f,ServiceRoute.Mouth+287.78f);return;
  }
  if(d>=281&&target==291&&Mathf.Abs(side-goal.x)>.65f){
   // Cross south of the core before turning to face the second clamp.
   destination=new Vector2(goal.x,ServiceRoute.Mouth+287.1f);return;
  }
  if(d>285&&target<269){destination=new Vector2(side>2.5f?4.91f:.09f,ServiceRoute.Mouth+284.4f);return;}
  destination=goal;
 }
 void ServiceWalk(){
  notice="";
  if(altitude<.44f&&ServiceRoute.Wire(side,ahead)){
   dash=0; // A spark warns the player without moving them sideways.
   if(travelClock>repelUntil)audioFx.PlayOneShot(shortCircuit,.84f);
   repelUntil=travelClock+1.6f;
  }
  if(travelClock<repelUntil)notice="Искрит провод. Обойдите его по сухому краю.";
  else if(beat.at==5648&&Chainage>250||beat.at==5413&&Chainage>15)notice="Вернитесь к отметке на полу";
  if(Mathf.Abs(ahead-milesAtSave)>73)SaveTrail();
  if(altitude<=.001f&&hike.AtTarget(side,ahead)&&world.Clear(side,z))ActNorth(Journey.Input.Reach);
 }
 void ServiceAtlas(){
  var teal=new Color(.22f,.88f,.84f);var orange=new Color(1,.64f,.27f);
  Block(0,0,1280,720,new Color(.025f,.056f,.076f,.985f));
  GUI.Label(new Rect(72,44,980,72),TitleNorth,title);
  GUI.Label(new Rect(75,124,1110,49),hike.Walking?beat.text:paragraph<79?"Спуск в шахту":paragraph<=96?"Ремонтная камера":hike.CellPacked?"Сердечник в рюкзаке":"Машинный зал",copy);
  for(int i=0;i<29;i++)Block(80+i*40,204,1,299,new Color(.14f,.21f,.23f,.52f));
  for(int i=0;i<=7;i++)Block(80,214+i*40,1121,1,new Color(.14f,.21f,.23f,.52f));
  for(int i=0;i<=281;i++){
   float x=95+i*3.58f,y=354+ServiceRoute.Center(5400+i)*5;
   float w=ServiceRoute.Width(5400+i)*5;
   Block(x,y-w,5,w*2,new Color(.21f,.38f,.42f));
  }
  Block(1089,317,97,97,new Color(.24f,.42f,.44f),48);
  Block(1126,354,22,22,orange,11);
  foreach(int q in ServiceRoute.Breaks)Block(91+3.58f*q,355+ServiceRoute.Center(5400+q)*5,9,11,orange,4);
  GUI.Label(new Rect(80,291,185,45),"Лестница",small);
  GUI.Label(new Rect(885,241,290,49),"Ремонтная камера",small);
  GUI.Label(new Rect(992,447,264,49),"Машинный зал",small);
  if(hike.Walking)Block(88+(ServiceGoal.y-ServiceRoute.Mouth)*3.58f,347+ServiceGoal.x*5,14,14,Color.white,7);
  var px=95+Chainage*3.58f;var py=354+side*5;
  Block(px-13,py-13,26,26,new Color(.14f,1,.93f,.48f),13);Block(px-6,py-6,12,12,teal,6);
  GUI.Label(new Rect(78,535,293,46),"Бирюзовый — отряд",small);
  GUI.Label(new Rect(404,535,300,46),"Белый — цель",small);
  GUI.Label(new Rect(716,535,513,46),"Янтарный — кабели и станина",small);
  GUI.Label(new Rect(78,631,786,54),hike.CellPacked?"Рюкзак Хуры    /    Сердечник в ткани":"Зажимы    /    "+(hike.Released?"2":hike.LeftOpen?"1":"0")+" из 2",copy);
  if(Btn(977,632,228,"Закрыть   M"))overview=false;
 }
}
}
