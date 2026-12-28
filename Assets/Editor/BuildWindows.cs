using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Eteria;

public static class BuildWindows {
 [MenuItem("Eteria/Build Windows x64")]
 public static void Run(){
  const string path="Assets/Eteria.unity";
  if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))
   throw new InvalidOperationException("Windows Build Support (Mono) is required.");
  var scene=EditorSceneManager.OpenScene(path);
  if(!scene.IsValid()||UnityEngine.Object.FindFirstObjectByType<EteriaGame>()==null)
   throw new InvalidOperationException("Eteria scene could not be loaded");
  foreach(string key in new[]{"world","layout","ages","grove","grove_map","errands","road","road_layout","story","chapter4","chapter11","passage","valley","valley_layout","journey","reach_layout","reach","profile","relay","relay_profile","relay_layout","service","service_layout","crossing","crossing_layout","Millennium/house","Millennium/finishes"})
   if(!Resources.Load<TextAsset>(key))throw new InvalidOperationException("Missing "+key);
  if(!Resources.Load<Texture2D>("Trim/onyx"))throw new InvalidOperationException("Missing dragon scales");
  if(!Resources.Load<Texture2D>("north_chart")||!Resources.Load<Texture2D>("relay_chart"))throw new InvalidOperationException("Missing terrain chart");
  foreach(string name in new[]{"Eteria","Direct","Horizon","Sigil","Weather","RuneInk","Veil","Cascade","Millennium/Timber","Millennium/Window","ElevenGlass","HuraRiftVolume","HuraRiftLens","HuraRiftParticles","HuraRiftBolt","HuraRiftBloom","NorthernWater","NorthernGround","NorthernCloud","NorthernVegetation"}){
   var shader=Resources.Load<Shader>(name);
   if(!shader||ShaderUtil.ShaderHasError(shader))
    throw new InvalidOperationException("Missing or invalid shader: "+name);
  }
  foreach(string cue in new[]{"ritual","breakwave","deflect","camp","portal","dragon","wing","timber","kindle","compress","unfold","cataract","scanner","clasp","two_tones","turbines","scree","downdraft","gimbal","grille","terminal","rung","servos","speaker","coupling","insulator","seepage","overload","contact_wave","veil_open","ash_wind","magnetic","air_brake","track_alert"})
   if(!Resources.Load<AudioClip>("Audio/"+cue))throw new InvalidOperationException("Missing magic sound: "+cue);
  foreach(var jpg in Directory.GetFiles("Assets/Resources","*.jpg")){
   var pathInProject=jpg.Replace((char)92,'/');
   var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(pathInProject);
   if(!texture||texture.width!=4096||texture.height!=4096)
    throw new InvalidOperationException("4K import failed: "+pathInProject);
  }
  var finishes=JsonUtility.FromJson<Millennium.Palette>(Resources.Load<TextAsset>("Millennium/finishes").text);
  foreach(var p in finishes.items)
   if(!string.IsNullOrEmpty(p.texture)&&!Resources.Load<Texture2D>("Millennium/"+p.texture))
    throw new InvalidOperationException("Missing house texture "+p.texture);
  PlayerSettings.defaultIsNativeResolution=true;
  PlayerSettings.bundleVersion="11.10";
  PlayerSettings.productName="Krugosvetka 11.10";
  PlayerSettings.companyName="Eteria";
  PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
  PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
  bool instrumented=Array.IndexOf(Environment.GetCommandLineArgs(),"-testPlayer115")>=0;
  if(instrumented&&!File.Exists("Assets/Scripts/OpenWorldProbe.cs"))throw new InvalidOperationException("Missing test runner");
  bool huraQA=Array.IndexOf(Environment.GetCommandLineArgs(),"-testHuraPlayer")>=0;string output=(huraQA?"Build/Hura-test-only-":instrumented?"Build/Test-only-":"Build/Windows-11.10-")+DateTime.Now.ToString("yyyyMMdd-HHmmss");
  Directory.CreateDirectory(output);
  Debug.Log("ETERIA WINDOWS "+Path.GetFullPath(output));
  var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
   extraScriptingDefines=huraQA?new[]{"ETERIA_HURA_QA"}:instrumented?new[]{"ETERIA_INPUT_TEST"}:Array.Empty<string>(),
   scenes=new[]{path},locationPathName=output+"/Krugosvetka.exe",
   target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
  if(report.summary.result!=BuildResult.Succeeded)throw new Exception(report.summary.result.ToString());
 }
}

