using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 Texture2D basinChart;
 void Spot(float px,float py,float radius,Color tint){
  Block(px-radius,py-radius,2*radius,2*radius,tint,radius);
 }
 void RelayAtlas(){
  if(!basinChart)basinChart=Resources.Load<Texture2D>("relay_chart");
  GUI.DrawTexture(new Rect(0,0,1280,720),basinChart);
  float px=60+.422f*(ahead-3045),py=343+.89f*side;
  float pulse=Mathf.Cos(Time.unscaledTime*4);
  for(int k=3;k<6;k++){
   float u=60+.422f*(NorthViews[k]-3045),v=343+.89f*ViewSpot(k);
   Spot(u,v,6,new Color(1,.78f,.4f));if((finds&(1<<k))==0)Spot(u,v,4,new Color(.09f,.17f,.19f));
  }
  GUI.Label(new Rect(551,586,396,43),"Точки осмотра     "+FoundNorth+" / 3",small);
  if(px>42&&px<984&&py>137&&py<574){
   Spot(px,py,14+3*pulse,new Color(.12f,.94f,.88f,.34f));
   Spot(px,py,8,Color.white);Spot(px,py,4,new Color(.04f,.27f,.29f));
  }
  if(hike.Circuit){
   foreach(var t in party){
    Vector3 p=t.root.position;
    Spot(1127+(p.z-Profile.Origin-5080)*3.84f,338+p.x*3.84f,2.58f,new Color(.4f,1,.48f));
   }
   Spot(968,159,15+pulse*4,new Color(1,.51f,.09f,.29f));
   Spot(968,159,6,new Color(1,.75f,.39f));
   GUI.Label(new Rect(772,131,183,53),"За котловиной",small);
  }
  if(hike.ShaftMarked){
   Spot(1191,338,6+1.27f*pulse,new Color(.24f,1,.94f));
   GUI.Label(new Rect(1034,505,211,49),"Сервисный спуск",small);
  }
  GUI.Label(new Rect(36,649,370,46),TitleNorth,copy);
  GUI.Label(new Rect(451,649,508,46),hike.Circuit?"Три сигнала в зале    /    Один за границей":hike.Unlocked?"Жетоны приняты    ·    3 / 3":"Жетоны    ·    3 / 3",small);
  if(Btn(1007,649,238,"Закрыть    M"))overview=false;
 }
 void ScanUI(){
  Panel(255,549,770,123);
  GUI.Label(new Rect(288,558,706,46),hike.ScanReset?"Отпустите клавиши движения":"Не двигайтесь, пока дрон считывает жетоны",copy);
  GUI.Label(new Rect(288,600,703,38),"Рейман     /     Хура     /     Адриан",small);
  Block(288,645,704,6,new Color(.14f,.24f,.28f));
  Block(288,645,704*fx,6,new Color(.31f,.93f,.86f));
 }
}
}
