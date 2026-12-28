using UnityEngine;
using Cut=Eteria.Swordplay.Cut;
namespace Eteria {
public partial class EteriaGame {
 const int TailSamples=40;
 readonly Vector3[] edgeSamples=new Vector3[TailSamples],tipSamples=new Vector3[TailSamples];
 readonly float[] bladeTimes=new float[TailSamples];
 int trailCount;
 Vector3 framing;
 float brace;
 void FrameDuel(ref Vector3 target,ref Vector3 offset){
  if(!Role.can_use_sword||!FreeControl||inAges||lesson.Active||warp>0){framing=Vector3.zero;return;}
  Vector3 lead=Vector3.zero;
  if(opponent.Live&&!Held(KeyCode.Mouse1)){
   var d=ToFoe(opponent);
   float reach=pinned.Live?1.48f:.77f;
   lead=Vector3.ClampMagnitude(V(d.x,0,d.y)*.32f,reach)*stance;
   if(Physics.Linecast(target,target+lead,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))lead=Vector3.zero;
  }
  framing=Vector3.Lerp(framing,lead,1-Mathf.Exp(-9*Time.deltaTime));
  // Never move the focus through a wall when sidestepping.
  if(!Physics.Linecast(target,target+framing,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))target+=framing;
  float kick=0;
  if(hitAge<.23f&&!subdued){
   kick=Mathf.Sin(hitAge*34)*Mathf.Exp(-hitAge*13)*(finishedHit?.42f:heavyHit?.31f:.17f);
   target+=Vector3.up*kick*.23f;
  }
  offset+=offset.normalized*(kick+Mathf.Clamp01((zoom-2)*.4f)*stance*.39f);
 }
 void BladePose(Traveller h){
  if(h.blade==null)return;
  if(opponent.Live&&pinned.Live){
   Vector3 p=pinned.Point+Vector3.up*.55f;
   ink.SightMark(Num(p));
  }
  float w=blade.Weight,s=blade.Sweep,arc=2*s-1;
  float low=dash>0?Mathf.Sin(Mathf.PI*Mathf.Clamp01(dash/.18f)):0;
  brace=Mathf.MoveTowards(brace,spells.Guarding?1:0,Time.deltaTime*13);
  float guard=brace*(1-w);
  float ready=Mathf.Max(Mathf.Max(stance,brace),Mathf.Max(w,low));
  if(ready>.001f){
   float yaw=-arc*72,pitch=arc*26,twist=-arc*37,lean=9;
   switch(blade.Move){
    case Cut.Backhand:yaw=arc*80;pitch=-arc*13;twist=arc*36;lean=11;break;
    case Cut.Finish:yaw=-arc*99;pitch=arc*11;twist=-arc*49;lean=15;break;
    case Cut.Breaker:yaw=-arc*14;pitch=Mathf.Lerp(-86,44,s);twist=-arc*21;lean=Mathf.Lerp(-9,26,s);break;
    case Cut.Slip:yaw=arc*89;pitch=-arc*28;twist=arc*40;lean=19;break;
    case Cut.Counter:yaw=Mathf.Lerp(-32,43,s);pitch=Mathf.Lerp(17,-45,s);twist=arc*25;lean=12;break;
   }
   float plant=w*Mathf.Sin(blade.Progress*Mathf.PI);
   float drop=low*.205f+plant*.067f+guard*.046f;
   float facing=Mathf.Lerp(-12,twist,w)*ready+guard*25;
   var spine=Quaternion.Euler((5*ready+low*17+guard*4)*(1-w)+lean*w,facing,-low*sideStep*14);
   var pivot=V(0,.86f-crouch*.42f,0);
   var translation=V(.075f*sideStep*low,-drop,.071f*plant);
   Vector3 Shift(Vector3 p)=>pivot+spine*(p-pivot)+translation;
   h.body.localPosition=Shift(h.body.localPosition);
   h.body.localRotation=spine;
   h.head.localPosition=Shift(h.head.localPosition);
   h.head.localRotation=Quaternion.Euler(5*ready+low*7,facing*.23f,0);
   h.armL.localPosition=Shift(h.armL.localPosition);
   h.armR.localPosition=Shift(h.armR.localPosition);
   h.armL.localRotation=Quaternion.Slerp(h.armL.localRotation,Quaternion.Euler(-35+38*w-40*guard,-17,-18-w*18),ready);
   float armPitch=Mathf.Lerp(-33,-77+pitch*.53f,w)-38*guard+19*low;
   float armYaw=Mathf.Lerp(8,yaw*.67f,w)-39*guard;
   h.armR.localRotation=Quaternion.Slerp(h.armR.localRotation,Quaternion.Euler(armPitch,armYaw,9-11*guard),ready);
   // The game mesh has its pivot 12.9 cm forward of the fist. Turn at
   // the grip, independently of shoulder pitch, keeping the hilt in hand.
   Quaternion worldBlade=Quaternion.Euler(Mathf.Lerp(-14,pitch,w)-26*guard+31*low,
    Mathf.Lerp(18,yaw,w)-75*guard+58*low,Mathf.Lerp(7,twist,w)+guard*31);
   var wrist=Quaternion.Slerp(Quaternion.identity,Quaternion.Inverse(h.armR.localRotation)*worldBlade,ready);
   var grip=V(0,0,.129f);
   h.blade.localRotation=wrist;
   h.blade.localPosition+=wrist*grip-grip;
   float feet=Mathf.Max(plant,Mathf.Max(guard,low));
   h.left.localPosition+=translation;h.right.localPosition+=translation;
   var scale=Vector3.up*(drop/.848f);
   h.left.localScale-=scale;h.right.localScale-=scale;
   float stanceWidth=8+sideStep*low*17;
   h.left.localRotation=Quaternion.Slerp(h.left.localRotation,Quaternion.Euler(-15-10*low,0,-stanceWidth),feet);
   h.right.localRotation=Quaternion.Slerp(h.right.localRotation,Quaternion.Euler(15+8*low,0,12+17*sideStep*low),feet);
  }
  TraceEdge(h.blade);
  if(hitAge<.31f)ink.ContactDust(Num(contactSpot),hitAge,heavyHit,finishedHit);
 }
 void TraceEdge(Transform sword){
  const float life=.096f;
  float now=Time.time;
  int keep=0;
  for(int k=0;k<trailCount;k++){
   if(now-bladeTimes[k]>life)continue;
   bladeTimes[keep]=bladeTimes[k];edgeSamples[keep]=edgeSamples[k];tipSamples[keep++]=tipSamples[k];
  }
  trailCount=keep;
  if(blade.Busy&&blade.Age>=blade.Contact-.121f&&blade.Age<=blade.Contact+.115f&&
      trailCount<TailSamples&&(trailCount==0||now-bladeTimes[trailCount-1]>.003f)){
   edgeSamples[trailCount]=sword.TransformPoint(V(0,0,.46f));
   tipSamples[trailCount]=sword.TransformPoint(V(0,0,1.21f));
   bladeTimes[trailCount++]=now;
  }
  for(int k=1;k<trailCount;k++){
   if((tipSamples[k]-tipSamples[k-1]).sqrMagnitude>5)continue;
   ink.EdgeRibbon(Num(edgeSamples[k-1]),Num(tipSamples[k-1]),Num(edgeSamples[k]),Num(tipSamples[k]),
    1-(now-bladeTimes[k-1])/life,1-(now-bladeTimes[k])/life,spells.Gold>0);
  }
 }
}
}
