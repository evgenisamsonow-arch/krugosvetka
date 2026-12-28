#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 public static void RunNorthQA(){
  foreach(string key in new[]{"NorthernGround","NorthernWater","NorthernCloud","NorthernVegetation"}){var s=Resources.Load<Shader>(key);if(!s||ShaderUtil.ShaderHasError(s))throw new Exception("NORTH-QA shader "+key);Debug.Log("NORTH-QA PASS shader "+key);}
  EditorSceneManager.OpenScene("Assets/Eteria.unity");SessionState.SetBool("NorthQA",true);EditorApplication.EnterPlaymode();
 }
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void StartNorthQA(){
  if(!SessionState.GetBool("NorthQA",false))return;SessionState.SetBool("NorthQA",false);
  Application.logMessageReceived+=(m,t,k)=>{if((k==LogType.Error||k==LogType.Exception)&&(t.Contains("Eteria.")||m.StartsWith("NORTH-QA")))EditorApplication.delayCall+=()=>EditorApplication.Exit(2);};
  var g=UnityEngine.Object.FindFirstObjectByType<EteriaGame>();g.StartCoroutine(g.NorthQA());
 }
 void NorthShot(string name,Vector3 eye,Vector3 target){
  var dir=Path.GetFullPath("../QA-North");Directory.CreateDirectory(dir);
  var oldPos=cam.transform.position;var oldRot=cam.transform.rotation;var old=cam.targetTexture;var active=RenderTexture.active;
  var rt=new RenderTexture(1280,720,24);cam.transform.position=eye;cam.transform.LookAt(target);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
  var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();File.WriteAllBytes(Path.Combine(dir,name+".png"),ImageConversion.EncodeToPNG(tex));
  cam.targetTexture=old;cam.transform.position=oldPos;cam.transform.rotation=oldRot;RenderTexture.active=active;Destroy(tex);Destroy(rt);
 }
 IEnumerator NorthQA(){
  while(!loaded)yield return null;StartEleven();yield return null;yield return null;
  int unsupported=0,overroute=0;foreach(var o in dressingRecords){if(float.IsNaN(o.bounds.min.y)||o.bounds.min.y>o.support.y+.18f)unsupported++;if(o.zone!=6&&o.solid&&o.route<5.5f)overroute++;}
  Debug.Log("NORTH-QA placed="+dressingRecords.Count+" unsupported="+unsupported+" route="+overroute);
  if(unsupported>0||overroute>0)throw new Exception("NORTH-QA unsupported or road intrusions");
  for(int i=0;i<6;i++)if(dressingCount[i]<35)throw new Exception("NORTH-QA insufficient zone "+i+" count="+dressingCount[i]);
  float[] dx={12,-12,-12,-8,-7,4},dz={24,-8,1,-20,-21,-9};
  for(int r=0;r<6;r++){
   NorthAtmosphere(r);Vector3 target=World.Ground(ElevenLand.OriginX(r)+dx[r],ElevenLand.OriginZ(r)+dz[r])+Vector3.up*1.3f;
   Vector3 eye=target+V(-15,10,-19);
   NorthShot("zone"+r+"_ground",eye,target);NorthShot("zone"+r+"_overview",target+V(-33,24,-40),target);
   Debug.Log("NORTH-QA PASS zone "+r+" objects "+dressingCount[r]);yield return null;
  }
  // Confirm epilogue objects remain invisible before the authored final mark.
  if(epilogueDressing&&epilogueDressing.gameObject.activeSelf)throw new Exception("NORTH-QA early epilogue assets");
  if(dressingCount[6]<3)throw new Exception("NORTH-QA epilogue missing props");Debug.Log("NORTH-QA PASS epilogue gated, objects "+dressingCount[6]);
  Debug.Log("NORTH-QA MEMORY "+UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()+" bytes graphics "+UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver());
  Physics.SyncTransforms();int pass=0;for(int lane=-3;lane<=3;lane++)for(float z=12540;z<=12563;z+=.25f){if(!world.Clear(685+lane*.5f,z))throw new Exception("NORTH-QA plateau lane blocked "+lane+" "+z);pass++;}Debug.Log("NORTH-QA final plateau support clearance "+pass+" samples");Debug.Log("NORTH-QA COMPLETE");EditorApplication.delayCall+=()=>EditorApplication.Exit(0);
 }
}}
#endif