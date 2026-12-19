Shader "Spring/CRT"{
Properties{_MainTex("Studio",2D)="black"{}}
SubShader{Pass{
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
sampler2D _MainTex;
struct input{float4 pos:POSITION;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct output{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
output vert(input v){
 UNITY_SETUP_INSTANCE_ID(v);output o;UNITY_INITIALIZE_OUTPUT(output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(v.pos);o.uv=v.pos.xy+.5;return o;
}
fixed4 frag(output i):SV_Target{
 float2 p=i.uv*2-1;
 float2 uv=.5+p*(.48+.019*dot(p,p));
 float3 col=tex2D(_MainTex,uv).rgb;
 float y=dot(col,float3(.26,.61,.13));
 col=lerp(col,y*float3(.86,1,1.07),.28);
 float lines=1-.065*cos(uv.y*690);
 float grain=frac(sin(dot(floor(uv*420),float2(17.23,52.21))+floor(_Time.y*15))*9231)-.5;
 float vignette=1-.20*dot(p,p);
 return float4(col*lines*vignette*1.13+float3(.014,.032,.035)+grain*.029,1);
}
ENDCG
}}}
