using System.Linq;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Eteria;
using Cmd=Eteria.ChapterFour.Command;
public static class FourChecks {
 static void Check(bool success,string rule){
  if(!success)throw new Exception("Chapter IV: "+rule);
 }
 public static void Run(){
  var book=JsonSerializer.Deserialize<FourthBook>(File.ReadAllText("Assets/Resources/chapter4.json"),new JsonSerializerOptions{IncludeFields=true});
  AuthorText.Equal(string.Join(" ",book.manuscript.Skip(1)),AuthorText.Section("IV","V"),"IV source");
  Check(book.cues.Length==76&&Array.FindAll(book.cues,c=>c.line==43).Length==1,"camp and cargo page count");
  for(int line=1;line<book.manuscript.Length;line++){
   string merged=string.Join(" ",book.cues.Where(c=>c.line==line).Select(c=>c.action=="Read"?c.text:c.narration??""));
   AuthorText.Equal(merged,book.manuscript[line],"IV cue "+line);
  }
  var expected="Bridge Key Cast Cross Cart Haul Dam Repair Herd Gift CargoTakeA CargoTakeB CargoDropA CargoDropB Camp Lesson Ash Land Steel Deflect Cover Roll Lure Throw Brand Charge Gold Leap Thrust Wave Rift Fall Last Watch";
  for(int pass=0;pass<3;pass++){
   var scene=new ChapterFour(book);
   var trace=new List<string>();var said=new HashSet<int>();
   int prev=1;
   while(scene.Step!="End"){
    string a=scene.Step;int k=scene.Index;
    Check(scene.Line>=prev,"order");prev=scene.Line;
    if(a!="Read")trace.Add(a);
    if(scene.Current.duration>0){
     foreach(Cmd c in Enum.GetValues(typeof(Cmd)))Check(!scene.Use(c),"blocked "+a);
     if(a=="Cast")Check(scene.Current.duration==10,"portal duration");
     var seconds=scene.Current.duration;
     Check(!scene.Tick(seconds*.89f),"early "+a);
     Check(scene.Tick(seconds*.12f),"late "+a);
    }else{
     Cmd proper=a switch{
      "Bridge" or "Lure"=>Cmd.Walk,"Cover"=>Cmd.Dodge,"Steel"=>Cmd.Hit,"Leap"=>Cmd.Jump,
      "Read"=>Cmd.Continue,"Charge" or "Wave" or "Key"=>Cmd.Spell,
      "CargoTakeA" or "CargoTakeB" or "CargoDropA" or "CargoDropB" or "Cart" or "Dam" or "Herd" or "Camp" or "Throw" or "Lesson"=>Cmd.Use,
      _=>throw new Exception(a)
     };
     if(a=="Read"){
      Check(!string.IsNullOrWhiteSpace(scene.Current.text)&&scene.Current.text.Length<=420,"page");
      said.Add(scene.Line);
     }
     if(a=="Herd"){
      Check(!scene.Fed&&scene.Sheep==0,"fresh flock");
      for(int j=0;j<3;j++){
       Check(!scene.Use(Cmd.Use),"early reward");
       Check(!scene.Use(Cmd.Use,true,(j+pass)%3),"collect");
       Check(!scene.Use(Cmd.Use,true,(j+pass)%3),"no double count");
      }
     }
     Check(!scene.Use(proper,false),"out of range");
     Check(!scene.Tick(1234),"no timeout "+a);
     if(a=="Cover"){scene.RetryBreath();Check(scene.Age==0,"breath reset");}
     foreach(Cmd c in Enum.GetValues(typeof(Cmd)))if(c!=proper)Check(!scene.Use(c),"wrong control");
     int actor=CharacterRole.Performer(a);
     if(actor>=0)for(int k2=0;k2<3;k2++)if(k2!=actor)Check(!scene.Use(proper,actor:k2),"wrong role "+a);
     Check(scene.Use(proper,actor:actor),a);
    }
    Check(scene.Index==k+1,"exactly one beat");
   }
   Check(scene.Fed&&!scene.Use(Cmd.Continue)&&!scene.Tick(100),"watch");
   Check(string.Join(" ",trace)==expected,"sequence");
   foreach(int i in new[]{4,5,12,13,14,16,21,22,24,27,31,35,37,38,40,42,43,45,47,48})Check(said.Contains(i),"missing line "+i);
  }
  Console.WriteLine("PASS: IV, 3 complete routes, "+book.cues.Length+" cues, 48 manuscript lines, wrong keys, portal, herd, breath retry, gold blade, watch");
 }
}
