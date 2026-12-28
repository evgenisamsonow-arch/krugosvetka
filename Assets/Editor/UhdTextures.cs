using UnityEditor;
using UnityEngine;
public sealed class UhdTextures:AssetPostprocessor {
 void OnPreprocessTexture(){
  if(assetPath=="Assets/Resources/north_chart.png"||assetPath=="Assets/Resources/relay_chart.png"){
   var map=(TextureImporter)assetImporter;
   map.maxTextureSize=2048;map.mipmapEnabled=false;map.npotScale=TextureImporterNPOTScale.None;
   map.wrapMode=TextureWrapMode.Clamp;map.textureCompression=TextureImporterCompression.Uncompressed;
   return;
  }
  if(!assetPath.StartsWith("Assets/Resources/")||!assetPath.EndsWith(".jpg"))return;
  var src=(TextureImporter)assetImporter;
  src.textureType=TextureImporterType.Default;
  src.sRGBTexture=!assetPath.EndsWith("_nor_gl.jpg")&&!assetPath.Contains("/Trim/");
  src.maxTextureSize=4096;
  src.mipmapEnabled=true;
  src.isReadable=false;
  src.filterMode=FilterMode.Trilinear;
  src.anisoLevel=8;
  src.textureCompression=TextureImporterCompression.CompressedHQ;
 }
}
