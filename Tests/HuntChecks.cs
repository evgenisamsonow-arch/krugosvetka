using Eteria;
using System;
using System.Text.Json;
using System.IO;
using V=System.Numerics.Vector3;

public static class HuntChecks {
 static void Check(bool ok,string message){if(!ok)throw new Exception("Hunt: "+message);}
 public static void Run(){
  var ink=new RuneInk();
  int peak=0;
  foreach(string name in new[]{"Spider","Rat","Bat","Ghost_Skull","Zombie_Arm"}){
   foreach(int fps in new[]{20,30,60,144}){
    float dt=1f/fps;
    var h=new Hunt(name);
    for(int i=0;i<fps*3;i++)Check(!h.Tick(dt,2,1,false)&&!h.Engaged,"through wall");
    h.Tick(dt,8,1,true);Check(h.state==Hunt.Mode.Pursue,"acquire");
    h.Tick(dt,h.reach-.01f,1,true);Check(h.state==Hunt.Mode.Warn,"warn");
    int strikes=0;
    for(int i=0;i<fps*2;i++){
     bool fired=h.Tick(dt,1,0,true);
     if(fired){
      Check(i*dt>=h.warning+Hunt.RushTime-dt*1.1f,"premature");
      Check(h.state==Hunt.Mode.Recover,"no recovery");strikes++;
     }
     if(!h.Locked)continue;
     ink.Begin(new V(0,2,-3),V.UnitX,V.UnitY,(i&1)==1);
     ink.Warning(new V(0,1,6),V.Zero,h.state==Hunt.Mode.Warn?h.age/h.warning:1,h.state==Hunt.Mode.Rush?h.age/Hunt.RushTime:0,h.Ranged);
     Check(ink.Count>0&&!ink.Clipped,"vfx");
     for(int j=0;j<ink.Count;j++)Check(float.IsFinite(ink.Vertices[j].Position.LengthSquared()),"invalid glow");
     peak=Math.Max(ink.Count,peak);
    }
    Check(strikes==1,"strike count "+name+" "+strikes);
    h.Tick(dt,23,14,true);Check(h.state==Hunt.Mode.Home,"leash");
    h.Tick(dt,4,.2f,false);Check(h.state==Hunt.Mode.Roam&&h.life==h.maximum,"return");
    Check(!h.Damage(2)&&h.life==h.maximum-2,"parry");
    Check(h.Damage(6)&&!h.Alive&&!h.Damage(3),"death");
    for(int i=0;i<3*fps;i++)Check(!h.Tick(dt,0,0,true),"dead strike");
   }
  }
  using var doc=JsonDocument.Parse(File.ReadAllText("Assets/Resources/road_layout.json"));
  int count=doc.RootElement.GetProperty("foes").GetArrayLength();Check(count<=63,"save slots");
  long cleared=0;
  for(int i=0;i<count;i+=2)cleared=Hunt.Mark(cleared,i);
  long restored=long.Parse(cleared.ToString());
  for(int i=0;i<count;i++)Check(Hunt.Marked(restored,i)==(i%2==0),"saved foe");
  Profile.Load(File.ReadAllBytes("Assets/Resources/profile.bytes"));
  Profile.Extend(File.ReadAllBytes("Assets/Resources/relay_profile.bytes"));Profile.UseBasin(true);
  foreach(var key in new[]{"foes","props"}){
   foreach(var rec in doc.RootElement.GetProperty(key).EnumerateArray()){
    float x=rec.GetProperty("x").GetSingle(),d=rec.GetProperty("z").GetSingle()-3000;
    if(d<0||rec.TryGetProperty("baseY",out var y)&&y.GetSingle()!=0)continue;
    Check(float.IsFinite(Profile.Height(x,d)),key+" off terrain "+x+" "+d);
   }
  }
  Console.WriteLine($"Road: 5 types x 4 frame rates. Windup, single strike, cover, return, health, death, {count} save flags, north terrain and VFX ({peak}/32768) passed.");
 }
}
