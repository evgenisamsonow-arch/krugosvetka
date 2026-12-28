using System;
namespace Eteria {
// Combat timings are in seconds. The aim freezes at the start of a warning.
public sealed class Hunt {
 public enum Mode { Roam, Pursue, Warn, Rush, Recover, Home, Down, Stagger }
 public readonly string model,title;
 public readonly int maximum,power;
 public readonly float pace,reach,warning,rush,eye;
 public Mode state {get;private set;}
 public int life {get;private set;}
 public float age {get;private set;}
 public float flash {get;private set;}
 public bool Ranged=>model=="Ghost_Skull"||model=="XI_Drone"||model=="XI_Shooter";
 public bool Armoured=>model=="Spider"||model=="XI_Crawler";
 public bool Alive=>life>0;
 public bool Engaged=>Alive&&state!=Mode.Roam&&state!=Mode.Home;
 public bool Locked=>state==Mode.Warn||state==Mode.Rush;
 public Hunt(string name){
  model=name;
  switch(name){
   case "XI_Raider":title="Мародёр";maximum=5;power=13;pace=2.9f;reach=2.7f;warning=.88f;rush=1.6f;eye=1.12f;break;
   case "XI_Shooter":title="Стрелок лагеря";maximum=4;power=12;pace=2.5f;reach=9;warning=1.05f;rush=0;eye=1.2f;break;
   case "XI_Drone":title="Чистильщик";maximum=3;power=11;pace=3.5f;reach=8.3f;warning=.88f;rush=0;eye=.2f;break;
   case "XI_Crawler":title="Панцирный ползун";maximum=5;power=13;pace=3.7f;reach=3.4f;warning=.72f;rush=2.3f;eye=.5f;break;
   case "Spider":title="Панцирник";maximum=5;power=18;pace=3.4f;reach=3.8f;warning=.72f;rush=2.63f;eye=.6f;break;
   case "Bat":title="Ночница";maximum=3;power=12;pace=4.7f;reach=5;warning=.59f;rush=3.99f;eye=1.2f;break;
   case "Rat":title="Щелкун";maximum=3;power=9;pace=4.15f;reach=2.65f;warning=.47f;rush=1.87f;eye=.41f;break;
   case "Zombie_Arm":title="Заражённый";maximum=6;power=22;pace=2.8f;reach=2.67f;warning=.88f;rush=1.76f;eye=1.14f;break;
   case "Ghost_Skull":title="Пепельная тень";maximum=4;power=16;pace=4.15f;reach=10.6f;warning=.91f;rush=0;eye=1.17f;break;
   default:throw new ArgumentException(name);
  }
  life=maximum;
 }
 public void Reset(){life=maximum;flash=0;Set(Mode.Roam);}
 void Set(Mode mode){state=mode;age=0;}
 public bool Damage(int n){
  if(!Alive||n<=0)return false;
  life=Math.Max(0,life-n);flash=.19f;
  if(!Alive)Set(Mode.Down);
  else if(state==Mode.Roam||state==Mode.Home)Set(Mode.Pursue);
  return !Alive;
 }
 public void Stagger(){
  if(Alive)Set(Mode.Stagger);
 }
 public const float StunTime=.59f;
 public const float RushTime=.28f;
 // Returns true exactly once per attack. The caller tests the swept hit and line of sight.
 public bool Tick(float dt,float distance,float fromHome,bool sight){
  age+=dt;flash=Math.Max(0,flash-dt);
  if(!Alive)return false;
  if(state==Mode.Home){
   if(fromHome<.36f)Reset();
   return false;
  }
  if(Engaged&&(fromHome>21||distance>19)){Set(Mode.Home);return false;}
  switch(state){
   case Mode.Roam:if(sight&&distance<12.6f)Set(Mode.Pursue);break;
   case Mode.Pursue:
    if(sight&&distance<reach)Set(Mode.Warn);
    else if(!sight&&age>3.6f)Set(Mode.Home);
    break;
   case Mode.Warn:if(age>=warning)Set(Mode.Rush);break;
   case Mode.Rush:if(age>=RushTime){Set(Mode.Recover);return true;}break;
   case Mode.Stagger:if(age>=StunTime)Set(Mode.Pursue);break;
   case Mode.Recover:if(age>=(Ranged?1.69f:model=="Rat"?.74f:1.15f))Set(Mode.Pursue);break;
  }
  return false;
 }
 public static bool Marked(long bits,int id)=>(bits&(1L<<id))!=0;
 public static long Mark(long bits,int id)=>bits|(1L<<id);
}
}
