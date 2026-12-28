Shader "Eteria/HuraRiftLens" {
 Properties {_Amount("Strength",Range(0,1))=.3 _Age("Age",Float)=0 _Opening("Opening",Float)=1 _Shock("Shock",Float)=0}
 SubShader {
 Tags{"Queue"="Transparent-20" "RenderType"="Transparent" "IgnoreProjector"="True"}
 GrabPass{"_HuraBackground"}
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass{CGPROGRAM
 #pragma target 3.0
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _HuraBackground;
 float _Amount,_Age,_Opening,_Shock;
 struct v2f{float4 p:SV_POSITION;float4 grab:TEXCOORD0;float2 uv:TEXCOORD1;};
 v2f vert(appdata_base v){v2f o;o.p=UnityObjectToClipPos(v.vertex);o.grab=ComputeGrabScreenPos(o.p);o.uv=v.texcoord.xy;return o;}
 fixed4 frag(v2f i):SV_Target{
 float2 p=i.uv*2.-1.;float r=length(p);float fall=saturate((1.-r)*5.);clip(fall-.01);
 float a=atan2(p.y,p.x+.0001);float wave=sin(a*11.+r*40.-_Age*8.)*.003+sin(r*25.+a*7.+_Age*5.)*.004;
 float shock=exp(-pow((r-_Shock)*17.,2.))*step(.001,_Shock)*step(_Shock,.98);
 float2 offset=(p/(.17+r))*(wave*_Amount+shock*.025);
 float4 q=i.grab;q.xy+=offset*q.w;
 float3 c=tex2Dproj(_HuraBackground,UNITY_PROJ_COORD(q)).rgb;
 return float4(c,fall*saturate(.75*_Amount+shock*.5));
 }
 ENDCG}
 }
 Fallback Off
}