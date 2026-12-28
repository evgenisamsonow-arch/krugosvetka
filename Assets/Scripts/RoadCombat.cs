using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 RoadWorld roads;
 long hunted;
 float roadHurt;
 bool knocked;
 int roadArea;
 Stalker threat;
 Stalker[] packRoad;
 int FieldArea=>hike!=null?(InRing||Seven?7:Eight||Rising?8:AtLine?10:5):four!=null&&valley.root.gameObject.activeSelf?4:1;
 bool FieldWalk=>(openWalkToV||openLeg)&&RpgSideCombat?true:eleven!=null?XIField:!menu&&!Weaving&&(hike!=null?hike.Walking&&!OnFootway:four!=null?four.Roam:
  !story.Reading&&speaker<0&&!failed&&!lesson.Active&&!InBattle&&(story.Next==361||story.Next==55||story.Next==63));

 float SwingPose=>Role.can_use_sword&&FreeControl?blade.Weight*.38f:0;
 sealed class Stalker {
  public int id;
  public Hunt brain;
  public Transform root;
  public Mesh skin;
  public Vector3[] pose;
  public Vector2 nest,at,aim,lockedPoint;
  public float frozen,slow;
  public float stride,clock,delay,rushDistance;
  public bool crossed;
  public RoadModel model;
  public MaterialPropertyBlock stain;
  public MeshRenderer renderer;
  public Traveller xiHuman;
  public Transform xiRotor;
  public Vector3 Target=>root.position+Vector3.up*brain.eye;
  public void Draw(float dt,bool moving){
   var state=brain.state;
   if(xiHuman!=null){clock+=dt;xiHuman.Pose(clock*6,moving?22:0,brain.Alive?0:.8f,0,brain.Locked?.74f:0,false,!brain.Alive);return;}
   if(xiRotor){clock+=dt;xiRotor.Rotate(0,brain.Alive?dt*1060:0,0);if(!brain.Alive)root.localRotation=Quaternion.Euler(22,0,36);return;}
   clock+=dt;stride+=moving?dt*brain.pace*.42f:0;
   delay-=dt;if(delay>0)return;
   delay=.026f;
   bool recovery=state==Hunt.Mode.Recover&&brain.age<.39f;
   int clip=!brain.Alive?3:brain.Locked||recovery?2:moving?1:0;
   float u=clip==0?Mathf.Repeat(clock*.7f,1):clip==1?Mathf.Repeat(stride,1):
      clip==3?Mathf.Clamp01(brain.age/1.14f):
      recovery?.66f+.34f*brain.age/.39f:state==Hunt.Mode.Warn?.31f*brain.age/brain.warning:.31f+.35f*brain.age/Hunt.RushTime;
   var frames=model.clips[clip];
   float f=Mathf.Clamp01(u)*(frames.Length-1);
   int a=(int)f,b=Mathf.Min(frames.Length-1,a+1);
   for(int i=0;i<pose.Length;i++)pose[i]=Vector3.LerpUnclamped(frames[a][i],frames[b][i],f-a);
   skin.vertices=pose;skin.RecalculateNormals();skin.RecalculateBounds();
   stain.SetColor("_Color",brain.flash>0?new Color(1.9f,.49f,.41f):brain.Locked?new Color(1.57f,.71f,.5f):Color.white);
   stain.SetFloat("_Glow",brain.flash>0?.75f:brain.Locked?.43f:.07f);renderer.SetPropertyBlock(stain);
  }
 }
 void SetUpRoad(){
  roads=new RoadWorld(world);
  packRoad=new Stalker[roads.sites.Length];
 }
 void ResetRoad(){
  hunted=0;threat=null;knocked=false;roadHurt=0;
  if(packRoad==null)return;
  foreach(var a in packRoad)if(a!=null){
   a.brain.Reset();a.at=a.nest;a.root.gameObject.SetActive(false);
  }
  roads.Stream(10,1,fullDetail);
 }
 void RoadRestore(string key){
  long.TryParse(PlayerPrefs.GetString(key+"cleared","0"),out hunted);
  health=Mathf.Clamp(PlayerPrefs.GetInt(key+"vital",100),1,100);
  roadHurt=1.8f;
 }
 void RoadSave(){
  PlayerPrefs.SetString(Slot+"cleared",hunted.ToString());
  PlayerPrefs.SetInt(Slot+"vital",health);
 }
 void RoadView(){
  int area=FieldArea;
  roads.Stream(z,ElevenLand.WorldReady&&!inAges?RoadWorld.Area(z):area,fullDetail);
  if(!FieldWalk){
   if(threat!=null)threat=null;
   foreach(var a in packRoad)if(a!=null&&a.root.gameObject.activeSelf)a.root.gameObject.SetActive(false);
  }
 }
 Stalker SpawnRoad(int id){
  RoadSite p=roads.sites[id];
  var at=RpgRoadNest(p.Point,p.name);
  if(!world.Clear(at.x,at.y)){
   bool found=false;
   for(int i=1;i<=72;i++){
    Vector2 v=p.Point+new Vector2(Mathf.Sin(i*2.4f),Mathf.Cos(i*2.4f))*(.22f+i*.049f);
    if(world.Clear(v.x,v.y)){at=v;found=true;break;}
   }
   if(!found)return null;
  }
  var h=new Hunt(p.name);var data=roads.models[p.name];
  var o=new GameObject(h.title);var mesh=Instantiate(data.mesh);mesh.MarkDynamic();
  o.transform.SetParent(world.map,false);
  o.AddComponent<MeshFilter>().sharedMesh=mesh;
  var renderer=o.AddComponent<MeshRenderer>();renderer.sharedMaterial=world.Paint(152);
  var a=new Stalker{id=id,brain=h,root=o.transform,skin=mesh,pose=new Vector3[mesh.vertexCount],
    nest=at,at=at,model=data,clock=id*.74f,stain=new MaterialPropertyBlock(),renderer=renderer};
  o.transform.position=World.Ground(at.x,at.y);o.transform.rotation=Quaternion.Euler(0,180,0);
  return packRoad[id]=a;
 }
 bool Sight(Stalker a){
  Vector3 p=World.Ground(side,z)+Vector3.up*(1.03f+altitude);
  return !Physics.Linecast(p,a.Target,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore);
 }
 bool WalkHunter(Stalker a,Vector2 move,bool straight){
  float origin=Relief.Height(a.at.x,a.at.y);
  for(int i=0;i<(straight?1:5);i++){
   float t=i==0?0:i==1?.66f:i==2?-.66f:i==3?1.32f:-1.32f;
   var v=a.at+new Vector2(move.x*Mathf.Cos(t)-move.y*Mathf.Sin(t),move.y*Mathf.Cos(t)+move.x*Mathf.Sin(t));
   bool clear=eleven!=null&&eleven.Encounter==1&&!RpgSideFoe(a)?RaidStep(a,v):world.Clear(v.x,v.y);
   if(clear&&Mathf.Abs(Relief.Height(v.x,v.y)-origin)<.58f){a.at=v;return true;}
  }
  return false;
 }
 void TrackHunter(Stalker a,float dt,float distance){
  Hunt h=a.brain;var prior=h.state;
  if(h.Alive){
   if(a.frozen>0){a.frozen=Mathf.Max(0,a.frozen-dt);a.Draw(dt,false);return;}
   if(a.slow>0){a.slow=Mathf.Max(0,a.slow-dt);dt*=.3f;}
  }
  float leash=Vector2.Distance(a.nest,a.at);
  Vector2 bait=new Vector2(stoneEnd.x,stoneEnd.z);
  bool follow=Luring&&(a.at-bait).sqrMagnitude<14*14;
  bool see=!follow&&distance<17&&Sight(a);
  bool strike=h.Tick(dt,distance,leash,see);
  if(prior==Hunt.Mode.Roam&&h.Engaged){
   audioFx.PlayOneShot(h.model=="Bat"?wingSound:beastCall,.33f);
  }
  if(prior!=h.state&&h.state==Hunt.Mode.Warn){
   a.lockedPoint=Here;a.aim=(Here-a.at).normalized;a.rushDistance=Mathf.Min(h.rush,Mathf.Max(0,distance-.95f));
   a.crossed=false;audioFx.PlayOneShot(h.model=="Ghost_Skull"?deflect:swing,.42f);
  }
  var prev=a.at;
  if(h.state==Hunt.Mode.Rush&&!h.Ranged){
   var delta=a.aim*(a.rushDistance*Mathf.Min(dt,Hunt.RushTime-h.age)/Hunt.RushTime);
   int n=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.135f));
   for(int i=0;i<n;i++)if(!WalkHunter(a,delta/n,true))break;
  }else if(h.state==Hunt.Mode.Pursue||h.state==Hunt.Mode.Home||h.state==Hunt.Mode.Roam){
   Vector2 goal=follow?bait:h.state==Hunt.Mode.Pursue?Here:h.state==Hunt.Mode.Home?a.nest:
     a.nest+new Vector2(Mathf.Sin(a.clock*.68f),Mathf.Cos(a.clock*.44f))*.81f;
   Vector2 move=Vector2.MoveTowards(a.at,goal,dt*(h.state==Hunt.Mode.Roam?.52f:h.pace))-a.at;
   if(h.state==Hunt.Mode.Pursue&&!follow){
    Vector2 push=Vector2.zero;
    foreach(var b in FightPool){
     if(b==null||b==a||!b.brain.Alive||!b.root.gameObject.activeSelf)continue;
     Vector2 line=a.at-b.at;
     if(line.sqrMagnitude<2.56f)push+=line.normalized*(1.6f-line.magnitude);
    }
    move=Vector2.ClampMagnitude(move+push*(dt*4.3f),dt*h.pace);
   }
   if(move.sqrMagnitude>.000001f)WalkHunter(a,move,false);
   if(eleven==null&&h.state==Hunt.Mode.Home&&h.age>9&&distance>12){a.at=a.nest;h.Reset();}
  }
  var dir=h.Locked?a.aim:follow?bait-a.at:h.Engaged?Here-a.at:a.at-prev;
  if(dir.sqrMagnitude>.000001f)a.root.rotation=Quaternion.RotateTowards(a.root.rotation,Quaternion.LookRotation(V(dir.x,0,dir.y)),dt*420);
  if(h.state==Hunt.Mode.Stagger&&dir.sqrMagnitude>.0001f)a.root.rotation=Quaternion.LookRotation(V(dir.x,0,dir.y))*
    Quaternion.Euler(-21*Mathf.Sin(Mathf.PI*h.age/Hunt.StunTime),0,8*Mathf.Sin(Mathf.PI*h.age/Hunt.StunTime));
  float lift=0;
  if(h.model=="Spider"&&h.state==Hunt.Mode.Rush)lift=.42f*Mathf.Sin(Mathf.PI*h.age/Hunt.RushTime);
  if(h.model=="XI_Drone"&&h.Alive)lift=.85f+.14f*Mathf.Sin(a.clock*3.4f);
  if(h.model=="Bat"&&h.Alive){
   lift=h.state==Hunt.Mode.Rush?.52f*(1-h.age/Hunt.RushTime):h.state==Hunt.Mode.Recover?Mathf.Min(.52f,h.age):.52f+.14f*Mathf.Sin(a.clock*4.1f);
  }
  a.root.position=World.Ground(a.at.x,a.at.y)+Vector3.up*lift;
  if(!h.Ranged&&h.state==Hunt.Mode.Rush&&Vector2.Distance(a.at,Here)<1.58f&&altitude<.83f&&dash<=0&&Sight(a)&&roadHurt<=0)a.crossed=true;
  bool touched=h.Ranged?Vector2.Distance(a.lockedPoint,Here)<=1.56f:a.crossed&&Vector2.Distance(a.at,Here)<1.92f;
  if(strike&&h.Ranged)audioFx.PlayOneShot(discharge,.38f);
  if(!follow&&strike&&touched&&roadHurt<=0&&altitude<.83f&&dash<=0&&Sight(a)){
   if(arts.Reflect()){
    ImpactSeal(a.Target);ResolveRoadDamage(a,2);roadHurt=.4f;
   }else if(spells.Guarding&&Role.can_use_sword){
    ImpactSeal(World.Ground(side,z)+Vector3.up*.86f+V(-a.aim.x,0,-a.aim.y)*.84f);
    if(spells.Riposte(leader,Vector2.Distance(a.at,Here),!h.Ranged)){
     h.Stagger();a.crossed=false;StartCounter(new DuelTarget(null,a));
    }
   }else{
    health=Mathf.Max(0,health-Mathf.Max(1,h.power-living.armor*2));roadHurt=.69f;audioFx.PlayOneShot(impact,.72f);
    if(health==0){knocked=true;stride=dash=0;altitude=vy=0;}
   }
  }
  a.Draw(dt,Vector2.Distance(prev,a.at)>dt*1.1f);
 }
 void WarningInk(){
  if(!inAges&&InBattle&&beastWind>0&&!failed&&!paused)
   ink.Warning(Num(beasts[enemy].position+Vector3.up*.7f),Num(World.Ground(side,z)),1-beastWind/.62f,0,false);
  if(!FieldWalk||overview||surveying||knocked)return;
  foreach(var a in FightPool){
   if(a==null||!a.root.gameObject.activeSelf||!a.brain.Locked)continue;
   var h=a.brain;bool prime=h.state==Hunt.Mode.Warn;
   var point=World.Ground(a.lockedPoint.x,a.lockedPoint.y);
   ink.Warning(Num(a.Target),Num(point),prime?h.age/h.warning:1,prime?0:h.age/Hunt.RushTime,h.Ranged);
  }
 }
 void HitRoad(Stalker a,int amount,Skill source){
  if(!LegalHit(source)||a==null||!a.brain.Alive||!XIDamageAllowed(a))return;
  ResolveRoadDamage(a,amount+(Role.can_use_sword?living.sword:0));
 }
 void ResolveRoadDamage(Stalker a,int amount){
  if(!XIDamageAllowed(a))return;
  audioFx.PlayOneShot(impact,.43f);
  if(a.brain.Damage(amount)){if(RpgFinishFoe(a)){if(threat==a)threat=null;return;}
   if(eleven!=null){eleven.Down(a.id);RaidDisarm(a);XISave();}else {if(!Hunt.Marked(hunted,a.id)&&!sparring&&!inAges)living.Earn(2500,24);hunted=Hunt.Mark(hunted,a.id);}health=Mathf.Min(100,health+12);
   if(threat==a)threat=null;
  }
 }
 void RoadTick(float dt){
  threat=null;
  if(!FieldWalk)return;
  ArmGuard();
  roadArea=FieldArea;
  if(!travelling&&!InJournal){StormTick(dt);ArtsTick(dt);}
  roadHurt=Mathf.Max(0,roadHurt-dt);
  float nearest=999;
  for(int i=0;i<packRoad.Length;i++){
   if(sparring&&System.Array.IndexOf(drillIds,i)<0)continue;
   var a=packRoad[i];var p=roads.sites[i];
   bool cleared=Hunt.Marked(hunted,i);
   if(RoadWorld.Area(p.z)!=roadArea||(p.Point-Here).sqrMagnitude>49*49||cleared&&(a==null||a.brain.Alive||a.brain.age>1.65f)){
    if(a!=null&&a.root.gameObject.activeSelf){a.root.gameObject.SetActive(false);a.at=a.nest;if(!cleared)a.brain.Reset();}
    continue;
   }
   if(a==null)a=SpawnRoad(i);
   if(a==null)continue;
   if(!a.root.gameObject.activeSelf)a.root.gameObject.SetActive(true);
   float distance=Vector2.Distance(a.at,Here);
   if(distance>28&&!a.brain.Engaged&&a.brain.state==Hunt.Mode.Roam)continue;
   TrackHunter(a,dt,distance);
   if(knocked)return;
   if(a.brain.Alive&&distance<nearest&&distance<15&&Sight(a)){threat=a;nearest=distance;}
  }
 }
 bool RoadRetry(){
  if(!knocked)return false;
  if(ActionKey){
   health=100;knocked=false;party[leader].body.localRotation=Quaternion.identity;ResetMagic();roadHurt=3.4f;
   if(world.Clear(lastSafe.x,lastSafe.y))EnterArea(lastSafe.x,lastSafe.y);
   foreach(var a in packRoad)if(a!=null&&a.brain.Alive){
    a.brain.Reset();a.at=a.nest;a.root.position=World.Ground(a.at.x,a.at.y);
   }
  }
  return true;
 }
 void RoadPose(){
  if(!FieldWalk)return;
  var h=party[leader];
  if(knocked){
   h.body.localRotation=Quaternion.Euler(28,0,0);
   h.head.localRotation=Quaternion.Euler(39,0,0);
   return;
  }
 }
 void RoadHud(){
  SkillStrip();
  if(knocked){
   Panel(350,243,580,205);
   GUI.Label(new Rect(389,269,521,74),"Отряд повержен",title);
   GUI.Label(new Rect(392,355,505,53),"E    Подняться и продолжить путь",copy);return;
  }
  if(!FieldWalk||threat==null||paused||overview||surveying)return;
  var shown=Role.can_use_sword&&pinned.Live&&pinned.road!=null?pinned.road:threat;
  var h=shown.brain;var delta=shown.at-Here;
  float angle=Mathf.DeltaAngle(turn,Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg);
  string way=Mathf.Abs(angle)>123?"позади":angle< -28?"слева":angle>28?"справа":"впереди";
  var alert=h.Locked?new Color(1,.39f,.18f):new Color(.98f,.73f,.32f);
  Panel(823,142,420,165);
  GUI.Label(new Rect(843,147,388,37),h.title+"   ·   "+way+"   "+Mathf.CeilToInt(delta.magnitude)+" м",small);
  Block(844,187,373,5,new Color(.21f,.27f,.29f));Block(844,187,373f*h.life/h.maximum,5,alert);
  string phaseText=spells.Guarding?(spells.Parry>0?"Парирование":"Блок"):h.state==Hunt.Mode.Stagger?"Оглушение":h.Locked?"Уклонитесь":Role.can_use_sword?"Удар мечом":Role.can_cast_magic?"Держите дистанцию":"Отвлечение";
  GUI.Label(new Rect(843,195,389,36),phaseText+"    ·    ОЗ "+health,copy);
  Block(844,235,373,4,new Color(.17f,.22f,.24f));Block(844,235,3.73f*health,4,new Color(.24f,.88f,.74f));
  GUI.Label(new Rect(843,245,389,26),Role.can_use_sword?"ЛКМ   Серия   •   X   Тяжёлый":Role.can_cast_magic?"R   Свет    •    от 3,25 до 16 м":"F   Камень    •    Q   Уклонение",small);
  GUI.Label(new Rect(843,270,385,28),Role.can_cast_magic?(h.Armoured?"Тяжёлая броня    •    45 маны":"Волна    •    22 маны"):Role.can_use_sword?"Ctrl   Блок    •    Q   Уход":"Бросок отвлекает без урона",small);
 }
}
}
