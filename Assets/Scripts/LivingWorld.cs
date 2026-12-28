using System;
using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  LivingState living=new LivingState();
  int rpgFrame=-1,rpgModal,rpgSite=-1,rpgTab;
  float rpgFade;
  Transform campFire;
  Light campLight,moonLight;
  string rpgNotice="";
  void RpgReset(){AtlasReset();RpgClearFoes();if(moonLight)moonLight.enabled=false;rpgStreamAt=0;foreach(var s in livingSites){if(s.escort){Destroy(s.escort.gameObject);s.escort=null;}if(s.root)s.root.gameObject.SetActive(false);}living=new LivingState();rpgModal=0;rpgSite=-1;rpgTab=0;rpgFade=0;if(campFire)campFire.gameObject.SetActive(false);}
  void RpgStore(string key){PlayerPrefs.SetString(key+"living119",JsonUtility.ToJson(living));}
  void RpgRestore(string key){var json=PlayerPrefs.GetString(key+"living119","");if(string.IsNullOrEmpty(json))return;try{living=JsonUtility.FromJson<LivingState>(json)??new LivingState();living.Validate();}catch(ArgumentException){living=new LivingState();}}
  void RpgSave(){if(eleven!=null)XISave();else if(hike!=null||openWalkToV||openLeg)SaveTrail();else SaveEarlyRpg();}
  string JourneyClock(string prefix=""){int day=living.Day,hh=(int)living.Hour,mm=(int)(living.minutes%60);return prefix+"День "+day+" · "+hh.ToString("00")+":"+mm.ToString("00")+" · "+Math.Max(0,90-day)+" суток";}
  bool RpgSafe=>StoryWalk&&!InJournal&&!StoryRiftActive&&!knocked&&!failed&&!InBattle&&(eleven==null||!eleven.Combat)&&(threat==null||Vector2.Distance(threat.at,Here)>15)&&altitude<.02f&&world.Clear(side,z)&&!(hike!=null&&hike.Driving)&&!(four!=null&&act=="Camp");
  void RpgTick(){
   if(rpgFrame==Time.frameCount)return;rpgFrame=Time.frameCount;spells.RunePractice=living.lessons;spells.DeviceCooling=living.cooling;
   if(menu||paused||overview||surveying||failed||knocked||sparring||inAges||Weaving||StoryRiftActive)return;
   if(rpgModal==0&&!skillsOpen&&!InJournal&&!atlasOpen)living.Advance(Time.unscaledDeltaTime);
   rpgFade=Mathf.MoveTowards(rpgFade,0,Time.unscaledDeltaTime*1.6f);
   RpgStream();if(StoryWalk){DistrictTick();RegionalLandscapeTick();}AtlasExplore();
  }
  void RpgMandatoryCamp(){if(living.mandatoryCamp==0){living.Morning();living.mandatoryCamp=1;}}
  void RpgRest(int hours,bool dawn,bool inn){
   if(!RpgSafe){rpgNotice="Здесь отдыхать небезопасно.";return;}
   int cost=inn?5000+hours*500:0;
   if(inn&&!living.Pay(cost)){rpgNotice="Не хватает денег на комнату.";return;}
   if(!inn&&!RpgPlaza(Here,2f)){rpgNotice="Для лагеря нужно свободное место шириной около четырёх метров.";return;}if(!inn&&living.food<=0){rpgNotice="Для лагеря нужны припасы. Купите провизию у торговца.";return;}
   if(!inn)living.food--;
   if(dawn)living.Morning();else living.Rest(hours);
   int effective=dawn?6:hours;
   health=Math.Min(100,health+effective*15);spells.RestoreExpedition(Math.Min(100,spells.Mana+effective*18),Math.Max(0,spells.Heat-effective*25),0);
   if(!inn)RpgCampVisual();
   rpgFade=1;rpgModal=0;rpgNotice="Отдых завершён. Можно продолжить путь.";Hint(rpgNotice);audioFx.PlayOneShot(cloth,.45f);RpgSave();
  }
  void RpgCampVisual(){
   if(!campFire){
    campFire=Node("Добровольный лагерь",world.map,Vector3.zero);
    for(int i=0;i<5;i++){float a=i*Mathf.PI*2/5;XIObj(campFire,"Камень костра",PrimitiveType.Sphere,V(Mathf.Sin(a)*.37f,.10f,Mathf.Cos(a)*.37f),V(.25f,.16f,.22f),101);}
    XIObj(campFire,"Пламя",PrimitiveType.Sphere,V(0,.31f,0),V(.27f,.5f,.25f),99);
    campLight=Node("Свет костра",campFire,V(0,.58f,0)).gameObject.AddComponent<Light>();campLight.type=LightType.Point;campLight.color=new Color(1,.47f,.16f);campLight.intensity=1.8f;campLight.range=6;
   }
   Vector2 p=FindClear(side+1.5f,z-1.1f);if(world.Clear(p.x,p.y)){campFire.position=World.Ground(p.x,p.y);campFire.gameObject.SetActive(true);}
  }
  void RpgUsePotion(){if(living.potions<=0){rpgNotice="Нет лечебного зелья.";return;}if(health>=100){rpgNotice="Здоровье уже полное.";return;}living.potions--;health=Math.Min(100,health+45);rpgNotice="Здоровье восстановлено.";RpgSave();}
  bool RpgInput(){
   if(rpgModal!=0){if(Key(KeyCode.Escape)||Key(KeyCode.N)||Key(KeyCode.U)||rpgModal==4&&Key(KeyCode.J)){rpgModal=0;rpgNotice="";return true;}if(rpgModal==1){if(Key(KeyCode.Alpha1))RpgRest(1,false,false);else if(Key(KeyCode.Alpha2))RpgRest(4,false,false);else if(Key(KeyCode.Alpha3))RpgRest(8,false,false);else if(Key(KeyCode.Alpha4))RpgRest(6,true,false);}else if(rpgModal==2&&rpgTab==0&&ActionKey&&rpgSite>=0)RpgQuestButton(livingSites[rpgSite]);return true;}
   if(Key(KeyCode.F5)&&hike==null&&eleven==null&&!openWalkToV&&!openLeg&&RpgSafe){if(SaveEarlyRpg())Hint("Сохранено.");return true;}if(RpgSafe&&Key(KeyCode.E)&&nearby<0&&localResident<0&&RpgNearSite()!=null&&!(eleven!=null&&!living.freeWorld&&Vector2.Distance(Here,openGoal)<3.5f))return RpgInteract();if(RpgSafe&&living.freeWorld&&Key(KeyCode.J)){rpgModal=4;rpgNotice="";return true;}if(!Key(KeyCode.N)&&!Key(KeyCode.U)&&!Key(KeyCode.I))return false;if(!RpgSafe)return false;
   if(Key(KeyCode.N)){rpgModal=1;rpgNotice="";return true;}
   if(Key(KeyCode.I)){rpgModal=3;rpgNotice="";return true;}
   if(Key(KeyCode.U)){if(RpgInteract())return true;Hint("U: подойдите к жителю, торговцу или месту исследования.");return true;}
   return false;
  }
  void RpgSky(){
   if(menu||inAges||Weaving||StoryRiftActive||huraPreview||sparring){Shader.SetGlobalVector("_RpgSolar",Vector4.zero);Shader.SetGlobalVector("_RpgLunar",Vector4.zero);if(moonLight)moonLight.enabled=false;return;}
   if(four!=null&&four.Step=="Camp"||hike!=null&&(hike.Driving||Eight||Rising)||story!=null&&eleven==null&&hike==null&&four==null&&story.Next<35){if(moonLight)moonLight.enabled=false;Shader.SetGlobalVector("_RpgSolar",Vector4.zero);Shader.SetGlobalVector("_RpgLunar",Vector4.zero);return;}
   float t=living.Hour,angle=(t-6)*15f;
   float elevation=Mathf.Sin(angle*Mathf.Deg2Rad);
   float light=Mathf.SmoothStep(0,1,Mathf.InverseLerp(-.16f,.36f,elevation));
   float twilight=Mathf.Clamp01(1-Mathf.Abs(elevation)*4f)*(t>=12?1:.65f);
   Color day=Color.Lerp(new Color(.17f,.23f,.40f),new Color(1,.96f,.86f),light);
   day=Color.Lerp(day,new Color(1,.66f,.38f),twilight*.58f);
   Vector3 solar=new Vector3(Mathf.Cos(angle*Mathf.Deg2Rad),elevation,.22f).normalized;Shader.SetGlobalVector("_RpgSolar",new Vector4(solar.x,solar.y,solar.z,1));Shader.SetGlobalVector("_RpgLunar",new Vector4(-solar.x,-solar.y,-solar.z,1));sun.transform.rotation=Quaternion.LookRotation(-solar);
   sun.intensity=Mathf.Lerp(.02f,1.08f,light);sun.color=day;
   if(!moonLight){moonLight=new GameObject("Луна — суточный цикл").AddComponent<Light>();moonLight.type=LightType.Directional;moonLight.color=new Color(.47f,.62f,1);moonLight.shadows=LightShadows.None;}
   moonLight.enabled=light<.88f;moonLight.intensity=(1-light)*.23f;if(light<.45f){fill.enabled=true;fill.intensity=Mathf.Max(fill.intensity,.17f+(1-light)*.14f);}moonLight.transform.rotation=Quaternion.Euler(Mathf.Max(8,-elevation*70),t*15+80,0);
   Shader.SetGlobalFloat("_Night",1-light);Shader.SetGlobalFloat("_Dusk",twilight);Shader.SetGlobalColor("_Day",day);
   RenderSettings.ambientSkyColor=Color.Lerp(new Color(.075f,.105f,.20f),new Color(.64f,.69f,.77f),light);
   RenderSettings.ambientEquatorColor=Color.Lerp(new Color(.040f,.055f,.095f),new Color(.42f,.47f,.50f),light);
   RenderSettings.ambientGroundColor=Color.Lerp(new Color(.035f,.045f,.08f),new Color(.23f,.22f,.17f),light);
   RenderSettings.fogColor=Color.Lerp(new Color(.045f,.065f,.115f),cam.backgroundColor,light);
   for(int i=0;i<streets.Length;i++)if(streets[i])streets[i].intensity=(1-light)*2.9f;
  }
  bool RpgHUD(){
   if(menu||inAges||Weaving||StoryRiftActive||huraPreview)return false;
   if(rpgFade>0){GUI.color=new Color(0,0,0,rpgFade);GUI.DrawTexture(new Rect(0,0,1280,720),Texture2D.whiteTexture);GUI.color=Color.white;}
   if(rpgModal==4){AtlasQuestJournal();return true;}if(rpgModal==0){if(StoryWalk&&!InJournal){GUI.Label(new Rect(20,671,700,37),JourneyClock()+"   N лагерь   U жители   I вещи",small);RpgSiteHint();}return false;}
   Panel(160,74,960,579);GUI.Label(new Rect(195,92,890,72),rpgModal==1?"Необязательный отдых":rpgModal==2?RpgSiteTitle():"Дорожная сумка",title);
   if(rpgModal==1){
    GUI.Label(new Rect(198,181,864,84),JourneyClock()+"\nПрипасы: "+living.food+"  •  Здоровье: "+health+"  •  Мана: "+Mathf.RoundToInt(spells.Mana),copy);
    if(Btn(200,285,420,"1 · Отдохнуть 1 час"))RpgRest(1,false,false);
    if(Btn(650,285,420,"2 · Отдохнуть 4 часа"))RpgRest(4,false,false);
    if(Btn(200,347,420,"3 · Разбить лагерь на 8 часов"))RpgRest(8,false,false);
    if(Btn(650,347,420,"4 · Дождаться утра"))RpgRest(6,true,false);
    GUI.Label(new Rect(200,426,850,56),"Одна порция припасов на отдых. Ночью можно путешествовать без ограничений.",small);
   }else if(rpgModal==3){
    GUI.Label(new Rect(198,181,870,150),"Дорожная касса: "+living.money.ToString("N0")+" енг\nПровизия "+living.food+" · Травы "+living.herbs+" · Руда "+living.ore+" · Зелья "+living.potions+" · Редкости "+living.artifacts+"\nМеч +"+living.sword+" · Броня +"+living.armor+" · Уроки магии "+living.lessons+" · Охлаждение +"+living.cooling+" · Опыт "+living.xp,copy);
    if(Btn(200,350,500,"Выпить лечебное зелье"))RpgUsePotion();
   }else RpgSiteUI();
   GUI.Label(new Rect(195,565,875,35),rpgNotice,small);
   if(Btn(790,605,280,"Закрыть Esc"))rpgModal=0;
   return true;
  }
 }
}