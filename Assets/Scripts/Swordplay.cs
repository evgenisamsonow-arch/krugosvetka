using System;
namespace Eteria {
// One clock for the pose, the foot plant and the damage event. A button press
// can reserve the next cut but never deals damage on its own.
public sealed class Swordplay {
 public enum Cut { None, Forehand, Backhand, Finish, Breaker, Slip, Counter }
 public Cut Move {get;private set;}
 public int Combo {get;private set;}
 public float Age {get;private set;}
 public float Duration {get;private set;}
 public float Contact {get;private set;}
 public float Recovery=>Math.Max(0,Duration-Age);
 public bool Busy=>Move!=Cut.None;
 public bool Strong=>Move==Cut.Breaker||Move==Cut.Finish||Move==Cut.Counter;
 public bool Sweeping=>Move==Cut.Backhand||Move==Cut.Finish||Move==Cut.Slip;
 public float Reach=>Move==Cut.Breaker?2.64f:Move==Cut.Counter?2.72f:2.45f;
 public float Step=>Move==Cut.Breaker?1.16f:Move==Cut.Slip?1.02f:Move==Cut.Finish?.85f:.69f;
 public float FloorDot=>Move==Cut.Breaker?.75f:Move==Cut.Finish?.05f:Sweeping?.26f:.49f;
 public bool Windup=>Busy&&Age<Contact;
 public bool Queued=>buffer>0;
 public bool CanEvade=>!Busy||Age<Contact*.65f||Age>=Contact+.06f;
 public bool Slipping=>slip>0;
 public float Progress=>Busy?Age/Duration:0;
 public float Sweep=>Busy?Ease((Age-Contact)/.192f+.5f):0;
 public float Weight=>Busy?Math.Min(Ease(Age/(Contact*.57f)),Ease(Recovery/((Duration-Contact)*.66f))):0;
 public float Plant=>Busy?Ease(Age/Contact):0;
 public int Power=>Move==Cut.Breaker||Move==Cut.Counter?3:Move==Cut.Finish||Move==Cut.Slip?2:Busy?1:0;
 float buffer,chain,slip,pause;
 bool heavy,resolved;
 static float Ease(float t){t=Math.Min(1,Math.Max(0,t));return t*t*(3-2*t);}
 public void Clear(){
  Move=Cut.None;Combo=0;Age=Duration=Contact=buffer=chain=slip=pause=0;
  heavy=resolved=false;
 }
 public void Tick(float dt){
  if(!(dt>0))return;
  float held=Math.Min(dt,pause);pause-=held;dt-=held;
  chain=Math.Max(0,chain-dt);slip=Math.Max(0,slip-dt);buffer=Math.Max(0,buffer-dt);
  if(chain<=0)Combo=0;
  if(!Busy)return;
  Age+=dt;
  if(Age+.00001f>=Duration){Move=Cut.None;Duration=Age=Contact=0;}
 }
 public bool Queue(int actor,bool breaker){
  if(!CharacterRole.Allows(actor,Skill.Sword)||Busy&&Recovery>.21f)return false;
  heavy=breaker;buffer=.245f;return true;
 }
 public void DropQueue(){buffer=0;}
 public bool Evade(int actor){
  if(!CharacterRole.Allows(actor,Skill.Dash)||!CanEvade)return false;
  Clear();slip=.52f;return true;
 }
 void Start(Cut cut,float hit,float end){
  Move=cut;Contact=hit;Duration=end;resolved=false;
  Age=buffer=pause=slip=0;
 }
 public bool Begin(int actor,bool held,bool guarding){
  if(!CharacterRole.Allows(actor,Skill.Sword)||Busy||guarding||!held&&!Queued)return false;
  if(Queued&&heavy){Clear();Start(Cut.Breaker,.34f,.74f);}
  else if(Slipping){Start(Cut.Slip,.135f,.39f);Combo=1;chain=1.08f;}
  else{
   Combo=chain>0?Combo%3+1:1;chain=1.08f;
   if(Combo==1)Start(Cut.Forehand,.155f,.38f);
   else if(Combo==2)Start(Cut.Backhand,.165f,.39f);
   else Start(Cut.Finish,.25f,.60f);
  }
  return true;
 }
 internal void Counter(){Clear();Start(Cut.Counter,.14f,.46f);}
 // Exactly one evaluation, including on a miss. The facing and cover are
 // checked again here by the caller against the enemy's current position.
 public bool Impact(int actor){
  if(!CharacterRole.Allows(actor,Skill.Sword)||!Busy||resolved||Age+.00001f<Contact)return false;
  return resolved=true;
 }
 public bool InArc(float distance,float dot,float elevation,bool clear)=>
  Busy&&clear&&distance>=0&&distance<=Reach&&Math.Abs(elevation)<=1.52f&&dot>=FloorDot;
 public void HitStop(bool fatal){if(Busy&&resolved)pause=fatal?.076f:Strong?.056f:.032f;}
 // A lower score wins. Explicit directional input has priority over proximity.
 public static float Score(float distance,float dot,bool steering,bool visible){
  if(!visible||distance<0||distance>12||dot<(steering?.1f:-.72f))return float.PositiveInfinity;
  return distance+(1-dot)*(steering?3.8f:1.5f);
 }
}
}
