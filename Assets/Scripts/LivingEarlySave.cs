using UnityEngine;
namespace Eteria {
 public partial class EteriaGame {
  const string EarlyRpgKey="Eteria119.Early.";
  bool HasEarlyRpg=>PlayerPrefs.HasKey(EarlyRpgKey+"index");
  bool SaveEarlyRpg(){
   if(!RpgSafe||hike!=null||eleven!=null||openWalkToV||openLeg||!world.Clear(side,z))return false;
   string k=EarlyRpgKey;
   PlayerPrefs.SetInt(k+"index",story.Index);PlayerPrefs.SetInt(k+"money",story.Money);PlayerPrefs.SetInt(k+"charms",story.Charms);PlayerPrefs.SetInt(k+"correct",story.Correct);
   PlayerPrefs.SetInt(k+"read",story.Reading?1:0);PlayerPrefs.SetInt(k+"wrong",story.Wrong?1:0);PlayerPrefs.SetInt(k+"enemy",enemy);PlayerPrefs.SetInt(k+"hits",hits);PlayerPrefs.SetInt(k+"hero",leader);PlayerPrefs.SetInt(k+"hp",health);
   PlayerPrefs.SetInt(k+"four",four!=null?four.Index:-1);if(four!=null){PlayerPrefs.SetInt(k+"sheep",four.Sheep);PlayerPrefs.SetInt(k+"fed",four.Fed?1:0);PlayerPrefs.SetFloat(k+"age",four.Age);PlayerPrefs.SetInt(k+"cargo",cargoEarned114);}
   PlayerPrefs.SetFloat(k+"x",side);PlayerPrefs.SetFloat(k+"z",z);PlayerPrefs.SetString(k+"cleared",hunted.ToString());PlayerPrefs.SetInt(k+"excluded",arts.excluded);
   for(int i=0;i<7;i++)PlayerPrefs.SetFloat(k+"wait"+i,arts.left[i]);StoreWalkState(k);PlayerPrefs.Save();return true;
  }
  void ResumeEarlyRpg(){
   string k=EarlyRpgKey;ResetGame();
   if(!story.RestoreState(PlayerPrefs.GetInt(k+"index"),PlayerPrefs.GetInt(k+"money"),PlayerPrefs.GetInt(k+"charms"),PlayerPrefs.GetInt(k+"correct"),PlayerPrefs.GetInt(k+"read")!=0,PlayerPrefs.GetInt(k+"wrong")!=0)){menu=true;return;}
   int fi=PlayerPrefs.GetInt(k+"four",-1);
   if(fi>=0){StartFourth(true);if(!four.RestoreState(fi,PlayerPrefs.GetInt(k+"sheep"),PlayerPrefs.GetInt(k+"fed")!=0,PlayerPrefs.GetFloat(k+"age"))){ResetGame();menu=true;return;}
    valley.root.gameObject.SetActive(true);passage.Hide();PreparePhysicalWorld();cargoEarned114=PlayerPrefs.GetInt(k+"cargo");fourCaptionSeen=fi;ChapterCue();
   }
   var at=new Vector2(PlayerPrefs.GetFloat(k+"x"),PlayerPrefs.GetFloat(k+"z"));roads.Stream(at.y,RoadWorld.Area(at.y),fullDetail);Physics.SyncTransforms();if(!world.Clear(at.x,at.y)){Hint("Не удалось восстановить безопасную точку.");ResetGame();menu=true;return;}
   EnterArea(at.x,at.y);leader=Mathf.Clamp(PlayerPrefs.GetInt(k+"hero"),0,2);health=Mathf.Clamp(PlayerPrefs.GetInt(k+"hp",100),1,100);enemy=Mathf.Clamp(PlayerPrefs.GetInt(k+"enemy"),0,3);hits=Mathf.Clamp(PlayerPrefs.GetInt(k+"hits",3),1,3);
   long.TryParse(PlayerPrefs.GetString(k+"cleared","0"),out hunted);spells.RestoreExpedition(PlayerPrefs.GetFloat(k+"mana",100),PlayerPrefs.GetFloat(k+"heat",0),PlayerPrefs.GetFloat(k+"gold",0),PlayerPrefs.GetInt(k+"hot",0)!=0);RestoreWalkState(k);RestoreArts(k);menu=paused=false;
  }
 }
}