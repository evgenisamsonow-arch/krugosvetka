using UnityEngine;
using Command=Eteria.ChapterFour.Command;
namespace Eteria {
public partial class EteriaGame {
 ChapterFour four;
 Passage passage;

 Valley valley;
 FourthBook manuscript;
 float northTime,breathHit;
 int rollCount;
 string act=>four.Step;
 int line4=>four.Line;
 float elapsed=>four.Age;
 float blend4=>four.Current.duration>0?Mathf.SmoothStep(0,1,elapsed/four.Current.duration):0;
 Vector3 Floor4(float x,float zed)=>Valley.At(x,zed);
 readonly Vector2[] flock={new Vector2(-5.3f,94),new Vector2(5,99),new Vector2(-4.3f,110)};
 AudioSource take,fireSound;
 AudioClip portalSound,wingSound,stoneSound,roarSound,kindle;
 void InitChapter(){
  manuscript=JsonUtility.FromJson<FourthBook>(Resources.Load<TextAsset>("chapter4").text);
  passage=new Passage(party[2],world);
  take=TrackAudio(null,false);take.volume=.7f;
  fireSound=TrackAudio("camp",true);
  portalSound=Sample("portal");wingSound=Sample("wing");stoneSound=Sample("timber");
  roarSound=Sample("dragon");kindle=Sample("kindle");
 }
 void EndChapter(){
  if(four==null)return;
  four=null;passage.Hide();
  valley.dragon.gameObject.SetActive(false);dragonPulse=0;world.Paint(135).SetFloat("_Glow",0);
  valley["torch"].gameObject.SetActive(false);valley["fire"].gameObject.SetActive(false);
  for(int j=0;j<3;j++)valley["slab"+j].gameObject.SetActive(false);
  if(!ElevenLand.WorldReady)valley.root.gameObject.SetActive(false);
  foreach(var actor in party){actor.armR.Find("gear").gameObject.SetActive(actor==party[0]);actor.body.localRotation=Quaternion.identity;}
  fireSound.volume=0;take.Stop();strokes.enabled=false;glint.enabled=false;
  cam.nearClipPlane=.045f;cam.farClipPlane=182;
  Shader.SetGlobalFloat("_Still",0);Shader.SetGlobalFloat("_Flatten",0);
 }
 void StartFourth(bool continueJourney=false){
  if(!continueJourney)ResetGame();
  else{ResetMagic();passage.Restore();leader=0;paused=failed=false;notice="";}
  menu=false;enemy=3;
  if(valley==null)valley=new Valley(world);
  valley.root.gameObject.SetActive(false);
  for(int i=0;i<3;i++)valley["slab"+i].gameObject.SetActive(false);
  valley["torch"].localScale=Vector3.one;
  four=new ChapterFour(manuscript);northTime=breathHit=0;rollCount=0;fourCaptionSeen=-1;PrepareCargo();
  foreach(var r in residents)r.root.gameObject.SetActive(false);
  foreach(var b in birds)b.gameObject.SetActive(false);
  foreach(var d in dust)d.gameObject.SetActive(false);
  practice.gameObject.SetActive(false);glyph.gameObject.SetActive(false);dome.gameObject.SetActive(false);
  merchant.root.gameObject.SetActive(false);grom.root.gameObject.SetActive(false);
  foreach(var g in gems){g.cord.gameObject.SetActive(false);foreach(var t in g.halves)t.gameObject.SetActive(false);}
  foreach(var h in party){h.root.gameObject.SetActive(true);h.root.rotation=Quaternion.identity;}
  thunder.Stop();
  if(!continueJourney)EnterArea(0,652);
  cam.farClipPlane=243;
  for(int i=0;i<3;i++)valley["sheep"+i].position=Floor4(flock[i].x,flock[i].y);
  valley["dam"].localRotation=Quaternion.Euler(0,0,-24);
  valley["cart"].localRotation=Quaternion.Euler(0,-21,19);
  valley["cart"].position=Floor4(4.25f,25)-Vector3.up*.25f;
 }
 void EnterArea(float x,float depth){
  side=x;z=depth;stride=altitude=vy=crouch=dash=tilt=turn=heading=0;zoom=5.45f;
  Regroup();for(int i=0;i<3;i++)locomotion[i]=0;
 }
 void ChapterCue(){
  notice="";
  if(!four.Roam&&!four.Free){stride=vy=altitude=dash=crouch=0;}
  switch(act){
   case "Key":leader=2;break;
   case "Cast":take.clip=portalSound;take.Play();break;
   case "Cross":passage.Restore();leader=0;break;
   case "Haul":case "Repair":audioFx.PlayOneShot(stoneSound,.68f);break;
   case "Gift":audioFx.PlayOneShot(coin,.47f);break;
   case "CargoTakeA":case "CargoTakeB":case "CargoDropA":case "CargoDropB":leader=1;break;
   case "Camp":health=100;break;
   case "Lesson":leader=1;break;
   case "Ash":audioFx.PlayOneShot(kindle,.68f);break;
   case "Land":valley["torch"].localScale=Vector3.one;take.clip=wingSound;take.Play();break;
   case "Steel":leader=0;break;
   case "Deflect":audioFx.PlayOneShot(swing);audioFx.PlayOneShot(deflect,.75f);break;
   case "Cover":audioFx.PlayOneShot(roarSound,.69f);break;
   case "Roll":audioFx.PlayOneShot(dashSound);break;
   case "Lure":leader=0;break;
   case "Throw":leader=1;break;
   case "Brand":audioFx.PlayOneShot(swing);break;
   case "Charge":leader=2;audioFx.PlayOneShot(roarSound,.63f);break;
   case "Gold":audioFx.PlayOneShot(tones[2],.63f);break;
   case "Leap":leader=0;break;
   case "Thrust":audioFx.PlayOneShot(dashSound);break;
   case "Wave":leader=2;audioFx.PlayOneShot(impact);break;
   case "Rift":audioFx.PlayOneShot(discharge);break;
   case "Fall":leader=0;audioFx.PlayOneShot(wingSound,.67f);break;
   case "Last":audioFx.PlayOneShot(beastCall,.46f);break;
   case "Watch":leader=2;break;
  }
  if(act=="Read"&&line4==33)spells.EndInfusion();
  if(act=="Read"&&line4==8&&!valley.root.gameObject.activeSelf){
   passage.Hide();valley.root.gameObject.SetActive(true);EnterArea(0,Valley.Origin+1);PreparePhysicalWorld();Physics.SyncTransforms();
  }
  if(act=="Read"&&line4==10){leader=0;ResetMagic();audioFx.PlayOneShot(kindle,.58f);}
 }
 void Do4(Command cmd,bool near=true,int sheep=-1){
  if(!near||!four.ValidActor(leader))return;
  if(act=="Leap"&&spells.Gold<=0)return;
  if(cmd==Command.Spell&&!Spend(act=="Key"?Skill.Orb:act=="Wave"?Skill.Wave:Skill.Infuse,act!="Key"))return;
  bool camp=act=="Camp";if(four.Use(cmd,near,sheep,leader)){if(camp)RpgMandatoryCamp();ChapterCue();}
 }
 void FourthMove(float dt){
  if(four.Roam&&!travelling&&Key(KeyCode.Tab))leader=(leader+1)%3;
  if(Held(KeyCode.Mouse1)){
   turn+=Input.GetAxisRaw("Mouse X")*3;
   tilt=Mathf.Clamp(tilt-Input.GetAxisRaw("Mouse Y")*2,-14,42);
  }
  zoom=Mathf.Clamp(zoom-Input.mouseScrollDelta.y*.48f,1.35f,9);
  var old=Here;
  for(float t=dt;t>0;t-=.0125f)Walk(Mathf.Min(.0125f,t),t==dt);
  Footfall((Here-old).magnitude);
  if(four.Roam){RoadTick(dt);RpgFightTick(dt);if(!knocked)SpellInput(dt);}
 }
 void UpdateFourth(float dt){
  if(!paused&&four.Roam&&TryRitual(dt))return;
  if(Key(KeyCode.Escape)&&act!="End"){
   paused=!paused;if(paused)take.Pause();else take.UnPause();
  }
  if(paused)return;
  if(FourCaptionPending){if(ActionKey)fourCaptionSeen=four.Index;return;}
  if(act=="End"){if(Key(KeyCode.Return)||Key(KeyCode.E))OpenTransitToV();return;}
  northTime+=dt;breathHit=Mathf.Max(0,breathHit-dt);
  if(four.Tick(act=="Cast"?Time.unscaledDeltaTime:dt)){ChapterCue();return;}
  if(act=="Read"){if(ActionKey)Do4(Command.Continue);return;}
  if(four.Free)FourthMove(dt);if(knocked)return;
  bool close;
  switch(act){
   case "Bridge":
    notice="Дойдите до середины моста";At(0,661,0);
    if(z>=660.55f){Do4(Command.Walk);}break;
   case "Key":notice="R    Адриан  ·  открыть запертый проход";if(Key(KeyCode.R))Do4(Command.Spell);break;
   case "Cart":close=At(3.15f,Valley.Origin+24,2.43f);notice=close?"E    Вытащить телегу из канавы":"У первой деревни застряла телега";
    if(Key(KeyCode.E))Do4(Command.Use,close);break;
   case "Dam":close=At(-5.52f,Valley.Origin+58.66f,2.25f);notice=close?"E    Выправить запруду":"Почините запруду у мельницы";
    if(Key(KeyCode.E))Do4(Command.Use,close);break;
   case "Herd":
    float best=float.MaxValue;int next=-1,have=0;
    for(int i=0;i<3;i++){
     if((four.Sheep&(1<<i))!=0){have++;continue;}
     var q=flock[i]+Vector2.up*Valley.Origin;
     if((q-Here).sqrMagnitude<best){best=(q-Here).sqrMagnitude;next=i;destination=q;}
    }
    close=next<0?At(4.2f,Valley.Origin+108.5f,2.13f):best<5.8f;
    notice=(next<0?(close?"E    Вернуть стадо и принять угощение":"Отведите стадо в загон"):
      close?"E    Подозвать овцу":"Соберите разбежавшееся стадо")+"   ·   "+have+" / 3";
    if(close&&Key(KeyCode.E)){Do4(Command.Use,true,next);audioFx.PlayOneShot(tones[1],.29f);}
    break;
   case "CargoTakeA":case "CargoTakeB":case "CargoDropA":case "CargoDropB":CargoMove();break;
   case "Camp":
    close=At(0,Valley.Origin+144,3.1f);notice=close?"E    Развести костёр":"Найдите место для привала на холме";
    if(Key(KeyCode.E))Do4(Command.Use,close);break;
   case "Lesson":notice="E    Хура  ·  попробовать повторить слова Адриана";if(Key(KeyCode.E))Do4(Command.Use);break;
   case "Steel":
    close=At(-1.5f,Valley.Origin+155.5f,2.26f);
    notice=close?"ЛКМ    Ударить клинком по передней лапе":"Подойдите к левой лапе дракона";
    if(Key(KeyCode.Mouse0)||Key(KeyCode.F))Do4(Command.Hit,close);break;
   case "Cover":
    notice="Q    Уйти перекатом за валун";
    if(Key(KeyCode.Q))Do4(Command.Dodge);
    else if(elapsed>=3.42f){
     health-=25;breathHit=.56f;audioFx.PlayOneShot(impact,.65f);four.RetryBreath();
     if(health<=0){health=100;rollCount++;}
    }break;
   case "Lure":
    notice="Рейман  ·  уведите дракона вправо от костра";
    if(At(4.5f,Valley.Origin+153,2.1f))Do4(Command.Walk);break;
   case "Throw":notice="E    Хура  ·  бросить головню в морду";if(Key(KeyCode.E))Do4(Command.Use);break;
   case "Charge":notice="T    Адриан  ·  зарядить клинок Реймана   /   40 маны";if(Key(KeyCode.T)||Key(KeyCode.R))Do4(Command.Spell);break;
   case "Leap":
    close=At(-3.63f,Valley.Origin+149.26f,2.04f);
    notice=close?"Пробел    Оттолкнуться и ударить под грудь":"Вернитесь к валуну для прыжка";
    if(Key(KeyCode.Space))Do4(Command.Jump,close);break;
   case "Wave":notice="R    Адриан  ·  пробить броню волной света   /   45 маны";if(Key(KeyCode.R))Do4(Command.Spell);break;
  }
 }
}
}
