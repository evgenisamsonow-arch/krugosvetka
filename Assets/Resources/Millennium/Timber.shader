Shader "Eteria/Millennium" {
 Properties {
  _MainTex("Albedo",2D)="white"{}
  _Color("Tint",Color)=(1,1,1,1)
  _Metal("Metal",Range(0,1))=0
  _House("Architecture",Float)=1
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Cull Off
  CGPROGRAM
  #pragma surface surf Standard fullforwardshadows addshadow
  #pragma target 3.5
  sampler2D _MainTex;
  half4 _Color,_Day;
  half _Rain,_Metal;
  struct Input {float2 uv_MainTex; float3 worldPos;};
  void surf(Input i,inout SurfaceOutputStandard o){
   half3 albedo=tex2D(_MainTex,i.uv_MainTex).rgb*_Color.rgb;
   half wet=_Rain*smoothstep(3.1,6.3,i.worldPos.y);
   o.Albedo=albedo*_Day.rgb*(1-.18*wet);
   o.Metallic=_Metal;
   o.Smoothness=.24+.48*_Metal+.24*wet;
   o.Alpha=1;
  }
  ENDCG
 }
 Fallback "Eteria/Direct"
}
