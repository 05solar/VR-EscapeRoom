Shader "Spring/AlleyGlow"{
Properties{_Color("Light",Color)=(1,1,1,1)}
SubShader{
Tags{"Queue"="Transparent" "RenderType"="Transparent"}
Blend One One
ZWrite Off
Cull Off
Pass{
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
struct input{float4 p:POSITION;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct output{float4 p:SV_POSITION;float2 offset:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
float4 _Color;
output vert(input v){
 UNITY_SETUP_INSTANCE_ID(v);
 output o; UNITY_INITIALIZE_OUTPUT(output,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.p=UnityObjectToClipPos(v.p);
 o.offset=v.p.xy*2;
 return o;
}
fixed4 frag(output i):SV_Target{
 float k=saturate(1-length(i.offset));
 return float4(_Color.rgb*_Color.a*k*k*(.57+.43*k),0);
}
ENDCG
}}}
