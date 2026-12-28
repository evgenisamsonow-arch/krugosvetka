using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  ElevenJourney eleven;
  const string XIKey="Eteria115.Eleven.",XILegacyKey="Eteria114.Eleven.";
  bool HasEleven=>PlayerPrefs.HasKey(XIKey+"index")||PlayerPrefs.HasKey(XILegacyKey+"index");
  bool XIRead=>eleven!=null&&eleven.Current.kind=="Read";
  bool XIField=>eleven!=null&&!XIRead&&(!eleven.Final||living.freeWorld)&&!paused&&!knocked&&!openMap&&!atlasOpen;
  Stalker[] elevenFoes=new Stalker[0];
  Stalker[] xiCombatTargets=new Stalker[0];
  Stalker[] FightPool=>RpgFightPool();
  void XIRefreshTargets(){xiCombatTargets=eleven!=null&&eleven.Combat?elevenFoes.Where(a=>a!=null&&a.id<eleven.Current.arg).ToArray():new Stalker[0];}
  int xiRegion=-1;
  float xiFxAge,xiFlashSave,xiRescueAge;
  bool xiMovingPerson;
  Transform xiProjectile;
  Vector3 xiThrowFrom,xiThrowTo;
  string xiInfo="";
  string XIZoneName(int z)=>z==0?"Лагерь у ветряков":z==1?"Зеркальные солончаки":z==2?"Оранжерея без купола":z==3?"Цветущий каньон":z==4?"Затопленный стеклянный город":z==5?"Облачная гряда":"Мост судеб и Мили'он";
  void StartEleven(bool restore=false,bool fromJourney=false){
   var previous=Here;
   if(eleven!=null)ExitEleven();
   if(!fromJourney)ResetGame();else ExitJourney();
   if(valley==null)valley=new Valley(world);
   if(reach==null)SetupJourney();
   // No previous chapter save is changed. XI uses its own key range.
   var data=Resources.Load<TextAsset>("chapter11");
   if(!data){Deny("Не найден текст XI");menu=true;return;}
   eleven=new ElevenJourney(JsonUtility.FromJson<ElevenBook>(data.text));
   // Only these two zone-6 beats stand on the valley side of the canonical portal.
   foreach(var step in eleven.Book.steps)if(step.zone==6&&(step.tag=="returnBridge"||step.tag=="openHome"))
    step.z+=Valley.Origin-1000;
   menu=paused=failed=knocked=overview=surveying=skillsOpen=journal=epochMap=false;
   enemy=3;health=100;xiRegion=-1;xiFxAge=10;xiMovingPerson=false;spells.RestoreExpedition(100,100,0);
   foreach(var b in beasts)b.gameObject.SetActive(false);
   foreach(var b in packRoad)if(b!=null)b.root.gameObject.SetActive(false);
   foreach(var r in residents)r.root.gameObject.SetActive(false);
   foreach(var b in birds)b.gameObject.SetActive(false);
   foreach(var d in dust)d.gameObject.SetActive(false);
   merchant.root.gameObject.SetActive(false);grom.root.gameObject.SetActive(false);practice.gameObject.SetActive(false);
   passage.Hide();lesson=new Lessons();cam.farClipPlane=820;
   PreparePhysicalWorld();openMap=false;
   if(fromJourney){
    // The rail journey already brought the party here. Disable only the riding camera;
    // do not replace side/z. Disembark using the visible physical platform.
    lastSafe=Here;turn=heading=0;Regroup();
   }else {EnterArea(2,11490);lastSafe=Here;}
   string loadKey=PlayerPrefs.HasKey(XIKey+"index")?XIKey:XILegacyKey;
   int index=PlayerPrefs.GetInt(loadKey+"index",-1);
   if(loadKey==XILegacyKey)index=Array.FindIndex(eleven.Book.steps,q=>q.legacyIndex==index);
   else if(PlayerPrefs.HasKey(loadKey+"stable"))index=Array.FindIndex(eleven.Book.steps,q=>q.stableId==PlayerPrefs.GetString(loadKey+"stable"));
   if(restore&&HasEleven&&eleven.Restore(index,PlayerPrefs.GetInt(loadKey+"enc"),PlayerPrefs.GetInt(loadKey+"down"),PlayerPrefs.GetInt(loadKey+"rescued"))){
    health=Mathf.Clamp(PlayerPrefs.GetInt(loadKey+"hp",100),1,100);leader=Mathf.Clamp(PlayerPrefs.GetInt(loadKey+"hero",0),0,2);
    spells.RestoreExpedition(PlayerPrefs.GetFloat(loadKey+"mana",100),PlayerPrefs.GetFloat(loadKey+"heat",0),PlayerPrefs.GetFloat(loadKey+"gold",0),PlayerPrefs.GetInt(loadKey+"hot",0)!=0);
    RestoreArts(loadKey);
    // Resolve the saved foot position before placing raiders, including a 5/6 restore.
    bool restoringRaid=eleven.Encounter==1&&!eleventhEncounterGone();
    if(!restoringRaid)XIEnterStep(true);
    float x=PlayerPrefs.GetFloat(loadKey+"x",side),d=PlayerPrefs.GetFloat(loadKey+"z",z);
    if(loadKey==XILegacyKey&&eleven.Current.zone>0&&eleven.Current.zone<6){
     x=ElevenLand.OriginX(eleventhZone())+(x-350*eleventhZone());d=ElevenLand.OriginZ(eleventhZone())+(d-11800);
    }
    if(PlayerPrefs.GetInt(loadKey+"valleyLayout",0)==0)ElevenLand.UpgradeValley(ref x,ref d);
    roads.Stream(d,RoadWorld.Area(d),fullDetail);Physics.SyncTransforms();
    if(!world.Clear(x,d)&&d>=Valley.Origin-18&&d<=ElevenLand.ValleyEnd){
     var free=FindClear(x,d);x=free.x;d=free.y;
    }
    if(TeluriTerrain.Inside(x,d)&&storyRiftRestorePermitted(loadKey)){BuildTeluri();Physics.SyncTransforms();}if(world.Clear(x,d))EnterArea(x,d);
    else {var q=eleven.Current;float xx=ElevenLand.OriginX(q.zone)+q.x,zz=ElevenLand.OriginZ(q.zone)+q.z;if(world.Clear(xx,zz))EnterArea(xx,zz);}
    if(loadKey==XIKey)RestoreWalkState(loadKey);
    if(restoringRaid)XIEnterStep(true);
   }else XIEnterStep(false);
   InitStoryRift(restore,loadKey);if(living.freeWorld)EnsureFreeBridge();XISave();ResumeStoryRift();
  }
  int eleventhZone()=>eleven.Current.zone;
  void ExitEleven(){
   CancelStoryRift();
   if(eleven==null)return;
   XIHideCombat();
   if(xiProjectile)xiProjectile.gameObject.SetActive(false);
   if(reach!=null&&reach.KeepOpen){reach.root.gameObject.SetActive(true);}
   ElevenLand.Active=false;openMap=false;eleven=null;xiRegion=-1;knocked=false;skillsOpen=false;spells.Switch();StopStorm();
   cam.farClipPlane=182;cam.nearClipPlane=.045f;
  }
  void XISave(){
   if(eleven==null||inAges)return;
   PlayerPrefs.SetInt(XIKey+"index",eleven.Index);PlayerPrefs.SetString(XIKey+"stable",eleven.Current.stableId??"");PlayerPrefs.SetInt(XIKey+"enc",eleven.Encounter);PlayerPrefs.SetInt(XIKey+"down",eleven.Defeated);PlayerPrefs.SetInt(XIKey+"rescued",eleven.Rescued);
   PlayerPrefs.SetInt(XIKey+"hero",leader);PlayerPrefs.SetInt(XIKey+"hp",Math.Max(1,health));
   PlayerPrefs.SetFloat(XIKey+"x",side);PlayerPrefs.SetFloat(XIKey+"z",z);

   PlayerPrefs.SetInt(XIKey+"excluded",arts.excluded);
   for(int i=0;i<7;i++)PlayerPrefs.SetFloat(XIKey+"wait"+i,arts.left[i]);
   SaveStoryRift();StoreWalkState(XIKey);PlayerPrefs.Save();xiFlashSave=1.2f;
  }
  void XIRegion(int region){
   if(xiRegion==region)return;
   XIHideCombat();
   xiRegion=region;ElevenLand.Active=true;ElevenLand.Zone=region;
   PreparePhysicalWorld();XIStateVisuals();
   // Objective region changes, the player transform and visible world do not.
  }
  // Road bends are compass hints only. Moving off the route never moves the party.
  List<Vector2> storyRoad;
  int roadBend;
  float storyDistance;
  Vector2 StoryDirection(Vector2 feet,Vector2 goal){
   if(storyRoad==null){
    storyRoad=StoryRoad(eleven.Current.tag,goal);roadBend=0;
   }
   if(storyRoad.Count<2){
    storyDistance=Vector2.Distance(feet,goal);
    return OpenGuide(feet,goal);
   }
   // Rejoin the nearest segment on loading a save or returning from a detour.
   float best=(feet-storyRoad[0]).sqrMagnitude;
   int nearest=0;
   for(int i=1;i<storyRoad.Count;i++){
    var a=storyRoad[i-1];var v=storyRoad[i]-a;
    float f=Mathf.Clamp01(Vector2.Dot(feet-a,v)/Mathf.Max(.01f,v.sqrMagnitude));
    float d=(feet-a-v*f).sqrMagnitude;
    if(d+.25f<best){best=d;nearest=i;}
   }
   // A short projection past a corner can still lie behind a building.
   // Keep the approach bend until the player reaches the next clear stretch.
   if(best<1.8f*1.8f&&nearest>roadBend)roadBend=nearest;
   else if(best>24*24&&nearest<roadBend)roadBend=nearest;
   while(roadBend+1<storyRoad.Count&&(feet-storyRoad[roadBend]).sqrMagnitude<.46f*.46f)roadBend++;
   var target=storyRoad[roadBend];
   storyDistance=Vector2.Distance(feet,target);
   for(int i=roadBend+1;i<storyRoad.Count;i++)storyDistance+=Vector2.Distance(storyRoad[i-1],storyRoad[i]);
   return target;
  }
  List<Vector2> CoastalPath(){
   var p=new List<Vector2>{new Vector2(28,11500),new Vector2(35,11500),new Vector2(35,11489),new Vector2(30,11484),new Vector2(30,11100),new Vector2(30,10255),new Vector2(-40,10230),new Vector2(-40,9160)};
   for(int z=9160;z>ElevenLand.CoastJoin;z-=40)p.Add(new Vector2(ElevenLand.OuterCenter(z),z));
   p.Add(new Vector2(ElevenLand.OuterCenter(ElevenLand.CoastJoin),ElevenLand.CoastJoin));p.Add(new Vector2(0,ElevenLand.ValleyStart+58));p.Add(new Vector2(0,Valley.Origin+1));return p;
  }
 List<Vector2> StoryRoad(string tag,Vector2 target){
  var route=new List<Vector2>();
  void P(float x,float z0)=>route.Add(new Vector2(x,z0));
  void N(int start,int end){
   int sign=end>=start?1:-1;
   for(int i=start;;i+=sign){var a=ElevenLand.NorthRoad[i];P(a.x,a.z);if(i==end)break;}
  }
  switch(tag){
   case "leaveCamp":P(4,11500);N(2,3);break;
   case "saltStart":N(4,8);break;
   case "gardenEnter":N(11,14);break;
   case "canyonEnter":N(16,18);break;
   case "lakeEnter":N(22,24);break;
   case "cloudEnter":P(530,12384);N(27,30);break;
   case "returnNight1":N(30,27);break;
   case "returnCanyon":N(24,20);break;
   case "returnMira":N(18,16);break;
   case "returnBridge":N(15,3);route.AddRange(CoastalPath());route.RemoveAt(route.Count-1);break;
   case "returnFortressN":P(0,460);P(-32,455);break;
   case "returnMerchant":P(-32,364);P(-4.15f,364);P(-4.15f,349);P(0,347);break;
   case "returnGate":P(0,346);break;
   case "returnSquare":P(0,10);break;
  }
  route.Add(target);return route;
 }
  void XIEnterStep(bool restore=false){
   storyRoad=null;
   if(eleven==null)return;
   living.optionalSkipped+=eleven.SkipOptionalRests();XIRegion(eleven.Current.zone);
   xiInfo="";xiMovingPerson=false;
   var b=eleven.Current;RpgBattleAction(b);
   if(b.kind=="Spawn"){
    RpgArenaGuide(b);return;
   }
   // Hero is chosen by the player. The objective explains which role is required.
   if(b.kind=="Read"){stride=altitude=vy=dash=0;StopStorm();}
   else if(b.kind=="Fight"&&elevenFoes.Length==0)XIRestoreCombat();
   if(restore)XIRestoreCombat();
   XIStateVisuals();
   if(eleventhEncounterGone())XIHideCombat();
   XIRefreshTargets();
  }
  bool eleventhEncounterGone(){
   if(eleven==null)return true;
   return eleven.Encounter==1&&eleven.Passed("tagorPeace")||eleven.Encounter==2&&eleven.Passed("droneFinish")||eleven.Encounter==3&&eleven.Passed("crawlerFinish")||eleven.Encounter==4&&eleven.Passed("marauderPeace");
  }
  void XIAdvance(){
   if(eleven==null)return;
   bool huraReveal=eleven.IsHuraReveal&&storyRiftStatus==0;string last=eleven.Current.tag;
   if(eleven.Press(leader,true,true)){if(last=="raidFinish"||last=="droneFinish"||last=="crawlerFinish"||last=="marauderFinish"){living.battleMasks[eleven.Encounter]=eleven.Defeated;Debug.Log("RPG BATTLE COMPLETE group="+eleven.Encounter+" mask="+eleven.Defeated+" count="+eleven.DefeatedCount);}
    // Optional camp slots no longer restore resources automatically.
    XIStateVisuals();XIEnterStep();if(huraReveal){TriggerStoryRift();return;}XISave();
   }
  }
  void XIHideCombat(){
   foreach(var a in elevenFoes)if(a!=null&&a.root){a.root.gameObject.SetActive(false);Destroy(a.root.gameObject);}
   elevenFoes=new Stalker[0];xiCombatTargets=new Stalker[0];threat=null;ClearBlade();
  }
  void XIRestoreCombat(){
   if(eleven.Encounter<=0||eleventhEncounterGone())return;
   if(elevenFoes.Length==0)XISpawnCombat(eleven.Encounter);
   for(int i=0;i<elevenFoes.Length;i++)if((eleven.Defeated&(1<<i))!=0&&elevenFoes[i].brain.Alive)elevenFoes[i].brain.Damage(999);
  }
  void XISpawnCombat(int group){
   XIHideCombat();
   int n=group==1?6:group==4?4:3;
   elevenFoes=new Stalker[n];
   if(group==1)Physics.SyncTransforms();
   for(int i=0;i<n;i++){
    bool drone=group==2,crawler=group==3,ranged=group==1&&(i==2||i==3);
    string type=drone?"XI_Drone":crawler?"XI_Crawler":ranged?"XI_Shooter":"XI_Raider";
    var h=new Hunt(type);
    Vector2 at=RpgArenaSpawn(group,i,n);
    Transform root;Traveller human=null;Transform rotor=null;Mesh skin=null;RoadModel model=null;MeshRenderer renderer=null;Vector3[] pose=null;
    if(crawler){
     model=roads.models["Spider"];var m=Instantiate(model.mesh);m.MarkDynamic();
     root=Surface("Панцирный ползун",xiZones[xiRegion],m,148);skin=m;pose=new Vector3[m.vertexCount];renderer=root.GetComponent<MeshRenderer>();
    }else if(drone){
     root=Node("Чистильщик",xiZones[xiRegion],Vector3.zero);
     XIObj(root,"низкий металлический корпус",PrimitiveType.Sphere,V(0,.15f,0),V(1.13f,.46f,.9f),101);
     XIPlain(root,"красная линза",PrimitiveType.Sphere,V(0,.15f,.43f),V(.21f,.18f,.12f),xiRed);
     rotor=Node("винты",root,V(0,.46f,0));for(int k=0;k<2;k++)XIObj(rotor,"винт",PrimitiveType.Cube,Vector3.zero,k==0?V(1.55f,.055f,.11f):V(.11f,.055f,1.55f),101);
    }else{
     human=new Traveller(world,"Страж");root=human.root;root.name=group==1?"Нападающий лагеря":"Мародёр";
     root.SetParent(xiZones[xiRegion],false);
     var hand=human.armL;
     XIObj(hand,"щит из дорожного знака",PrimitiveType.Cube,V(.03f,-.5f,.16f),V(.53f,.67f,.10f),101);
    }
    root.position=World.Ground(at.x,at.y)+(drone?V(0,1,0):Vector3.zero);
    root.rotation=Quaternion.LookRotation(V(0,0,-1));
    var a=new Stalker{id=i,brain=h,root=root,nest=at,at=at,skin=skin,pose=pose,model=model,stain=new MaterialPropertyBlock(),renderer=renderer,clock=i*.74f,xiHuman=human,xiRotor=rotor};
    elevenFoes[i]=a;
    if((eleven.Defeated&(1<<i))!=0){h.Damage(999);RaidDisarm(a);}
   }
   XIRefreshTargets();
  }
  bool XIDamageAllowed(Stalker a)=>RpgSideFoe(a)?eleven==null||!eleven.Combat:eleven==null||
    (a.id>=0&&a.id<elevenFoes.Length&&elevenFoes[a.id]==a&&eleven.CanDamage(a.id,leader));
  void XICombatTick(float dt){
   if(elevenFoes.Length==0)XIRestoreCombat();
   threat=null;roadHurt=Mathf.Max(0,roadHurt-dt);
   if(knocked)return;
   bool fight=eleven.Combat;
   if(fight||RpgSideCombat){ArmGuard();StormTick(dt);ArtsTick(dt);}else{arts.Tick(dt);StopStorm();}
   float nearest=999;
   foreach(var a in elevenFoes){
    if(a==null||!a.root||!a.root.gameObject.activeSelf)continue;
    float dist=Vector2.Distance(Here,a.at);
    if(fight&&a.id<eleven.Current.arg)TrackHunter(a,dt,dist);
    else a.Draw(dt,false);
    if(fight&&a.brain.Alive&&a.id<eleven.Current.arg&&dist<nearest&&Sight(a)){nearest=dist;threat=a;}
   }
  }
  void XIProjectile(int target,bool clothFx){
   if(!xiProjectile){xiProjectile=XIObj(world.map,"Действие Хуры",PrimitiveType.Sphere,Vector3.zero,V(.24f,.24f,.24f),101);}
   xiProjectile.localScale=clothFx?V(.37f,.12f,.32f):Vector3.one*.28f;
   xiProjectile.gameObject.SetActive(true);xiThrowFrom=World.Ground(side,z)+Vector3.up*1.35f;
   var a=elevenFoes.Length>target?elevenFoes[target]:null;
   xiThrowTo=a!=null?a.Target:xiThrowFrom+Facing*5;xiFxAge=0;
   audioFx.PlayOneShot(cloth,.64f);
   if(a!=null&&a.brain.Alive){a.brain.Stagger();a.frozen=5.4f;}
  }
  void XIRest(){
   spells.RestoreExpedition(100,0,0);health=100;audioFx.PlayOneShot(cloth,.5f);XIAdvance();
  }
  bool XIAction(ElevenBeat b,bool close){
   if(!eleven.Allowed(leader)){xiInfo="Tab  /  нужен "+names[b.role];return false;}
   var type=b.kind;
   if(type=="Infuse"){
    if(Key(KeyCode.T)||Key(KeyCode.R)){if(Spend(Skill.Infuse)){chargeAge=0;XIAdvance();}return true;}return false;
   }
   if(type=="Cut"){
    if((Key(KeyCode.F)||Key(KeyCode.Mouse0)||Key(KeyCode.E))&&close){
     if(spells.Gold<=0){xiInfo="Адриан: T — зачаровать клинок, затем Рейман: F";return true;}
     audioFx.PlayOneShot(swing,.76f);audioFx.PlayOneShot(impact,.6f);party[0].armR.localRotation=Quaternion.Euler(-82,0,0);spells.EndInfusion();XIAdvance();return true;
    }return false;
   }
   bool mana=type=="Warm"||type=="InspectMana"||type=="Flash";
   bool key=mana?(Key(KeyCode.R)||Key(KeyCode.V)||Key(KeyCode.E)):Key(KeyCode.E);
   if(!key||!close)return false;
   if(mana){if(!Spend(Skill.Orb))return true;xiFxAge=0;
    if(type=="Flash"){
     for(int i=0;i<Math.Min(b.arg,elevenFoes.Length);i++)if(elevenFoes[i].brain.Alive){elevenFoes[i].brain.Stagger();elevenFoes[i].frozen=4.8f;}
    }
   }
   if(type=="Shrink"||type=="Expand"||type=="Donate"){
    int kg=type=="Donate"?3:Math.Max(10,b.arg);
    if(!UseDevice(kg))return true;
    audioFx.PlayOneShot(Sample(type=="Shrink"?"compress":"unfold"),.65f);
   }
   if(type=="Throw"){XIProjectile(b.arg,b.tag=="droneCloth");}
   if(type=="Repair"){audioFx.PlayOneShot(Sample("terminal"),.7f);}
   if(b.tag=="openHome"){
    // Canonical portal, explicitly opened by Adrian standing on the original opposite side.
    audioFx.PlayOneShot(portalSound,.65f);EnterArea(0,661.4f);turn=heading=180;Regroup();
   }
   if(type=="Rest"){XIRest();return true;}
   if(type=="Rescue"){
    if(xiMovingPerson)return true;
    int i=eleven.Rescued;
    if(i>=xiRefugees.Count)return true;
    xiMovingPerson=true;xiRescueAge=0;audioFx.PlayOneShot(cloth,.46f);return true;
   }
   XIAdvance();return true;
  }
  void XIAdvanceProjectile(float dt){
   xiFxAge+=dt;
   if(xiProjectile&&xiProjectile.gameObject.activeSelf){float u=Mathf.Clamp01(xiFxAge/.7f);xiProjectile.position=Vector3.Lerp(xiThrowFrom,xiThrowTo,u)+Vector3.up*(2.6f*u*(1-u));xiProjectile.Rotate(0,120*dt,370*dt);if(u>=1)xiProjectile.gameObject.SetActive(false);}
  }
  void XIUpdate(float dt){
   if(eleven==null)return;
   xiFlashSave=Mathf.Max(0,xiFlashSave-dt);
   if(eleven.Final){if(living.freeWorld){FreeWorldTick(dt);return;}if(Key(KeyCode.Return)||ActionKey)LeaveFinale();else if(Key(KeyCode.Escape)){ExitEleven();ResetGame();menu=true;}return;}
   if(InJournal){LogInput();return;}
   if(Key(KeyCode.Escape)){if(openMap){openMap=false;return;}paused=!paused;return;}
   if(paused)return;
   if(Key(KeyCode.J)){openMap=false;LogInput();return;}
   if(Key(KeyCode.M)){openMap=!openMap;return;}if(openMap)return;
   XIAdvanceProjectile(dt);
   if(knocked){
    if(ActionKey){health=100;knocked=false;roadHurt=1.7f;ResetMagic();XIRestoreCombat();}
    return;
   }
   if(Key(KeyCode.F5)){if(altitude<=.01f&&world.Clear(side,z))XISave();else Hint("Для сохранения встаньте на землю");return;}
   
   var b=eleven.Current;
   if(!eleven.Passed("campNight"))spells.RestoreExpedition(spells.Mana,100,spells.Gold);if(eleventhEncounterGone()&&elevenFoes.Length>0)XIHideCombat();
   if(eleventhEncounterGone())threat=null;
   if(eleventhEncounterGone()||eleven.Allowed(leader))xiInfo="";
   if(b.kind=="Read"){if(ActionKey)XIAdvance();return;}
   if(!eleven.Combat&&!xiMovingPerson&&FieldInteractions())return;
   if(Key(KeyCode.Tab)&&!storm.Active){leader=(leader+1)%3;spells.Switch();ClearBlade();}
   if(Held(KeyCode.Mouse1)){turn+=Input.GetAxisRaw("Mouse X")*3;tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-15,42);}
   zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.46f,1.35f,10);
   var old=Here;for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(.0125f,t),t==dt);
   Footfall((Here-old).magnitude);
   XICombatTick(dt);RpgFightTick(dt);if(knocked)return;if(RpgSideCombat&&!eleven.Combat&&b.kind=="Walk")SpellInput(dt);
   if(b.kind=="Fight"){
    if(eleven.Encounter==1)RaidGuide();
    else if(threat!=null)destination=threat.at;
    SpellInput(dt);
    if(eleventhEncounterGone())return;
    if(eleventhEncounterGone()||eleven.DefeatedCount>=b.arg){if(eleven.Allowed(leader))XIAdvance();}
    return;
   }
   if(b.kind=="Spawn"){RpgArenaGuide(b);return;}
   bool near=true;
   if(b.kind!="Infuse"&&b.kind!="Fight"){
    Vector2 target=new Vector2(ElevenLand.OriginX(b.zone)+b.x,ElevenLand.OriginZ(b.zone)+b.z);
    openGoal=target;destination=(b.tag=="tagorPeace"||b.tag=="tagorTalk")?RpgCampReturn(Here,target):StoryDirection(Here,target);near=Vector2.Distance(Here,target)<2.6f&&altitude<.5f;
   }
   if(b.kind=="Walk"){
    if(near&&eleven.Allowed(leader))XIAdvance();
    else if(!eleven.Allowed(leader))xiInfo="Tab  /  нужен "+names[b.role];
    return;
   }
   if(xiMovingPerson&&b.kind=="Rescue"){
    var p=xiRefugees[eleven.Rescued].root;
    var goal=V((eleven.Rescued%4-1.5f)*1.35f,.28f,-1-(eleven.Rescued/4)*1.4f);
    p.localPosition=Vector3.MoveTowards(p.localPosition,goal,dt*12f);
    p.localRotation=Quaternion.Euler(0,180,0);
    if(Vector3.Distance(p.localPosition,goal)<.12f){eleven.SavePerson();xiMovingPerson=false;XISave();if(eleven.Rescued>=b.arg)XIAdvance();}
    return;
   }

   if(!XIAction(b,near)){
    // Allow normal switching and mastery controls while walking, and let Adrian re-charge before a required sword cut.
    if(b.kind=="Cut"&&leader==2&&Key(KeyCode.T)){if(Spend(Skill.Infuse))chargeAge=0;}
    else if(b.kind!="Infuse"&&b.kind!="Cut"&&b.kind!="Flash"&&b.kind!="Throw")SpellInput(dt);
   }
  }
  void XIView(){
   if(eleven==null)return;
   Sky(false,0,0);Shader.SetGlobalFloat("_Dusk",0);Shader.SetGlobalFloat("_Night",0);
   var daylight=eleven.Current.day%2==0?new Color(.98f,.92f,.81f):new Color(.94f,.97f,1);
   Shader.SetGlobalColor("_Day",daylight);cam.backgroundColor=RenderSettings.fogColor=ElevenLand.Area(side,z)==5?new Color(.8f,.86f,.94f):new Color(.55f,.68f,.78f);
   RenderSettings.fog=!direct;RenderSettings.fogDensity=.006f;sun.intensity=1.15f;sun.color=daylight;sun.transform.rotation=Quaternion.Euler(46,-42,0);
   fill.enabled=!direct;fill.intensity=.32f;NorthAtmosphere();
   for(int i=0;i<3;i++){
    int slot=(i-leader+3)%3;var q=slot==0?Here:escorts[slot];var h=party[i];h.root.gameObject.SetActive(true);
    h.root.position=World.Ground(q.x,q.y)+Vector3.up*(slot==0?altitude:0);
    h.root.rotation=Quaternion.Euler(0,heading,0);
    float walk=StoryRiftCrossing?32:XIRead||paused?0:slot==0?stride:locomotion[slot];
    h.Pose(phase+i,walk,slot==0?crouch:0,slot==0?altitude:0,slot==0?SwingPose:0,false,false);
    h.armR.Find("gear").gameObject.SetActive(i==0);
    Shader.SetGlobalVector(i==0?"_FeetA":i==1?"_FeetB":"_FeetC",h.root.position);
   }
   if(xiProps.TryGetValue("globeCore",out var globe)&&globe.gameObject.activeInHierarchy)globe.Rotate(0,Time.deltaTime*11,0);
   Vector3 eye=Vector3.zero,aim=Vector3.zero;
   Orbit(party[leader].root.position,ref eye,ref aim);cam.fieldOfView=61;cam.transform.position=eye;cam.transform.LookAt(aim);fill.transform.rotation=cam.transform.rotation;
   DrawInk(!XIRead,party[leader].root.position);
  }
  void ElevenUI(){
   if(eleven==null)return;
   var b=eleven.Current;LogStyles();StoryRiftRecapHint();
   if(InJournal){EpochUI();return;}
   if(StoryWalk&&!eleven.Combat&&!xiMovingPerson)StatusTasks();
   if(openMap){OpenWorldMapUI();return;}if(eleven.Final&&living.freeWorld){FreeWorldHUD();return;}
   if(eleven.Final){
    Panel(124,174,1032,374);GUI.Label(new Rect(154,197,976,82),"Крестный проход",title);
    GUI.Label(new Rect(154,287,964,100),"Мили'он. "+JourneyClock()+"\nКонтур Теллури восстановлен на первую ступень.",copy);
    if(Btn(154,406,913,"Выйти в открытый мир"))LeaveFinale();if(Btn(154,474,913,"Вернуться в меню")){XISave();ExitEleven();ResetGame();menu=true;}return;
   }
   if(paused){
    Panel(257,165,766,383);GUI.Label(new Rect(289,187,706,76),"Пауза",title);
    if(Btn(295,282,690,"Продолжить"))paused=false;
    if(Btn(295,361,690,"Сохранить и выйти в меню")){XISave();ExitEleven();ResetGame();menu=true;}return;
   }
   Panel(28,22,925,100);
   GUI.Label(new Rect(49,27,582,37),XIChapter(b),small);
   GUI.Label(new Rect(644,27,290,37),JourneyClock(),small);
   GUI.Label(new Rect(49,68,878,47),XIRead?"Рассказчик":b.label,copy);
   if(XIRead){ManuscriptCaption(ElevenJourney.PlayNarrative(b.label),XIChapter(b)+" • День "+b.day,XIAdvance);return;}
   if(knocked){Panel(350,245,580,195);GUI.Label(new Rect(385,265,520,73),"Герой повержен",title);GUI.Label(new Rect(385,350,520,70),"E    Подняться и продолжить путь",copy);return;}
   RoleMessages();
   if(b.kind!="Infuse"&&(b.kind!="Fight"||eleven.Encounter==1&&eleven.DefeatedCount<b.arg))Compass();
   RoleHud(628);SkillStrip();
   Panel(28,133,685,51);
   string prompt=b.kind=="Fight"?(b.role==2?"R   волна маны · ":eleven.Encounter==1?"ЛКМ / X    меч    •    Z / Y    приёмы    •    ":"ЛКМ   меч · ")+eleven.DefeatedCount+" / "+b.arg:b.kind=="Rescue"?"Спасено: "+eleven.Rescued+" / 12":b.kind=="Walk"?"Идите к цели":b.kind=="Cut"?"F   разрезать":b.kind=="Infuse"?"T   зачаровать клинок":b.kind=="Warm"||b.kind=="InspectMana"||b.kind=="Flash"?"R / E   мана":"E   взаимодействие";
   if(b.kind!="Fight"&&b.kind!="Infuse"){
    float dist=storyDistance;
    prompt+=(dist<=2.6f?"  /  Рядом":"   •   До цели "+Mathf.CeilToInt(dist)+" м");
   }
   if(xiInfo!="")prompt=xiInfo;
   if(b.role>=0&&b.role!=leader){
    prompt="Tab   Выберите героя — "+names[b.role];
    if(b.kind!="Fight"&&b.kind!="Infuse")prompt+="   •   "+Mathf.CeilToInt(storyDistance)+" м";
   }
   GUI.Label(new Rect(49,137,645,43),prompt+"    •    "+names[leader]+"    •    HP "+health,small);
   GUI.Label(new Rect(824,672,426,42),xiFlashSave>0?"СОХРАНЕНО":"M карта   F5 сохранить   K мастерство   Tab герой",small);
  }
 }
}

