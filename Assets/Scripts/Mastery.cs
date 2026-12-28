using System;
namespace Eteria {
 // One bit per finished job. Story progress is derived from the current route, never from kill count.
 public sealed class Mastery {
  public static readonly int[] Recharge={6,8,7,10,8,12,15};
  public static readonly string[] Names={"Круг стали","Сжимающий луч","Цепная молния","Пробой","Петля","Зеркальный купол","Рунный вихрь"};
  public static readonly string[] Effects={
   "2 урона и оглушение всем в радиусе 4 м",
   "Ближайшая цель до 13 м действует на 70% медленнее 5 с",
   "До 3 целей по 3 урона в радиусе 14 м • 22 маны",
   "4 урона по линии взгляда • длина 6 м, ширина 2 м",
   "Ловушка под ногами на 8 с • обездвижит врагов в 3 м на 3 с",
   "Отразит первый удар в течение 6 с • 2 урона в ответ • 26 маны","Молнии через 2,2 с • 4 урона всем в 5 м • 40 маны"};
  public readonly float[] left=new float[7];
  public int excluded;
  public float shield,trap;
  public static int Stage(int chapter,int defeated,int charms,int answers){
   if(chapter>=4)return Math.Min(6,chapter-1);
   if(answers>=3)return 3;
   if(charms>0)return 2;
   return defeated>=3?1:0;
  }
  public int Rank(int stage,int finished,bool drill){
   if(drill)return 6;
   int bits=finished&~excluded&511;
   while(bits!=0){stage++;bits&=bits-1;}
   return Math.Min(6,stage);
  }
  public static int Hero(int id)=>id==6?2:id%3;
  public static int Required(int id)=>id==6?4:id+1;
  public static bool Enabled(int id)=>id>=0&&id<7&&id!=1&&id!=4;
  public bool Ready(int id,int actor,int rank)=>Enabled(id)&&Hero(id)==actor&&rank>=Required(id)&&left[id]<=0;
  public bool Use(int id,int actor,int rank,Spells kit){
   if(!Ready(id,actor,rank))return false;
   if(actor==2&&!kit.TechniqueMana(actor,id==2?22:id==6?40:26))return false;
   left[id]=Recharge[id];
   
   if(id==5)shield=6;
   return true;
  }
  public bool Reflect(){if(shield<=0)return false;shield=0;return true;}
  public bool Trigger(float distance){trap=0;return false;}
  public void Tick(float dt){
   if(!(dt>0))return;
   for(int i=0;i<7;i++)left[i]=Math.Max(0,left[i]-dt);
   shield=Math.Max(0,shield-dt);trap=0;
  }
  public static bool Reach(int id,float distance,float front,float lateral,bool clear){
   if(!clear||!Enabled(id))return false;
   switch(id){
    case 0:return distance<=4;
    
    case 2:return distance<=14;
    case 3:return front>0&&front<=6&&Math.Abs(lateral)<=1;
    default:return false;
   }
  }
 }
}
namespace Eteria {
 public sealed class RuneCast {
  public const float Radius=5, Burst=6.61f, Speed=3;
  public bool Active {get;private set;}
  public float Time {get;private set;}
  public void Begin(){Active=true;Time=0;}
  public void Stop(){Active=false;Time=0;}
  public static bool InRange(float distance,bool sight)=>sight&&distance>=0&&distance<=Radius;
  public bool Step(float dt){
   if(!Active||!(dt>0))return false;
   float previous=Time;Time+=Speed*dt;
   bool hit=previous<Burst&&Time>=Burst;
   if(Time>=RuneInk.Duration)Active=false;
   return hit;
  }
 }
}
