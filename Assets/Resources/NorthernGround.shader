Shader "Eteria/NorthernGround" {
 Properties {_Soil("Soil",2D)="white"{} _Rock("Rock",2D)="white"{} _Mud("Mud",2D)="white"{} _EarthNormal("Earth normal",2D)="bump"{} _RockNormal("Rock normal",2D)="bump"{}}
 SubShader {Tags{"RenderType"="Opaque"} LOD 220
 CGPROGRAM
 #pragma surface surf Standard fullforwardshadows
 #pragma target 3.0
 sampler2D _Soil,_Rock,_Mud,_EarthNormal,_RockNormal;
 struct Input{float3 worldPos;float4 color:COLOR;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 void surf(Input i,inout SurfaceOutputStandard o){
 float2 p=i.worldPos.xz;
 float salt=saturate(1-length((p-float2(100,11965))/float2(84,87)));
 float alpine=saturate(1-length((p-float2(685,12550))/float2(100,110)));
 float canyon=saturate(1-length((p-float2(350,12245))/float2(95,83)));
 float wet=saturate(1-length((p-float2(530,12388))/float2(95,93)));
 float n=sin(p.x*.089+p.y*.065)*sin(p.y*.109-p.x*.052)*.5+.5;
 float rough=saturate(.32+.45*n+.51*canyon+.7*alpine+.35*wet);
 float2 uv=p*.21;float3 soil=tex2D(_Soil,uv).rgb,rock=tex2D(_Rock,uv*.86).rgb,mud=tex2D(_Mud,uv*1.17).rgb;
 float3 tex=lerp(soil,rock,rough);tex=lerp(tex,mud,wet*.35);
 float grey=dot(rock,float3(.30,.55,.15));float3 saltColor=lerp(float3(.60,.64,.67),float3(.70,.72,.73),grey);
 tex=lerp(tex,saltColor,smoothstep(.06,.72,salt));
 float3 tint=lerp(i.color.rgb,float3(.94,.96,.98),salt*.22);
 o.Albedo=saturate(tint*lerp(.43,.96,tex)*(.83+.17*n));
 o.Normal=normalize(lerp(UnpackNormal(tex2D(_EarthNormal,uv)),UnpackNormal(tex2D(_RockNormal,uv*.86)),rough));
 o.Metallic=.015+salt*.045;o.Smoothness=.13+.46*salt+.17*wet;o.Occlusion=.93;
 }
 ENDCG
 }
 Fallback "Diffuse"
}