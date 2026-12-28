Shader "Eteria/ElevenGlass" {
 Properties { _Color("Tint",Color)=(0.3,0.8,0.9,0.35) _Glossiness("Gloss",Range(0,1))=0.65 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _Color; float _Glossiness;
   struct appdata { float4 vertex:POSITION; float3 normal:NORMAL; };
   struct v2f { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
   v2f vert(appdata v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.world=mul(unity_ObjectToWorld,v.vertex).xyz;o.normal=UnityObjectToWorldNormal(v.normal);return o;}
   fixed4 frag(v2f i):SV_Target {
    float3 N=normalize(i.normal),V=normalize(_WorldSpaceCameraPos-i.world);
    float fresnel=pow(1-saturate(abs(dot(N,V))),4);
    float3 H=normalize(V+normalize(float3(.3,.9,-.35)));
    float gloss=pow(saturate(abs(dot(N,H))),24+64*_Glossiness);
    float3 rgb=lerp(_Color.rgb,float3(.85,.96,1),fresnel*.65)+gloss*.3;
    return float4(rgb,saturate(_Color.a+fresnel*.24));
   }
   ENDCG
  }
 }
 Fallback Off
}