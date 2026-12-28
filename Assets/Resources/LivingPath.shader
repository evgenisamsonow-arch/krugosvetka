Shader "Eteria/LivingPath" {
 Properties { _MainTex ("Ground",2D)="white"{} }
 SubShader {
 Tags {"Queue"="Transparent-10" "RenderType"="Transparent" }
 LOD 150
 Cull Off ZWrite Off
 CGPROGRAM
 #pragma surface surf Lambert alpha:fade
 sampler2D _MainTex;
 struct Input {float2 uv_MainTex;float3 worldPos;};
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 void surf(Input IN,inout SurfaceOutput o){
  float2 w=IN.worldPos.xz*.7;
  float3 tex=tex2D(_MainTex,w).rgb;
  float grit=hash(floor(IN.worldPos.xz*18));
  float edge=min(IN.uv_MainTex.x,1-IN.uv_MainTex.x);
  o.Albedo=lerp(float3(.38,.30,.20),tex*.88,.55)+grit*.045;
  o.Alpha=smoothstep(.015,.19,edge+grit*.045)*.97;
 }
 ENDCG
 }
 Fallback "Transparent/Diffuse"
}