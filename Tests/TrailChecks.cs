using System;
using System.IO;
using System.Text.Json;
using System.Linq;
using Eteria;
using V=System.Numerics.Vector3;
using I=Eteria.Journey.Input;
static class TrailChecks {
 static void Check(bool ok,string msg){if(!ok)throw new Exception(msg);}
 public static void Run(){
  const string dir="Assets/Resources/";
  var book=JsonSerializer.Deserialize<TrailBook>(File.ReadAllText(dir+"journey.json"),new JsonSerializerOptions{IncludeFields=true});
  AuthorText.Equal(string.Join(" ",book.manuscript.Skip(1)),AuthorText.Section("V","XI",true),"V–X source");
  Check(book.steps.Length==352&&book.steps.Count(s=>s.action=="Read")==215,"journey page count");
  Check(book.steps[0].line==1&&book.steps[0].action=="Read"&&book.steps[1].action=="Pack"&&book.steps[2].action=="PackFx","dawn and packing");
  Check(book.steps[41].action=="Mana"&&book.steps[42].action=="ManaFx"&&book.steps[43].line==18&&book.steps[43].action=="Read"&&book.manuscript[17].Contains("перечеркнутая короткой поперечной чертой"),"grotto narration after mana");
  Check(book.steps[80].line==40&&book.steps[88].line==46&&book.steps[126].line==61&&book.steps[133].line==64&&book.steps[146].line==71&&book.steps[222].line==106&&book.steps[225].line==107,"legacy restored passages keep index");
  for(int line=1;line<=153;line++){
   if(line==26){Check(book.manuscript[line].StartsWith("Глава VI"),"chapter VI heading");continue;}
   string merged=string.Join(" ",book.steps.Where(b=>b.line==line).Select(b=>b.action=="Read"?b.text:b.narration??""));
   AuthorText.Equal(merged,book.manuscript[line],"V–X cue "+line);
  }
  var route=new Journey(book);
  int go=0,read=0,uses=0;float fx=0;
  foreach(var step in book.steps){
   int p=route.Index;
   Check(step==route.Page,"step order");
   var copy=new Journey(book);
   Check(copy.Restore(p)==route.CanSave,"restore during animation");
   if(step.action=="End")break;
   if(step.action=="Still"){
    Check(!route.Tick(2.43f)&&!route.Tick(.41f,true)&&route.ScanReset&&route.Age==0&&!route.Unlocked,"scan must restart");
   }
   if(step.action=="Accepted")Check(!route.Unlocked,"red light during check");
   if(step.line>=56)Check(route.Unlocked,"credentials");
   if(step.line<65)Check(!route.Circuit,"early map contact");
   if(step.line>65)Check(route.Circuit,"late map contact");
   if(step.line<72)Check(!route.ShaftMarked,"early shaft");
   if(step.line>72)Check(route.ShaftMarked,"late shaft");
   if(step.line>=76&&step.line<108&&route.Walking){
    Check(route.Chapter==8&&route.CellPacked==copy.CellPacked&&route.LeftOpen==copy.LeftOpen&&route.Released==copy.Released,"VIII inventory after restore");
    Check(route.LeftOpen==(step.at==5692||step.line>=105)&&route.Released==(step.line>=105)&&route.CellPacked==route.Released,"clamps and inventory");
    ServiceRoute.Fallback(step.at,route.Returning,out float x,out float z);
    Check(ServiceRoute.Valid(x,z)&&!route.AtTarget(x,z),"emergency spawn "+step.at);
   }
   if(step.line>=50&&step.line<76&&route.Walking){
    if(step.at>=4957)Check(!route.Press(I.Reach,step.at+.1f,46),"lateral bypass");
    Check(copy.Unlocked==route.Unlocked&&copy.ShaftMarked==route.ShaftMarked,"restore state");
   }
   if(step.line>=108){
    if(step.line<113)Check(!route.Powered,"premature power");
    if(step.line>=114)Check(route.Powered,"missing power");
    if(step.line<118)Check(!route.Marked,"premature pass");
    if(step.line>=119)Check(route.Marked,"missing mark");
    if(step.line>=122)Check(route.ArchOpen,"arch still closed");
    if(step.line<150)Check(!route.StoneCleared,"early removal");
    if(step.line>=151)Check(route.StoneCleared,"missing clearance");
   }
   if(route.Driving){
    Check(!route.Press(I.Next)&&!route.Press(I.Use)&&!route.Press(I.Reach),"driving bypass");
    int ticks=0;while(!route.Drive(.033f,true,false))Check(++ticks<3000,"drive timeout");
   }else if(step.duration>0){
    Check(!route.Press(I.Next)&&!route.Press(I.Reach,3200)&&!route.Press(I.Use),"timed bypass");
    bool down=step.action=="Rungs"||step.action=="Climb"||route.HoldBrake;
    if(down)Check(!route.Tick(30)&&route.Age==0,"ladder waits for input");
    Check(!route.Tick(.34f*step.duration,down)&&route.Tick(.661f*step.duration,down),"timeout");
    fx+=step.duration;
   }else if(route.Walking){
    Check(copy.Index==p&&copy.Page.at==step.at,"restore");
    if(route.Chapter>=9){
     Check(!route.Press(I.Next)&&route.Press(I.Reach,step.at,Crossing.X(step.at)),"new route "+step.at);
    }else if(route.Chapter==8){
     float x=ServiceRoute.GoalX(step.at,route.Returning),z=ServiceRoute.GoalS(step.at);
     Check(!route.Press(I.Reach,z,60)&&!route.Press(I.Next),"VIII bypass");
     if(step.at>=5691)Check(!route.Press(I.Reach,z,5-x),"wrong coupling");
     Check(route.Press(I.Reach,z,x),"VIII reach "+step.at);
    }else Check(!route.Press(I.Reach,step.at-.3f)&&!route.Press(I.Next)&&route.Press(I.Reach,step.at+.001f),"reach "+step.at);go++;
   }else if(step.action=="Read"){
    Check(step.text.Length<=340&&route.Press(I.Next),"dialogue");read++;
   }else{
    bool orb=step.action=="Mana"||step.action=="Light"||step.action=="Lantern"||step.action=="Inspect"||step.action=="Hatch"||step.action=="GuideLight";
    int actor=CharacterRole.Performer(step.action);
    if(actor>=0)for(int x=0;x<3;x++)if(x!=actor)Check(!route.Press(orb?I.Spell:I.Use,actor:x),"role "+step.action);
    Check(!route.Press(orb?I.Use:I.Spell,actor:actor)&&!route.Press(I.Next)&&route.Press(orb?I.Spell:I.Use,actor:actor),"Use "+step.action);uses++;
   }
   Check(route.Index==p+1&&route.Age==0,"advance");
  }
  Check(!route.Restore(-1)&&!route.Restore(book.steps.Length)&&route.Page.action=="End"&&!route.Press(I.Use)&&!route.Tick(40),"end");
  string key=string.Join(" ",book.steps.Where(b=>b.action!="Read"&&b.action!="Go").Select(b=>b.action));
  Check(key=="Pack PackFx Bars BarsFx Gems GemsFx Seals SealsFx Mana ManaFx Dust DustFx Stow StowFx Expand ExpandFx Unlock Map MapFx Sweep Pulse Wear WearFx LockOn Still Accepted Over OverFx Enter EnterFx Light LightFx Boot Trace TraceFx Plan PlanFx Grate Rungs Lantern LanternFx Inspect InspectFx PassKey PassKeyFx Port PortFx Starboard StarboardFx Reduce ReduceFx Bundle BundleFx Farewell Climb Hatch HatchFx Unwrap UnwrapFx Refit RefitFx Reboot Branch BranchFx Leave LeaveFx Seal GuideLight GuideLightFx Plaque PlaqueFx Panel PanelFx Board BoardFx Lift Drive Alarm Brake Dismount DismountFx Boulder BoulderFx Toss TossFx Remount RemountFx Drive Dock End","sequence");
  route.BeginSix();Check(route.Page.line==27&&route.Chapter==6,"shortcut");
  Console.WriteLine($"V–X {book.steps.Length} states, {read} dialogue pages, {go} walk segments, {uses} actions, {fx:F1}s staged scenes. Restore and chapter select passed.");
  Profile.Load(File.ReadAllBytes(dir+"profile.bytes"));
  route.BeginSeven();Check(route.Chapter==7&&route.Page.line==50,"shortcut VII");
  Check(book.steps.Where(b=>b.line>=50&&b.action=="Read").GroupBy(b=>b.line).Count()==104,"coverage");
  for(int line=50;line<154;line++){
   string merged=string.Join(" ",book.steps.Where(b=>b.line==line&&b.action=="Read").Select(b=>b.text));
   AuthorText.Equal(merged,book.manuscript[line],"dialogue "+line);
  }
  CrossingChecks.Run(book);
  route.BeginEight();Check(route.Chapter==8&&route.Page.line==76&&!route.Returning&&!route.CellPacked,"shortcut VIII");
  Check(!ServiceRoute.Valid(2.5f,5691)&&!ServiceRoute.Valid(-2.49f,5667.46f)&&!ServiceRoute.Valid(-1.16f,5666.25f),"solid objects");
  Check(!ServiceRoute.Valid(-2,5669)&&!ServiceRoute.Valid(6,5675)&&!ServiceRoute.Valid(2.51f,5401),"walls");
  foreach(int wire in ServiceRoute.Breaks)Check(ServiceRoute.Wire(ServiceRoute.Center(5400+wire)+.9f,5400+wire),"exposed wire");
  float metres=0;
  V oldPoint=default;
  void Leg(float x,float d){
   V a=oldPoint,b=new V(x,0,d);
   int n=(int)Math.Ceiling(V.Distance(a,b)*20);
   for(int j=1;j<=n;j++){
    var u=V.Lerp(a,b,(float)j/n);float s=5400+u.Z;
    Check(float.IsFinite(Profile.Height(u.X,s))&&!ServiceRoute.Wire(u.X,s),"blocked at "+u);
   }
   metres+=V.Distance(a,b);oldPoint=b;
  }
  oldPoint=new V(0,0,2);
  for(int i=9;i<=992;i++)Leg(ServiceRoute.Center(5400+.25f*i),i*.25f);
  Leg(-2.46f,264);Leg(2.5f,266.5f);Leg(2.5f,268);Leg(2.5f,284);Leg(.09f,288);Leg(.09f,291);
  Leg(.09f,288);Leg(4.91f,288);Leg(4.91f,291);Leg(4.91f,288);
  Leg(2.5f,284);Leg(2.5f,268);Leg(.18f,264);
  for(int i=992;i>=16;i--)Leg(ServiceRoute.Center(5400+.25f*i),i*.25f);
  Check(metres>590,"short tunnel");
  Console.WriteLine($"VIII route {metres:F1} m, both clamps, return, wires, detour, ladder pause and 32 manuscript lines OK");
  Profile.Extend(File.ReadAllBytes(dir+"relay_profile.bytes"));
  Check(float.IsNaN(Profile.Height(0,4104)),"old profile cap");
  Profile.UseBasin(true);
  for(int mask=0;mask<8;mask++){
   float travelled=0;V last=default;
   for(int j=3045*8;j<=5093*8;j++){
    float s=j/8f;
    int bit=s<4000?1:s<4500?2:4;
    float x=Profile.Center(s)+((mask&bit)==0?0:Profile.Spur(s));
    if(s>=5076)x=3.05f*Math.Clamp(Math.Min((s-5076)/2,(5093-s)/10),0,1);
    V next=new V(x,Profile.Height(x,s),s);
    Check(float.IsFinite(next.Y)&&next.Y>0,"VII terrain "+s);
    if(j>3045*8){
     Check(Math.Abs(next.Y-last.Y)<.3f,"ledge "+s);
     travelled+=V.Distance(next with {Y=0},last with {Y=0});
    }
    last=next;
   }
   Check(travelled>2050,"short trail");
   Console.WriteLine($"VII trail {mask}: {travelled:F1}m");
  }
  Check(float.IsNaN(Profile.Height(0,5098))&&float.IsFinite(Profile.Height(-3,5098)),"service shaft");
  Profile.UseBasin(false);
  float shortest=float.MaxValue,longest=0,main=0;
  for(int mask=0;mask<8;mask++){
   V prev=default;float flat=0,dist=0;
   for(int k=43*4;k<=3045*4;k++){
    float s=k*.25f,dx=(mask&(s<700?1:s<1270?2:4))==0?0:Profile.Spur(s);
    float x=Profile.Center(s)+dx;
    V now=new V(x,Profile.Height(x,s),s);
    Check(float.IsFinite(now.Y)&&now.Y>0&&MathF.Abs(dx)<Profile.Width(s)-1,"path at "+s);
    Check(float.IsNaN(Profile.Height(Profile.Center(s)+Profile.Width(s)+1,s)),"boundary");
    if(k>43*4){
     Check(MathF.Abs(prev.Y-now.Y)<.65f,"jump "+s);
     dist+=V.Distance(now,prev);flat+=V.Distance(now with {Y=0},prev with {Y=0});
    }
    prev=now;
   }
   if(mask==0)main=dist;
   shortest=MathF.Min(shortest,flat);longest=MathF.Max(longest,flat);
   Console.WriteLine($"Route {mask}: {flat:F1} m planar, {dist:F1} m on surface");
  }
  Check(shortest>3100&&main>3100&&longest-shortest>45,"scope");
  Check(Profile.Height(Profile.Center(2790),2790)-Profile.Height(0,2340)==90,"stairs rise");
  var ink=new RuneInk();
  for(int i=0;i<213;i++){
   float t=i/30f;
   ink.Begin(-V.UnitZ,V.UnitX,V.UnitY,i%2==0);
   ink.Globe(V.UnitY,t,1);ink.LensBeam(V.Zero,V.One,t);ink.Mist(V.UnitZ,t,true);ink.Scan(V.Zero,V.UnitZ*788,t);ink.Beacon(V.Zero,t);ink.Mist(V.Zero,t,false);
   ink.Worlds(new V(0,6.91f,5080),t);
   ink.Frayed(V.Zero,t);ink.Frayed(V.One,t+4);ink.Globe(V.Zero,t,1);ink.LensBeam(V.Zero,V.One,t*.25f);
   ink.Debris(V.Zero,t,true);ink.Readout(V.One,t,t/7.1f);ink.Token(V.Zero,.85f,t);
   ink.MapNode(V.One,t);ink.Optic(V.One,V.Zero,t,true);ink.Vent(V.One,t,1);
   Check(!ink.Clipped&&ink.Count>100,"vertex cap");
   foreach(var v in ink.Vertices.AsSpan(0,ink.Count))Check(float.IsFinite(v.Position.LengthSquared()+v.Energy),"nonfinite fx");
  }
  Console.WriteLine("North profile, heights, edges, rune and waterfall meshes OK");
 }
}
