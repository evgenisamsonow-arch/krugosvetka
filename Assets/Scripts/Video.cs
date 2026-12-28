using UnityEngine;
namespace Eteria {
public partial class EteriaGame {
 bool fullDetail;
 int nativeW,nativeH;
 void SetupDisplay(){
  nativeW=Display.main.systemWidth;
  nativeH=Display.main.systemHeight;
  QualitySettings.anisotropicFiltering=AnisotropicFiltering.ForceEnable;
  fullDetail=PlayerPrefs.GetInt("Eteria32.Full",1)!=0;
  SetResolution();
 }
 void SetResolution(){
  // Preserve the monitor aspect ratio even on ultrawide screens.
  if(nativeW<1||nativeH<1)return;
  int h=Mathf.Min(nativeH,fullDetail?2160:1080);
  int w=Mathf.RoundToInt(h*(float)nativeW/nativeH);
  QualitySettings.globalTextureMipmapLimit=fullDetail?0:1;
  if(!Application.isEditor)Screen.SetResolution(w,h,FullScreenMode.FullScreenWindow);
 }
 void ToggleDetail(){
  fullDetail=!fullDetail;SetResolution();
  PlayerPrefs.SetInt("Eteria32.Full",fullDetail?1:0);PlayerPrefs.Save();
  videoUntil=Time.unscaledTime+3;
 }
 float videoUntil;
 string VideoText()=>"F9    "+Screen.width+" × "+Screen.height+"    /    Текстуры "+(fullDetail?"4K":"2K");
}
}
