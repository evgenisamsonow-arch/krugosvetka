using System.Linq;
using System.Text.Json;
using Eteria;
using System;
using System.IO;
using System.Collections.Generic;
if(args.Length>0&&args[0]=="--ink"){InkTests.Stream(args);return;}
MasteryChecks.Run();
HuntChecks.Run();
ThreadChecks.Run();
InkTests.Run();
TrailChecks.Run();
var text=File.ReadAllText("Assets/Resources/story.json");
Book book=JsonSerializer.Deserialize<Book>(text,new JsonSerializerOptions{IncludeFields=true});
var forestPage=Array.FindAll(book.pages,p=>p.line==61);
if(book.pages.Length!=115||forestPage.Length!=1||book.pages[73]!=forestPage[0]||forestPage[0].speaker!="Рейман"||!forestPage[0].text.Contains("Третий день из девяноста идет"))
 throw new Exception("Chapter III: exact new line and legacy index");
AuthorText.Equal(string.Join(" ",Array.FindAll(book.pages,p=>p.line>=5).Select(p=>p.text)),AuthorText.Section("I","IV"),"I–III exact transcript");
Console.WriteLine("PASS: I–III exact author text, 115 pages, original prologue and gate indexes");
var story=new Story(book);
if(story.Buy())throw new Exception("remote purchase");
var gates=new List<int>();
int[] correct={1,0,2};
while(!story.Complete){
 if(!story.Reading){gates.Add(story.Next);story.Trigger();}
 int line=story.Next;
 if(line==49){
  int page=story.Index;
  story.Advance();
  if(!story.Shop||story.Money!=40000000||story.Charms!=0||page!=story.Index)throw new Exception("unconfirmed");
  story.LeaveShop();
  if(story.Reading||story.Buy())throw new Exception("defer");
  story.Trigger();
  if(!story.Buy()||story.Buy()||story.Next!=50||story.Charms!=3||story.Money!=38500000)throw new Exception("transaction");
  continue;
 }
 if(story.Fracture){
  for(int i=3;i>0;i--){
   story.Advance();
   if(!story.Fracture||story.Charms!=i)throw new Exception("skip");
   story.Shatter();
  }
  story.Shatter();
  if(story.Charms!=0)throw new Exception("break count");
 }
 if(line==51&&(story.Money!=38500000||story.Charms!=3))throw new Exception("seller");
 if(line==64&&story.Charms!=0)throw new Exception("shards");
 if(story.Current.correct>=0){
  int a=correct[story.Correct];int before=story.Index;
  story.Advance((a+1)%3);
  if(!story.Wrong||story.Index!=before)throw new Exception("wrong answer");
  story.Advance(a);
  if(story.Index!=before+1)throw new Exception("correct answer");
 }else story.Advance();
}
if(story.Correct!=3||string.Join(",",gates)!="12,18,35,361,40,55,57,63,88,89,90"||story.Money!=38500000)throw new Exception("sequence");
Console.WriteLine($"PASS: {story.Index} pages, {gates.Count} gates, {story.Correct} questions, {story.Money} ENG");
PartyChecks.Run();
BladeChecks.Run(book);
float last=0;
foreach(int hero in new[]{0,2,1}){
 float at=ShardFlight.SplitAt[hero];
 if(at<=last)throw new Exception("order");
 last=at;
 for(int j=0;j<2;j++){
  float h=1.224f,hit=ShardFlight.Impact(h,j);
  if(ShardFlight.Height(0,h,j)!=h||ShardFlight.Height(hit,h,j)>.001f||
     ShardFlight.Height(hit+.09f,h,j)<=0||ShardFlight.Height(.92f,h,j)!=0||
     at+.92f>=ShardFlight.Duration)throw new Exception("flight");
 }
}
Console.WriteLine("PASS: six shards, launch, impact, bounce and rest");
FourChecks.Run();

ElevenChecks.Run();
