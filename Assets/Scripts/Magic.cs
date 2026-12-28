using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 Spells spells=new Spells();
 AudioClip[] tones=new AudioClip[3];
 Light glint,handLight;
 int selectedHero;
 int leader {
  get=>selectedHero;
  set{
   if(value==selectedHero)return;
   StopStorm();selectedHero=value;spells.Switch();ClearBlade();blockAge=10;
  }
 }
 CharacterRole Role=>CharacterRole.At(leader);
 bool travelling=>waveAge<.32f;
 float waveAge=9,chargeAge=9,stoneAge=9,lureTime;
 Vector3 waveFrom,waveEnd,stoneStart,stoneEnd,pickupAt;
 float pickupAge=2;
 Transform pebble,lensGrip;
 string denial="";
 float denialUntil;
 int waveTarget=-1;
 Stalker waveFoe;
 bool FreeControl=>eleven!=null?XIField:inAges?warp<=0&&movie<=0&&!InJournal:
  !menu&&!paused&&!surveying&&!overview&&!knocked&&!failed&&!Weaving&&
  (openWalkToV||openLeg?true:hike!=null?hike.Walking&&!OnFootway:four!=null?four.Roam:!story.Reading&&speaker<0&&story.Next>35);
 bool Luring=>lureTime>0;
 void Deny(string s){denial=s;denialUntil=Time.unscaledTime+2.1f;}
 void PrepareMagic(){
  SetupInk();
  glint=new GameObject("Отблеск").AddComponent<Light>();
  glint.type=LightType.Point;glint.shadows=LightShadows.None;glint.range=3.7f;
  handLight=new GameObject("Мана Адриана").AddComponent<Light>();
  handLight.type=LightType.Point;handLight.range=10;handLight.color=new Color(.44f,.85f,1);
  handLight.shadows=LightShadows.None;handLight.enabled=false;
  pebble=Decor(world.map,PrimitiveType.Sphere,Vector3.zero,V(.21f,.143f,.166f),142);
  pebble.gameObject.SetActive(false);
  lensGrip=Node("Уменьшитель Хуры",party[1].body,V(.29f,-.14f,.12f));
  Decor(lensGrip,PrimitiveType.Cube,Vector3.zero,V(.145f,.214f,.122f),101);
  Thread(lensGrip,V(0,.029f,.06f),V(0,.029f,.1f),.06f,146);
  Decor(lensGrip,PrimitiveType.Sphere,V(0,.03f,.104f),V(.097f,.097f,.032f),145);
  for(int i=1;i<=2;i++)party[i].armR.Find("gear").gameObject.SetActive(false);
 }
 void ResetMagic(){
  spells.Switch();ClearBlade();beastWind=0;waveFoe=null;waveTarget=-1;lureTime=0;
  CancelWeave();waveAge=stoneAge=chargeAge=blockAge=pickupAge=10;strokes.enabled=false;
  glint.enabled=handLight.enabled=false;
 }
 void RoleTick(float dt){
  if(paused||overview||surveying||knocked||failed||journal||epochMap||menu&&!Weaving)return;
  // Waiting at a story prompt cannot exhaust the one charge required for the weak point.
  spells.Tick(dt,eleven!=null&&(XIRead||eleven.Current.kind=="Cut")||!inAges&&four!=null&&line4>=26&&line4<=32);
  blockAge+=dt;chargeAge+=dt;CombatTick(dt);
  if(InJournal||Weaving)return;
  float before=waveAge;waveAge+=dt;
  if(before<.32f&&waveAge>=.32f){
   if(leader==2&&FreeControl){
    if(waveTarget==-2&&lesson.Active)lesson.Apply(2,Skill.Wave);
    else if(waveTarget>=0&&waveTarget==enemy&&InBattle&&ClearShot(beasts[enemy].position+Vector3.up*.66f))
     DamageBeast(2,Skill.Wave);
    else if(waveFoe!=null&&waveFoe.brain.Alive&&waveFoe.root.gameObject.activeSelf&&ClearShot(waveFoe.Target))
     HitRoad(waveFoe,3,Skill.Wave);
    audioFx.PlayOneShot(discharge,.4f);
   }
   waveTarget=-1;waveFoe=null;
  }
  float age=stoneAge;stoneAge+=dt;pickupAge+=dt;lureTime=Mathf.Max(0,lureTime-dt);
  if(age<.72f&&stoneAge>=.72f){
   audioFx.PlayOneShot(stoneSound,.38f);
   if(!lesson.Active&&!inAges)lureTime=4.6f;
  }
 }
 void DamageBeast(int amount,Skill source){
  if(!LegalHit(source)||!InBattle)return;
  audioFx.PlayOneShot(impact,.33f);hits-=amount;
  if(hits>0)return;
  beastWind=hurt=0;beasts[enemy].gameObject.SetActive(false);enemy++;hits=3;health=Mathf.Min(100,health+15);
 }
 bool LegalHit(Skill skill)=>CharacterRole.Allows(leader,skill)&&
   (skill==Skill.Sword||skill==Skill.Block||skill==Skill.Wave);
 bool Spend(Skill skill,bool heavy=false){
  if(!spells.Cast(leader,skill,heavy)){Deny(spells.Failure);return false;}
  audioFx.PlayOneShot(tones[2],.44f);return true;
 }
 bool UseDevice(int kg,bool charged=false){
  if(!spells.Resize(leader,kg,charged)){Deny(spells.Failure);return false;}
  if(spells.Hot)Deny("Линза перегрелась. Хура ждёт, пока она остынет.");
  return true;
 }
 static Vector3 Hands(Traveller actor)=>(Palm(actor)+actor.armR.TransformPoint(V(.018f,-.637f,.046f)))*.5f;
 Vector3 Facing=>Quaternion.Euler(0,turn,0)*Vector3.forward;
 bool ClearShot(Vector3 p){
  var ray=p-waveFrom;var axis=waveEnd-waveFrom;
  return Spells.InBeam(ray.magnitude,Vector3.Dot(axis.normalized,ray.normalized),
   !Physics.Linecast(waveFrom,p,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore));
 }
 void Wave(){
  var from=World.Ground(side,z)+Vector3.up*(1.34f+altitude);
  var dir=Facing;float best=Spells.MaxRange+.01f;int id=-1;Stalker target=null;
  Vector3 end=from+dir*Spells.MaxRange;
  bool tooClose=false;
  void Consider(Vector3 p,int k,Stalker foe){
   var line=p-from;float dist=line.magnitude;
   if(dist>=best||Vector3.Dot(dir,line.normalized)<.82f)return;
   if(dist<Spells.MinimumRange){tooClose=true;return;}
   if(!Spells.InBeam(dist,Vector3.Dot(dir,line.normalized),
     !Physics.Linecast(from,p,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore)))return;
   best=dist;end=p;id=k;target=foe;
  }
  if(lesson.Active){end=AimPoint;id=-2;}
  else if(!inAges){
   if(InBattle)Consider(beasts[enemy].position+Vector3.up*.66f,enemy,null);
   foreach(var foe in FightPool)if(foe!=null&&foe.brain.Alive&&foe.root.gameObject.activeSelf)
    Consider(foe.Target,-1,foe);
  }
  if(tooClose&&target==null&&id==-1){Deny("Слишком близко. Отойдите хотя бы на 3,25 м.");return;}
  if(!Spend(Skill.Wave,target!=null&&target.brain.Armoured))return;
  if(id==-1&&target==null&&Physics.Linecast(from,end,out var wall,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))end=wall.point;
  waveFrom=from;waveEnd=end;waveTarget=id;waveFoe=target;waveAge=0;
  heading=Mathf.Atan2(end.x-from.x,end.z-from.z)*Mathf.Rad2Deg;
 }
 void Stone(){
  if(altitude>.05f||stoneAge<.75f||pickupAge<.38f)return;
  Skill action=spells.Carrying?Skill.Toss:Skill.Pickup;
  if(!spells.LooseItem(leader,action))return;
  if(action==Skill.Pickup){
   var root=party[1].root;
   pickupAt=World.Ground(side,z)+root.right*.23f+root.forward*.18f+Vector3.up*.072f;
   pickupAge=0;audioFx.PlayOneShot(cloth,.57f);return;
  }
  stoneStart=World.Ground(side,z)+Vector3.up*1.48f;
  var q=stoneStart+Facing*9;
  if(Physics.Linecast(stoneStart,q,out var wall,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))q=wall.point-Facing*.45f;
  for(int i=0;i<22&&!world.Clear(q.x,q.z);i++)q=Vector3.MoveTowards(q,stoneStart,.45f);
  stoneEnd=World.Ground(q.x,q.z)+Vector3.up*.09f;stoneAge=0;heading=turn;
  audioFx.PlayOneShot(swing,.26f);
 }
 void SpellInput(float dt){
  if(!FreeControl||travelling||storm.Active)return;
  if(lesson.Active&&(leader!=lesson.Actor||lesson.Step==Lessons.Stage.Done))return;
  bool wantsR=Key(KeyCode.R);
  if(leader==1){
   if(wantsR){Deny("Хура сбился на втором слове. Ничего не произошло.");audioFx.PlayOneShot(cloth,.57f);}
   if(Key(KeyCode.F)||Key(KeyCode.Mouse0)){
    if(lesson.Active&&((lesson.Required==Skill.Pickup)==spells.Carrying))return;
    bool before=spells.Carrying;Stone();
    if(lesson.Active&&before!=spells.Carrying)lesson.Apply(1,before?Skill.Toss:Skill.Pickup);
   }
   return;
  }
  if(Role.can_use_sword){
   if(lesson.Active&&lesson.Required==Skill.Block){
    if(spells.Guarding)lesson.Apply(0,Skill.Block);return;
   }
   SwordInput();return;
  }
  if(!Role.can_cast_magic)return;
  if(Key(KeyCode.V)&&(!lesson.Active||lesson.Required==Skill.Orb)){
   if(Spend(Skill.Orb)&&lesson.Active)lesson.Apply(2,Skill.Orb);
  }else if(Key(KeyCode.T)&&(!lesson.Active||lesson.Required==Skill.Infuse)){
   if(Spend(Skill.Infuse)){chargeAge=0;if(lesson.Active)lesson.Apply(2,Skill.Infuse);}
  }else if((wantsR||Key(KeyCode.Mouse0))&&(!lesson.Active||lesson.Required==Skill.Wave))Wave();
 }
 void SpellView(){
  bool walking=!menu&&!story.Complete&&!story.Reading&&!failed&&speaker<0;
  var hero=party[leader].root.position;
  SchoolView(walking,hero);
  DrawInk(walking,hero);
 }
}
}
