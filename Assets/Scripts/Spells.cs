using System;
namespace Eteria {
public enum Skill { Sword, Block, Dash, Evade, Orb, Wave, Infuse, Pickup, Toss, Resize, Repeat }
public sealed class CharacterRole {
 public readonly string character_name,party_role;
 public readonly bool is_playable=true,can_use_sword,can_cast_magic,has_combat_skills;
 readonly bool technician;
 CharacterRole(string name,string role,bool sword,bool magic){
  character_name=name;party_role=role;can_use_sword=sword;can_cast_magic=magic;
  has_combat_skills=sword||magic;technician=name=="Hura";
 }
 public const int Reyman=0,Hura=1,Adrian=2;
 static readonly CharacterRole[] roster={
  new CharacterRole("Reyman","leader",true,false),
  new CharacterRole("Hura","middle",false,false),
  new CharacterRole("Adrian","rear",false,true)
 };
 public static CharacterRole At(int id)=>roster[id];
 public static bool Allows(int id,Skill skill){
  if(id<0||id>=roster.Length)return false;
  var who=roster[id];
  switch(skill){
   case Skill.Sword:case Skill.Block:case Skill.Dash:return who.can_use_sword;
   case Skill.Orb:case Skill.Wave:case Skill.Infuse:return who.can_cast_magic;
   case Skill.Resize:case Skill.Pickup:case Skill.Toss:case Skill.Repeat:return who.technician;
   case Skill.Evade:return true;
   default:return false;
  }
 }
 public static int Performer(string action){
  switch(action){
   case "Key":case "Charge":case "Wave":case "Mana":case "Lantern":case "Light":
   case "Inspect":case "GuideLight":case "Hatch":case "mana":case "spurMana":return Adrian;
   case "CargoTakeA":case "CargoTakeB":case "CargoDropA":case "CargoDropB":
   case "Throw":case "Lesson":case "Bars":case "Gems":case "Seals":case "Stow":case "Expand":
   case "Reduce":case "Bundle":case "Unwrap":case "Refit":case "Boulder":case "Toss":case "shrink":case "unfold":return Hura;
   case "Steel":case "Leap":case "Lure":case "Cover":return Reyman;
   default:return -1;
  }
 }
 public static int Mass(string step){
  switch(step){
   case "Bars":return 86;case "Gems":return 34;case "Seals":return 46;
   case "Stow":case "Expand":return 28;
   case "Reduce":case "Refit":return 225;
   case "Boulder":return 1500;
   default:return 0;
  }
 }
}
// Shared resources survive changes of control, dialogue and cinematics.
public sealed class Spells {
 public const int MassLimit=1500; public int RunePractice,DeviceCooling;
 public const float MinimumRange=3.25f,MaxRange=16;
 public float Mana{get;private set;}=100;
 public float Heat{get;private set;}
 public bool Hot{get;private set;}
 public float Light{get;private set;}
 public float Gold{get;private set;}
 public float Delay{get;private set;}
 public readonly Swordplay Blade=new Swordplay();
 public float Recovery=>Blade.Recovery;
 public int Combo=>Blade.Combo;
 public bool Carrying{get;private set;}
 public bool Guarding{get;private set;}
 public float Parry{get;private set;}
 public float GuardWait{get;private set;}
 public string Failure{get;private set;}="";
 float regenWait;
 public static int Cost(Skill kind,bool heavy=false){
  switch(kind){
   case Skill.Orb:return 16;
   case Skill.Wave:return heavy?45:22;
   case Skill.Infuse:return heavy?40:26;
   default:return 0;
  }
 }
 public static bool InBeam(float range,float facing,bool clear)=>clear&&range>=MinimumRange&&range<=MaxRange&&facing>=.82f;
 public static bool InReach(float range,bool clear)=>clear&&range>=0&&range<=3.05f;
 bool Fail(string message){Failure=message;return false;}
 public bool Cast(int actor,Skill kind,bool heavy=false){
  int cost=Cost(kind,heavy);
  if(cost==0||!CharacterRole.Allows(actor,kind))return Fail("Ману направляет только Адриан");
  if(Delay>0)return Fail("Дайте Адриану закончить жест");
  if(Mana<cost)return Fail("Нужно "+cost+" маны. Дождитесь восстановления");
  Mana-=cost;regenWait=1.3f;Delay=.74f;
  if(kind==Skill.Orb)Light=18;
  if(kind==Skill.Infuse)Gold=12;
  Failure="";return true;
 }
 public bool Resize(int actor,int kg,bool charged=false){
  if(!CharacterRole.Allows(actor,Skill.Resize))return Fail("Уменьшитель у Хуры");
  if(kg<=0||kg>MassLimit)return Fail("Превышен предел массы в 1 500 кг");
  if(Hot)return Fail("Перегрев. Дождитесь охлаждения линзы до 35 %");
  Heat=Math.Min(100,Heat+(charged?100:18+82*kg/(float)MassLimit));
  Hot=Heat>=99.99f;Failure="";return true;
 }
 public bool LooseItem(int actor,Skill kind){
  if(!CharacterRole.Allows(actor,kind))return false;
  if(kind==Skill.Pickup&&!Carrying){Carrying=true;return true;}
  if(kind==Skill.Toss&&Carrying){Carrying=false;return true;}
  return false;
 }
 public bool TechniqueMana(int actor,int amount){
  if(actor!=CharacterRole.Adrian||Delay>0||Mana<amount||(amount!=22&&amount!=26&&amount!=40))return false;
  Mana-=amount;regenWait=1.3f;Delay=.74f;return true;
 }
 public void Switch(){
  Guarding=false;Parry=0;Blade.Clear();
 }
 public void Guard(int actor,bool down,bool held){
  Guarding=CharacterRole.Allows(actor,Skill.Block)&&held&&Recovery<=0;
  if(!Guarding){Parry=0;return;}
  Blade.DropQueue();
  if(down&&GuardWait<=0){Parry=.26f;GuardWait=1.1f;}
 }
 public bool Riposte(int actor,float distance,bool melee){
  if(!CharacterRole.Allows(actor,Skill.Block)||!Guarding||Parry<=0||!melee||!InReach(distance,true))return false;
  Guarding=false;Parry=0;Blade.Counter();return true;
 }
 public int Slash(int actor,bool held=true){
  if(!Blade.Begin(actor,held,Guarding))return 0;
  return Blade.Power+(Gold>0?1:0);
 }
 public void EndInfusion(){Gold=0;}
 public void RestoreExpedition(float mana,float heat,float gold,bool? hot=null){Mana=Math.Max(0,Math.Min(100,mana));Heat=Math.Max(0,Math.Min(100,heat));Hot=hot??(Heat>=99.99f);Gold=Math.Max(0,Math.Min(12,gold));}
 public void Tick(float dt,bool holdCharge=false){
  if(!(dt>0))return;
  Mana=Math.Min(100,Mana+Math.Max(0,dt-regenWait)*(8+RunePractice*.45f));
  regenWait=Math.Max(0,regenWait-dt);Delay=Math.Max(0,Delay-dt);
  if(!holdCharge)Gold=Math.Max(0,Gold-dt);Light=Math.Max(0,Light-dt);
  Heat=Math.Max(0,Heat-dt*(9+DeviceCooling*1.4f));if(Heat<=35)Hot=false;
  Parry=Math.Max(0,Parry-dt);GuardWait=Math.Max(0,GuardWait-dt);
  Blade.Tick(dt);
 }
}
}
