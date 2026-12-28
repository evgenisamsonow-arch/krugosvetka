using System;
namespace Eteria {
[Serializable] public class Cue {
 public int line;
 public string action,speaker,text,narration;
 public float duration;
}
[Serializable] public class FourthBook {
 public string title;
 public Cue[] cues;
 public string[] manuscript;
}
public sealed class ChapterFour {
 public enum Command { Continue,Use,Spell,Hit,Jump,Dodge,Walk }
 public readonly FourthBook Book;
 public int Index {get;private set;}
 public float Age {get;private set;}
 public int Sheep {get;private set;}
 public bool Fed {get;private set;}
 public Cue Current=>Book.cues[Index];
 public string Step=>Current.action;
 public int Line=>Current.line;
 public bool Free=>Step=="Bridge"||Step=="Cart"||Step=="Dam"||Step=="Herd"||Step=="Camp"||Step=="Steel"||Step=="Lure"||Step=="Leap"||Step.StartsWith("Cargo");
 public bool Roam=>Step=="Cart"||Step=="Dam"||Step=="Herd"||Step=="Camp"||Step.StartsWith("Cargo");
 public ChapterFour(FourthBook book){Book=book;} public bool RestoreState(int index,int sheep,bool fed,float age){if(index<0||index>=Book.cues.Length||sheep<0||sheep>7)return false;Index=index;Sheep=sheep;Fed=fed;Age=Math.Max(0,age);return true;}
 bool Advance(){
  if(Index+1>=Book.cues.Length)return false;
  Index++;Age=0;
  if(Step=="Gift")Fed=true;
  return true;
 }
 public bool Tick(float seconds){
  Age+=Math.Max(0,seconds);
  return Current.duration>0&&Age>=Current.duration&&Advance();
 }
 public void RetryBreath(){if(Step=="Cover")Age=0;}
 public bool ValidActor(int actor){
  int required=CharacterRole.Performer(Step);
  return required<0||actor==required;
 }
 public bool Use(Command input,bool near=true,int animal=-1,int actor=-1){
  if(Current.duration>0||!near||!ValidActor(actor))return false;
  switch(Step){
   case "Bridge":case "Lure":return input==Command.Walk&&Advance();
   case "Read":return input==Command.Continue&&Advance();
   case "Key":case "Charge":case "Wave":return input==Command.Spell&&Advance();
   case "Steel":return input==Command.Hit&&Advance();
   case "Cover":return input==Command.Dodge&&Advance();
   case "Leap":return input==Command.Jump&&Advance();
   case "Herd":
    if(input!=Command.Use)return false;
    if(animal>=0&&animal<3)Sheep|=1<<animal;
    return animal==-1&&Sheep==7&&Advance();
   case "CargoTakeA":case "CargoTakeB":case "CargoDropA":case "CargoDropB":
   case "Cart":case "Dam":case "Camp":case "Throw":case "Lesson":
    return input==Command.Use&&Advance();
   default:return false;
  }
 }
}
}
