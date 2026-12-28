using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  const string LastTravelKey="Eteria115.Latest";
  Vector2 travelSavedAt;
  int localResident=-1,visitor=-1;
  void ResumeLatest(){
   string latest=PlayerPrefs.GetString(LastTravelKey,"");
   if(latest==EarlyRpgKey&&HasEarlyRpg)ResumeEarlyRpg();else if(latest==Slot&&HasTrail)StartJourney(-1);
   else if(HasEleven&&(latest==XIKey||PlayerPrefs.HasKey(XIKey+"index")||!PlayerPrefs.HasKey(Slot+"page")))StartEleven(true,false);
   else if(HasTrail)StartJourney(-1);
  }
  void StoreWalkState(string key){
   RpgStore(key);PlayerPrefs.SetString(LastTravelKey,key);
   PlayerPrefs.SetInt(key+"valleyLayout",1);PlayerPrefs.SetInt(key+"relayFloor",1);
   PlayerPrefs.SetFloat(key+"turn",turn);PlayerPrefs.SetFloat(key+"face",heading);
   PlayerPrefs.SetFloat(key+"tilt",tilt);PlayerPrefs.SetFloat(key+"zoom",zoom);
   PlayerPrefs.SetFloat(key+"mana",spells.Mana);PlayerPrefs.SetFloat(key+"heat",spells.Heat);
   PlayerPrefs.SetFloat(key+"gold",spells.Gold);PlayerPrefs.SetInt(key+"hot",spells.Hot?1:0);
  }
  void RestoreWalkState(string key){RpgRestore(key);
   turn=PlayerPrefs.GetFloat(key+"turn",turn);heading=PlayerPrefs.GetFloat(key+"face",heading);
   tilt=PlayerPrefs.GetFloat(key+"tilt",tilt);zoom=PlayerPrefs.GetFloat(key+"zoom",zoom);
   if(key==Slot)spells.RestoreExpedition(PlayerPrefs.GetFloat(key+"mana",100),
    PlayerPrefs.GetFloat(key+"heat",0),PlayerPrefs.GetFloat(key+"gold",0),PlayerPrefs.GetInt(key+"hot",0)!=0);
  }
  void InvalidWalk(){
   Debug.LogWarning("Не удалось восстановить маршрут. Сохранение оставлено без изменений.");
   ResetGame();menu=true;
  }
  // Restore the terrain and the current sector before validating the feet.
  // A detour out of the chapter's old bounds remains legal if the ground is clear.
  void RestoreWalk(bool toV){
   float x=PlayerPrefs.GetFloat(Slot+"x",float.NaN),depth=PlayerPrefs.GetFloat(Slot+"depth",float.NaN);
   if(PlayerPrefs.GetInt(Slot+"valleyLayout",0)==0)ElevenLand.UpgradeValley(ref x,ref depth);
   if(!(Mathf.Abs(x)<5000&&depth>=-1000&&depth<=13000)){InvalidWalk();return;}
   bool oldRing=!toV&&PlayerPrefs.GetInt(Slot+"relayFloor",0)==0;
   if(oldRing&&ServiceRoute.Underground&&depth>=8400)depth+=ServiceRoute.Delta;
   roads.Stream(depth,RoadWorld.Area(depth),fullDetail);Physics.SyncTransforms();
   var p=new Vector2(x,depth);
   if(!world.Clear(x,depth))p=FindClear(x,depth);
   if(!world.Clear(p.x,p.y)){InvalidWalk();return;}
   EnterArea(p.x,p.y);
   RoadRestore(Slot);RestoreArts(Slot);finds=PlayerPrefs.GetInt(Slot+"finds",0);
   travelSavedAt=Here;milesAtSave=ahead;bookmark=-10;
   if(toV)destination=openGoal;
   else {
    cam.farClipPlane=1490;
    if(Eight)StartServiceLeg();
    if(Beyond)LineLeg();
    openLeg=PlayerPrefs.GetInt(Slot+"walk")==2;
    if(openLeg){
     openLegGoal=new Vector2(PlayerPrefs.GetFloat(Slot+"goalX"),PlayerPrefs.GetFloat(Slot+"goalZ"));
     if(Eight&&paragraph==76)openLegGoal=ShaftGate;
     else if(oldRing&&ServiceRoute.Underground&&openLegGoal.y>=8400)openLegGoal.y+=ServiceRoute.Delta;
     if(!(Mathf.Abs(openLegGoal.x)<5000&&openLegGoal.y>=0&&openLegGoal.y<=13000)){InvalidWalk();return;}
     destination=openLegGoal;
    }else GuideNorth();
   }
   leader=Mathf.Clamp(PlayerPrefs.GetInt(Slot+"hero",0),0,2);RestoreWalkState(Slot);
  }
  void StreamTravel(){roads.Stream(z,RoadWorld.Area(z),fullDetail);}
  bool TryGate(){
   if(!StoryWalk||!Enterable||InJournal||!Key(KeyCode.G)||(TrailGate()-Here).sqrMagnitude>=7)return false;
   BeginJump(-1);return true;
  }
  bool FieldInteractions(){
   if(InJournal)return LogInput();
   if(!StoryWalk)return false;
   if(TryGate())return true;
   return (Key(KeyCode.E)||Key(KeyCode.J))&&LogInput();
  }
  bool WalkControls(float dt){
   flashSave=Mathf.Max(0,flashSave-dt);
   if(FieldInteractions())return true;
   if(paused)return false;
   bool explicitSave=Key(KeyCode.F5);
   if(explicitSave||(Here-travelSavedAt).sqrMagnitude>125*125){
    if(!SaveTrail()&&explicitSave)Hint("Для сохранения встаньте на землю");
   }
   return explicitSave;
  }
  void WalkSaveUI(){
   if(!paused){
    GUI.Label(new Rect(819,673,440,37),flashSave>0?"СОХРАНЕНО":"F5 сохранить    J задания    Tab герой",small);
    return;
   }
   Panel(257,165,766,330);GUI.Label(new Rect(289,187,706,76),"Пауза",title);
   if(Btn(295,282,690,"Продолжить"))paused=false;
   if(Btn(295,361,690,"Сохранить и выйти в меню")){
    if(SaveTrail()){ResetGame();menu=true;}
    else{paused=false;Hint("Для сохранения встаньте на землю");}
   }
  }
  void UpdateVisitors(){
   localResident=-1;
   if(eleven==null&&hike==null&&four==null&&!openWalkToV||inAges)return;
   float best=3.1f;
   for(int i=0;i<residents.Length;i++){
    var actor=residents[i];var t=actor.root;var position=t.position;
    bool visible=!menu&&Mathf.Abs(position.z-z)<58;
    if(t.gameObject.activeSelf!=visible)t.gameObject.SetActive(visible);
    if(!visible)continue;
    var delta=Here-new Vector2(position.x,position.z);
    actor.Pose(0,0,0,0,0,i==visitor,false);
    if(delta.magnitude>=best)continue;
    localResident=i;best=delta.magnitude;
    if(best>.01f)t.rotation=Quaternion.LookRotation(V(delta.x,0,delta.y));
   }
  }
 }
}
