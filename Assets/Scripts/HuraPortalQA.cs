#if UNITY_EDITOR || ETERIA_HURA_QA
using System;
using System.Collections;
using System.IO;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif
using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
#if UNITY_EDITOR
 public static void RunHuraQA(){
  foreach(string n in new[]{"HuraRiftVolume","HuraRiftLens","HuraRiftParticles","HuraRiftBolt","HuraRiftBloom"}){
   var s=Resources.Load<Shader>(n);if(!s||ShaderUtil.ShaderHasError(s))throw new Exception("HURA shader failed "+n);Debug.Log("HURA PASS shader "+n);}
  EditorSceneManager.OpenScene("Assets/Eteria.unity");SessionState.SetBool("HuraQA",true);EditorApplication.EnterPlaymode();
 }
#endif
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void StartHuraQA(){
#if UNITY_EDITOR
  if(!SessionState.GetBool("HuraQA",false))return;SessionState.SetBool("HuraQA",false);
#else
  if(Array.IndexOf(Environment.GetCommandLineArgs(),"-huraQA")<0)return;Application.runInBackground=true;
#endif
  Application.logMessageReceived+=(m,t,k)=>{if((k==LogType.Error||k==LogType.Exception)&&(t.Contains("Eteria.")||m.StartsWith("HURA")))ExitHuraQA(2);};
  var g=UnityEngine.Object.FindFirstObjectByType<EteriaGame>();g.StartCoroutine(g.HuraQA());
 }
 static void ExitHuraQA(int code){
#if UNITY_EDITOR
 EditorApplication.delayCall+=()=>EditorApplication.Exit(code);
#else
 Application.Quit(code);
#endif
 }
 void HuraShot(string n){
  string dir;
#if UNITY_EDITOR
 dir=Path.GetFullPath("../QA");
#else
 dir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","..","QA-Player"));
#endif
Directory.CreateDirectory(dir);var rt=new RenderTexture(1280,720,24);var old=cam.targetTexture;var active=RenderTexture.active;
  cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1280,720),0,0);tex.Apply();
  File.WriteAllBytes(Path.Combine(dir,n+".png"),ImageConversion.EncodeToPNG(tex));cam.targetTexture=old;RenderTexture.active=active;Destroy(tex);Destroy(rt);
 }
 IEnumerator HuraQA(){
  while(!loaded)yield return null;
  StartDrill();huraPreview=true;leader=1;EnterArea(0,32);turn=heading=0;zoom=6.4f;yield return null;yield return null;
  bool oldHDR=cam.allowHDR;var oldDepth=cam.depthTextureMode;
  if(!BeginHuraRift())throw new Exception("HURA OPEN failed on clear preview ground");
  for(int i=0;i<5;i++){
   float[] times={1f,2.6f,3.55f,5.35f,6.4f};
   while(huraRift.Age<times[i])yield return null;
   HuraShot("phase"+(i+1));Debug.Log("HURA PASS phase "+(i+1)+" t="+huraRift.Age);}
  if(!huraRift.Stable)throw new Exception("HURA stable state failed");
  float stamp=Time.realtimeSinceStartup;int frames=0;while(Time.realtimeSinceStartup-stamp<3){frames++;yield return null;}
  Debug.Log("HURA STABLE FPS "+frames/(Time.realtimeSinceStartup-stamp));
  huraRift.Cinematic=false;turn=heading=40;yield return null;HuraShot("stable_angle");turn=heading=0;huraRift.Cinematic=true;
  huraRift.Close();float closing=Time.realtimeSinceStartup;while(Time.realtimeSinceStartup-closing<.85f)yield return null;HuraShot("closing");
  while(huraRift.Active)yield return null;
  if(cam.allowHDR!=oldHDR||cam.depthTextureMode!=oldDepth)throw new Exception("HURA renderer state leak");
  Debug.Log("HURA PASS close and restore HDR/depth state");
  long mem=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();for(int i=0;i<2;i++){if(!BeginHuraRift())throw new Exception("HURA reopen failed");while(!huraRift.Stable)yield return null;huraRift.Close();while(huraRift.Active)yield return null;}
  Debug.Log("HURA PASS three open/close cycles");Debug.Log("HURA MEMORY before="+mem+" after="+UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());huraPreview=false;sparring=false;ResetGame();menu=true;Debug.Log("HURA QA COMPLETE");ExitHuraQA(0);
 }
}}
#endif