Shader "Eteria/HuraRiftParticles" {
 SubShader{
 Tags{"Queue"="Transparent+30" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass{
 CGPROGRAM
 #pragma target 4.5
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
 float3 _Center,_AxisRight,_AxisUp,_AxisForward,_CamRight,_CamUp;
 float _Age,_Energy,_Radius,_Mode,_Spread,_Collapse;
 float hash(float n){return frac(sin(n*127.1+31.7)*43758.5453);}
 struct vary{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 screen:TEXCOORD1;float eye:TEXCOORD2;float4 color:COLOR;float smoke:TEXCOORD3;};
 vary vert(uint vid:SV_VertexID){uint iid=vid/6;vid=vid%6;
  float idx=(float)iid+_Mode*977.;float h=hash(idx),h2=hash(idx+31.7),h3=hash(idx+79.2);
  float2 uv=vid==0||vid==3?float2(-1,-1):vid==1?float2(1,-1):vid==2||vid==4?float2(1,1):float2(-1,1);
  float phase=frac(h+_Age*(.11+h2*.29));float a=idx*2.399963+_Age*(.6+h3*.7)+phase*5.5;
  float radius=_Radius*(.32+(1-phase)*.92+.23*h2)*lerp(1.,.12,_Collapse);
  float3 p=_Center+_AxisRight*cos(a)*radius+_AxisUp*sin(a)*radius*lerp(1.15,1.,_Mode)+_AxisForward*(h3-.5)*_Spread*(.4+phase);
  float smoke=step(.28,h);
  float size=lerp(.009+.027*h2,.12+.21*phase,smoke)*_Radius*lerp(.5,1.,_Energy);
  p+=(uv.x*_CamRight+uv.y*_CamUp)*size;
  vary o;o.pos=UnityWorldToClipPos(p);o.uv=uv;o.screen=ComputeScreenPos(o.pos);o.eye=-UnityWorldToViewPos(p).z;
  float3 bright=lerp(float3(.65,.08,2.4),float3(2.6,2.35,3.1),step(.72,h2));
  float3 dark=lerp(float3(.008,.001,.013),float3(.075,.006,.21),h3);
  o.smoke=smoke;o.color=float4(lerp(bright,dark,smoke),sin(phase*3.14159)*_Energy*lerp(.9,.47,smoke));
  return o;
 }
 fixed4 frag(vary i):SV_Target{
 float r=length(i.uv);float grain=sin(i.uv.x*18.+sin(i.uv.y*9.)*3.)*sin(i.uv.y*14.+_Age*1.1);float f=smoothstep(1.,.12,r+i.smoke*grain*.09);clip(f-.007);
 float scene=LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture,UNITY_PROJ_COORD(i.screen)));
 float soft=max(.16,saturate((scene-i.eye)*4.));
 return float4(i.color.rgb,i.color.a*f*soft);
 }
 ENDCG
 }
 }
 Fallback Off
}