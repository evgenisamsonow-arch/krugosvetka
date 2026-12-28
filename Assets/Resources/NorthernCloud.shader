Shader "Eteria/NorthernCloud" { Properties{_Color("Cloud",Color)=(.9,.94,.98,.5)}
 SubShader{Tags{"Queue"="Transparent-4" "RenderType"="Transparent"} Cull Back ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass{CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Color;
 struct v{float4 p:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1;};
 v vert(appdata_base a){v o;o.p=UnityObjectToClipPos(a.vertex);o.w=mul(unity_ObjectToWorld,a.vertex).xyz;o.n=UnityObjectToWorldNormal(a.normal);return o;}
 float noise(float3 p){return sin(p.x)*sin(p.y)*sin(p.z);}
 fixed4 frag(v i):SV_Target{float3 d=normalize(_WorldSpaceCameraPos-i.w),n=normalize(i.n);
 float edge=saturate(dot(n,d));float x=noise(i.w*.35+_Time.y*.055)*.45+noise(i.w*.81-_Time.y*.035)*.22+noise(i.w*1.7)*.08+.5;
 float alpha=saturate((edge-.12)*2.25)*saturate(x+.2)*_Color.a;
 float3 c=_Color.rgb*(.76+.23*saturate(n.y+.4)+.12*x);return float4(c,alpha);}
 ENDCG} }Fallback Off }