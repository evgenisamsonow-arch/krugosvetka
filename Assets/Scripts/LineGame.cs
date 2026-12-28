using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 bool Beyond=>hike!=null&&hike.Chapter>=9;
 bool Rising=>Beyond&&paragraph<=109;
 bool InRing=>Beyond&&paragraph>=110&&paragraph<128;
 bool AtLine=>Beyond&&paragraph>=128;
 bool OnFootway=>paragraph>=149&&paragraph<=150;
 bool InCar=>paragraph>=143&&cue!="Board";
 static Vector3 LinePoint(float x,float y,float s)=>V(x,y,s+Profile.Origin);
 static Vector3 RailPoint(float x,float y,float d)=>LinePoint(Crossing.Axis+x,y,Crossing.Platform+d);
 Transform Part(string name)=>reach["line."+name];
 Vector2 LineGoal=>new Vector2(Crossing.X(beat.at),Profile.Origin+beat.at);
 float LineProgress=>hike.Chapter==9?(paragraph-108)/20f:paragraph<143?.48f*Mathf.Clamp01((ahead-6000)/1200):.48f+.52f*DistanceOnRail/1300;
 float DistanceOnRail {
  get {
   if(hike.Driving)return hike.Rail;
   if(cue=="Brake")return 630+10*(2*fx-fx*fx);
   if(cue=="Dock")return 1290+10*(2*fx-fx*fx);
   if(paragraph>=153)return 1300;
   if(paragraph>=151)return 1290;
   if(paragraph>=146)return 640;
   if(paragraph==145)return 630;
   return 0;
  }
 }
 float TrainSpeed=>hike.Driving?hike.Speed:hike.HoldBrake?6.41f*(1-fx):0;
 float Levitation=>cue=="Lift"?Ramp(fx,.08f,.84f):cue=="Dock"?1-Ramp(fx,.63f,1):paragraph>=144&&paragraph<153?1:0;
 Vector3 Deck=>RailPoint(0,.15f*Levitation+.013f*Levitation*Mathf.Sin(travelClock*3.71f),DistanceOnRail);
 Vector3 UnitBase=>Station(0,.1f,2.27f);
 float rideYaw,ridePitch,driveSaved,armTimer;
 AudioSource lineAir,traction;
 AudioClip wave,dustLock,brakeSound,warning;
 Light guideLamp,railLamp;
 // The carriage carries a physical deck and a short boarding plate.
 // The car and its hinged plate carry the passenger until they reach the station.
 BoxCollider carFloor;
 Transform boardingPlate;
 readonly Vector3[] railStarts=new Vector3[3];
 Vector3 transferFrom,transferTo;
 Transform stationCrossing;
 Coroutine returningShuttle;
 // When the train enters the cut, the crossing rolls back beyond the front of the train.
 // At a stop the car floor and the short gangway provide support all the way to the platform.
 void SetStationCrossing(float carZ){
  if(!stationCrossing)return;
  float front=Mathf.Clamp(carZ+5f,11484,11505);
  stationCrossing.position=V(6.0925f,-.12f,(front+11518f)*.5f);
  stationCrossing.localScale=V(5.415f,.24f,11518f-front);
 }
 void SetShuttle(float distance){
  Vector3 center=RailPoint(0,0,distance);
  Part("car").position=center;
  Part("lever").position=center+V(.78f,1.119f,2.32f);
  Part("idle").position=center+V(-2.482f,.106f,-.43f);
  boardingPlate.gameObject.SetActive(distance<1);
  SetStationCrossing(center.z);
 }
 System.Collections.IEnumerator ReturnShuttle(){
  for(float t=0;t<1;t+=Time.deltaTime/2.4f){
   if(eleven==null)break;
   SetShuttle(Mathf.SmoothStep(Crossing.End,Crossing.End-22,t));
   yield return null;
  }
  if(eleven!=null)SetShuttle(Crossing.End-22);
  returningShuttle=null;
 }
 void SyncStationCrossing(){
  if(!stationCrossing||!carFloor)return;
  if(eleven!=null){
   if(returningShuttle!=null)return;
   if(Part("car").position.z>11499&&side<=3.35f&&z>11490&&z<11510)
    returningShuttle=StartCoroutine(ReturnShuttle());
   else SetShuttle(Crossing.End-22);
  }else{
   if(returningShuttle!=null){StopCoroutine(returningShuttle);returningShuttle=null;}
   if(AtLine)PlaceCar();else SetShuttle(0);
  }
 }
 void MakeRailFloor(){
  if(carFloor)return;
  var car=Part("car");
  var floor=Node("Настил дрезины",car,Vector3.zero);
  floor.gameObject.layer=8;carFloor=floor.gameObject.AddComponent<BoxCollider>();
  carFloor.center=V(0,-.045f,0);carFloor.size=V(4.26f,.09f,8.96f);
  var plate=GameObject.CreatePrimitive(PrimitiveType.Cube);
  plate.name="Откидной трап дрезины";plate.layer=8;
  boardingPlate=plate.transform;boardingPlate.SetParent(car,false);
  boardingPlate.localPosition=V(-2.62f,-.045f,-.82f);
  boardingPlate.localScale=V(.98f,.09f,4.25f);
  plate.GetComponent<MeshRenderer>().sharedMaterial=world.Paint(101);
 }
 void PlaceCar(){
  Part("car").position=Deck;
  if(carFloor){
   carFloor.enabled=true;
   boardingPlate.gameObject.SetActive(paragraph<144||DistanceOnRail>=Crossing.End);
   SetStationCrossing(Deck.z);
  }
 }
 void BeginRailTransfer(){
  PlaceCar();Physics.SyncTransforms();
  for(int i=0;i<3;i++){
   int slot=(i-leader+3)%3;
   var key=slot==0?Here:escorts[slot];
   railStarts[i]=World.Ground(key.x,key.y);
  }
  transferFrom=cue=="DismountFx"?Deck:World.Ground(side,z);
  transferTo=cue=="DismountFx"?World.Ground(Crossing.X(7849),Profile.Origin+Crossing.Platform+Crossing.Stop):Deck;
 }
 Vector3 BoardPath(Vector3 a,Vector3 b,float t){
  var threshold=Deck+V(-2.62f,.035f,-.82f);
  return t<.48f?Vector3.Lerp(a,threshold,t/.48f):Vector3.Lerp(threshold,b,(t-.48f)/.52f);
 }
 // No coordinate assignment at the next Go/Drive cue: even the last
 // 10 m under braking and both transfers advance with their visible motion.
 bool TickJourneyStep(float dt){
  string before=cue;
  bool jumping=before=="DismountFx"||before=="RemountFx";
  bool boarding=before=="BoardFx";
  if(boarding||jumping){
   Vector3 target=transferTo;
   if(!Physics.Raycast(target+Vector3.up*.48f,Vector3.down,out var support,.81f,1<<8,QueryTriggerInteraction.Ignore)
      ||support.normal.y<.7f||Mathf.Abs(support.point.y-target.y)>.17f){
    Deny("Нет опоры под трапом дрезины");return false;
   }
  }
  bool done=hike.Tick(dt,Beyond?LineHold():Eight?Descending():Seven&&MovedDuringScan());
  float u=done?1:fx;
  if(before=="Rungs"||before=="Climb")MoveOnShaft(before=="Rungs",u);
  if(boarding||jumping){
   Vector3 p=boarding?BoardPath(transferFrom,transferTo,Ramp(u,0,.72f)):Vector3.Lerp(transferFrom,transferTo,u);
   side=p.x;z=p.z;
   if(done)Regroup();
  }
  if(before=="Brake"||before=="Dock"){
   PlaceCar();var p=Deck;side=p.x;z=p.z;
   if(done){Physics.SyncTransforms();Regroup();}
  }
  return done;
 }
 void LoadLine(bool on){
  reach.EnableLine(world,on);
  if(on)MakeRailFloor();
  if(on&&!lineAir){
   lineAir=TrackAudio("ash_wind",true);traction=TrackAudio("magnetic",true);
   wave=Sample("contact_wave");dustLock=Sample("veil_open");warning=Sample("track_alert");brakeSound=Sample("air_brake");
   guideLamp=LampRelay(reach.crossing,Vector3.zero,new Color(1,.59f,.27f),12);
   railLamp=LampRelay(reach.crossing,Vector3.zero,new Color(.21f,.67f,1),10);
  }
  if(lineAir)lineAir.volume=traction.volume=0;
  rideYaw=ridePitch=armTimer=0;
  if(!on||InRing){
   reach.caseGlow.color=new Color(1,.53f,.14f);
   reach["chart"].gameObject.SetActive(false);
  }
 }
 void LineLeg(){
  leader=paragraph>=125&&paragraph<=136?2:OnFootway?1:0;
  turn=heading=hike.Walking&&(beat.at==5084||beat.at==5062||beat.at==7840)?180:0;
  if(hike.Walking&&beat.at==5171&&ahead<5057&&Mathf.Abs(side)<17)turn=heading=82;
  zoom=InRing?4.62f:paragraph<132?3.77f:4.41f;tilt=InRing?1:-3;
  if(AtLine)PlaceCar();
  if(hike.Driving)driveSaved=hike.Rail;
  Regroup();
 }
 void LineCue(){
  if(paragraph==108){
   LoadLine(true);RequireOpenLeg(0,ServiceRoute.Mouth+2);LineLeg();
  }
  if(paragraph==110){
   LoadService(false);LoadRelay(true);reach["rampart0"].gameObject.SetActive(false);
   Physics.SyncTransforms();RequireOpenLeg(0,8093);LineLeg();
  }
  if(paragraph==128){
   LoadRelay(false);Physics.SyncTransforms();RequireOpenLeg(0,9006);LineLeg();
  }
  if(hike.Walking){
   if(beat.at==5171){
    Crossing.Spawn(beat.at,out var startX,out var startS);RequireOpenLeg(startX,Profile.Origin+startS);
   }
   if(beat.at==5062)RequireOpenLeg(0,Profile.Origin+5084.6f);
   if(beat.at==5183)RequireOpenLeg(0,Profile.Origin+5174.1f);
   if(beat.at==5084||beat.at==5062||beat.at==5171||beat.at==5183||beat.at==6402||beat.at==7849||beat.at==7840)LineLeg();
  }
  if(hike.Driving){LineLeg();rideYaw=ridePitch=0;SaveTrail();}
  switch(cue){
   case "HatchFx":audioFx.PlayOneShot(latches);audioFx.PlayOneShot(tones[2],.55f);break;
   case "UnwrapFx":case "LeaveFx":audioFx.PlayOneShot(cloth);break;
   case "Climb":StartShaftMove();break;
   case "Board":leader=0;break;
   case "BoardFx":BeginRailTransfer();audioFx.PlayOneShot(cloth);break;
   case "End":
    // The player walks from the dock to the station with normal controls.
    turn=heading=-90;RequireOpenLeg(2,Profile.Origin+Crossing.Platform+Crossing.End);break;
   case "RefitFx":audioFx.PlayOneShot(wave);break;
   case "Reboot":case "PanelFx":audioFx.PlayOneShot(Sample("terminal"),.69f);break;
   case "Seal":audioFx.PlayOneShot(dustLock);audioFx.PlayOneShot(Sample("two_tones"),.52f);break;
   case "GuideLightFx":audioFx.PlayOneShot(tones[2],.65f);break;
   case "BranchFx":case "PlaqueFx":audioFx.PlayOneShot(Sample("scanner"),.35f);break;
   case "DismountFx":case "RemountFx":BeginRailTransfer();audioFx.PlayOneShot(Sample("rung"),.69f);break;
   case "Alarm":audioFx.PlayOneShot(warning);break;
   case "BoulderFx":audioFx.PlayOneShot(squeeze);audioFx.PlayOneShot(Sample("overload"),.81f);break;
   case "TossFx":audioFx.PlayOneShot(Sample("scree"),.54f);break;
   case "Brake":case "Dock":armTimer=0;break;
  }
 }
 bool LineHold(){
  if(cue=="Climb"){
   if(!(Held(KeyCode.W)||Held(KeyCode.UpArrow)))return false;
   if(timeInStep>=armTimer){
    audioFx.PlayOneShot(stepSteel,.51f+.11f*Mathf.Sin(timeInStep*5));
    armTimer=timeInStep+.47f;
   }
   return true;
  }
  if(!hike.HoldBrake)return false;
  // Pull once. On the two safety stops the lever stays latched until the car is stationary.
  if(armTimer==0&&(Held(KeyCode.S)||Held(KeyCode.DownArrow))){
   audioFx.PlayOneShot(brakeSound,.8f);armTimer=1;
  }
  return armTimer>0;
 }
 void DriveLine(float dt){
  if(Held(KeyCode.Mouse1)){
   rideYaw=Mathf.Clamp(rideYaw+Input.GetAxisRaw("Mouse X")*2.3f,-51,51);
   ridePitch=Mathf.Clamp(ridePitch-Input.GetAxisRaw("Mouse Y")*2.3f,-7,22);
  }else{
   rideYaw=Mathf.MoveTowards(rideYaw,0,dt*73);ridePitch=Mathf.MoveTowards(ridePitch,0,dt*48);
  }
  bool stop=hike.Drive(dt,Held(KeyCode.W)||Held(KeyCode.UpArrow),Held(KeyCode.S)||Held(KeyCode.DownArrow));
  PlaceCar();z=Deck.z;side=Deck.x;
  if(stop){EnterBeat();return;}
  if(Key(KeyCode.F5)||hike.Rail-driveSaved>=135){
   SaveTrail();driveSaved=hike.Rail;
  }
 }
 void LineGuide(){
  var goal=LineGoal;
  float s=ahead;
  int at=beat.at;
  if(at==5062&&s>5077&&Mathf.Abs(side)<4){
   destination=new Vector2(side<0?-3.48f:3.48f,Profile.Origin+(s>5082.4f?5082:5076));return;
  }
  if(at==5171&&s<5109){
   float flank=side<0?-1:1;
   bool nearDoor=s<5057&&Mathf.Abs(side)<23;
   destination=new Vector2(flank*(nearDoor?25:31),Profile.Origin+(nearDoor?5055:s<5082?5084:5110));return;
  }
  if(at==7199&&s<7185){
   // The damaged crossbeam now lies west of the clear strip.
   destination=new Vector2(1.15f,Profile.Origin+Mathf.Min(7186,s+12));return;
  }
  if(at>=6402&&at<=7066&&goal.y-z>11)goal.y=z+11;
  destination=goal;
 }
 void LineWalk(){
  notice="";
  if(Mathf.Abs(ahead-milesAtSave)>=117)SaveTrail();
  if(altitude<=.001f&&world.Clear(side,z)&&hike.AtTarget(side,ahead))ActNorth(Journey.Input.Reach);
 }
}
}
