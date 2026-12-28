using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 void ChapterInk(){
  if(Weaving)return;
  if(four.Free&&destination.y>600)ink.Marker(Num(World.Ground(destination.x,destination.y)),northTime);
  if(line4<8){
   ink.PassageFlow(Num(passage.Orb),Num(passage.Gate),passage.Radius,act=="Cast"?elapsed:act=="Cross"?10:0,northTime);
   return;
  }
  if(line4<10||act=="Camp")return;
  ink.Embers(Num(firePos),northTime,line4>=32&&line4<44?.52f:1);
  if(line4>=19&&line4<=32)ink.Wyrm(Num(EyeMark),Num(valley["headD"].TransformPoint(V(-.616f,.217f,-1.382f))),
    Num(breathTip),dragonPulse,act=="Cover");
  if(line4>=11&&line4<=15)ink.Globe(Num(Hands(party[2])),northTime,.58f);
  if(act=="Ash")ink.Cinder(Num(firePos),elapsed);
  if(act=="Cover"||act=="Roll")ink.Breath(Num(breathTip),Num(FireMark+Vector3.up*.62f),act=="Roll"?3.32f:elapsed);
  if(act=="Deflect"&&elapsed>.31f)ink.Strike(Num(Floor4(-1.54f,155.86f)+Vector3.up*.55f),elapsed-.31f);
  if(act=="Brand"&&elapsed>.93f)ink.Strike(Num(EyeMark),elapsed-.93f);
  if(act=="Throw"||act=="Brand"&&elapsed<.96f)ink.Embers(Num(valley["torch"].TransformPoint(V(0,0,-.56f))-Vector3.up*.24f),northTime,.43f);
  if(act=="Rift")ink.LightWave(Num(Hands(party[2])),Num(flashPoint),elapsed);
  if(line4>=26&&line4<=33&&act!="Charge"){
   float e=act=="Gold"?Ramp(elapsed,1,1.42f):line4==33?1-Ramp(elapsed,0,2.31f):1;
   if(line4==33){
    var b=party[0].armR.Find("gear");b.gameObject.SetActive(true);
    swordBase=b.TransformPoint(V(0,0,.14f));swordTip=b.TransformPoint(V(0,0,1.21f));
   }
   ink.Sword(Num(Hands(party[2])),Num(swordBase),Num(swordTip),Num(flashPoint),
    act=="Rift"?elapsed*1.6f:elapsed,e,act=="Gold",act=="Rift");
  }
 }
}
}
