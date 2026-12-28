using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 Mastery arts=new Mastery();
 bool skillsOpen;
 Vector2 snare;
 int artId=-1,previousRank;
 float artAge;
 Vector3 originArt;
 readonly Stalker[] chosen=new Stalker[3];
 readonly Vector3[] bolts=new Vector3[3];
 int chainSize;
 int CompletedJobs(){
  int mask=0;
  for(int i=0;i<jobs.Length;i++)if(Done(i))mask|=1<<i;
  return mask;
 }
 int StoryRank=>Mastery.Stage(eleven!=null?11:hike!=null?hike.Chapter:four!=null?4:1,enemy,
   story.Charms>0||story.Money==38500000?1:0,story.Correct);
 int Rank=>Mathf.Max(living.Rank,arts.Rank(Mathf.Min(2,StoryRank),CompletedJobs(),sparring));
 void FreshArts(){
  StopStorm();arts=new Mastery{excluded=CompletedJobs()};skillsOpen=false;previousRank=0;artId=-1;
  foreach(var a in FightPool)if(a!=null)a.frozen=a.slow=0;
 }
 void StoreArts(){
  PlayerPrefs.SetInt(Slot+"excluded",arts.excluded);
  for(int i=0;i<7;i++)PlayerPrefs.SetFloat(Slot+"wait"+i,arts.left[i]);
 }
 void RestoreArts(string key){
  arts.excluded=PlayerPrefs.GetInt(key+"excluded",0)&511;
  for(int i=0;i<7;i++)arts.left[i]=Mathf.Clamp(PlayerPrefs.GetFloat(key+"wait"+i,0),0,Mastery.Recharge[i]);
  previousRank=Rank;
 }
 bool ArtsInput(){
  if(skillsOpen){
   if(Key(KeyCode.Escape)||Key(KeyCode.K)||Key(KeyCode.J))skillsOpen=false;
   return true;
  }
  if(!menu&&!knocked&&!paused&&!overview&&!surveying&&!InBattle&&!failed&&!Weaving&&
    (sparring||journal||StoryWalk)&&Key(KeyCode.K)){skillsOpen=true;return true;}
  if(!menu&&!sparring&&!inAges&&!InJournal&&StoryWalk&&Rank>previousRank){
   previousRank=Rank;
   Hint("Мастерство отряда "+Rank+" / 6   •   K — доступные приёмы");
  }
  return false;
 }
 bool LiveRoad(Stalker a)=>a!=null&&a.root.gameObject.activeSelf&&a.brain.Alive;
 bool Eligible(Stalker a,int id){
  if(!LiveRoad(a)||eleven!=null&&!eleven.CanDamage(a.id,leader))return false;
  var delta=a.at-Here;
  var dir=Facing;
  return Mastery.Reach(id,delta.magnitude,delta.x*dir.x+delta.y*dir.z,delta.x*dir.z-delta.y*dir.x,Sight(a));
 }
 void ActivateArt(int id){
  if(!Mastery.Enabled(id)||leader==1){Deny("Хура использует только подручные предметы и уменьшитель.");return;}
  int rank=Rank;
  if(rank<Mastery.Required(id)){Deny("Нужен уровень "+Mastery.Required(id)+"   •   K   Мастерство");return;}
  if(storm.Active)return;
  if(!arts.Ready(id,leader,rank)){Deny("Приём восстанавливается");return;}
  if(travelling||dash>0||altitude>.05f||blade.Busy||spells.Guarding){Deny("Закончите текущее движение");return;}
  var start=World.Ground(side,z);
  if(id<4){
   bool found=false;foreach(var a in FightPool)if(Eligible(a,id)){found=true;break;}
   if(!found){Deny(id==3?"Направьте взгляд вдоль линии удара":"Нет видимой цели в радиусе приёма");return;}
  }
  if(!arts.Use(id,leader,rank,spells)){Deny(spells.Delay>0?"Закончите жест":"Недостаточно маны");return;}
  if(id==6){storm.Begin();strikeCount=0;chant.pitch=RuneCast.Speed;chant.Play();return;}
  artId=id;artAge=0;originArt=start;chainSize=0;
  audioFx.PlayOneShot(leader==0?swing:leader==1?cloth:discharge,.58f);
  if(id==4){snare=Here;return;}
  if(id==5)return;
  if(id==0||id==3){
   bolts[0]=start+Vector3.up+Facing*6;
   foreach(var a in FightPool)if(Eligible(a,id)){
    HitRoad(a,id==0?2:4,Skill.Sword);
    if(a.brain.Alive&&id==0)a.brain.Stagger();
   }
   return;
  }
  for(int i=0;i<(id==1?1:3);i++){
   Stalker next=null;float best=float.MaxValue;
   var from=i==0?start+Vector3.up:bolts[i-1];
   foreach(var a in FightPool){
    if(!Eligible(a,id)||System.Array.IndexOf(chosen,a,0,i)>=0)continue;
    float dist=(a.Target-from).sqrMagnitude;
    if(dist>=best||i>0&&Physics.Linecast(from,a.Target,(1<<8)|(1<<9),QueryTriggerInteraction.Ignore))continue;
    best=dist;next=a;
   }
   if(next==null)break;
   chosen[i]=next;bolts[i]=next.Target;chainSize++;
   if(id==1)next.slow=5;else HitRoad(next,3,Skill.Wave);
  }
 }
 void ArtsTick(float dt){
  arts.Tick(dt);artAge+=dt;
  if(Key(KeyCode.L)){if(leader==2)ActivateArt(6);else Deny("Рунный вихрь доступен Адриану");}
  else if(Key(KeyCode.Z)&&leader!=1)ActivateArt(leader);
  else if(Key(KeyCode.Y)&&leader!=1)ActivateArt(leader+3);

 }
 void DrawArts(){
  if(!FieldWalk||inAges||knocked)return;
  StormView();
  var here=World.Ground(side,z);
  if(arts.shield>0)ink.Technique(5,Num(here),default,(6-arts.shield)/6);

  foreach(var a in FightPool)if(LiveRoad(a)&&(a.slow>0||a.frozen>0))
   ink.Technique(5,Num(a.root.position),default,.5f*Mathf.Repeat(a.clock,1));
  if(artAge>=.64f||artId<0||artId>=4)return;
  var src=originArt+Vector3.up;
  if(artId==0||artId==3)ink.Technique(artId,Num(artId==0?originArt:src),Num(bolts[0]),artAge/.64f);
  else for(int i=0;i<chainSize;i++)ink.Technique(artId,Num(i==0?src:bolts[i-1]),Num(bolts[i]),artAge/.64f);
 }
 string Readiness(int id)=>Mastery.Names[id]+(id==6&&storm.Active?(storm.Time<RuneCast.Burst?"  •  заряд":"  •  разряд") : StatusArt(id));
 string StatusArt(int id)=>(Rank<Mastery.Required(id)?"  ур. "+Mastery.Required(id):arts.left[id]>0?"  "+Mathf.CeilToInt(arts.left[id])+" с":"  готово");
 void SkillStrip(){
  if(!FieldWalk||inAges||InJournal||paused||surveying||overview||knocked)return;
  LogStyles();
  if(leader==1){Panel(823,426,420,105);GUI.Label(new Rect(843,429,393,30),"Хура — выживание и техника",teal);GUI.Label(new Rect(843,459,393,30),"F / ЛКМ — подручный предмет",small);GUI.Label(new Rect(843,490,393,30),"E — уменьшитель у цели",small);return;}
  Panel(823,426,420,leader==2?134:105);
  GUI.Label(new Rect(843,429,393,30),"K   Мастерство   "+Rank+" / 6     •     "+names[leader],teal);
  GUI.Label(new Rect(843,459,393,30),"Z     "+Readiness(leader),Rank>leader?small:quiet);
  GUI.Label(new Rect(843,490,393,30),"Y     "+Readiness(leader+3),Rank>leader+3?small:quiet);
  if(leader==2)GUI.Label(new Rect(843,521,393,30),"L     "+Readiness(6),Rank>=4?small:quiet);
 }
 void SkillScreen(){
  LogStyles();
  Block(0,0,1280,720,Slate);
  GUI.Label(new Rect(54,16,780,69),"Мастерство отряда     "+Rank+" / 6",title);
  GUI.Label(new Rect(58,86,1180,37),sparring?"Тренировка   •   Все приёмы доступны только здесь. Прогресс похода не меняется.":
   "+1 за каждое новое поручение и веху   •   Три клыкача, обереги, Гром, начало глав V, VI и VII",teal);
  int row=0;
  for(int i=0;i<7;i++){
   if(!Mastery.Enabled(i))continue;
   float y=126+65*row++;bool open=Rank>=Mastery.Required(i);
   Block(56,y,1168,61,new Color(.075f,.154f,.188f));
   Block(56,y,5,61,open?Tide:Color.gray);
   GUI.Label(new Rect(75,y,177,66),names[Mastery.Hero(i)]+"    "+(i<3?"Z":i==6?"L":"Y"),open?teal:quiet);
   GUI.Label(new Rect(253,y,235,66),Mastery.Names[i],open?copy:small);
   GUI.Label(new Rect(491,y,535,66),Mastery.Effects[i],quiet);
   GUI.Label(new Rect(1030,y,190,66),open?"Открыто  •  "+Mastery.Recharge[i]+" с":"Ур. "+Mastery.Required(i)+"  •  "+Mastery.Recharge[i]+" с",open?teal:quiet);
  }
  GUI.Label(new Rect(58,587,1160,41),"Время справа — перезарядка. Приёмы действуют в дорожных боях и тренировке F4.",small);
  GUI.Label(new Rect(58,634,1160,45),"Tab   Сменить героя      •      K / Esc   Вернуться      •      Для пробоя поверните камеру к цели.",teal);
 }
}
}