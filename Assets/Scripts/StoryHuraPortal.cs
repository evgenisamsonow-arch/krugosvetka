using System;
using System.Collections.Generic;
using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 // Authored reveal, followed by a single cinematic return. Persisted transaction: 0 before, 1 pending, 2 arrived.
 int storyRiftStatus,storyRiftPhase,storyRiftHero,storyRiftReviewIndex;
 float storyRiftClock,storyRiftFade,storyRiftRetry;
 Vector2 storyRiftFrom,storyRiftTo; readonly Vector2[] riftPartyFrom=new Vector2[3];
 bool storyRiftReview;
 public bool StoryRiftActive=>storyRiftPhase!=0;
 bool StoryRiftCrossing=>(storyRiftPhase==2&&storyRiftClock<2.05f)||(storyRiftPhase==4&&storyRiftRetry==0);
 const string StoryRiftSave="huraReturn118";
 const string StoryRiftHeroSave="huraReturnHero118";
 void InitStoryRift(bool restore,string key){
  storyRiftPhase=0;storyRiftFade=0;storyRiftReview=false;storyRiftStatus=restore?Mathf.Clamp(PlayerPrefs.GetInt(key+StoryRiftSave,0),0,2):0;
  storyRiftHero=restore?Mathf.Clamp(PlayerPrefs.GetInt(key+StoryRiftHeroSave,0),0,2):0;
  if(storyRiftStatus==1&&eleven.Index>=eleven.CityArrivalIndex)storyRiftStatus=2;
  if(storyRiftStatus==1&&eleven.Index<=eleven.RevealIndex)storyRiftStatus=0;
 }
 void SaveStoryRift(){PlayerPrefs.SetInt(XIKey+StoryRiftSave,storyRiftStatus);PlayerPrefs.SetInt(XIKey+StoryRiftHeroSave,storyRiftHero);}
 void CancelStoryRift(){if(huraRift&&StoryRiftActive)huraRift.Clear();storyRiftPhase=0;storyRiftFade=0;storyRiftReview=false;}
 void TriggerStoryRift(){
  if(eleven==null||storyRiftStatus!=0||eleven.Index!=eleven.RevealIndex+1)return;
  storyRiftStatus=1;storyRiftHero=leader;
  // Commit the safe plateau bookmark before switching hero, camera or any visual state.
  XISave();BeginStoryRift();
 }
 void ResumeStoryRift(){if(eleven!=null&&storyRiftStatus==1&&eleven.Index>eleven.RevealIndex&&eleven.Index<eleven.CityArrivalIndex)BeginStoryRift();}
 static readonly Vector2 StoryGlobe=new Vector2(685,12550);
 bool StorySegmentClear(Vector2 from,Vector2 to){
  int n=Mathf.Max(2,Mathf.CeilToInt(Vector2.Distance(from,to)/.3f));
  float prev=Relief.Height(from.x,from.y);
  for(int i=1;i<=n;i++){var q=Vector2.Lerp(from,to,i/(float)n);float h=Relief.Height(q.x,q.y);if(float.IsNaN(h)||Mathf.Abs(h-prev)>.35f||!world.Clear(q.x,q.y))return false;prev=h;}return true;
 }
 bool FindRiftSpace(Vector2 from,out Vector2 target,out Vector3 direction){
  var radial=from-StoryGlobe;float tangent=Mathf.Atan2(radial.x,radial.y)*Mathf.Rad2Deg+90;
  for(int ring=0;ring<3;ring++)for(int step=0;step<16;step++){
   float a=tangent+step*22.5f,dist=2.65f+ring*.45f;Vector3 dir=Quaternion.Euler(0,a,0)*Vector3.forward;
   Vector2 p=from+new Vector2(dir.x,dir.z)*dist;if(Vector2.Distance(p,StoryGlobe)<5.1f||!StorySegmentClear(from,p))continue;
   // Camera and two wingmen must be out of the restored globe's silhouette.
   Vector2 across=new Vector2(dir.z,-dir.x);bool clear=true;
   for(int k=-3;k<=3;k++){var q=p+across*(k*.65f);if(!world.Clear(q.x,q.y)){clear=false;break;}}
   if(!clear||!StorySegmentClear(p,p+new Vector2(dir.x,dir.z)*.9f))continue;var back=from-new Vector2(dir.x,dir.z)*3f;if(Vector2.Distance(back,StoryGlobe)<3.0f)continue;
   target=p;direction=dir;return true;
  }
  target=from;direction=Vector3.forward;return false;
 }
 bool FindStoryStage(out Vector2 stage){
  stage=Here;float best=float.MaxValue;
  if(Vector2.Distance(Here,StoryGlobe)>=5.2f&&FindRiftSpace(Here,out _,out _))return true;
  for(int ring=0;ring<3;ring++)for(int i=0;i<32;i++){
   float a=i*Mathf.PI/16;var point=StoryGlobe+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*(5.4f+ring*.8f);
   float d=Vector2.Distance(Here,point);if(d>=best||!world.Clear(point.x,point.y)||!StorySegmentClear(Here,point)||!FindRiftSpace(point,out _,out _))continue;
   stage=point;best=d;
  }
  return best<float.MaxValue;
 }
 void BeginStoryRift(){
  if(eleven==null||storyRiftStatus!=1||StoryRiftActive)return;
  paused=openMap=overview=surveying=skillsOpen=journal=epochMap=false;knocked=false;
  stride=altitude=vy=dash=crouch=0;StopStorm();ClearBlade();threat=null;
  if(huraRift)huraRift.Clear();huraPreview=false;
  leader=1;Regroup();
  if(!FindStoryStage(out var stage)){storyRiftPhase=4;storyRiftClock=0;storyRiftRetry=1;return;}
  if(Vector2.Distance(Here,stage)>.15f){storyRiftTo=stage;storyRiftPhase=4;storyRiftRetry=0;storyRiftClock=0;return;}
  OpenStoryRift();
 }
 void OpenStoryRift(){
  if(!FindRiftSpace(Here,out storyRiftTo,out var dir)){storyRiftPhase=4;storyRiftClock=0;storyRiftRetry=1;return;}
  if(!huraRift){var g=new GameObject("Hura black magic");huraRift=g.AddComponent<HuraRift>();huraRift.Initialize(party[1],cam,sun,fill);}
  storyRiftFrom=Here;leader=1;turn=heading=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;Regroup();tilt=0;zoom=6.4f;XIView();
  huraRift.Cinematic=true;var at=World.Ground(storyRiftTo.x,storyRiftTo.y)+Vector3.up*1.65f;
  if(!huraRift.Open(at,dir))throw new InvalidOperationException("Story rift initialization failed");
  storyRiftPhase=1;storyRiftClock=0;storyRiftFade=0;
  Debug.Log("STORY-RIFT OPEN after exact XX reveal, index="+eleven.Index+" cast="+Here+" portal="+storyRiftTo);
 }
 bool StoryReturnInput(){
  if(storyRiftReview){if(Key(KeyCode.Escape)||Key(KeyCode.O)){storyRiftReview=false;return true;}if(Key(KeyCode.E)||Key(KeyCode.Return)){storyRiftReviewIndex++;if(storyRiftReviewIndex>=StoryReturnPages().Count)storyRiftReview=false;}return true;}
  if(!StoryRiftActive){
   if(eleven!=null&&storyRiftStatus==2&&!eleven.Final&&Key(KeyCode.O)){storyRiftReview=true;storyRiftReviewIndex=0;return true;}return false;
  }
  // Scripted cinematic: no user input, menus, saves, combat or movement can interrupt it.
  float dt=Mathf.Min(.08f,Time.unscaledDeltaTime);storyRiftClock+=dt;
  if(storyRiftPhase==4){
   // A brief authored blocking movement clears the large transparent globe before casting.
   if(storyRiftRetry!=0){if(storyRiftClock>=.5f){storyRiftPhase=0;BeginStoryRift();}XIView();return true;}
   var delta=storyRiftTo-Here;heading=turn=Mathf.Atan2(delta.x,delta.y)*Mathf.Rad2Deg;
   var next=Vector2.MoveTowards(Here,storyRiftTo,dt*3.4f);
   if(world.Clear(next.x,next.y)){side=next.x;z=next.y;phase+=dt*8;stride=32;Regroup();}
   if(Vector2.Distance(Here,storyRiftTo)<.16f){stride=0;OpenStoryRift();}
   XIView();return true;
  }
  if(storyRiftPhase==1){
   if(huraRift.Age>=3.15f&&!eleven.Passed("linkWorlds")){
    // Preserve the canonical activation as a visible, automatic action by Adrian, without a new resource cost.
    if(!eleven.LinkWorldsForReturn())throw new InvalidOperationException("Story rift canonical link missing");
    XIStateVisuals();xiFxAge=0;audioFx.PlayOneShot(tones[2],.48f);
    party[2].armR.localRotation=Quaternion.Euler(-81,0,0);
    Debug.Log("STORY-RIFT linkWorlds preserved");
   }
   if(huraRift.Stable){riftPartyFrom[0]=Here;riftPartyFrom[1]=escorts[1];riftPartyFrom[2]=escorts[2];storyRiftPhase=2;storyRiftClock=0;Debug.Log("STORY-RIFT STABLE, crossing automatically");}
  }else if(storyRiftPhase==2){
   var axis=(storyRiftTo-storyRiftFrom).normalized;var wing=new Vector2(axis.y,-axis.x);
   for(int i=0;i<3;i++){
    float t=Mathf.SmoothStep(0,1,Mathf.Clamp01((storyRiftClock-i*.24f)/1.56f));
    Vector2 p=Vector2.Lerp(riftPartyFrom[i],storyRiftTo+axis*.84f+wing*(i==1?-.40f:i==2?.40f:0),t);
    if(world.Clear(p.x,p.y)){if(i==0){side=p.x;z=p.y;escorts[0]=p;}else escorts[i]=p;}
   }
   phase+=dt*9.5f;stride=32;
   storyRiftFade=Mathf.SmoothStep(0,1,Mathf.Clamp01((storyRiftClock-1.18f)/.9f));
   if(storyRiftClock>=1.95f&&huraRift.Stable)huraRift.Close();
   if(storyRiftClock>=2.13f&&!huraRift.Active)FinishStoryArrival();
  }else if(storyRiftPhase==3){
   storyRiftFade=1-Mathf.SmoothStep(0,1,Mathf.Clamp01(storyRiftClock/1.10f));
   if(storyRiftClock>=1.10f){storyRiftPhase=0;storyRiftFade=0;storyRiftStatus=2;XISave();Debug.Log("STORY-RIFT ARRIVED, controls restored at "+Here+" index="+eleven.Index);}
  }
  XIView();return true;
 }
 void FinishStoryArrival(){
  // Still under the opaque transition. No duplicate city, no spawn in a mesh.
  if(huraRift)huraRift.Clear();
  var arrival=eleven.Book.steps[eleven.CityArrivalIndex-1];
  Vector2 target=new Vector2(ElevenLand.OriginX(arrival.zone)+arrival.x,ElevenLand.OriginZ(arrival.zone)+arrival.z);
  roads.Stream(target.y,RoadWorld.Area(target.y),fullDetail);Physics.SyncTransforms();
  if(!world.Clear(target.x,target.y))target=FindClear(target.x,target.y);
  if(!world.Clear(target.x,target.y))throw new InvalidOperationException("Story rift city spawn is obstructed");
  if(!eleven.CompleteHuraReturn())throw new InvalidOperationException("Story rift arrival event not found");
  leader=storyRiftHero;EnterArea(target.x,target.y);turn=heading=180;Regroup();XIEnterStep();XIStateVisuals();
  storyRiftStatus=2;storyRiftPhase=3;storyRiftClock=0;storyRiftFade=1;
  // Atomically save chapter/city coordinates, completion bit, selected hero and existing stats.
  XISave();Debug.Log("STORY-RIFT city committed, day "+eleven.Current.day);
 }
 List<string> StoryReturnPages(){var p=new List<string>();if(eleven==null)return p;for(int i=eleven.RevealIndex+1;i<eleven.CityArrivalIndex;i++)if(eleven.Book.steps[i].kind=="Read")p.Add(eleven.Book.steps[i].label);return p;}
 bool StoryRiftHUD(){
  if(storyRiftReview){var pages=StoryReturnPages();if(storyRiftReviewIndex>=pages.Count){storyRiftReview=false;return false;}
   Panel(56,410,1168,280);GUI.Label(new Rect(85,420,1080,43),"ИСХОДНАЯ РУКОПИСЬ · Возвращение "+(storyRiftReviewIndex+1)+" / "+pages.Count,small);
   GUI.Label(new Rect(86,470,1090,155),pages[storyRiftReviewIndex],copy);
   if(Btn(84,630,580,"Далее  E")){storyRiftReviewIndex++;if(storyRiftReviewIndex>=pages.Count)storyRiftReview=false;}
   if(Btn(690,630,462,"Закрыть  Esc"))storyRiftReview=false;return true;
  }
  if(!StoryRiftActive)return false;
  if(storyRiftPhase==1&&huraRift&&huraRift.Age>=.7f&&huraRift.Age<5.8f){
   Panel(60,591,780,65);GUI.Label(new Rect(82,601,740,52),"Хура · разрыв реальности",copy);
  }
  if(storyRiftFade>.001f){GUI.color=new Color(0,0,0,storyRiftFade);GUI.DrawTexture(new Rect(0,0,1280,720),Texture2D.whiteTexture);GUI.color=Color.white;}
  if(storyRiftPhase==3&&storyRiftFade>.45f){GUI.Label(new Rect(77,316,1140,58),"Мили'он · "+JourneyClock(),title);}
  return true;
 }
 void StoryRiftRecapHint(){if(storyRiftStatus==2&&!eleven.Final)GUI.Label(new Rect(825,622,422,32),"O · прочитать исходный путь",small);}
}
}