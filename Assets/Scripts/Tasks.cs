using System;
using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 const string ThreadsKey="Eteria115.Journal";
 Threads log;
 Errand[] jobs;
 readonly Transform[] marks=new Transform[9];
 readonly Traveller[] authors=new Traveller[9];
 readonly int[] shown=new int[9],located=new int[9];
 readonly Vector2[] places=new Vector2[9];
 int citizen=-1,companion=-1;
 int nearby=-1,modal=-1,stageIndex,page=-1;
 bool journal,epochMap;
 string digits="",hint="";
 float hintEnd,spellStamp=-10;
 Vector3 spellGoal;
 bool InJournal=>visitor>=0||companion>=0||journal||epochMap||modal>=0;
 bool Done(int id)=>log.Done(jobs,id);
 TaskPoint TaskAt(int id)=>jobs[id].steps[log.progress[id]];
 void LoadTasks(){
  jobs=JsonUtility.FromJson<Errands>(Resources.Load<TextAsset>("errands").text).jobs;
  try{log=JsonUtility.FromJson<Threads>(PlayerPrefs.GetString(ThreadsKey,PlayerPrefs.GetString("Eteria114.Journal",PlayerPrefs.GetString("Eteria113.Journal",PlayerPrefs.GetString("Eteria112.Journal",PlayerPrefs.GetString("Eteria111.Journal",PlayerPrefs.GetString("Eteria110.Journal","{}")))))))??new Threads();}catch(ArgumentException){log=new Threads();}
  log.Check(jobs);
  for(int i=0;i<shown.Length;i++)located[i]=shown[i]=-1;
  trunks.Clear();
 }
 void KeepTasks(){
  PlayerPrefs.SetString(ThreadsKey,JsonUtility.ToJson(log));PlayerPrefs.Save();
 }
 void Hint(string text){hint=text;hintEnd=Time.unscaledTime+4.3f;}
 bool StoryWalk=>!sparring&&!inAges&&!menu&&!paused&&!surveying&&!overview&&!failed&&!knocked&&!travelling&&
    (openWalkToV||openLeg||FieldWalk&&(eleven!=null||hike!=null||four!=null||story.Next>35&&!story.Shop));
 bool OpenTrail=>inAges||StoryWalk;
 bool Local(int id){
  if(id>=4)return inAges;
  if(inAges)return false;
  if(id==0)return z<800;
  if(!Profile.Ready)return false;
  if(id==1)return z>=3000&&z<5200;
  if(id==2)return z>=5200&&z<8400;
  return id==3&&z>=8800&&z<10300;
 }
 Vector2 PlaceTask(int id,TaskPoint t){
  if(id>=4)return AgePoint(t.x,t.z);
  float x=t.x;
  float d=t.z;
  if(id!=0){
   d+=Profile.Origin;
   if(id<3)x+=Profile.Center(t.z)+(t.action.StartsWith("spur")?Profile.Spur(t.z):0);
  }
  return FindClear(x,d);
 }
 Vector2 FindClear(float x,float depth){
  for(int k=0;k<185;k++){
   float a=k*2.4f,r=k*.052f;
   float u=x+r*Mathf.Sin(a),v=depth+r*Mathf.Cos(a);
   if(world.Clear(u,v)&&world.Clear(u,v-.62f))return new Vector2(u,v);
  }
  return new Vector2(x,depth);
 }
 Vector3 Foot(Vector2 v)=>World.Ground(v.x,v.y);
 void RebuildMark(int id,TaskPoint point){
  if(marks[id])Destroy(marks[id].gameObject);
  shown[id]=log.progress[id];authors[id]=null;
  var t=marks[id]=Node(point.title,world.map,Foot(places[id]));
  string a=point.action;
  if(a=="npc"){
   string actor=new[]{"Марта","Остап","Смотритель","Страж","Страж","Остап","Марта","Незнакомец","Смотритель"}[id];
   var h=authors[id]=new Traveller(world,actor);
   h.root.SetParent(t,false);h.root.localRotation=Quaternion.Euler(0,180,0);
   if(id==6||id==8){
    Thread(t,V(.48f,0,.21f),V(.49f,1.96f,.21f),.035f,101);
    Decor(t,PrimitiveType.Sphere,V(.49f,2,.21f),Vector3.one*.17f,145);
   }
  }else if(a=="robot"){
   foreach(string key in new[]{"srv.keeper","srv.right","srv.head","srv.eye"}){
    var src=reach[key];var copy=Instantiate(src,t,false);
    copy.localPosition=src.localPosition-reach["srv.keeper"].localPosition;copy.gameObject.SetActive(true);
   }
  }else if(a=="trace"){
   for(int k=0;k<4;k++)Decor(t,PrimitiveType.Sphere,V(k%2*.39f-.2f,.041f,k*.27f-.45f),V(.24f,.071f,.4f),146);
  }else if(a=="sheep"||a=="escort"){
   Scenery("Hay",t,V(.87f,0,0),0,Vector3.one,151);
  }else{
   string key=a=="shrink"?"Crate":a=="unfold"?"Pipes":id==7?"Rock_1":"CinderBlock";
   Scenery(key,t,Vector3.zero,21,Vector3.one*1.3f,150);
   for(int i=-1;i<=1;i++){
    var u=V(i*.227f,.84f,0);
    Thread(t,u-Vector3.up*.81f,u,.063f,101);
    Decor(t,PrimitiveType.Sphere,u,Vector3.one*.136f,i==0?145:99);
   }
  }
  Decor(t,PrimitiveType.Cube,V(0,2.54f,0),Vector3.one*.163f,99).localRotation=Quaternion.Euler(42,11,49);
 }
 void UpdateTasks(){
  UpdateVisitors();
  nearby=-1;float least=3.78f;
  bool active=OpenTrail&&!journal&&!epochMap&&warp<=0&&movie<=0;
  for(int i=0;i<jobs.Length;i++){
   bool available=active&&Local(i)&&log.Ready(jobs,i);
   if(!available){if(marks[i])marks[i].gameObject.SetActive(false);continue;}
   var t=TaskAt(i);
   if(located[i]!=log.progress[i]){
    places[i]=PlaceTask(i,t);located[i]=log.progress[i];
   }
   float d=(places[i]-Here).magnitude;
   if(d<96&&shown[i]!=log.progress[i]){
    // Resolve the exact spot after streamed props in this sector have become solid.
    places[i]=PlaceTask(i,t);RebuildMark(i,t);d=(places[i]-Here).magnitude;
   }
   if(marks[i])marks[i].gameObject.SetActive(d<96&&shown[i]==log.progress[i]);
   if(d<50&&authors[i]!=null){
    var actor=authors[i];
    var delta=Here-places[i];if(delta.sqrMagnitude>.01f)actor.root.rotation=Quaternion.Euler(0,Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg,0);
    actor.Pose(Time.time*2,0,0,0,0,modal==i,false);
   }
   if(d<least){least=d;nearby=i;}
  }
 }
 int TrackId(){
  if(log.selected>=0&&Local(log.selected)&&log.Ready(jobs,log.selected))return log.selected;
  int best=-1;float nearest=float.MaxValue;
  for(int i=0;i<jobs.Length;i++)if(Local(i)&&log.Ready(jobs,i)){
   float dist=(places[i]-Here).sqrMagnitude;
   if(dist<nearest){nearest=dist;best=i;}
  }
  return best;
 }
 bool deviceStamp;
 int aligned,failedTries,totalChecks;
 float dialStart;
 bool Tuning=>modal>=0&&aligned<totalChecks;
 float Signal=>Threads.Needle((Time.unscaledTime-dialStart)*(subdued?.64f:1));
 void Capture(){
  if(!Threads.Tuned(modal,stageIndex,aligned,Signal,failedTries)&&failedTries<5){
   failedTries++;audioFx.PlayOneShot(cloth,.54f);return;
  }
  if(aligned+1==totalChecks){
   if(leader!=CharacterRole.Performer(TaskAt(modal).action))return;
   var kind=TaskAt(modal).action;
   deviceStamp=kind=="shrink"||kind=="unfold";
   if(deviceStamp){
    int kg=modal==4&&stageIndex==5||kind=="unfold"?1270:modal==4?860:modal==7?58:112;
    if(!UseDevice(kg))return;
   }else if(!Spend(Skill.Orb))return;
  }
  aligned++;failedTries=0;
  audioFx.PlayOneShot(tones[aligned-1],.53f);
  if(!Tuning){
   spellStamp=Time.unscaledTime;spellGoal=Foot(places[modal])+Vector3.up*.85f;
   audioFx.PlayOneShot(TaskAt(modal).action=="shrink"?stoneSound:tones[2],.68f);
  }
 }
 bool CodePanel=>modal>=0&&jobs[modal].steps[stageIndex].action.StartsWith("pin")&&digits!="OK";
 void Digit(int k){
  digits+=k.ToString();
  if(digits.Length!=3)return;
  if(jobs[modal].steps[stageIndex].action=="pin"+digits){digits="OK";audioFx.PlayOneShot(coin,.4f);}
  else{digits="";Hint("Не совпало. Сверьтесь с записями и повторите.");audioFx.PlayOneShot(cloth);}
 }
 void SubmitTask(){
  int id=modal;
  if(id<0||CodePanel||Tuning)return;
  string answer=jobs[id].steps[stageIndex].action;
  if(!log.TurnIn(jobs,id,stageIndex,answer.StartsWith("pin")?answer.Substring(3):"",leader))return;
  modal=-1;digits="";audioFx.PlayOneShot(coin,.32f);
  if(id==5&&log.progress[5]==3){sheepPoint=AgePoint(-733,723);RememberSheep();}
  if(Done(id)){
   Hint("Получено  ·  "+jobs[id].prize);health=100;
   if(id==8){movie=.01f;audioFx.PlayOneShot(portalSound,.72f);}
   if(id>=4&&id<=7&&log.Ready(jobs,8))log.selected=8;
  }
  KeepTasks();UpdateTasks();
 }
 string Requirement(int i){
  var a=TaskAt(i).action;
  if(a=="trace"&&crouch<.69f)return "Удерживайте C, затем нажмите E";
  int needed=CharacterRole.Performer(a);
  if(needed>=0&&needed!=leader)return needed==1?"Tab   Выберите Хуру для работы с прибором":"Tab   Выберите Адриана для шара маны";
  if(a=="escort"&&(sheepPoint-Here).magnitude>8)return "Вернитесь за овцой и подведите её к загону";
  return "";
 }
 void InteractTask(){
  if(Requirement(nearby)!=""){Hint(Requirement(nearby));return;}
  modal=nearby;stageIndex=log.progress[modal];digits="";stride=0;dash=0;
  var kind=TaskAt(nearby).action;
  dialStart=Time.unscaledTime;aligned=failedTries=0;
  totalChecks=kind=="mana"||kind=="spurMana"?3:kind=="shrink"||kind=="unfold"?2:0;
 }
 bool LogInput(){
  if(visitor>=0){if(ActionKey||Key(KeyCode.Escape))visitor=-1;return true;}
  if(companion>=0){if(ActionKey||Key(KeyCode.Escape))companion=-1;return true;}
  if(modal>=0){
   if(Key(KeyCode.Escape)){modal=-1;return true;}
   if(Tuning){if(ActionKey)Capture();return true;}
   if(CodePanel){
    for(int i=1;i<=3;i++)if(Key((KeyCode)((int)KeyCode.Alpha1+i-1))){Digit(i);break;}
   }else if(ActionKey)SubmitTask();
   return true;
  }
  if(journal||epochMap){
   if(epochMap&&Key(KeyCode.J)){epochMap=false;journal=true;page=8;return true;}
   if(journal&&inAges&&Key(KeyCode.M)){journal=false;epochMap=true;return true;}
   if(Key(KeyCode.Escape)||Key(KeyCode.J)||Key(KeyCode.M)){journal=epochMap=false;}
   return true;
  }
  if(Key(KeyCode.J)||inAges&&Key(KeyCode.Escape)){
   journal=true;page=TrackId();if(page<0)page=inAges?8:0;return true;
  }
  if(inAges&&Key(KeyCode.M)){epochMap=true;return true;}
  if(inAges&&nearby<0&&gate<0&&citizen>=0&&Key(KeyCode.E)){
   companion=citizen;stride=dash=0;return true;
  }
  if(nearby>=0&&hike!=null&&!travelling&&Key(KeyCode.Tab)){leader=(leader+1)%3;return true;}
  if(Key(KeyCode.E)&&altitude<=0&&threat==null){
   if(nearby>=0){InteractTask();return true;}
   if(localResident>=0){visitor=localResident;stride=dash=0;return true;}
  }
  return false;
 }
}
}
