Shader "Eteria/Direct" {
 Properties {
  _House("Architecture",Float)=0
  _MainTex("Surface",2D)="white"{}
  _Color("Tint",Color)=(1,1,1,1)
  _Foliage("Cutout",Float)=0
  _Glow("Emission",Float)=0
  _Relief("Detail",Float)=0
 }
 SubShader {
  Tags { "RenderType"="Opaque" "Queue"="Geometry" }
  Pass {
   Cull Off ZWrite On ZTest LEqual
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float4 _MainTex_ST;
   half4 _Color;
   half _House,_Night,_Glow, _Foliage, _Relief;
   struct Vertex {
    float4 pos:POSITION;
    float3 normal:NORMAL;
    float2 uv:TEXCOORD0;
    half4 color:COLOR;
   };
   struct Pixel {
    float4 pos:SV_POSITION;
    float2 uv:TEXCOORD0;
    half3 pigment:TEXCOORD1;
    half light:TEXCOORD2;
   };
   Pixel vert(Vertex v){
    Pixel o;
    o.pos=UnityObjectToClipPos(v.pos);
    o.uv=TRANSFORM_TEX(v.uv,_MainTex);
    o.pigment=sqrt(saturate(v.color.rgb))*_Color.rgb;
    float3 n=UnityObjectToWorldNormal(v.normal);
    o.light=(.62+.46*saturate(dot(n,float3(.36,.80,-.48)))+.08*n.y)*(1-.36*_Night);
    return o;
   }
   half4 frag(Pixel i):SV_Target {
    half4 texel=tex2D(_MainTex,i.uv);
    if(_Foliage>.5)clip(texel.a-.38);
    half3 baseColor=i.pigment*(.42+.58*texel.rgb);
    if(_House>.5)baseColor=texel.rgb*_Color.rgb;
    if(_Relief>0)baseColor=lerp(i.pigment,texel.rgb,.72);
    return half4(saturate(baseColor*i.light+_Glow*i.pigment),1);
   }
   ENDCG
  }
 }
}
