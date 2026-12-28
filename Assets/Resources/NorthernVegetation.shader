Shader "Eteria/NorthernVegetation" {
 SubShader{Tags{"RenderType"="Opaque"} Cull Off LOD 180
 CGPROGRAM
 #pragma target 3.0
 #pragma surface surf Standard vertex:wind addshadow
 struct Input{float4 color:COLOR;float3 worldPos;};
 void wind(inout appdata_full v){
  float3 wp=mul(unity_ObjectToWorld,v.vertex).xyz;float w=saturate(v.texcoord.y);
  v.vertex.x+=w*.10*sin(wp.x*.61+wp.z*.43+_Time.y*2.0);
  v.vertex.z+=w*.045*cos(wp.z*.83-wp.x*.26+_Time.y*1.7);
 }
 void surf(Input i,inout SurfaceOutputStandard o){o.Albedo=max(.018,i.color.rgb)*.93;o.Metallic=0;o.Smoothness=.17;o.Occlusion=.85;}
 ENDCG
 }Fallback "Diffuse" }