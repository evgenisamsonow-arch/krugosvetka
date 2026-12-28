using UnityEngine;
using JInput=Eteria.Journey.Input;
namespace Eteria {
public partial class EteriaGame {
 Reach reach;
 Journey hike;
 TrailBook trailBook;
 AudioSource waterSound;
 AudioClip squeeze,expand,listen,latches;
 bool overview;
 const string OldSlot="Eteria60.North.",Slot7="Eteria70.North.",Slot8="Eteria80.North.",Slot10="Eteria100.North.",Slot101="Eteria101.North.",Slot110="Eteria110.North.",Slot111="Eteria111.North.",Slot112="Eteria112.North.",Slot113="Eteria113.North.",Slot114="Eteria114.North.",Slot="Eteria115.North.";
 string LastSlot=>PlayerPrefs.HasKey(Slot+"page")?Slot:PlayerPrefs.HasKey(Slot114+"page")?Slot114:PlayerPrefs.HasKey(Slot113+"page")?Slot113:PlayerPrefs.HasKey(Slot112+"page")?Slot112:PlayerPrefs.HasKey(Slot111+"page")?Slot111:PlayerPrefs.HasKey(Slot110+"page")?Slot110:PlayerPrefs.HasKey(Slot101+"page")?Slot101:PlayerPrefs.HasKey(Slot10+"page")?Slot10:PlayerPrefs.HasKey(Slot8+"page")?Slot8:PlayerPrefs.HasKey(Slot7+"page")?Slot7:OldSlot;
 bool HasTrail=>PlayerPrefs.HasKey(LastSlot+"page");
 bool Seven=>hike!=null&&hike.Chapter==7;
 float milesAtSave,travelClock,bookmark,flashSave;
 int finds,lookout=-1;
 bool surveying;
 float surveyAge;
 static readonly int[] NorthViews={342,983,1494,3490,4320,4710};
 static readonly string[] ViewNames={"Поля на рассвете","Разметка прежнего мира","Башня в расщелине","Осыпь над котловиной","Оборванный переход","Внешнее кольцо"};
 float ViewSpot(int id)=>Profile.Center(NorthViews[id])+Profile.Spur(NorthViews[id]);
 void Survey(){
  surveying=!surveying;surveyAge=0;stride=0;
  if(surveying){dash=0;for(int i=1;i<3;i++)locomotion[i]=0;}
 }
 TrailBeat beat=>hike.Page;
 int paragraph=>beat.line;
 string cue=>beat.action;
 float ahead=>z-Profile.Origin-(ServiceRoute.Underground?ServiceRoute.Delta:0);
 bool ManaOn=>paragraph>=17&&paragraph<=33&&(paragraph!=17||cue=="ManaFx");
 bool FreeMarch=>!Beyond&&!Eight&&hike.Walking&&!ManaOn&&(!Seven||paragraph<59);
 float timeInStep=>hike.Age;
 float fx=>hike.Progress;
 bool CarryMap=>paragraph>=39||(paragraph==38&&cue=="Read")||(cue=="MapFx"&&fx>.74f);
 void SetupJourney(){
  if(reach!=null)return;
  trailBook=JsonUtility.FromJson<TrailBook>(Resources.Load<TextAsset>("journey").text);
  reach=new Reach(world);
  waterSound=TrackAudio("cataract",true);squeeze=Sample("compress");expand=Sample("unfold");listen=Sample("scanner");latches=Sample("clasp");
  // Chapter IV owns the only dragon in the valley. No duplicate at the waterfall.
 }
 void StartJourney(int chapter,bool continuous=false){
  int excludedBefore=arts.excluded;
  bool walkingOn=four!=null&&!menu&&chapter==5;
  if(!continuous)StartFourth();
  if(chapter==-1&&LastSlot==Slot&&PlayerPrefs.GetInt(Slot+"walk")==1){
   OpenTransitToV(true);
   RestoreWalk(true);return;
  }
  if(walkingOn)arts.excluded=excludedBefore;
  SetupJourney();EndChapter();
  world.Paint(135).SetFloat("_Glow",0);
  reach.root.gameObject.SetActive(true);Physics.SyncTransforms();
  overview=paused=menu=failed=false;hike=new Journey(trailBook);journeyCaptionSeen=-1;
  travelClock=flashSave=0;finds=0;lookout=-1;surveying=false;
  var limits=cam.layerCullDistances;limits[11]=206;limits[12]=525;cam.layerCullDistances=limits;
  drizzle.volume=0;
  float s=43,dx=0;
  if(chapter==6){hike.BeginSix();s=2341;}
  if(chapter==7){hike.BeginSeven();s=3045;dx=Profile.Center(s);}
  if(chapter==8){hike.BeginEight();s=ShaftGate.y-Profile.Origin;dx=ShaftGate.x;}
  if(chapter==9||chapter==10){hike.BeginCrossing(chapter);s=chapter==9?5402:6006;}
  string key=LastSlot;
  bool resumingLeg=chapter==-1&&key==Slot&&PlayerPrefs.GetInt(key+"walk")==2;
  int savedPage=PlayerPrefs.GetInt(key+"page",-1);
  bool restoring=chapter==-1&&(resumingLeg?hike.RestoreOpenLeg(savedPage):hike.Restore(savedPage));
  if(chapter==-1&&!restoring){InvalidWalk();return;}
  PreparePhysicalWorld();
  ServiceRoute.Underground=chapter==9||restoring&&(Eight&&paragraph>=78||Rising&&paragraph==108);
  LoadRelay(hike.Chapter<=7||InRing);if(hike.Chapter<=7)BuildRidge();LoadService(Eight||Rising);LoadLine(Beyond);Physics.SyncTransforms();
  if(restoring&&key==Slot&&PlayerPrefs.HasKey(key+"walk")&&!hike.Driving){
   RestoreWalk(false);return;
  }
  if(restoring){
   s=PlayerPrefs.GetFloat(key+"s");dx=PlayerPrefs.GetFloat(key+"x");finds=PlayerPrefs.GetInt(key+"finds",0);
   RoadRestore(key);RestoreArts(key);
   roads.Stream(Profile.Origin+s,FieldArea,fullDetail);
   if(hike.Walking&&!float.IsNaN(s)&&!float.IsNaN(dx)&&!world.Clear(dx,Profile.Origin+s)){
    // An older save can now be inside a wreck. Prefer a walkable position beside it.
    for(int i=1;i<=128;i++){
     float x0=dx+Mathf.Sin(i*2.4f)*(.28f+.048f*i),s0=s+Mathf.Cos(i*2.4f)*(.28f+.048f*i);
     if(world.Clear(x0,Profile.Origin+s0)&&(!Beyond||Crossing.Valid(beat.at,x0,s0))){s=s0;dx=x0;break;}
    }
   }
   if(Beyond){
    if(hike.Driving){hike.ResetDrive(PlayerPrefs.GetFloat(key+"rail",-1));s=7200+hike.Rail;dx=Crossing.Axis;}
    else if(!Crossing.Valid(beat.at,dx,s)||!world.Clear(dx,s+Profile.Origin))Crossing.Spawn(beat.at,out dx,out s);
   }else if(Eight){
    if(!ServiceRoute.Valid(dx,s)||!world.Clear(dx,Profile.Origin+s))ServiceRoute.Fallback(beat.at,hike.Returning,out dx,out s);
   }else if(float.IsNaN(dx)||float.IsNaN(s)||s<2||s>beat.at+(Seven?155:4.8f)||!world.Clear(dx,Profile.Origin+s)){
    s=Mathf.Clamp(beat.at-9,44,Seven?5094:3044);dx=Profile.Center(s);
    if(Seven)FallbackRelay(ref s,ref dx);
   }
  }
  leader=ManaOn?2:0;if(!continuous)EnterArea(dx,Profile.Origin+s+(ServiceRoute.Underground?ServiceRoute.Delta:0));else Regroup();
  cam.farClipPlane=1490;bookmark=-10;milesAtSave=s;
  if(restoring&&key==Slot&&hike.Driving)RestoreWalkState(key);
  if(chapter==-1&&hike.Walking&&!ManaOn)leader=Mathf.Clamp(PlayerPrefs.GetInt(key+"hero",leader),0,2);
  if(Eight)StartServiceLeg();
  if(Beyond)LineLeg();
  GuideNorth();
 }
 void ExitJourney(){
  ServiceRoute.Underground=false;
  if(hike==null)return;
  LoadLine(false);LoadService(false);LoadRelay(false);if(!reach.KeepOpen)reach.root.gameObject.SetActive(false);hike=null;overview=surveying=false;
  var limits=cam.layerCullDistances;limits[11]=limits[12]=0;cam.layerCullDistances=limits;
  take.Stop();waterSound.volume=0;fireSound.volume=0;
  cam.farClipPlane=182;cam.nearClipPlane=.045f;
  foreach(var h in party)h.armR.Find("gear").gameObject.SetActive(h==party[0]);
  world.Paint(135).SetFloat("_Glow",1);sun.shadowStrength=.65f;
 }
  bool SaveTrail(){
   if(knocked||inAges||sparring||(!openWalkToV&&!openLeg&&(hike==null||!hike.CanSave)))return false;
   bool drive=hike!=null&&hike.Driving;
   if(!drive&&(altitude>.01f||!world.Clear(side,z)))return false;
   if(drive)PlayerPrefs.SetFloat(Slot+"rail",hike.Rail);
   PlayerPrefs.SetInt(Slot+"page",openWalkToV?0:hike.Index);PlayerPrefs.SetInt(Slot+"hero",leader);
   PlayerPrefs.SetFloat(Slot+"s",ahead);PlayerPrefs.SetFloat(Slot+"x",side);PlayerPrefs.SetInt(Slot+"finds",finds);
   PlayerPrefs.SetInt(Slot+"walk",openWalkToV?1:openLeg?2:0);
   PlayerPrefs.SetFloat(Slot+"goalX",openLegGoal.x);PlayerPrefs.SetFloat(Slot+"goalZ",openLegGoal.y);
   PlayerPrefs.SetFloat(Slot+"depth",z);
   StoreWalkState(Slot);RoadSave();StoreArts();PlayerPrefs.Save();
   travelSavedAt=Here;milesAtSave=ahead;flashSave=1.48f;
   return true;
  }
 void GuideNorth(){
  if(!hike.Walking)return;
  if(Beyond){LineGuide();return;}
  if(Eight){ServiceGuide();return;}
  if(Seven){GuideRelay();return;}
  float length=4;
  float next=Mathf.Min(beat.at,ahead+length);
  float xx=Profile.Guide(ahead,side,next);
  if(next>=beat.at&&(beat.at==2299||beat.at==2845||next>1800))xx=Profile.Center(next);
  if(beat.at>2304&&ahead<2314&&ahead>2288){next=ahead<2299.55f||ahead<2301&&side>-7.25f?2300:2310;xx=-8;if(ahead>=2308){next=2317;xx=0;}}
  if(beat.at>2845&&ahead>=2841&&ahead<2851){next=2852;xx=-2;}
  destination=new Vector2(xx,Profile.Origin+next);
 }
 void EnterBeat(){
  notice="";overview=false;lookout=-1;
  if(!hike.Walking)altitude=vy=dash=crouch=stride=0;
  if(Beyond)LineCue();
  if(Eight)ServiceCue();
  if(Seven)RelayCue();
  if(cue=="PackFx")audioFx.PlayOneShot(cloth);
  if(cue=="BarsFx"||cue=="GemsFx"||cue=="SealsFx"||cue=="StowFx")audioFx.PlayOneShot(squeeze);
  if(cue=="ManaFx")audioFx.PlayOneShot(tones[2]);
  if(cue=="DustFx"||cue=="MapFx")audioFx.PlayOneShot(cloth);
  if(cue=="ExpandFx")audioFx.PlayOneShot(expand);
  if(cue=="Unlock"||cue=="Pulse"||cue=="WearFx")audioFx.PlayOneShot(latches);
  if(cue=="Sweep"){take.clip=listen;take.Play();}
  if(cue=="Go"){


   if(paragraph==2||paragraph==12||paragraph==34||paragraph==49)leader=0;
   if(ManaOn)leader=2;
   if(paragraph==25||paragraph==12){turn=0;tilt=0;Regroup();}
   GuideNorth();SaveTrail();
  }
  int actor=CharacterRole.Performer(cue);if(actor>=0)leader=actor;
  if(!hike.Walking){ResetMagic();if(paragraph==13||paragraph==34)leader=0;}
 }
 void ActNorth(JInput input){
  int actor=CharacterRole.Performer(cue);
  if(actor>=0&&actor!=leader)return;
  if(input==JInput.Spell&&hike.CastKey&&!Spend(Skill.Orb))return;
  int kg=CharacterRole.Mass(cue);
  if(input==JInput.Use&&kg>0&&!UseDevice(kg,cue=="Reduce"||cue=="Refit"))return;
  if(hike.Press(input,ahead,side,leader))EnterBeat();
 }
 void TogglePauseNorth(){
  paused=!paused;if(paused)take.Pause();else take.UnPause();
 }
 void UpdateJourney(float dt){
  if(OpenLegUpdate(dt))return;
  if(cue=="End"){StartEleven(false,true);return;}
  if(surveying){
   surveyAge+=dt;travelClock+=dt;
   if(ActionKey||Key(KeyCode.Escape)||Held(KeyCode.W)||Held(KeyCode.A)||Held(KeyCode.S)||Held(KeyCode.D))Survey();
   return;
  }
  if(!paused&&!overview&&FreeMarch&&TryRitual(dt))return;
  if(Key(KeyCode.Escape)){if(overview){overview=false;return;}TogglePauseNorth();}
  if(paused)return;
  if(JourneyCaptionPending){if(ActionKey)journeyCaptionSeen=hike.Index;return;}
  if(Key(KeyCode.M)&&(hike.CanSave||CarryMap&&cue=="Read"))overview=!overview;
  if(overview)return;
  travelClock+=dt;flashSave=Mathf.Max(0,flashSave-dt);
  if(hike.Driving){DriveLine(dt);return;}
  if(TickJourneyStep(dt)){EnterBeat();return;}
  if(cue=="Read"){if(ActionKey)ActNorth(JInput.Next);return;}
  if(!hike.Walking){
   if(hike.CastKey&&Key(KeyCode.R))ActNorth(JInput.Spell);
   else if(Key(KeyCode.E)||Key(KeyCode.Return))ActNorth(JInput.Use);
   return;
  }
  if(lookout>=0&&Key(KeyCode.E)&&altitude==0&&!travelling){Survey();return;}
  if(Key(KeyCode.F5))SaveTrail();
  if(FreeMarch&&Key(KeyCode.Tab)&&!travelling)leader=(leader+1)%3;
  if(Held(KeyCode.Mouse1)){
   turn+=Input.GetAxisRaw("Mouse X")*3;
   tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-16,41);
  }
  zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.48f,1.35f,9);
  var old=Here;for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(.0125f,t),t==dt);
  Footfall((Here-old).magnitude);
  RoadTick(dt);RpgFightTick(dt);if(knocked)return;
  if(!OnFootway)SpellInput(dt);
  GuideNorth();
  if(Beyond){LineWalk();return;}
  if(Eight){ServiceWalk();return;}
  if(Mathf.Abs(ahead-milesAtSave)>133)SaveTrail();
  lookout=-1;
  if(!Seven&&ahead<1810||Seven&&ahead>=3300&&ahead<4900){
   for(int k=Seven?3:0;k<(Seven?6:3);k++){
    int q=NorthViews[k];
    if(Mathf.Abs(ahead-q)<10&&Mathf.Abs(side-ViewSpot(k))<11){
     lookout=k;
     if((finds&(1<<k))!=0)break;
     finds|=1<<k;bookmark=travelClock;audioFx.PlayOneShot(coin,.29f);
    }
   }
  }
  notice="";
  if(Seven&&!hike.AtTarget(side,ahead)){
   if(ahead>=beat.at)notice="Вернитесь к отметке   ·   "+beat.text;
   return;
  }
  if(ahead>=beat.at){if(RpgFarFromStory())return;
   if((beat.at==2299||beat.at==2845)&&(ahead-beat.at>4.8f||Mathf.Abs(side-Profile.Center(beat.at))>4.67f)){notice=beat.at==2299?"Подойдите к золоту":"Вернитесь под навес";return;}
   if(!world.Clear(side,z)){side=lastSafe.x;z=lastSafe.y;return;}
   ActNorth(JInput.Reach);
  }
 }
}
}
