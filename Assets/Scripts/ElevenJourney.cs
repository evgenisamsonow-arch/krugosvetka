using System;
using System.Linq;
namespace Eteria {
 [Serializable] public sealed class ElevenBeat {
  public string kind,label,tag,chapterTitle,stableId;
  public int role,zone,day,line,arg,chapter,authorLine,legacyIndex=-1;
  public float x,z;
  public string DisplayTitle=>chapter==20&&authorLine<380?"Глава XX":chapterTitle??("Глава "+chapter);
 }
 [Serializable] public sealed class ElevenBook {public string title;public string[] manuscript;public ElevenBeat[] steps;}
 public sealed class ElevenJourney {
  public readonly ElevenBook Book;
  public int Index{get;private set;}
  public int Encounter{get;private set;}
  public int Defeated{get;private set;}
  public int Rescued{get;private set;}
  public ElevenBeat Current=>Book.steps[Index];
    public const string RevealText="Теллури. Контур восстановлен на первую ступень";
  public int RevealIndex=>Array.FindIndex(Book.steps,b=>b.chapter==20&&b.authorLine==380&&b.stableId=="r:372:0"&&b.kind=="Read"&&b.label.Contains(RevealText));
  public int CityArrivalIndex=>Array.FindIndex(Book.steps,b=>b.tag=="returnSquare"&&b.chapter==21&&b.zone==6)+1;
  public bool IsHuraReveal=>RevealIndex>=0&&Index==RevealIndex;
  public bool LinkWorldsForReturn(){
   int link=Array.FindIndex(Book.steps,b=>b.tag=="linkWorlds"&&b.chapter==20);
   if(RevealIndex<0||link<=RevealIndex||Index!=RevealIndex+1)return false;
   Index=link+1;return true;
  }
  public bool CompleteHuraReturn(){
   int to=CityArrivalIndex;
   if(RevealIndex<0||to<=RevealIndex||Index<=RevealIndex||Index>=to||!Passed("linkWorlds")||Book.steps[to].chapter!=21||Book.steps[to].zone!=6||Book.steps[to].kind!="Read")return false;
   Index=to;return true;
  }
  public static string PlayNarrative(string raw){
   if(string.IsNullOrWhiteSpace(raw))return raw;
   var sentences=System.Text.RegularExpressions.Regex.Split(raw,@"(?<=[.!?…])\s+");
   return string.Join(" ",sentences.Where(s=>!System.Text.RegularExpressions.Regex.IsMatch(s,@"\b(ночев\w*|ночлег\w*|спальник\w*|уснул\w*|улегл\w*|легли спать|пора спать|перед сном|провалива\w* в сон)\b",System.Text.RegularExpressions.RegexOptions.IgnoreCase))).Trim();
  }
  public int SkipOptionalRests(){
   int count=0;
   while(!Final){
    if(Current.kind=="Rest"){Index++;count++;continue;}
    if(Current.kind=="Warm"&&Current.tag=="saltFire"||Current.kind=="Read"&&Current.chapter>=11&&string.IsNullOrWhiteSpace(PlayNarrative(Current.label))){Index++;continue;}
    break;
   }
   return count;
  }
  public bool Final=>Current.kind=="Final";
  public bool Combat=>Current.kind=="Fight";
  public int DefeatedCount{get {int n=Defeated,c=0;while(n!=0){n&=n-1;c++;}return c;}}
  public ElevenJourney(ElevenBook book){Book=book;if(book==null||book.steps==null||book.steps.Length==0)throw new ArgumentException("XI book");}
  public bool Restore(int index,int encounter,int defeated,int rescued){
   if(index<0||index>=Book.steps.Length||encounter<0||encounter>4||defeated<0||defeated>63||rescued<0||rescued>12)return false;
   Index=index;Encounter=encounter;Defeated=defeated;Rescued=rescued;return true;
  }
  public bool Passed(string tag){for(int i=0;i<Index;i++)if(Book.steps[i].tag==tag)return true;return false;}
  public bool Allowed(int actor)=>Current.role<0||Current.role==actor;
  public void Spawn(int group){Encounter=group;Defeated=0;}
  public bool CanDamage(int id,int actor)=>Combat&&Allowed(actor)&&id>=0&&id<Current.arg&&(Defeated&(1<<id))==0;
  public void Down(int id){if(id>=0&&id<6)Defeated|=1<<id;}
  public bool SavePerson(){if(Current.kind!="Rescue"||Rescued>=Current.arg)return false;Rescued++;return true;}
  public bool Press(int actor,bool near,bool complete){
   if(Final||!Allowed(actor)||!near||!complete)return false;
   if(Combat&&DefeatedCount<Current.arg)return false;
   if(Current.kind=="Rescue"&&Rescued<Current.arg)return false;
   Index++;return true;
  }
 }
}
