using UnityEngine;
namespace Eteria {
public sealed class Traveller {
 public readonly Transform root,head,body,left,right,armL,armR;
 public readonly Transform blade;
 readonly Vector3 grip;
 readonly Vector3[] rest;
 readonly Transform[] joints;
 public Traveller(World world,string name){
  root=world.Actor(name);
  head=root.Find("head");body=root.Find("body");left=root.Find("legL");right=root.Find("legR");
  armL=root.Find("armL");armR=root.Find("armR");
  if(name=="Рейман"){blade=armR.Find("gear");grip=blade.localPosition;}
  joints=new[]{head,body,left,right,armL,armR};
  rest=new Vector3[joints.Length];
  for(int i=0;i<joints.Length;i++)rest[i]=joints[i].localPosition;
 }
 public void Pose(float phase,float stride,float duck,float leap,float attack,bool talking,bool afraid){
  if(blade!=null){body.localRotation=Quaternion.identity;blade.localRotation=Quaternion.identity;blade.localPosition=grip;}
  float swing=Mathf.Sin(phase)*stride;
  for(int i=0;i<joints.Length;i++)joints[i].localPosition=rest[i]-Vector3.up*(duck*.42f);
  left.localScale=right.localScale=new Vector3(1,1-duck*.49f,1);
  left.localRotation=Quaternion.Euler(swing+leap*24,0,0);
  right.localRotation=Quaternion.Euler(-swing-leap*28,0,0);
  armL.localRotation=Quaternion.Euler(-swing*.7f-(afraid?52:0),0,0);
  armR.localRotation=Quaternion.Euler(swing*.7f-attack*104-(afraid?42:0),0,0);
  head.localRotation=Quaternion.Euler(talking?Mathf.Sin(Time.time*9)*5:afraid?12:0,Mathf.Sin(Time.time*2)*4,0);
  if(afraid)body.localPosition+=Vector3.right*(.013f*Mathf.Sin(Time.time*38));
 }
}
}
