namespace Eteria {
public sealed class Lessons {
 public enum Stage { Idle, Orb, Wave, Charge, Strike, Block, Pickup, Throw, Done }
 public Stage Step{get;private set;}
 public bool Active=>Step!=Stage.Idle;
 public bool Passed{get;private set;}
 public int Actor=>Step<=Stage.Charge?2:Step<=Stage.Block?0:1;
 public Skill Required=>Step==Stage.Orb?Skill.Orb:Step==Stage.Wave?Skill.Wave:Step==Stage.Charge?Skill.Infuse:
   Step==Stage.Strike?Skill.Sword:Step==Stage.Block?Skill.Block:Step==Stage.Pickup?Skill.Pickup:Skill.Toss;
 public void Start(){Step=Stage.Orb;}
 public bool Apply(int actor,Skill skill){
  if(!Active||Step==Stage.Done||Actor!=actor||skill!=Required||!CharacterRole.Allows(actor,skill))return false;
  Step++;if(Step==Stage.Done)Passed=true;
  return true;
 }
 public void Leave(){Step=Stage.Idle;}
}
}
