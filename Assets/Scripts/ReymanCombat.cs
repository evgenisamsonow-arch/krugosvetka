using UnityEngine;
using Cut=Eteria.Swordplay.Cut;
namespace Eteria {
public partial class EteriaGame {
 Swordplay blade=>spells.Blade;
 // A target is an actual opponent, not an index that may move on to
 // the next scripted encounter during a swing.
 readonly struct DuelTarget {
  public readonly Transform beast;
  public readonly Stalker road;
  public DuelTarget(Transform b,Stalker r){beast=b;road=r;}
  public bool Live=>road!=null?road.brain.Alive&&road.root.gameObject.activeInHierarchy:
   beast!=null&&beast.gameObject.activeInHierarchy;
  public Vector3 Point=>road!=null?road.Target:beast.position+Vector3.up*.72f;
  public bool Same(DuelTarget other)=>beast==other.beast&&road==other.road;
 }
 DuelTarget pinned,opponent,cutTarget;
 Vector2 cutAxis,steer;
 float advance,planted,stance,hitAge=2,feedback,sideStep;
 bool heavyHit,finishedHit;
 Vector3 contactSpot;
 string result="";
 Vector3 BladeOrigin=>World.Ground(side,z)+Vector3.up*(1.08f+altitude);
 Vector2 Axis(float degrees)=>new Vector2(Mathf.Sin(degrees*Mathf.Deg2Rad),Mathf.Cos(degrees*Mathf.Deg2Rad));
 static float Bearing(Vector2 v)=>Mathf.Atan2(v.x,v.y)*Mathf.Rad2Deg;
 Vector2 ToFoe(DuelTarget a){
  var p=a.Point;return new Vector2(p.x-side,p.z-z);
 }
 bool VisibleFoe(DuelTarget a,float max){
  if(inAges||lesson.Active||!a.Live)return false;
  if(a.road!=null?!FieldWalk:!InBattle||beasts[enemy]!=a.beast)return false;
  if(ToFoe(a).sqrMagnitude>max*max)return false;
  return !Physics.Linecast(BladeOrigin,a.Point,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore);
 }
 DuelTarget SelectFoe(Vector2 axis,bool directed,float distance,bool anySide=false){
  DuelTarget best=default;float low=float.PositiveInfinity;
  void Consider(DuelTarget f){
   if(!VisibleFoe(f,distance))return;
   var d=ToFoe(f);
   float cosine=Vector2.Dot(axis,d.normalized);
   float score=Swordplay.Score(d.magnitude,cosine,directed,true);
   if(anySide&&float.IsInfinity(score))score=d.magnitude+3.2f;
   if(score<low){best=f;low=score;}
  }
  if(!inAges&&!lesson.Active){
   if(InBattle)Consider(new DuelTarget(beasts[enemy],null));
   else if(FieldWalk)foreach(var a in FightPool)if(a!=null&&a.brain.Alive&&a.root.gameObject.activeSelf)
     Consider(new DuelTarget(null,a));
  }
  return best;
 }
 void ClearBlade(){
  pinned=opponent=cutTarget=default;
  advance=planted=stance=sideStep=feedback=0;hitAge=2;trailCount=0;brace=0;framing=Vector3.zero;steer=Vector2.zero;
  blade.Clear();
 }
 void CombatTick(float dt){
  if(!Role.can_use_sword||!FreeControl||warp>0){
   if(blade.Busy||blade.Queued||stance>0||pinned.Live||hitAge<1||blade.Slipping)ClearBlade();
   return;
  }
  hitAge+=dt;feedback=Mathf.Max(0,feedback-dt);
  stance=Mathf.MoveTowards(stance,opponent.Live||spells.Guarding||blade.Busy?1:0,dt*5.5f);
 }
 void DuelFacing(Vector2 motion){
  steer=motion;
  if(!VisibleFoe(pinned,12))pinned=default;
  if(Key(KeyCode.Mouse2))pinned=pinned.Live?default:SelectFoe(Axis(turn),false,12,true);
  bool steering=motion.sqrMagnitude>.04f;
  opponent=pinned.Live?pinned:SelectFoe(Axis(turn),false,6.5f,true);
  if(pinned.Live&&!Held(KeyCode.Mouse1)){
   float yaw=Bearing(ToFoe(pinned));
   turn=Mathf.MoveTowardsAngle(turn,yaw,Time.deltaTime*192);
  }
  if(blade.Busy)heading=Bearing(cutAxis);
  else if(opponent.Live&&(pinned.Live||spells.Guarding||dash>0||!steering||ToFoe(opponent).sqrMagnitude<12))
   heading=Bearing(ToFoe(opponent));
  else if(steering)heading=Bearing(motion);
 }
 void SetCut(DuelTarget foe){
  cutTarget=foe;
  Vector2 d=foe.Live?ToFoe(foe):Vector2.zero;
  cutAxis=d.sqrMagnitude>.001f?d.normalized:steer.sqrMagnitude>.1f?steer.normalized:Axis(heading);
  heading=Bearing(cutAxis);
  advance=foe.Live?Mathf.Clamp(d.magnitude-1.32f,0,blade.Step):0;
  planted=0;trailCount=0;
  audioFx.PlayOneShot(swing,blade.Strong?.71f:.48f);
 }
 void StartCounter(DuelTarget foe){
  SetCut(foe);
  result="Парирование";feedback=.46f;
 }
 void PlantFoot(){
  if(!blade.Busy||dash>0||altitude>0||!cutTarget.Live||advance<=0)return;
  float dx=Mathf.Min((blade.Plant-planted)*advance,ToFoe(cutTarget).magnitude-1.24f);
  planted=blade.Plant;
  // Sweep the short step, using the same walk mesh and blockers as WASD.
  while(dx>.0001f){
   float amount=Mathf.Min(.085f,dx);
   var next=Here+cutAxis*amount;
   if(!world.Clear(next.x,next.y)||Mathf.Abs(Relief.Height(next.x,next.y)-Relief.Height(side,z))>.27f||
      !VisibleFoe(cutTarget,4.3f)){advance=0;return;}
   side=next.x;z=next.y;lastSafe=Here;dx-=amount;
  }
 }
 void SwordInput(){
  if(!Role.can_use_sword)return;
  bool heavy=Key(KeyCode.X)&&!lesson.Active;
  bool press=Key(KeyCode.Mouse0)||Key(KeyCode.F);
  if(!spells.Guarding&&(press||heavy))blade.Queue(leader,heavy);
  if(blade.Impact(leader)){
   if(lesson.Active)lesson.Apply(leader,Skill.Sword);
   else if(!inAges)ResolveCut();
  }
  if(dash>0||altitude>.04f||vy>0||Held(KeyCode.C)||spells.Guarding||blade.Busy)return;
  if(lesson.Active&&lesson.Required!=Skill.Sword)return;
  if(spells.Slash(leader,Held(KeyCode.Mouse0)||Held(KeyCode.F))==0)return;
  bool directed=steer.sqrMagnitude>.04f&&!lesson.Active;
  var f=pinned.Live?pinned:SelectFoe(directed?steer.normalized:Axis(turn),directed,blade.Reach+blade.Step,!directed);
  if(!f.Live&&blade.Move==Cut.Slip&&opponent.Live&&ToFoe(opponent).magnitude<=blade.Reach+blade.Step)f=opponent;
  SetCut(f);
 }
 void ResolveCut(){
  DuelTarget first=default,second=default;
  float d1=float.MaxValue,d2=float.MaxValue;
  void Test(DuelTarget foe){
   if(!VisibleFoe(foe,blade.Reach))return;
   if(blade.Move==Cut.Counter&&!cutTarget.Same(foe))return;
   var line=ToFoe(foe);
   float dot=line.sqrMagnitude<.001f?1:Vector2.Dot(cutAxis,line.normalized);
   if(!blade.InArc(line.magnitude,dot,foe.Point.y-BladeOrigin.y,true))return;
   float score=foe.Same(cutTarget)?-1:line.magnitude-dot;
   if(score<d1){second=first;d2=d1;first=foe;d1=score;}
   else if(score<d2){second=foe;d2=score;}
  }
  if(InBattle)Test(new DuelTarget(beasts[enemy],null));
  else if(FieldWalk)foreach(var a in FightPool)if(a!=null&&a.brain.Alive&&a.root.gameObject.activeSelf)
    Test(new DuelTarget(null,a));
  if(!first.Live)return;
  contactSpot=Vector3.Lerp(BladeOrigin,first.Point,.82f);
  bool sweep=blade.Sweeping&&second.Live;
  int power=blade.Power+(spells.Gold>0?1:0);
  Land(first,power);
  if(sweep)Land(second,Mathf.Max(1,power-1));
  finishedHit=!first.Live||sweep&&!second.Live;
  heavyHit=blade.Strong;hitAge=0;feedback=.55f;
  blade.HitStop(finishedHit);
  result=blade.Move==Cut.Counter?"Ответный удар":sweep?"Две цели":finishedHit?"Враг повержен":
   blade.Strong?"Оглушение":blade.Move==Cut.Slip?"Удар с ухода":"Попадание";
 }
 void Land(DuelTarget foe,int power){
  Skill source=blade.Move==Cut.Counter?Skill.Block:Skill.Sword;
  if(foe.road!=null){
   var a=foe.road;
   HitRoad(a,power,source);
   if(a.brain.Alive&&blade.Strong){a.brain.Stagger();a.crossed=false;}
   var push=ToFoe(foe).normalized*.082f;
   float lift=a.root.position.y-World.Ground(a.at.x,a.at.y).y;
   for(int j=0;j<(blade.Strong?6:1);j++)if(!WalkHunter(a,push,true))break;
   a.root.position=World.Ground(a.at.x,a.at.y)+Vector3.up*Mathf.Max(0,lift);
  }else if(InBattle&&foe.beast==beasts[enemy]){
   if(blade.Strong){beastWind=0;hurt=.67f;}
   DamageBeast(power,source);
  }
 }
}
}
