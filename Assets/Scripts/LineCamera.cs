using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 void LineCamera(ref Vector3 eye,ref Vector3 aim,ref float lens){
  lens=57;cam.nearClipPlane=.056f;
  if(hike.Walking){
   Orbit(World.Ground(side,z),ref eye,ref aim);lens=64;
   return;
  }
  if(Rising){
   if(cue!="Climb"){
    aim=party[leader].root.position+Vector3.up;
    eye=paragraph==109?Station(2.75f,2.4f,12.4f):Tunnel(2.45f,2.1f,3.48f);return;
   }
   float v=Climbing;
   aim=Vector3.Lerp(party[1].root.position,party[0].root.position,Ramp(v,.46f,.78f))+V(0,1.04f,0);
   eye=Tunnel(2.51f,aim.y-ServiceRoute.Floor+.43f,3.45f);
   return;
  }
  if(InRing){
   if(paragraph==110){
    eye=Station(2.71f,2.84f,10.81f);aim=Station(0,2.46f,.49f);lens=44;
   }else if(paragraph<=119){
    eye=Station(1.12f,2.59f,6.17f);aim=Station(0,1.52f,1.59f);
    if(paragraph==112){eye=Station(.53f,2.64f,4.31f);aim=UnitBase+V(0,.29f,0);}
    else if(paragraph==113||paragraph==114){eye=Station(3.75f,3.07f,5.16f);aim=Station(0,1.78f,1.72f);lens=51;}
    else if(paragraph==118){eye=Station(-2.68f,2.33f,4.26f);aim=Station(-.42f,2.19f,1.28f);lens=56;}
    else if(paragraph>=115){eye=Station(-.54f,2.1f,5.21f);aim=Station(.73f,1.43f,2.39f);lens=65;}
   }else if(cue=="Leave"||cue=="LeaveFx"){
    aim=party[leader].root.position+Vector3.up;eye=aim+V(1.8f,1.18f,-2.67f);lens=61;
   }else if(paragraph==127){
    eye=Station(1.79f,2.11f,110.13f);aim=Station(0,1.41f,102.26f);lens=46;
   }else if(paragraph==124){
    eye=Station(-.59f,1.84f,92.81f);aim=Station(-2.87f,1.61f,94.81f);lens=49;
   }else{
    eye=Station(2.7f,2.86f,87.53f);aim=Station(0,3.17f,95.31f);lens=61;
   }
   return;
  }
  if(paragraph<=130){
   eye=LinePoint(-2.18f,2.27f,ahead-4.52f);aim=LinePoint(.32f,1.71f,ahead+4.72f);return;
  }
  if(paragraph<=135){
   eye=LinePoint(-2.62f,2.49f,7075);aim=LinePoint(3.41f,1.11f,7084);
   if(paragraph==131){eye=LinePoint(1.43f,2.46f,7061);aim=LinePoint(-1.33f,3.1f,7101);lens=70;}
   if(paragraph==134){eye=LinePoint(-6.89f,1.92f,7081);aim=LinePoint(-12.31f,1.43f,7093);}
   if(paragraph==135){eye=LinePoint(-1.08f,2.23f,7175.94f);aim=Deck+V(0,.67f,-1);lens=32;}
   return;
  }
  if(!InCar||cue=="BoardFx"){
   eye=Deck+V(-6.17f,2.43f,-7.67f);aim=Deck+V(-1.95f,.83f,0);
   if(paragraph==136||paragraph==137){eye=Deck+V(-3.96f,1.23f,-2.11f);aim=Deck+V(-2.59f,.35f,-.41f);lens=49;}
   if(paragraph==141){eye=Deck+V(-.23f,2.27f,1.16f);aim=Deck+V(-.276f,1.33f,2.512f);lens=39;}
   return;
  }
  if(cue=="End"||paragraph==153){
   eye=Deck+V(-.62f,3.87f,-6.73f);aim=Deck+V(1.23f,3.38f,24.9f);lens=52;return;
  }
  if(paragraph==152||paragraph==151&&cue=="Read"){
   eye=Deck+V(2.51f,3.21f,5.64f);aim=RailPoint(7.21f,18.1f,1420);lens=33;return;
  }
  if(OnFootway&&WalkingHura){
   eye=RailPoint(-2.82f,2.29f,645.8f);aim=RailPoint(-1.01f,.48f,651.31f);lens=57;
   if(cue.StartsWith("Dismount")||cue.StartsWith("Remount")){
    eye=RailPoint(-4.51f,2.43f,635.11f);aim=RailPoint(-2.27f,1.16f,640);
   }
   if(cue=="TossFx")aim=Vector3.Lerp(aim,focusTreasure,.68f);
   return;
  }
  if(paragraph==147||paragraph==148||cue=="Dismount"||paragraph==150&&cue=="Read"){
   eye=Deck+V(-3.14f,2.41f,2.11f);aim=Deck+V(-.24f,1.38f,-.37f);lens=66;return;
  }
  Vector3 offset=Quaternion.Euler(hike.Driving?ridePitch:0,hike.Driving?rideYaw:0,0)*V(-.29f,2.87f,-5.68f);
  eye=Deck+offset+Vector3.up*(Mathf.Sin(travelClock*9)*.01f*TrainSpeed/21);
  aim=Deck+V(0,1.96f,5.74f);lens=58+.27f*TrainSpeed;
  if(cue=="Alarm"||cue=="Brake"||paragraph==145&&!hike.Driving){eye=Deck+V(-1.07f,2.34f,1.86f);aim=RailPoint(0,1.62f,651.6f);lens=57;}
 }
 void LineInk(){
  if(orbLevel>0)ink.Globe(Num(mote),travelClock,orbLevel);
  if(cue=="TossFx"&&fx<.32f)ink.LensBeam(Num(Palm(party[1])),Num(focusTreasure),fx*4.26f);
  if(cue=="BoulderFx"||cue=="RefitFx"&&fx<.64f)
   ink.LensBeam(Num(reach["lens"].TransformPoint(Vector3.forward*.226f)),Num(focusTreasure),cue=="BoulderFx"?fx*1.37f:fx*2.14f);
  if(InRing){
   var center=Num(Station(0,2.91f,.57f));
   ink.Worlds(center,travelClock,!hike.Powered);
   if(hike.Powered)ink.LineCross(center,1);
   var pane=Num(Station(0,1.321f,-.303f));ink.Readout(pane,travelClock,cue=="BranchFx"?fx:1);
   if(cue=="Reboot")ink.PulseFloor(Num(UnitBase),fx);
   if(cue=="BranchFx")ink.BranchTrace(center,travelClock,fx);
   if(paragraph==118&&hike.Marked)ink.MapNode(Num(reach["chart"].TransformPoint(V(.163f,.02f,.09f))),travelClock);
   if(ahead>5130)ink.SandGate(Num(Station(0,.19f,96.37f)),travelClock,OpenSeal);
  }
  if(cue=="Seal"||cue=="PanelFx")foreach(var item in reach.passes)ink.Token(Num(item.position),Jumper(fx),travelClock);
  if(AtLine){
   var p=Num(InCar?Deck:party[leader].root.position);
   ink.Debris(p,travelClock,hike.Walking&&stride>0);
   if(paragraph>=141)ink.DashLine(Num(Deck+V(-.276f,1.313f,2.49f)),travelClock,DistanceOnRail,hike.StoneCleared,cue=="Alarm"||cue=="Brake");
   if(Levitation>.05f)ink.HoverDust(Num(Deck),travelClock,TrainSpeed);
   if(DistanceOnRail>1130)ink.CampSmoke(Num(LinePoint(14,19.17f,8620)),travelClock);
  }
 }
}
}
