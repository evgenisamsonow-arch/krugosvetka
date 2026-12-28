using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Eteria;
static class ElevenChecks {
 static void C(bool pass,string message){if(!pass)throw new Exception("XI: "+message);}
 public static void Run(){
  var b=JsonSerializer.Deserialize<ElevenBook>(File.ReadAllText("Assets/Resources/chapter11.json"),new JsonSerializerOptions{IncludeFields=true});
  AuthorText.Equal(string.Join(" ",b.manuscript),AuthorText.Section("XI",null),"XI–XX and epilogue exact manuscript");
  C(b.steps.All(q=>q.chapter>=11&&q.chapter<=21&&q.stableId!=null),"chapter metadata");
  C(b.steps.Count(q=>q.legacyIndex>=0)==277,"legacy identity");
  foreach(var q in b.steps.Where(x=>x.authorLine<380))
   C(!q.DisplayTitle.Contains("Теллури")&&!q.label.Contains("Теллури"),"unrevealed world "+q.stableId);
  C(b.steps.Any(x=>x.authorLine==380&&x.kind=="Read"&&x.label.Contains("Теллури")),"Adrian names the world");
  C(b.steps.Where(x=>x.kind=="Rest"&&x.chapter==21).Select(x=>x.day).SequenceEqual(new[]{20,21,22}),"three return nights");
  C(b.steps.Single(x=>x.tag=="returnBridge").day==23&&b.steps.Single(x=>x.tag=="openHome").day==24,"last walk and arrival");
  for(int n=247;n<=401;n++){
   var line=b.manuscript[n-247];
   if(line.StartsWith("Глава ")||line.StartsWith("Эпилог ")){C(b.steps.Any(x=>x.chapterTitle==line),"title "+n);continue;}
   AuthorText.Equal(string.Join(" ",b.steps.Where(x=>x.kind=="Read"&&x.authorLine==n).Select(x=>x.label)),line,"playable line "+n);
  }
  var j=new ElevenJourney(b);int fights=0,spawns=0,acts=0,read=0,lastDay=6,rescues=0;
  while(!j.Final){
   var q=j.Current;int before=j.Index;C(q.day>=lastDay&&q.day<=24,"day");lastDay=q.day;
   C(!j.Press(q.role,false,true)&&!j.Press(q.role,true,false),"range/completion");
   if(q.role>=0) C(!j.Press((q.role+1)%3,true,true),"role");
   if(q.kind=="Read")read++;else acts++;
   if(q.kind=="Spawn"){j.Spawn(q.arg);spawns++;}
   if(q.kind=="Fight"){
    C(!j.Press(q.role,true,true),"combat cannot skip");
    for(int i=0;i<q.arg;i++)if(j.CanDamage(i,q.role)){
     C(!j.CanDamage(i,(q.role+1)%3),"role damage");j.Down(i);fights++;
    }
   }
   if(q.kind=="Rescue"){
    for(int k=0;k<q.arg;k++){C(!j.Press(q.role,true,true),"no rescue skip");C(j.SavePerson(),"rescue");rescues++;}
   }
   var saved=new ElevenJourney(b);C(saved.Restore(j.Index,j.Encounter,j.Defeated,j.Rescued)&&saved.Current==q&&saved.Rescued==j.Rescued,"save");
   C(j.Press(q.role<0?0:q.role,true,true)&&j.Index==before+1,"one step "+q.tag);
  }
  C(spawns==4&&fights==16&&rescues==12&&j.Current.day==24,"all battles / rescued / ending");
  foreach(string tag in new[]{"tagorPeace","coilShrink","coilInstall","pumpOn","goldGift","insulators","bridgeCross","marauderPeace","relayOn","blueprint","stoneShrink","bridgeDry","evacuation","leaveMap","pylons","coreFit","linkWorlds","openHome","foundCross"})C(j.Passed(tag),"state "+tag);
  C(!float.IsNaN(ElevenLand.Ground(1,12,0,false,false))&&!float.IsNaN(ElevenLand.Ground(1,0,0,false,false)),"salt hazards");
  C(ElevenLand.Ground(3,9,0,false,false)<-10&&ElevenLand.Ground(3,0,0,false,false)==0,"safe middle bridge");
  C(ElevenLand.Ground(4,0,14,false,false)<0&&ElevenLand.Ground(4,0,14,true,true)>0,"repaired bridge");
  C(!j.Restore(-1,0,0,0)&&!j.Restore(b.steps.Length,0,0,0),"invalid saves");
  Console.WriteLine($"PASS XI: {b.steps.Length} states, {read} exact pages, {acts} actions; {fights} combatants, {rescues} survivors, restored contour, day {j.Current.day}, complete round-trip");
 }
}
