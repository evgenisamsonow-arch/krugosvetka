Shader "Eteria/Millennium glass" {
 Properties { _Color("Tint",Color)=(.35,.59,.66,1) }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
  Pass {
   Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   half4 _Color;
   struct App {float4 pos:POSITION;float3 n:NORMAL;};
   struct Pixel {float4 pos:SV_POSITION;float3 eye:TEXCOORD0;float3 n:TEXCOORD1;};
   Pixel vert(App v){
    Pixel o;
    o.pos=UnityObjectToClipPos(v.pos);
    o.n=UnityObjectToWorldNormal(v.n);
    o.eye=UnityWorldSpaceViewDir(mul(unity_ObjectToWorld,v.pos).xyz);
    return o;
   }
   half4 frag(Pixel i):SV_Target {
    float3 view=normalize(i.eye),n=normalize(i.n);
    half rim=pow(1-saturate(abs(dot(n,view))),4);
    half sky=saturate(.32+reflect(-view,n).y);
    return half4(_Color.rgb*(.39+.51*sky)+.18*rim,.105+.26*rim);
   }
   ENDCG
  }
 }
}
