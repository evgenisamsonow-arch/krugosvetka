using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  readonly Vector2[] rpgArenas=new Vector2[5];
  Vector2 RpgArena(int group){
   if(rpgArenas[group]!=Vector2.zero)return rpgArenas[group];
   Vector2 center=group<=2?new Vector2(44,11515):group==3?new Vector2(100,12003):new Vector2(350,12291);
   for(int k=0;k<75;k++){
    float a=k*2.4f,r=k*.32f;var p=center+new Vector2(Mathf.Sin(a)*r,Mathf.Cos(a)*r);
    bool clear=true;float min=999,max=-999;
    for(int x=-3;x<=3&&clear;x++)for(int zz=-3;zz<=3;zz++){
     if(!RpgGround(p+new Vector2(x*2,zz*2),out float h)){clear=false;break;}min=Mathf.Min(min,h);max=Mathf.Max(max,h);
    }
    if(clear&&max-min<2.5f){rpgArenas[group]=p;Debug.Log("RPG ARENA group="+group+" center="+p+" 12x12 clear");return p;}
   }
   // Do not silently spawn in an obstructed position. A fallback must still be physically supported.
   var fallback=FindClear(center.x,center.y);Debug.LogWarning("RPG ARENA fallback group="+group+" "+fallback);rpgArenas[group]=fallback;return fallback;
  }
  Vector2 RpgArenaSpawn(int group,int id,int count){
   var p=RpgArena(group);float a=id*Mathf.PI*2/count;
   for(int offset=0;offset<16;offset++){
    float q=a+offset*.12f;var at=p+new Vector2(Mathf.Sin(q),Mathf.Cos(q))*(4.8f+offset*.065f);
    if(!world.Clear(at.x,at.y)||group==1&&!RaidSupport(at))continue;
    bool clear=true;for(int i=0;i<id;i++)if(elevenFoes[i]!=null&&Vector2.Distance(at,elevenFoes[i].at)<2.2f)clear=false;
    if(clear)return at;
   }
   return FindClear(p.x+Mathf.Sin(a)*3,p.y+Mathf.Cos(a)*3);
  }
  readonly Vector2[] earlyRpgArena=new Vector2[3];
  bool RpgClearArena(Vector2 p,float radius){
   for(int x=-2;x<=2;x++)for(int zz=-2;zz<=2;zz++)if(!RpgGround(p+new Vector2(x,zz)*(radius/2),out _))return false;return true;
  }
  Vector2 RpgEarlyArena(int id){
   if(earlyRpgArena[id]!=Vector2.zero)return earlyRpgArena[id];
   Vector2 start=new Vector2(0,ambush[id]);for(int k=0;k<85;k++){float a=k*2.4f,r=k*.15f;var at=start+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*r;if(RpgClearArena(at,3.1f)){earlyRpgArena[id]=at;Debug.Log("RPG EARLY ARENA "+id+" "+at);return at;}}
   earlyRpgArena[id]=FindClear(start.x,start.y);Debug.LogWarning("RPG EARLY natural narrow encounter "+id+" "+earlyRpgArena[id]);return earlyRpgArena[id];
  }
  Vector2 RpgRoadNest(Vector2 start,string model){
   if(start.y>=8050&&start.y<=8430||start.y>=10222&&start.y<=11484)return start; // deliberately constrained tunnels
   float radius=model=="Spider"||model=="Zombie_Arm"?3.0f:2.2f;
   for(int k=0;k<60;k++){float a=k*2.4f,r=k*.20f;var at=start+new Vector2(Mathf.Sin(a),Mathf.Cos(a))*r;
    if(RpgClearArena(at,radius)&&RpgPath(start,at,0.45f)||k==0&&RpgClearArena(start,radius))return at;
   }return start;
  }
  void RpgBattleAction(ElevenBeat b){
   int group=b.tag=="raidFlash"||b.tag=="raidDisc"?1:b.tag=="droneCloth"?2:b.tag=="crawlerSalt"?3:b.tag=="marauderThorn"?4:0;
   if(group==0)return;var p=RpgArena(group);b.x=p.x-ElevenLand.OriginX(b.zone);b.z=p.y-ElevenLand.OriginZ(b.zone);
  }
  Vector2 RpgCampReturn(Vector2 feet,Vector2 target){
   if(feet.x>8.8f&&Mathf.Abs(feet.y-11500)>.65f)return new Vector2(28,11500);
   if(feet.x>3.0f&&Mathf.Abs(feet.y-11500)<1.2f)return new Vector2(2,11500);
   if(feet.x>8.8f)return new Vector2(2,11500);
   if(Mathf.Abs(feet.y-target.y)>1.8f)return new Vector2(2,target.y);
   return target;
  }
  void RpgArenaGuide(ElevenBeat b){
   var target=RpgArena(b.arg);openGoal=target;
   // The squad walks across the existing platform/ramp; never teleports to the arena.
   if(b.arg<=2&&Here.x<27.4f){if(Here.x<8.8f&&Mathf.Abs(Here.y-11500)>.8f){destination=Here.x>3.25f&&Here.y>11501?new Vector2(2,Here.y):new Vector2(2,11500);}else destination=new Vector2(28,11500);}
   else destination=target;
   xiInfo="Пройдите к открытой площадке. Столкновение начнётся на месте.";
   if(Vector2.Distance(Here,target)<2.8f){eleven.Spawn(b.arg);XISpawnCombat(b.arg);eleven.Press(leader,true,true);XIEnterStep();XISave();}
  }
 }
}