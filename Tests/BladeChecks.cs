using System;
using System.IO;
using System.Text.Json;
using System.Numerics;
using Eteria;
using Cut=Eteria.Swordplay.Cut;
static class BladeChecks {
 static void Check(bool ok,string tag){if(!ok)throw new Exception("Blade: "+tag);}
 public static void Run(Book book){
  var drill=Story.Practice(book);
  Check(drill.Next==361&&!drill.Reading&&!drill.Complete&&new Story(book).Index==0,"separate road practice");
  using var data=JsonDocument.Parse(File.ReadAllText("Assets/Resources/road_layout.json"));
  var sites=data.RootElement.GetProperty("foes");
  Check(sites.GetArrayLength()==63,"saved indices");
  foreach(int i in new[]{1,57,58}){
   var site=sites[i];
   Check(Math.Abs(site.GetProperty("z").GetDouble()-126)<4,"training group");
  }
  var ink=new RuneInk();int frames=0;
  foreach(int fps in new[]{20,30,60,90,144}){
   float dt=1f/fps;
   foreach(var move in new[]{Cut.Forehand,Cut.Backhand,Cut.Finish,Cut.Slip,Cut.Breaker,Cut.Counter}){
    var kit=new Spells();var b=kit.Blade;
    if(move==Cut.Backhand||move==Cut.Finish){kit.Slash(0);kit.Tick(.41f);}
    if(move==Cut.Finish){kit.Slash(0);kit.Tick(.41f);}
    if(move==Cut.Counter){
     kit.Guard(0,true,true);kit.Tick(.2f);
     Check(!kit.Riposte(0,7,true)&&!kit.Riposte(0,1,false)&&kit.Riposte(0,1,true),"perfect block");
     Check(!kit.Guarding&&!kit.Riposte(0,1,true),"single counter");
    }else{
     if(move==Cut.Slip){Check(b.Evade(0),"dash");kit.Tick(.18f);}
     Check(b.Queue(0,move==Cut.Breaker)&&kit.Slash(0,false)>0,"input");
    }
    Check(b.Move==move&&b.Windup&&!b.Impact(0),"anticipation "+move);
    Check(!b.InArc(.8f,-1,0,true)&&!b.InArc(.9f,1,0,false)&&!b.InArc(.9f,1,2,true)&&!b.InArc(3.1f,1,0,true),"direction, cover, height, range");
    Check(b.InArc(1.9f,1,0,true)&&b.InArc(1.5f,.32f,0,true)==b.Sweeping,"sweep");
    float prev=0;int hits=0;
    for(int frame=0;frame<fps&&b.Busy;frame++){
     kit.Tick(dt);
     if(!b.Busy)break;
     Check(b.Plant>=prev&&b.Plant<=1&&b.Weight>=0&&b.Weight<=1&&b.Sweep>=0&&b.Sweep<=1,"pose");
     prev=b.Plant;
     if(b.Impact(0)){
      Check(b.Age>=b.Contact-.0001f&&b.Age<=b.Contact+dt+.0001f,"contact frame");
      Check(!b.Impact(0)&&prev>.999f,"double contact");
      b.HitStop(true);hits++;
     }
     ink.Begin(new Vector3(0,2,-4),Vector3.UnitX,Vector3.UnitY,frame%2==0);
     ink.SightMark(Vector3.UnitY);
     ink.ContactDust(Vector3.One,b.Age-b.Contact,b.Strong,true);
     for(int i=0;i<39;i++)ink.EdgeRibbon(Vector3.UnitX,Vector3.One,Vector3.UnitY,Vector3.UnitZ,i/40f,(i+1)/40f,i%2==0);
     Check(!ink.Clipped,"trail capacity");
     for(int n=0;n<ink.Count;n++)Check(float.IsFinite(ink.Vertices[n].Position.LengthSquared()+ink.Vertices[n].Energy),"finite sparks");
     frames++;
    }
    Check(!b.Busy&&hits==1,"single hit "+fps+" "+move);
   }
   var chain=new Spells();
   chain.Blade.Queue(0,false);
   for(int i=1;i<=3;i++){
    Check(chain.Slash(0,false)==(i==3?2:1)&&chain.Combo==i,"buffered chain "+i);
    while(chain.Recovery>.15f)chain.Tick(dt);
    Check(chain.Blade.Queue(0,false),"buffer");
    while(chain.Blade.Busy)chain.Tick(dt);
   }
   var enemy=new Hunt("Zombie_Arm");
   enemy.Tick(dt,2,0,true);enemy.Tick(dt,1,0,true);
   Check(enemy.Locked,"windup");
   enemy.Stagger();
   for(int f=0;f<fps*.56f;f++)Check(!enemy.Tick(dt,1,0,true),"stagger cancelled strike");
   Check(!enemy.Locked,"no instant retaliation");
   enemy.Tick(.15f,1,0,true);Check(enemy.Engaged,"stun expired");
   var guard=new Spells();guard.Guard(0,true,true);guard.Tick(.29f);
   Check(guard.Guarding&&!guard.Riposte(0,1,true)&&guard.Slash(0)==0,"late block");
  }
  var m=new Spells();
  for(int i=1;i<=2;i++)Check(!m.Blade.Queue(i,true)&&!m.Blade.Evade(i)&&!m.Blade.Begin(i,true,false)&&!m.Blade.Impact(i),"role");
  m.Blade.Queue(0,true);m.Slash(0,false);m.Tick(.2f);m.Switch();m.Tick(.2f);
  Check(!m.Blade.Impact(0)&&!m.Blade.Impact(1)&&!m.Blade.Busy&&!m.Blade.Queued,"cancel on switch");
  m.Blade.Evade(0);m.Tick(.54f);m.Slash(0);Check(m.Blade.Move==Cut.Forehand,"expired dash");
  m.Tick(.13f);Check(!m.Blade.Evade(0),"no cancel during contact");
  m.Tick(.12f);Check(m.Blade.Evade(0),"cancel during recovery");
  Check(Swordplay.Score(2,.95f,true,true)<Swordplay.Score(.9f,.26f,true,true)&&
        float.IsInfinity(Swordplay.Score(1,1,true,false))&&float.IsInfinity(Swordplay.Score(1,-1,true,true)),"retarget");
  Console.WriteLine("PASS: 6 sword moves x 5 frame rates, "+frames+" pose/VFX samples, arc, height, cover, timing, queue, parry, dodge, interruption, switch, practice, 63 spawn IDs.");
 }
}
