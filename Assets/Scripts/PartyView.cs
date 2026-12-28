using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 static readonly string[] TrainingHint={
  "V    Соберите шар маны в ладонях",
  "R    Направьте волну света на дальний кристалл",
  "T    Передайте свет мечу Реймана",
  "ЛКМ    Сделайте пробный взмах мечом",
  "Ctrl    Поставьте блок клинком",
  "F    Подберите камень для отвлечения",
  "F    Бросьте камень за учебный круг"
 };
 Spells savedKit;
 void BeginLesson(){savedKit=spells;spells=new Spells();}
 void EndLesson(){if(savedKit!=null)spells=savedKit;savedKit=null;}
 void ArmGuard(){
  bool can=FreeControl&&Role.can_use_sword&&dash<=0;
  spells.Guard(leader,can&&Key(KeyCode.LeftControl),can&&Held(KeyCode.LeftControl));
 }
 string PrimaryText=>Role.can_use_sword?"ЛКМ   серия    X   тяжёлый    Ctrl   блок    Q   рывок    СКМ   цель":
   Role.can_cast_magic?"R / ЛКМ   волна света    V   шар маны    T   заряд меча    Q   уход":
   (spells.Carrying?"F   бросить камень":"F   поднять камень")+"    E   уменьшитель у цели    Q   уклонение";
 string MeterText{
  get{
   if(Role.can_cast_magic)return "Мана   "+Mathf.FloorToInt(spells.Mana)+" / 100"+(spells.Light>0?"      Свет   "+Mathf.CeilToInt(spells.Light)+" с":"");
   if(Role.can_use_sword)return (feedback>0?result:spells.Guarding?(spells.Parry>0?"Парирование":"Блок"):
     blade.Move==Swordplay.Cut.Breaker?"Тяжёлый удар":blade.Slipping?"ЛКМ   Удар с ухода":"Серия   "+spells.Combo+" / 3")+
     (pinned.Live?"    Цель закреплена":"")+
     (spells.Gold>0?"    Заряд Адриана   "+Mathf.CeilToInt(spells.Gold)+" с":"");
   return (spells.Hot?"Перегрев":"Нагрев")+"   "+Mathf.CeilToInt(spells.Heat)+" %    Предел   1 500 кг";
  }
 }
 void RoleHud(float y){
  Panel(28,y,780,73);
  GUI.Label(new Rect(48,y+3,742,31),names[leader]+"    /    "+MeterText,small);
  GUI.Label(new Rect(48,y+35,743,31),PrimaryText,quiet??small);
  float value=Role.can_use_sword?spells.Combo/3f:Role.can_cast_magic?spells.Mana/100:spells.Heat/100;
  Block(32,y+70,776*value,3,Role.can_cast_magic?Tide:spells.Hot&&leader==1?new Color(1,.32f,.19f):Ochre);
 }
 void SpellHud(){RoleHud(632);}
 void RoleMessages(){
  if(menu||paused||surveying||overview||journal||epochMap||movie>0||warp>0)return;
  if(Time.unscaledTime<denialUntil){
   Panel(253,173,774,49);
   GUI.Label(new Rect(271,174,735,45),denial,small);
  }
  if(!inAges&&!InJournal&&((hike!=null&&!hike.Walking&&cue!="Read"&&CharacterRole.Performer(cue)>0)||
    (four!=null&&CharacterRole.Performer(act)==2))){
   Panel(29,25,579,49);GUI.Label(new Rect(47,27,552,43),names[leader]+"    /    "+MeterText,small);
  }
 }
 void RoleEffects(bool walking){
  // The imported pieces remain on their original bones, never enabled as equipment.
  for(int i=1;i<=2;i++)party[i].armR.Find("gear").gameObject.SetActive(false);
  bool active=FreeControl&&(walking||inAges||hike!=null);
  lensGrip.gameObject.SetActive(active&&leader==1||Tuning&&leader==1||deviceStamp&&Time.unscaledTime-spellStamp<1.35f);
  bool inFlight=stoneAge<.72f;
  pebble.gameObject.SetActive(active&&(inFlight||leader==1&&spells.Carrying));
  if(pebble.gameObject.activeSelf){
   float u=Mathf.Clamp01(stoneAge/.72f);
   party[1].armR.localRotation=Quaternion.Euler(inFlight?-141+124*u:-52,0,7);
   pebble.position=inFlight?Vector3.Lerp(stoneStart,stoneEnd,u)+Vector3.up*(6.4f*u*(1-u)):Vector3.Lerp(pickupAt,party[1].armR.TransformPoint(V(0,-.638f,.01f)),Ramp(pickupAge,.04f,.34f));
   pebble.rotation=Quaternion.Euler(u*514,20,18);
  }
  handLight.enabled=false;
  if(!active){trailCount=0;return;}
  var hero=party[leader];
  if(Role.can_use_sword)BladePose(hero);
  if(blockAge<.5f)ink.Strike(Num(parryPoint),blockAge*2);
  var mage=party[2];
  if(spells.Light>0||waveAge<.68f||chargeAge<1.17f){
   mage.armL.localRotation=Quaternion.Euler(-88,0,-13);
   mage.armR.localRotation=Quaternion.Euler(-88,0,13);
  }
  var hands=Hands(mage);
  if(spells.Light>0){
   ink.Globe(Num(hands),Time.time,Mathf.Min(1,spells.Light));
   handLight.enabled=!direct;handLight.transform.position=hands;handLight.intensity=subdued?1.49f:2.72f;
  }
  if(waveAge<.74f)ink.LightWave(Num(waveFrom),Num(waveEnd),waveAge);
  if(spells.Gold>0){
   var b=party[0].armR.Find("gear");
   if(b.gameObject.activeInHierarchy)
    ink.Sword(Num(hands),Num(b.TransformPoint(V(0,0,.14f))),Num(b.TransformPoint(V(0,0,1.2f))),
     Num(b.position),chargeAge,Mathf.Min(1,spells.Gold),chargeAge<1.27f,false);
  }
 }
}
}
