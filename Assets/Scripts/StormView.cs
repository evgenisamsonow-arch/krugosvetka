using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  // Use the original Ritual timeline, with its burst at 6.61 seconds.
  readonly RuneCast storm=new RuneCast();
  readonly Vector3[] strikes=new Vector3[63];
  int strikeCount;
  void StopStorm(){
   if(!storm.Active)return;
   storm.Stop();strikeCount=0;
   if(chant){chant.Stop();chant.pitch=1;}
  }
  void StormTick(float dt){
   if(!storm.Active)return;
   if(leader!=CharacterRole.Adrian||!FieldWalk||inAges||knocked||failed){StopStorm();return;}
   if(storm.Step(dt)){
    strikeCount=0;
    foreach(var a in FightPool){
     if(!LiveRoad(a)||!RuneCast.InRange(Vector2.Distance(Here,a.at),Sight(a)))continue;
     strikes[strikeCount++]=a.Target;
     HitRoad(a,4,Skill.Wave);
    }
    audioFx.PlayOneShot(discharge,.8f);
   }
   if(!storm.Active){chant.Stop();chant.pitch=1;strikeCount=0;}
  }
  void StormView(){
   if(!storm.Active||leader!=2)return;
   var mage=party[2];
   float t=storm.Time;
   var feet=World.Ground(side,z);
   mage.root.position=feet+Vector3.up*(RuneInk.Lift(t)+altitude);
   RuneInk.Pose(t,out var l,out var r,out var headPose);
   mage.armL.localRotation=Quaternion.Euler(Vec(l));
   mage.armR.localRotation=Quaternion.Euler(Vec(r));
   mage.head.localRotation=Quaternion.Euler(Vec(headPose));
   mage.left.localRotation=Quaternion.Euler(Vec(RuneInk.Leg(t,-1)));
   mage.right.localRotation=Quaternion.Euler(Vec(RuneInk.Leg(t,1)));
   ink.Ritual(Num(feet),Num(Hands(mage)),t);
   for(int i=0;i<strikeCount;i++)ink.StormArc(Num(strikes[i]),t,i);
  }
 }
}