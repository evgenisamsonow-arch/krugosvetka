using UnityEngine;

namespace Eteria {
 public partial class EteriaGame {
  // XI: use the clear platform between the station wall and the train.
  // Separate first pair, shooters and the last two attackers by depth.
  static readonly Vector2[] raidPosts={
   new Vector2(1,11496.5f),new Vector2(3,11496.5f),
   new Vector2(1,11506),new Vector2(3,11506),
   new Vector2(1,11501),new Vector2(3,11501)
  };

  bool RaidSupport(Vector2 p){
   if(!world.Clear(p.x,p.y))return false;
   float y=Relief.Height(p.x,p.y);
   var foot=new Vector3(p.x,y,p.y);
   if(!Physics.Raycast(foot+Vector3.up*.5f,Vector3.down,out var support,.7f,1<<8,QueryTriggerInteraction.Ignore)
      ||support.normal.y<.8f||Mathf.Abs(support.point.y-y)>.12f)return false;
   if(Physics.CheckCapsule(foot+Vector3.up*.49f,foot+Vector3.up*1.42f,.405f,768,QueryTriggerInteraction.Ignore))return false;
   // Even when its support collider is disabled after docking, the car body is solid.
   if(carFloor&&carFloor.transform.parent.gameObject.activeInHierarchy){
    var local=carFloor.transform.InverseTransformPoint(foot)-carFloor.center;
    if(Mathf.Abs(local.x)<carFloor.size.x*.5f+.5f&&Mathf.Abs(local.z)<carFloor.size.z*.5f+.5f)return false;
   }
   return true;
  }

  bool RaidClearPost(Vector2 p,int i){
   if((Here-p).sqrMagnitude<1.65f*1.65f)return false;
   for(int j=0;j<i;j++){
    var other=elevenFoes[j];
    if(other!=null&&(other.at-p).sqrMagnitude<1.85f*1.85f)return false;
   }
   // Require continuous access from the cover point. Sight alone can pass over a hole.
   var cover=new Vector2(2,11492);
   int n=Mathf.Max(1,Mathf.CeilToInt(Vector2.Distance(cover,p)/.35f));
   for(int k=0;k<=n;k++)if(!RaidSupport(Vector2.Lerp(cover,p,k/(float)n)))return false;
   return !Physics.Linecast(World.Ground(cover.x,cover.y)+Vector3.up,
     World.Ground(p.x,p.y)+Vector3.up,768,QueryTriggerInteraction.Ignore);
  }

  Vector2 RaidPost(int i){
   Vector2 home=raidPosts[i];
   if(RaidClearPost(home,i))return home;
   for(int k=0;k<32;k++){
    float row=11494+2*(k/4);
    float column=.55f+(k%4)*.85f;
    Vector2 option=new Vector2(column,row);
    if(RaidClearPost(option,i))return option;
   }
   throw new System.InvalidOperationException("Нет доступного места для участника засады "+i);
  }

  bool RaidStep(Stalker actor,Vector2 p){
   if(!RaidSupport(p))return false;
   foreach(var other in elevenFoes){
    if(other==null||actor==other||!other.brain.Alive)continue;
    float next=(p-other.at).sqrMagnitude;
    if(next<1.1f*1.1f&&next<(actor.at-other.at).sqrMagnitude)return false;
   }
   return true;
  }

  void RaidDisarm(Stalker actor){
   if(eleven.Encounter==1&&!actor.brain.Alive&&actor.root){
    actor.root.gameObject.SetActive(false);
   }
  }

  void RaidGuide(){
   Stalker closest=threat;
   if(closest==null){
    float best=float.PositiveInfinity;
    foreach(var a in FightPool)if(LiveRoad(a)){
     float d=(Here-a.at).sqrMagnitude;
     if(d<best){best=d;closest=a;}
    }
   }
   if(closest!=null)destination=closest.at;
  }
 }
}
