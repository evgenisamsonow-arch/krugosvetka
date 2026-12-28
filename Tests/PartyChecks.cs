using Eteria;
using System;
using System.Numerics;
static class PartyChecks {
 static void Check(bool ok,string why){if(!ok)throw new Exception(why);}
 public static void Run(){
  var allowed=new[]{"Sword Block Dash Evade","Evade Pickup Toss Resize Repeat","Evade Orb Wave Infuse"};
  string[] ids={"Reyman","Hura","Adrian"},roles={"leader","middle","rear"};
  for(int i=0;i<3;i++){
   var c=CharacterRole.At(i);
   Check(c.character_name==ids[i]&&c.party_role==roles[i]&&c.is_playable,"identity");
   Check(c.can_cast_magic==(i==2)&&c.can_use_sword==(i==0)&&c.has_combat_skills==(i!=1),"flags");
   foreach(Skill action in Enum.GetValues<Skill>()){
    bool ok=Array.IndexOf(allowed[i].Split(' '),action.ToString())>=0;
    Check(CharacterRole.Allows(i,action)==ok,"skills "+i+action);
    var a=new Spells();
    Check(a.Cast(i,action)==(i==2&&Spells.Cost(action)>0),"spell leak");
   }
   var tool=new Spells();
   Check(tool.Resize(i,10)==(i==1),"device leak");
   Check(tool.LooseItem(i,Skill.Pickup)==(i==1),"pickup leak");
   Check(tool.LooseItem(i,Skill.Toss)==(i==1),"toss leak");
   Check(!tool.LooseItem(i,Skill.Toss),"infinite throw");
   tool.Guard(i,true,true);
   Check(tool.Guarding==(i==0),"guard leak");
   Check(!tool.Riposte(i,14,false)&&!tool.Riposte(i,4,true)&&tool.Riposte(i,2,true)==(i==0),"riposte leak");
   tool.Switch();Check(!tool.Guarding&&tool.Parry==0,"stuck guard");
   Check((tool.Slash(i)>0)==(i==0),"hidden melee");
  }
  Check(!CharacterRole.Allows(99,Skill.Wave)&&!CharacterRole.Allows(2,(Skill)99),"unknown");
  var m=new Spells();
  Check(m.Slash(0)==1&&m.Slash(0)==0,"sword cooldown");
  m.Tick(.4f);Check(m.Slash(0)==1,"combo 2");m.Tick(.4f);Check(m.Slash(0)==2,"combo 3");
  m.Tick(1.4f);Check(m.Combo==0&&m.Slash(0)==1,"combo expired");m.Tick(1);
  Check(!m.Cast(0,Skill.Infuse)&&m.Cast(2,Skill.Infuse)&&m.Mana==74,"charge origin");
  m.Switch();Check(m.Slash(0)==2&&m.Slash(1)==0,"empowered sword");m.Tick(12.1f);
  Check(m.Gold==0&&m.Slash(0)==1,"temporary");
  var encounter=new Spells();
  Check(encounter.Cast(2,Skill.Infuse,true)&&encounter.Mana==60,"dragon cost");
  encounter.Switch();encounter.Tick(30,true);
  Check(encounter.Gold==12&&encounter.Slash(0)==2,"story wait");
  encounter.EndInfusion();Check(encounter.Gold==0,"story charge consumed");
  Check(!Spells.InBeam(2,1,true)&&!Spells.InBeam(5,-1,true)&&!Spells.InBeam(10,1,false)&&Spells.InBeam(7,.95f,true),"beam");
  Check(new Hunt("Spider").Armoured&&!new Hunt("Bat").Armoured,"armour");
  Check(m.Cast(2,Skill.Wave)&&m.Mana==78&&!m.Cast(2,Skill.Wave),"mana");
  m.Tick(1);Check(m.Cast(2,Skill.Wave,true)&&m.Mana==33,"heavy mana cost");
  m.Tick(1);Check(!m.Cast(2,Skill.Wave,true)&&m.Mana==33,"underflow");
  m.Tick(2);Check(m.Mana>33&&m.Mana<54,"gradual regen");m.Tick(15);
  Check(m.Mana==100&&m.Cast(2,Skill.Orb)&&m.Light>0,"orb");m.Tick(19);Check(m.Light==0,"light timeout");
  Check(!m.Resize(1,1501)&&!m.Resize(1,-10)&&m.Heat==0,"mass");
  Check(m.Resize(1,1500)&&m.Hot,"heavy load");
  m.Switch();m.Tick(5);Check(!m.Resize(1,1),"overheated");m.Tick(3);
  Check(m.Resize(1,225,true)&&m.Hot,"core");m.Tick(12);Check(!m.Hot&&m.Heat==0,"cooling");
  var school=new Lessons();school.Start();
  foreach(var s in new[]{Skill.Orb,Skill.Wave,Skill.Infuse,Skill.Sword,Skill.Block,Skill.Pickup,Skill.Toss}){
   int actor=school.Actor;
   for(int i=0;i<3;i++)if(i!=actor)Check(!school.Apply(i,s),"training role");
   Check(!school.Apply(actor,Skill.Repeat)&&school.Apply(actor,s),"training order");
  }
  Check(school.Passed,"training");school.Leave();Check(!school.Active,"exit");
  var ink=new RuneInk();
  for(int j=0;j<90;j++){
   ink.Begin(new Vector3(0,2,-5),Vector3.UnitX,Vector3.UnitY,false);
   ink.LightWave(Vector3.UnitY,new Vector3(0,1,9),j/120f);
   Check(!ink.Clipped,"wave vertices");
   for(int i=0;i<ink.Count;i++)Check(float.IsFinite(ink.Vertices[i].Position.Length()),"wave geometry");
  }
  Console.WriteLine("PASS: 3 identities, 30 permissions, no hidden melee or spells, combo, block, parry, distance, armour, regen, infusion, mass, overheat, cooldown, 7 lessons and 90 wave frames.");
 }
}
