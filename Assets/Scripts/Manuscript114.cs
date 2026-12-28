using System;
using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  int fourCaptionSeen=-1,journeyCaptionSeen=-1;
  bool FourCaptionPending=>four!=null&&fourCaptionSeen!=four.Index&&!String.IsNullOrEmpty(four.Current.narration);
  bool JourneyCaptionPending=>hike!=null&&journeyCaptionSeen!=hike.Index&&!String.IsNullOrEmpty(beat.narration);
  GUIStyle manuscriptCaptionStyle;
  void ManuscriptCaption(string text,string chapter,Action next){
   if(manuscriptCaptionStyle==null)manuscriptCaptionStyle=Style(22,new Color(.96f,.97f,.99f));
   float height=Mathf.Clamp(manuscriptCaptionStyle.CalcHeight(new GUIContent(text),1088)+14,90,380);
   float top=592-height;
   Panel(67,top-47,1146,height+126);
   GUI.Label(new Rect(96,top-40,1080,36),chapter+"     /     РАССКАЗЧИК",small);
   GUI.Label(new Rect(96,top,1088,height),text,manuscriptCaptionStyle);
   if(Btn(959,619,224,"Далее     E"))next();
  }
  Transform[] cargo114;
  int cargoEarned114;
  void PrepareCargo(){
   cargoEarned114=0;
   if(cargo114==null){
    cargo114=new Transform[2];
    for(int i=0;i<2;i++){
     var crate=Node("Груз соседней деревни "+(i+1),valley.root,Vector3.zero);
     Decor(crate,PrimitiveType.Cube,V(0,.29f,0),V(.83f,.58f,.76f),5);
     for(int k=0;k<2;k++)Decor(crate,PrimitiveType.Cube,V(k==0?-.26f:.26f,.29f,0),V(.05f,.64f,.8f),101);
     cargo114[i]=crate;
    }
   }
   for(int i=0;i<2;i++){cargo114[i].gameObject.SetActive(false);cargo114[i].localScale=Vector3.one;cargo114[i].position=Floor4(3.7f+i*1.25f,107);}
  }
  void CargoMove(){
   int id=act.EndsWith("A")?0:1;bool take=act.StartsWith("CargoTake");
   var crate=cargo114[id];
   Vector3 point=take?Floor4(3.7f+id*1.25f,107):Floor4(-5+id*1.25f,125);
   if(take){crate.gameObject.SetActive(true);crate.position=point;}
   bool close=At(point.x,point.z,2.3f);
   notice=take?(close?"E    Уменьшить груз "+(id+1):"Заберите груз у местных"):
    (close?"E    Вернуть размер и сдать груз "+(id+1):"Доставьте груз в соседнее поселение");
   if(!close||!Key(KeyCode.E)||leader!=1)return;
   if(!UseDevice(70))return;
   crate.localScale=take?Vector3.one*.09f:Vector3.one;
   crate.position=point;crate.gameObject.SetActive(!take);
   audioFx.PlayOneShot(Sample(take?"compress":"unfold"),.58f);
   if(!take){story.Credit(100000);cargoEarned114+=100000;audioFx.PlayOneShot(coin,.5f);}
   Do4(ChapterFour.Command.Use);
  }
 }
}
