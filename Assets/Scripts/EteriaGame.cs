using UnityEngine;
using System.Collections.Generic;
using System.Globalization;
using System;
using System.Collections;

namespace Eteria {
public partial class EteriaGame:MonoBehaviour {
 World world;
 Book book;
 Story story;
 Traveller[] party;
 Traveller merchant,grom;
 Transform[] beasts,birds,dust;
 Transform bag,pack;
 Camera cam;
 Light sun,fill;
 AudioSource audioFx;
 AudioClip crack,caw;
 int enemy,health,hits;
 float z,side,altitude,vy,dash,cool,phase,hurt,crouch,turn,sceneTime;
 float dashForward,dashSide,dashSpeed=19;
 bool menu=true,paused,loaded,failed;
 string notice="";
 readonly float[] ambush={94,158,246};
 readonly string[] names={"Рейман","Хура","Адриан"};
 public static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
 static bool Key(KeyCode k)=>Input.GetKeyDown(k);
 static bool Held(KeyCode k)=>Input.GetKey(k);
 bool ActionKey=>Key(KeyCode.E)||Key(KeyCode.Return)||Key(KeyCode.Space);
 IEnumerator Start(){
  SetupDisplay();
  QualitySettings.vSyncCount=0;
  Application.targetFrameRate=90;
  cam=new GameObject("Камера").AddComponent<Camera>();
  cam.gameObject.AddComponent<AudioListener>();if(SilentGameRun)AudioListener.volume=0;cam.nearClipPlane=.045f;cam.farClipPlane=182;
  cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.07f,.12f,.15f);
  sun=new GameObject("Солнце").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(48,-40,0);
  fill=new GameObject("Рассеянный свет").AddComponent<Light>();fill.type=LightType.Directional;
  fill.color=new Color(.71f,.82f,1);
  cam.clearFlags=CameraClearFlags.Skybox;
  RenderSettings.skybox=new Material(Resources.Load<Shader>("Horizon"));
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
  audioFx=cam.gameObject.AddComponent<AudioSource>();SetUpSound();
  yield return null;
  book=JsonUtility.FromJson<Book>(Resources.Load<TextAsset>("story").text);
  world=new World();
  party=Array.ConvertAll(names,n=>new Traveller(world,n));
  merchant=new Traveller(world,"Незнакомец");merchant.root.position=World.Ground(3.45f,345.7f);
  merchant.root.rotation=Quaternion.Euler(0,194,0);
  grom=new Traveller(world,"Гром");MakeGrom();
  beasts=new Transform[3];birds=new Transform[18];
  for(int i=0;i<3;i++){
   beasts[i]=world.Actor("Клыкач");beasts[i].rotation=Quaternion.Euler(0,180,0);
  }
  for(int i=0;i<birds.Length;i++){
   birds[i]=world.Actor("Ворон");
  }
  bag=Decor(world.map,PrimitiveType.Cube,V(-.6f,Millennium.Table+.14f,Millennium.TableZ),V(.48f,.28f,.33f),5);
  pack=Decor(world.map,PrimitiveType.Cube,V(0,Millennium.Table+.075f,Millennium.TableZ),V(.48f,.15f,.34f),8);
  dust=new Transform[86];
  for(int i=0;i<dust.Length;i++)
   dust[i]=Decor(world.map,PrimitiveType.Sphere,Vector3.zero,Vector3.one*(.012f+.004f*(i%5)),99);
  Craft();PrepareMagic();EnvironmentSetup();BuildSchool();Populate();InitChapter();SetUpRoad();LoadTasks();ResetGame();loaded=true;
#if !UNITY_EDITOR && !ETERIA_INPUT_TEST
  if(Application.isBatchMode&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-smoke115")>=0){
   for(int frame=0;frame<60;frame++)yield return null;
   Debug.Log("ETERIA READY "+Application.version+" menu="+menu+" renderer="+SystemInfo.graphicsDeviceType);
   Application.Quit(menu?0:2);
  }
#endif
 }
 Transform Decor(Transform parent,PrimitiveType shape,Vector3 pos,Vector3 scale,int id){
  var o=GameObject.CreatePrimitive(shape);Destroy(o.GetComponent<Collider>());
  o.GetComponent<Renderer>().sharedMaterial=world.Paint(id);
  var t=o.transform;t.SetParent(parent,false);t.localPosition=pos;t.localScale=scale;return t;
 }
 void MakeGrom(){
  var t=grom.root;t.position=World.Ground(0,614);t.rotation=Quaternion.Euler(0,174,0);
 }
 void ResetGame(){RpgReset();
  if(huraRift)huraRift.Clear();huraPreview=false;
  openWalkToV=false;openLeg=false;openMap=false;visitor=nearby=modal=companion=-1;journal=epochMap=false;ExitEleven();savedKit=null;packing=false;spells=new Spells();ExitJourney();EndChapter();ResetRoad();FreshArts();ResetJewels();lesson=new Lessons();finishTime=walkDistance=lastLift=0;ResetMagic();
  speaker=near=-1;second=false;story=new Story(book);leader=enemy=0;health=100;hits=3;
  z=10;side=altitude=vy=cool=dash=hurt=crouch=turn=phase=sceneTime=0;
  heading=tilt=endTime=0;zoom=5.5f;Regroup();paused=failed=false;notice="";
  foreach(var t in beasts)t.gameObject.SetActive(false);
  for(int i=0;i<3;i++)beasts[i].position=World.Ground(0,ambush[i]);
  pack.localPosition=V(0,Millennium.Table+.075f,Millennium.TableZ);
  pack.gameObject.SetActive(true);pack.localScale=V(.48f,.15f,.34f);
  grom.root.position=World.Ground(0,614);
  if(world.gate)world.gate.localPosition=V(0,5,42);
  if(world.samovar)world.samovar.gameObject.SetActive(true);
 }
 bool packing;
 void Begin(){ResetGame();menu=false;}
 void Next(int answer=-1){
  if(Breaking||story.Shop)return;
  int before=story.Next;
  story.Advance(answer);
  if(story.Complete){StartFourth(true);return;}
  if(story.Fracture&&breakTime<0)breakTime=0;
  if(story.Next!=before){
   sceneTime=0;
   
   
   if(story.Next==35||story.Next==57)leader=0;
   if(story.Next==12)leader=1;
  }
 }
 void Trigger(){
  story.Trigger();sceneTime=0;
  if(story.Next==63)StageClearing();
  if(story.Next==55)audioFx.PlayOneShot(crack);
  if(story.Next==55)audioFx.PlayOneShot(caw);
 }
 void Update(){
  if(loaded&&StoryReturnInput())return;
  if(loaded&&HuraPortalInput())return;
  if(!loaded)return;RpgTick();if(AtlasInput()||RpgInput())return;
  if(ArtsInput())return;
  SoftMode();
  if(Key(KeyCode.F7))CycleAudio();
  if(Key(KeyCode.F9))ToggleDetail();
  if(Key(KeyCode.F8)){
   ApplyDisplay(!direct);
   PlayerPrefs.SetInt("Eteria31.Direct",direct?1:0);
   PlayerPrefs.Save();
   statusUntil=Time.unscaledTime+3;
  }
  float dt=Mathf.Min(.05f,Time.deltaTime);
  if(storm.Active&&(!FieldWalk||inAges||failed||knocked||Weaving))StopStorm();
  RoleTick(dt);
  if((inAges||warp>0||movie>0)&&EpochInput(dt))return;
  if(eleven!=null){XIUpdate(dt);return;}
  if(OpenTransitUpdate(dt))return;
  if(sparring){DrillTick(dt);return;}
  if(EpochInput(dt)||RoadRetry())return;
  if(hike!=null){UpdateJourney(dt);return;}
  if(four!=null){UpdateFourth(dt);return;}
  if(menu){
   if(Weaving)TryRitual(dt);
   else if(Key(KeyCode.F4))StartDrill();
   else if(Key(KeyCode.Alpha5)||Key(KeyCode.Keypad5))StartJourney(5);
   else if(Key(KeyCode.Alpha6)||Key(KeyCode.Keypad6))StartJourney(6);
   else if(Key(KeyCode.Alpha7)||Key(KeyCode.Keypad7))StartJourney(7);
   else if(Key(KeyCode.Alpha9)||Key(KeyCode.Keypad9))StartJourney(9);
   else if(Key(KeyCode.Alpha0)||Key(KeyCode.Keypad0))StartJourney(10);
   else if(Key(KeyCode.Alpha8)||Key(KeyCode.Keypad8))StartJourney(8);
   else if(Key(KeyCode.F11))StartEleven(false,false);
   else if(Key(KeyCode.F10)&&(HasEleven||HasTrail||HasEarlyRpg))ResumeLatest();
   else if(Key(KeyCode.Alpha4)||Key(KeyCode.Keypad4))StartFourth();
   else if(Key(KeyCode.T))StartWeave();
   else if(ActionKey)Begin();
   return;
  }
  if(story.Complete){if(ActionKey)Begin();return;}
  if(speaker>=0){
   if(Key(KeyCode.Escape))speaker=-1;
   else if(ActionKey){if(second)speaker=-1;else second=true;}
   return;
  }
  if(story.Shop){
   if(Key(KeyCode.Escape))story.LeaveShop();
   else if(Key(KeyCode.B))Purchase();
   return;
  }
  if(!paused&&!story.Reading&&!lesson.Active&&TryRitual(dt))return;
  if(lesson.Active&&Key(KeyCode.Escape)){LeaveSchool();return;}
  if(Key(KeyCode.Escape))paused=!paused;
  if(paused)return;
  sceneTime+=dt;
  if(breakTime>=0&&breakTime<4)breakTime+=dt;
  if(Breaking)return;
  if(story.Reading){
   if(story.Current.correct>=0){
    for(int i=0;i<3;i++)if(Key((KeyCode)((int)KeyCode.Alpha1+i))){Next(i);break;}
   }else if(ActionKey)Next();
   return;
  }
  notice="";
  switch(story.Next){
   case 12:
    if(!packing){
     notice="E   Хура · Уменьшить вещи и освободить место для самовара";
     if(!ActionKey||!UseDevice(22))return;
     packing=true;audioFx.PlayOneShot(Sample("compress"),.55f);
    }
    pack.localScale=Vector3.Lerp(pack.localScale,Vector3.one*.045f,dt*5);
    pack.localPosition=V(0,Millennium.Table+pack.localScale.y*.5f,Millennium.TableZ);
    if(pack.localScale.x<.053f){packing=false;pack.gameObject.SetActive(false);Trigger();}return;
   case 18:
    notice="E   Собраться за столом в 19:00";
    if(ActionKey){if(world.samovar)world.samovar.gameObject.SetActive(false);Trigger();}return;
   case 35:notice="E   Встретиться на площади на рассвете";if(ActionKey)Trigger();return;
  }
  if(!travelling&&Key(KeyCode.Tab))leader=(leader+1)%3;
  ArmGuard();
  if(lesson.Active){
   stride=0;SpellInput(dt);SchoolUpdate(dt);return;
  }
  if(Held(KeyCode.Mouse1)){
   turn+=Input.GetAxisRaw("Mouse X")*3;
   tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-14,42);
  }
  zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.48f,1.25f,9);
  if(failed){if(ActionKey){health=100;failed=false;ResetMagic();z=ambush[enemy]-10;side=0;Regroup();hits=3;beasts[enemy].position=World.Ground(0,ambush[enemy]);}return;}
  Vector2 previousStep=Here;
  for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(t,.0125f),t==dt);
  Footfall((Here-previousStep).magnitude);
  RoadTick(dt);RpgFightTick(dt);if(knocked)return;
  SpellInput(dt);
  if(story.Next==361){
   notice="Северные ворота • Тёмный лес • Миньхаус";
   if(enemy<3){
    At(0,ambush[enemy],0);
    Fight(dt);
   }else if(At(0,303,3.4f))Trigger();
   if(z<42)At(0,43,0);
  }else if(story.Next==40||story.Offer){
   notice="Перейдите мост и подойдите к лавке справа";
   At(3.45f,345.7f,0);
   if(Vector3.Distance(World.Ground(side,z),merchant.root.position)<4.1f){
    notice=story.Offer?"E   Купить три оберега":"E   Поговорить с продавцом оберегов";if(Key(KeyCode.E))Trigger();
   }
  }else if(story.Next==55){
   notice="Обойдите замок и найдите вход в лес";
   if(At(0,466,3)){leader=0;Trigger();}
   else if(z<445)At(side<0?-32:32,z<380?384:450,0);
  }else if(story.Next==57){notice="Войдите в Могучий лес";if(At(0,481,4))Trigger();}
  else if(story.Next==63){notice="На развилке выберите путь к прогалине";if(At(0,605,1.85f)){leader=0;Trigger();}}
  else if(story.Next==88){notice="Пройдите мимо Грома";if(At(0,621,4))Trigger();}
  else if(story.Next==89){notice="Идите к свету";if(At(0,638,5))Trigger();}
  else if(story.Next==90){notice="Выйдите на золотой мост";At(0,651,0);if(z>=650&&z<=682&&Mathf.Abs(side)<=3.15f)Trigger();}
  if(threat==null&&!SchoolUpdate(dt))Chat();
  if(story.Reading)altitude=vy=dash=crouch=0;
 }
 float stride,beastWind;
 void Walk(float dt,bool first){
  if(first&&!inAges&&(eleven!=null||openLeg||openWalkToV))StreamTravel();
  float h=(Held(KeyCode.D)||Held(KeyCode.RightArrow)?1:0)-(Held(KeyCode.A)||Held(KeyCode.LeftArrow)?1:0);
  float f=(Held(KeyCode.W)||Held(KeyCode.UpArrow)?1:0)-(Held(KeyCode.S)||Held(KeyCode.DownArrow)?1:0);
  var move=Vector2.ClampMagnitude(new Vector2(h,f),1);
  var motion=Quaternion.Euler(0,turn,0)*V(move.x,0,move.y);
  move=new Vector2(motion.x,motion.z);
  // Only retreat on idle input. Keep looking at the threat and never override manual movement.
  if(Role.can_cast_magic&&!storm.Active&&move.sqrMagnitude<.001f&&!inAges&&FreeControl&&!lesson.Active&&dash<=0&&altitude<=0&&!Held(KeyCode.C)){
   Vector2 enemyToHero=threat==null?new Vector2(20,20):Here-threat.at;
   if(InBattle){
    var beast=beasts[enemy].position;var away=Here-new Vector2(beast.x,beast.z);
    if(away.sqrMagnitude<enemyToHero.sqrMagnitude)enemyToHero=away;
   }
   if(enemyToHero.sqrMagnitude<16&&enemyToHero.sqrMagnitude>.001f){
    var step=enemyToHero.normalized;
    Vector2 probe=Here+step*.67f;
    if(world.Clear(probe.x,probe.y)&&Mathf.Abs(Relief.Height(probe.x,probe.y)-Relief.Height(side,z))<.43f)
     move=step*.61f;
    heading=Mathf.Atan2(-step.x,-step.y)*Mathf.Rad2Deg;
   }
  }
  bool sword=Role.can_use_sword&&FreeControl;
  if(sword){
   if(first){ArmGuard();DuelFacing(move);PlantFoot();}
  }else if((h!=0||f!=0)&&move.sqrMagnitude>.001f)heading=Mathf.Atan2(move.x,move.y)*Mathf.Rad2Deg;
  bool duck=Held(KeyCode.C)&&altitude<=0&&(!sword||!blade.Busy);
  crouch=Mathf.MoveTowards(crouch,duck?1:0,7*dt);
  cool=Mathf.Max(0,cool-dt);
  if(first&&!duck&&altitude<=0&&dash<=0){
   if(Key(KeyCode.Space)&&(!sword||!blade.Busy))vy=7.25f;
   else if(Key(KeyCode.Q)&&cool==0&&(!sword||blade.CanEvade)&&CharacterRole.Allows(leader,Role.can_use_sword?Skill.Dash:Skill.Evade)){
    audioFx.PlayOneShot(dashSound,.49f);dash=.18f;cool=1.2f-(Done(0)?.15f:0)-(Done(2)?.15f:0);
    bool close=sword&&opponent.Live&&ToFoe(opponent).sqrMagnitude<10;
    dashSpeed=close?10:19;
    float sign=Role.can_use_sword&&!close?1:-1;
    if(sword&&opponent.Live){
     var delta=ToFoe(opponent);
     Vector2 drive=move.sqrMagnitude<.01f?Axis(heading)*sign:move;
     if(Vector2.Dot(drive,delta.normalized)>.86f)
      dashSpeed=Mathf.Min(dashSpeed,Mathf.Max(0,delta.magnitude-1.19f)/.18f);
    }
    if(sword){
     blade.Evade(leader);trailCount=0;spells.Guard(leader,false,false);
     sideStep=Vector2.Dot(move,new Vector2(Mathf.Cos(heading*Mathf.Deg2Rad),-Mathf.Sin(heading*Mathf.Deg2Rad)));
     if(close)cool=.73f;
    }
    dashForward=move==Vector2.zero?sign*Mathf.Cos(heading*Mathf.Deg2Rad):move.y;
    dashSide=move==Vector2.zero?sign*Mathf.Sin(heading*Mathf.Deg2Rad):move.x;
   }
  }
  altitude+=vy*dt-10*dt*dt;vy-=20*dt;if(Eight&&altitude>.95f){altitude=.95f;vy=Mathf.Min(0,vy);}if(altitude<=0){altitude=vy=0;}
  float speed=duck?2:(Held(KeyCode.LeftShift)||Held(KeyCode.RightShift)?8:4.8f);
  if(speed==8)speed+=(Done(1)?.4f:0)+(Done(3)?.4f:0);
  if(sword&&blade.Busy)speed*=blade.Windup?.12f:.32f;
  else if(sword&&spells.Guarding)speed*=.49f;
  float boost=Mathf.Min(dash,dt);dash-=boost;
  float burst=Role.can_use_sword?dashSpeed:13;
  float dx=move.x*speed*(dt-boost)+dashSide*boost*burst;
  float dz=move.y*speed*(dt-boost)+dashForward*boost*burst;
  float old=z,prev=side;
  if(WalkableStep(side+dx,z+dz,side,z,altitude)){side+=dx;z+=dz;}
  else if(WalkableStep(side+dx,z,side,z,altitude))side+=dx;
  else if(WalkableStep(side,z+dz,side,z,altitude))z+=dz;
  if(altitude<=0){
   if(world.Clear(side,z))lastSafe=Here;
   else {side=lastSafe.x;z=lastSafe.y;}
  }
  Track(dt);
  stride=(Mathf.Abs(old-z)+Mathf.Abs(prev-side)>.00001f)?speed*4:0;
  phase+=stride*dt*.48f;
 }
 void Fight(float dt){
  Vector2 nest=RpgEarlyArena(enemy);
  Transform monster=beasts[enemy];float nestDistance=Vector2.Distance(Here,nest);
  if(!monster.gameObject.activeSelf){
   if(nestDistance>15)return;
   monster.position=World.Ground(nest.x,nest.y);audioFx.PlayOneShot(beastCall,.46f);monster.gameObject.SetActive(true);
  }
  if(nestDistance>21){
   var p0=new Vector2(monster.position.x,monster.position.z);var next=Vector2.MoveTowards(p0,nest,dt*2.65f);
   if(WalkableStep(next.x,next.y,p0.x,p0.y,0))monster.position=World.Ground(next.x,next.y);
   if(Vector2.Distance(next,nest)<.30f){monster.gameObject.SetActive(false);beastWind=0;}
   return;
  }
  destination=new Vector2(monster.position.x,monster.position.z);
  Vector3 p=World.Ground(side,z);
  float distance=Vector3.Distance(p,monster.position);
  hurt=Mathf.Max(0,hurt-dt);
  bool decoy=Luring&&(stoneEnd-monster.position).sqrMagnitude<16*16;
  Vector3 seek=decoy?stoneEnd:p;
  if(decoy)beastWind=0;
  if(beastWind>0){
   beastWind=Mathf.Max(0,beastWind-dt);
   if(beastWind<=0){
    hurt=.83f;
    if(distance<=2.05f&&altitude<.7f&&dash<=0&&VisibleFoe(new DuelTarget(monster,null),2.1f)){
     if(spells.Guarding&&Role.can_use_sword){
      ImpactSeal(p+Vector3.up*.91f+(monster.position-p).normalized*.74f);
      if(spells.Riposte(leader,distance,true))StartCounter(new DuelTarget(monster,null));
     }else{health=Mathf.Max(0,health-10);audioFx.PlayOneShot(impact,.51f);if(health<=0)failed=true;}
    }
   }
  }else if((monster.position-seek).sqrMagnitude>1.65f*1.65f){
   var v=Vector3.MoveTowards(monster.position,seek,dt*2.65f);if(WalkableStep(v.x,v.z,monster.position.x,monster.position.z,0))monster.position=World.Ground(v.x,v.z);
  }else if(!decoy&&hurt<=0&&altitude<.7f&&dash<=0){
   beastWind=.62f;audioFx.PlayOneShot(swing,.33f);
  }
  if((seek-monster.position).sqrMagnitude>.01f)monster.LookAt(seek);
  if(beastWind>0)monster.Rotate(-16*Mathf.Sin(Mathf.PI*beastWind/.62f),0,0);
  notice="Клыкач   "+hits+"/3     "+(decoy?"Отвлечён":beastWind>0?(Role.can_use_sword?"Замах    •    Ctrl или Q":"Замах    •    Q") :Role.can_use_sword?"ЛКМ — меч":Role.can_cast_magic?"R — волна с дистанции":"F — камень для отвлечения");
 }
 void LateUpdate(){
  if(!loaded)return;
  if(inAges){Echoes();UpdateTasks();EpochView();TimeLens();return;}
  if(eleven!=null||openWalkToV||openLeg){
   StreamTravel();UpdateTasks();
   if(eleven!=null)XIView();else OpenTransitView();RpgSky();
   return;
  }

  Echoes();UpdateTasks();

  StandardView();TimeLens();RpgSky();
 }
 void StandardView(){
  RoadView();
  if(hike!=null){ViewJourney();RoadPose();return;}
  if(four!=null){FourthView();RoadPose();return;}
  int n=story.Next;
  bool inside=!menu&&n<=35&&!(n==35&&story.Reading);
  bool exterior=inside&&story.Reading&&story.Index==0;
  bool council=inside&&n>=18;

  float dusk=Mathf.SmoothStep(0,1,(z-620)/27);
  float woods=Mathf.SmoothStep(0,1,(z-455)/20)*(1-dusk);
  Sky(inside&&!exterior,dusk,woods);
  world.house.Frame(inside&&!exterior,council,direct);
  Color day=council?new Color(.78f,.63f,.51f):Color.Lerp(Color.white,new Color(.71f,.85f,.96f),night);
  Shader.SetGlobalColor("_Day",day);
  Shader.SetGlobalFloat("_Dusk",dusk);
  for(int i=0;i<dust.Length;i++){
   bool show=z>630;
   if(dust[i].gameObject.activeSelf!=show)dust[i].gameObject.SetActive(show);
   if(show){
    float depth=647+i*.32f;
    dust[i].position=V(3*Mathf.Sin(i*71)+.23f*Mathf.Cos(Time.time+i),
     Mathf.Max(0,Relief.Height(0,depth))+.36f+Mathf.Repeat(i*13.7f+Time.time*.3f,2.7f),depth);
   }
  }
  if(!menu&&!inside){
   Shader.SetGlobalVector("_FeetA",World.Ground(side,z)+Vector3.up*altitude);
   Shader.SetGlobalVector("_FeetB",World.Ground(escorts[1].x,escorts[1].y));
   Shader.SetGlobalVector("_FeetC",World.Ground(escorts[2].x,escorts[2].y));
  }else{
   Shader.SetGlobalVector("_FeetA",Vector3.down*30);
   Shader.SetGlobalVector("_FeetB",Vector3.down*30);
   Shader.SetGlobalVector("_FeetC",Vector3.down*30);
  }
  bool encounter=n>=63&&n<=87&&story.Reading;
  bool retreat=n==88&&!story.Reading;
  bool visible=(encounter&&n>=65)||retreat;
  grom.root.gameObject.SetActive(visible);
  if(visible){
   float progress=n==65?Mathf.Clamp01(sceneTime*.48f):1;
   grom.root.position=World.Ground(retreat?Mathf.Min(sceneTime*2.5f,2.38f):0,619-progress*5);
   grom.Pose(Time.time*6,progress<1?16:0,0,0,0,story.Current.speaker=="Гром",false);
  }
  merchant.root.gameObject.SetActive(z>=292&&z<=397);
  if(merchant.root.gameObject.activeSelf)merchant.Pose(0,0,0,0,0,story.Current.speaker=="Незнакомец",false);
  for(int i=0;i<birds.Length;i++){
   var t=birds[i];bool active=story.Reading&&(n==55||n==56);
   t.gameObject.SetActive(active);if(!active)continue;
   float f=Mathf.Max(0,sceneTime-i*.035f);
   if(i==0){
    float lift=n==56?Mathf.Min(1,sceneTime):Mathf.Clamp01(1-f*.8f);
    t.position=V(side,.102f+lift*3.15f,z+2+lift*3);
    t.rotation=Quaternion.Euler(0,155,0);
    if(n==55&&sceneTime>1.25f&&sceneTime-Time.deltaTime<=1.25f)audioFx.PlayOneShot(caw);
   }else t.position=V((i%2==0?1:-1)*(2+i%4+f*1.2f),3+i%5+f*2,z+6+i%6);
   float fold=i!=0?0:n==55?Mathf.SmoothStep(0,1,(f-1.04f)*2.5f):Mathf.Clamp01(1-f*5);
   float wing=Mathf.Sin(17*f)*49*(1-fold);
   for(int sign=-1;sign<=1;sign+=2){
    var w=t.Find(sign<0?"left":"right");
    w.localRotation=Quaternion.Euler(0,sign*60*fold,sign*(wing-15*fold));
    w.localScale=V(1-.54f*fold,1,1-.18f*fold);
   }
   t.Find("head").localRotation=Quaternion.Euler(6*Mathf.Sin(f*6),-20*fold+12*Mathf.Sin(f*3),0);
  }
  
  var focus=World.Ground(side,z);
  string voice=story.Current==null?"":story.Current.speaker;
  for(int i=0;i<3;i++){
   int slot=(i-leader+3)%3;
   var q=slot==0?Here:escorts[slot];
   Vector3 pos=World.Ground(q.x,q.y);
   if(slot==0)pos.y+=altitude;
   var h=party[i];
   float yaw=heading;
   if(slot!=0&&locomotion[slot]<.2f)yaw=Mathf.Atan2(side-q.x,z-q.y)*Mathf.Rad2Deg;
   if(inside){
    pos=V(i==0?0:i==1?-2.22f:2.22f,Millennium.Floor+.01f,i==0?-16.16f:-14.87f);
    yaw=i==0?0:i==1?78:-78;
   }else if(menu){
    pos=World.Ground(i==0?0:i==1?-1.38f:1.38f,i==0?18:17.4f);yaw=0;
   }
   if(story.Reading&&n>=40&&n<=54)yaw=65;
   if(story.Reading&&!inside&&!menu&&n>=55)yaw=0;
   h.root.position=pos;
   var facing=Quaternion.Euler(0,yaw,0);
   float turnRate=540;
   if(i==0&&slot==0&&blade.Busy)
    turnRate=Mathf.Max(turnRate,Quaternion.Angle(h.root.rotation,facing)/Mathf.Max(.001f,blade.Contact-blade.Age));
   h.root.rotation=inside||menu||story.Reading?facing:Quaternion.RotateTowards(h.root.rotation,facing,Time.deltaTime*turnRate);
   h.Pose(phase+i,story.Reading||paused||menu||story.Complete?0:slot==0?stride:locomotion[slot],slot==0?crouch:0,slot==0?Mathf.Min(1,altitude):0,
    slot==0&&i==CharacterRole.Reyman?SwingPose:0,voice==names[i],i==1&&n>=43&&n<=85);
  }
  if(story.Fracture){
   for(int i=0;i<party.Length;i++){
    float elapsed=breakTime-ShardFlight.SplitAt[i];
    float recoil=Mathf.Sin(Mathf.Clamp01((elapsed+.14f)/.64f)*Mathf.PI);
    party[i].head.localRotation=Quaternion.Euler(26*recoil,0,0);
    party[i].armL.localRotation=Quaternion.Euler(-44*recoil,0,13*recoil);
   }
  }
  CastPose();Jewels();
  Vector3 target=focus+V(0,1.15f,1.4f);
  Vector3 cameraPos=focus+Quaternion.Euler(0,turn,0)*V(0,3.15f,-5.5f);
  if(story.Complete)Finale(ref cameraPos,ref target);
  else if(menu){cameraPos=V(1.5f+.24f*Mathf.Sin(Time.unscaledTime*.22f),1.34f,22.6f);target=V(1.58f,1.02f,18);}
  else if(exterior){
   float t=Mathf.SmoothStep(0,1,sceneTime/8);
   cameraPos=V(.1f+.64f*t,11.7f-.72f*t,10.4f-.83f*t);
   target=V(-.5f,-.72f,-10.7f);
  }
  else if(inside){
   cameraPos=V(.35f,2.81f,-10.94f);target=V(0,1.30f,-14.85f);
   if(n>=6&&n<18){
    cameraPos=V(.95f,2.22f,-13.28f);target=V(.04f,1.12f,-14.77f);
   }
  }
  else if(story.Reading&&n>=40&&n<=54){cameraPos=V(1.4f,2,342.4f);target=merchant.root.position+Vector3.up*1.25f;}
  else if(story.Reading&&(n==55||n==56)){var raven=birds[0].position;
   float pull=n==55?Mathf.Clamp01(1-sceneTime*.8f):Mathf.Clamp01(sceneTime);
   cameraPos=Vector3.Lerp(raven+V(-.68f,.46f,-.69f),focus+V(-1.2f,1.42f,-.75f),pull);
   target=raven+V(0,.094f,0);}
  else if(encounter&&visible&&(voice=="Гром"||voice=="Рассказчик")){
   float close=n==65?Mathf.SmoothStep(0,1,(sceneTime-.3f)*.36f):.84f;
   target=grom.root.position+Vector3.up*Mathf.Lerp(1.25f,1.93f,close);
   cameraPos=target+V(.42f,.13f,Mathf.Lerp(-3.7f,-1.38f,close));
  }else if(story.Reading&&Array.IndexOf(names,voice)>=0&&z>46){
   var hero=party[Array.IndexOf(names,voice)].root;
   target=hero.position+Vector3.up*1.486f;cameraPos=target+hero.forward*1.036f+hero.right*.46f+Vector3.up*.184f;
  }else if(story.Reading&&z>=632){cameraPos=V(-2.4f,2.6f,641);target=V(0,2.65f,662);}
  if(!inside&&!menu&&!story.Reading&&!story.Complete)Orbit(focus,ref cameraPos,ref target);
  if(lesson.Active){
   target=focus+V(0,1.12f,1.04f);
   cameraPos=focus+V(1.58f,2.23f,-3.89f);
  }
  TownView(ref cameraPos,ref target);
  if(story.Reading&&n==63)JewelCamera(ref cameraPos,ref target);
  float lens=menu?44:exterior?62:inside?54:60;
  if(inside&&cam.aspect<1.6f)
   lens=Mathf.Min(88,2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(lens*.5f*Mathf.Deg2Rad)*1.6f/cam.aspect));
  if(Weaving)RitualCamera(RitualOrigin,ref cameraPos,ref target,ref lens);
  cam.fieldOfView=lens;
  cam.transform.position=cameraPos;cam.transform.LookAt(target);fill.transform.rotation=cam.transform.rotation;
  SpellView();RoadPose();
 }
 GUIStyle title,copy,small,button;
 GUIStyle Style(int size,Color color){
  var st=new GUIStyle(GUI.skin.label){fontSize=size,wordWrap=true,alignment=TextAnchor.MiddleLeft};
  st.normal.textColor=color;return st;
 }
 void Panel(float x,float y,float w,float h){
  GUI.color=new Color(.035f,.065f,.078f,.93f);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);
  GUI.color=new Color(.95f,.74f,.38f);GUI.DrawTexture(new Rect(x,y,4,h),Texture2D.whiteTexture);GUI.color=Color.white;
 }
 bool Btn(float x,float y,float width,string text)=>GUI.Button(new Rect(x,y,width,49),text,button);
 void OnGUI(){
  if(title==null){
   title=Style(49,new Color(1,.88f,.63f));copy=Style(23,Color.white);small=Style(19,new Color(.93f,.8f,.56f));
   button=new GUIStyle(GUI.skin.button){fontSize=19,wordWrap=true};
  }
  float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
  GUI.matrix=Matrix4x4.TRS(V((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);
  if(!loaded){GUI.Label(new Rect(65,300,900,90),"Загрузка Этерии…",title);return;}
  if(Time.unscaledTime<gainUntil){
   Panel(817,210,424,57);
   GUI.Label(new Rect(837,210,400,57),subdued?"F6   Мягкое свечение":"F6   Полное свечение",small);
  }
  if(StoryRiftHUD())return;if(huraPreview){HuraPreviewHUD();return;}if(AtlasHUD())return;HuraPortalHUD();if(RpgHUD())return;
  if(skillsOpen){SkillScreen();return;}
  if(inAges||warp>0||movie>0){EpochUI();return;}
  if(eleven!=null){ElevenUI();return;}
  if((openWalkToV||openLeg)&&EpochUI())return;
  if(openWalkToV){OpenTransitUI();return;}
  if(openLeg){OpenLegUI();return;}
  RoleMessages();
  if(sparring){DrillUI();return;}
  if(EpochUI())return;
  RoadHud();if(knocked)return;
  if(hike!=null){TrailUI();return;}
  if(four!=null){FourUI();return;}
  if(menu&&!Weaving){Welcome();return;}
  if(Weaving){
   if(ritual<1.65f)GUI.Label(new Rect(52,634,900,53),"Свет Адриана     /     Esc    прервать",small);
   return;
  }
  if(Time.unscaledTime<volumeUntil){
   Panel(765,280,470,52);
   GUI.Label(new Rect(781,280,443,52),VolumeText(),small);
  }
  if(Time.unscaledTime<videoUntil){
   Panel(765,220,470,52);
   GUI.Label(new Rect(781,220,443,52),VideoText(),small);
  }
  if(Time.unscaledTime<statusUntil){
   Panel(824,158,420,52);
   GUI.Label(new Rect(840,158,400,52),direct?"F8   Простое освещение":"F8   Обычное освещение",small);
  }
  if(speaker>=0){
   Panel(60,438,1160,258);
   GUI.Label(new Rect(92,448,1090,38),locals[speaker],small);
   GUI.Label(new Rect(92,488,1090,115),lines[speaker*2+(second?1:0)],copy);
   if(Btn(92,623,690,second?"Попрощаться    E":"Что ещё посоветуете?    E")){if(second)speaker=-1;else second=true;}
   if(Btn(840,623,300,"Уйти    Esc"))speaker=-1;
   return;
  }
  if(story.Complete||paused){
   Panel(46,130,560,462);
   GUI.Label(new Rect(79,160,510,85),paused?"Пауза":menu?"Кругосветка":"Мост судеб",title);
   GUI.Label(new Rect(80,235,500,80),paused?"Этерия":menu?"Мили’он   /   Миньхаус   /   Могучий лес":"Конец главы III",copy);
   GUI.Label(new Rect(80,310,490,106),"WASD — движение   Shift — бег   C — присесть\nПробел — прыжок   Q — рывок   Tab — герой\nПКМ — обзор   J — задания   Tab — сменить героя",small);
   if(Btn(80,433,480,paused?"Продолжить":menu?"Начать поход":"Начать заново")){
    if(paused)paused=false;else Begin();
   }
   if(Btn(80,497,480,menu?"Выход":"Главное меню")){
    if(menu)Application.Quit();else {ResetGame();menu=true;}
   }
   return;
  }
  if(story.Reading){
   if(story.Shop){ShopView();return;}
   if(Breaking)return;
   var p=story.Current;
   float storyExtra=CaptionOverflow(p.text,copy,1090,119);
   Panel(60,438-storyExtra,1160,258+storyExtra);
   GUI.Label(new Rect(92,448-storyExtra,1090,38),p.speaker+(story.Wrong?"    •    "+book.wrong:""),small);
   GUI.Label(new Rect(92,483-storyExtra,1090,119+storyExtra),p.text,copy);
   if(p.correct>=0){
    for(int i=0;i<3;i++)if(Btn(91+i*366,620,352,(i+1)+"    "+p.answers[i])){Next(i);break;}
   }else if(Btn(925,623,252,"Дальше    E"))Next();
   return;
  }
  if(lesson.Active){DrawSchool();SpellHud();return;}
  if(story.Next>35){Compass();if(!failed)SpellHud();}
  if(story.Next>=12){
   Panel(818,24,298,48);
   GUI.Label(new Rect(831,26,278,43),JourneyClock(),small);
  }
  Panel(25,24,780,108);
  GUI.Label(new Rect(45,34,745,36),names[leader]+"    •    Здоровье "+health+"    •    "+story.Money.ToString("N0",new CultureInfo("ru-RU"))+" енг    •    Обереги "+story.Charms,small);
  GUI.Label(new Rect(45,72,744,47),failed?"E   Повторить бой":notice,copy);
 }
}
}
