Shader "Eteria/Horizon" {
 SubShader {
 Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
 Cull Off ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f { float4 pos:SV_POSITION;float3 ray:TEXCOORD0; };
 v2f vert(float4 vertex:POSITION){
  v2f o;o.pos=UnityObjectToClipPos(vertex);o.ray=vertex.xyz;return o;
 }
 float _Dusk,_Storm,_Night,_Lightning;float4 _RpgSolar,_RpgLunar;
 float hash21(float2 p){
  float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);
 }
 float noise2D(float2 p){
  float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
  return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
 }
 half4 frag(v2f i):SV_Target{
  float3 d=normalize(i.ray);
  float h=saturate(d.y);
  float2 p=d.xz/(h+.08)*1.9+_Time.y*.003;
  float cloud=noise2D(p)*.52+noise2D(p*2.23)*.26+noise2D(p*4.73)*.14+noise2D(p*11.8)*.08;
  float3 top=lerp(float3(.12,.33,.61),float3(.17,.17,.36),_Dusk);
  float3 sky=lerp(unity_FogColor.rgb,top,saturate(pow(h,.62)*1.32));
  sky=lerp(sky,lerp(float3(.94,.94,.96),float3(1,.67,.52),_Dusk),smoothstep(.48,.77,cloud)*smoothstep(.01,.17,h)*.73);
  float sun=saturate(dot(d,normalize(float3(-.28,.23,1))));
  sky+=_Dusk*float3(1,.61,.22)*(.36*pow(sun,32)+.53*pow(sun,330)+2*smoothstep(.9997,.99986,sun));
  float2 flow=d.xz/(h+.18)*2.5+_Time.y*float2(.027,.009);
  float layers=.54*noise2D(flow)+.28*noise2D(flow*2.4)+.12*noise2D(flow*5.24)+.06*noise2D(flow*13);
  float3 grey=lerp(float3(.113,.15,.205),float3(.48,.54,.61),smoothstep(.22,.76,layers));
  grey+=.24*_Lightning*smoothstep(.23,.75,layers);
  sky=lerp(sky,lerp(unity_FogColor.rgb,grey,smoothstep(.0,.25,h)),_Storm);
  sky=lerp(sky,float3(.026,.064,.083)+.074*cloud,_Night);
  float ss=saturate(dot(d,_RpgSolar.xyz)),ms=saturate(dot(d,_RpgLunar.xyz));sky+=_RpgSolar.w*step(.0,_RpgSolar.y)*(1-_Storm*.8)*float3(1,.88,.59)*(.16*pow(ss,48)+1.35*smoothstep(.9995,.9998,ss));sky+=_RpgLunar.w*step(.0,_RpgLunar.y)*_Night*(1-_Storm*.75)*float3(.68,.80,1)*(.12*pow(ms,120)+.85*smoothstep(.9997,.99988,ms));
  return half4(sky,1);
 }
 ENDCG
 }
 }
}
