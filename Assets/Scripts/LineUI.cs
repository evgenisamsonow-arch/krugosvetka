using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 static readonly Color LineGold=new Color(1,.68f,.28f),LineTeal=new Color(.32f,.94f,.88f);
 void ThreeStops(float x,float y,float span){
  Block(x,y-2,span,4,new Color(.38f,.53f,.61f));
  for(int k=0;k<3;k++){
   float cx=x+span*.5f*k;
   Color c=k==0||k==1&&hike.StoneCleared?new Color(.39f,.98f,.63f):k==1?Color.Lerp(LineGold,Color.red,.34f+.31f*Mathf.Sin(6*travelClock)):LineTeal;
   Block(cx-7,y-7,14,14,c,7);
  }
  float pos=x+span*DistanceOnRail/1300;
  Block(pos-2,y-14,4,28,Color.white);
 }
 void LineAtlas(){
  Block(0,0,1280,720,new Color(.024f,.055f,.078f,.987f));
  GUI.Label(new Rect(69,48,1070,71),TitleNorth,title);
  GUI.Label(new Rect(74,129,1110,47),hike.CanSave?beat.text:paragraph<117?"Узел связи":"День 6 из 90    /    В запасе 84 дня",copy);
  for(int i=0;i<28;i++)Block(80+41*i,196,1,351,new Color(.101f,.181f,.207f,.74f));
  for(int i=0;i<9;i++)Block(80,203+i*41,1111,1,new Color(.101f,.181f,.207f,.74f));
  if(hike.Chapter==9){
   for(int j=0;j<2;j++)for(int i=0;i<189;i++){
    float a=i*2*Mathf.PI/189,r=j==0?44:168;
    Block(365+Mathf.Sin(a)*r,364-Mathf.Cos(a)*r,5,5,j==1?new Color(.29f,.49f,.52f):LineTeal);
   }
   Block(357,357,19,19,hike.Powered?LineGold:Color.gray,10);
   if(hike.Marked){Block(365,194,4,124,LineGold);Block(356,190,22,18,LineGold,4);}
   Block(360+1.68f*side,359-(Rising?13:ahead-5080)*1.68f,14,14,Color.white,7);
   GUI.Label(new Rect(638,252,574,59),hike.Powered?"Питание восстановлено":"Линия на резервном питании",copy);
   GUI.Label(new Rect(638,336,574,53),hike.Marked?"Северная арка    /    Жетоны  3 из 3":"Центральный пульт    /    Нижнее гнездо",small);
   GUI.Label(new Rect(638,407,574,52),"Белая точка — отряд. Север вверху.",small);
  }else if(paragraph<=140){
   Block(115,354,853,18,new Color(.25f,.43f,.46f));
   Block(955,277,189,126,new Color(.26f,.42f,.48f));
   Block(955,385,214,4,LineGold);
   Block(1124,376,35,22,LineGold,4);
   float px=ahead<7060?115+(ahead-6000)*.792f:959+(ahead-7060)*1.19f;
   Block(px-8,355+side*4,16,16,Color.white,8);
   GUI.Label(new Rect(107,232,493,49),"Северный коридор",copy);
   GUI.Label(new Rect(954,219,266,48),"Перрон 06",copy);
   GUI.Label(new Rect(1015,431,199,53),"Челнок",small);
  }else{
   ThreeStops(134,353,1011);
   GUI.Label(new Rect(104,250,318,52),"Перрон",copy);
   GUI.Label(new Rect(544,250,391,52),hike.StoneCleared?"Полоса свободна":"Обрыв опоры",copy);
   GUI.Label(new Rect(961,250,313,52),"Северная станция",copy);
   GUI.Label(new Rect(105,423,1031,57),"Пройдено  "+Mathf.RoundToInt(DistanceOnRail)+" м    /    1 300 м",copy);
  }
  GUI.Label(new Rect(74,628,818,64),paragraph<117?"Кольцо связи":paragraph<149?"День 6    /    84 дня в запасе":"Уменьшитель    /    "+(paragraph>=150?"Перегрев":"Остывает"),small);
  if(Btn(975,630,244,"Закрыть   M"))overview=false;
 }
 bool LineHUD(){
  if(paragraph==141&&cue!="Panel"){
   Panel(208,42,864,113);ThreeStops(265,81,746);
   GUI.Label(new Rect(235,98,220,42),"Перрон",small);
   GUI.Label(new Rect(561,98,218,42),"Обрыв опоры",small);
   GUI.Label(new Rect(847,98,210,42),"Северная станция",small);
  }
  if(cue=="Climb"){
   Panel(259,570,763,93);
   GUI.Label(new Rect(289,585,702,46),"Удерживайте W для подъёма     ·     "+Mathf.CeilToInt(19*(1-fx))+" м",copy);
   Block(291,645,696*fx,4,LineTeal);return true;
  }
  if(hike.Driving||hike.HoldBrake||cue=="Alarm"){
   Panel(34,26,720,135);
   GUI.Label(new Rect(59,31,664,37),"МАГНИТНЫЙ ЧЕЛНОК     /     "+NorthClock115+(flashSave>0?"     /     Сохранено":""),small);
   ThreeStops(67,83,645);
   GUI.Label(new Rect(60,103,686,43),Mathf.RoundToInt(TrainSpeed*3.6f)+" км/ч      "+Mathf.RoundToInt(DistanceOnRail)+" м      "+
    (paragraph<=149?"Обрыв опоры":"Северная станция"),copy);
   bool danger=cue=="Alarm"||hike.HoldBrake;
   Panel(121,608,1038,75);
   if(danger)Block(121,608,6,75,Color.red);
   string instruction=cue=="Alarm"?"Обрыв опоры    /    Автоматическое замедление":danger?(fx>0&&hike.HoldBrake?"Торможение…":cue=="Dock"?"S    Остановиться у перрона":"Обрыв опоры    /    S    Потянуть рычаг на себя"):
    "W    разгон       S    тормоз       ПКМ    обзор       M    схема       F5    сохранить";
   GUI.Label(new Rect(154,618,971,52),instruction,copy);return true;
  }
  if(paragraph==150&&hike.Walking){
   Panel(32,149,548,54);
   GUI.Label(new Rect(57,150,501,49),"Уменьшитель перегрелся. Лимит исчерпан.",small);
  }
  return false;
 }
}
}
