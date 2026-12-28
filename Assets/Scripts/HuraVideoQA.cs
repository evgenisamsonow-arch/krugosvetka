#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 public static void RunHuraVideo(){EditorSceneManager.OpenScene("Assets/Eteria.unity");SessionState.SetBool("HuraVideo",true);EditorApplication.EnterPlaymode();}
 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]static void StartHuraVideo(){
  if(!SessionState.GetBool("HuraVideo",false))return;SessionState.SetBool("HuraVideo",false);
  Application.logMessageReceived+=(m,t,k)=>{if((k==LogType.Error||k==LogType.Exception)&&t.Contains("Eteria."))EditorApplication.delayCall+=()=>EditorApplication.Exit(2);};
  var g=UnityEngine.Object.FindFirstObjectByType<EteriaGame>();g.StartCoroutine(g.HuraVideo());
 }
 IEnumerator HuraVideo(){
  while(!loaded)yield return null;StartDrill();huraPreview=true;leader=1;EnterArea(0,32);turn=heading=0;yield return null;yield return null;
  if(!BeginHuraRift())throw new System.Exception("HURA capture start failed");
  string dir=Path.GetFullPath("../VideoFrames");Directory.CreateDirectory(dir);
  var rt=new RenderTexture(960,540,24);var tex=new Texture2D(960,540,TextureFormat.RGB24,false);var old=cam.targetTexture;var active=RenderTexture.active;
  bool didClose=false;for(int i=0;i<216;i++){
   float t=i/24f;while(huraRift.Active&&huraRift.Age<t)yield return null;
   if(!didClose&&t>=7.2f){huraRift.Close();didClose=true;}
   cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,960,540),0,0);tex.Apply();
   File.WriteAllBytes(Path.Combine(dir,"frame"+i.ToString("D4")+".png"),ImageConversion.EncodeToPNG(tex));cam.targetTexture=old;RenderTexture.active=active;yield return null;
  }
  Destroy(rt);Destroy(tex);huraRift.Clear();huraPreview=false;sparring=false;ResetGame();menu=true;Debug.Log("HURA VIDEO COMPLETE 216 frames");EditorApplication.delayCall+=()=>EditorApplication.Exit(0);
 }
}}
#endif