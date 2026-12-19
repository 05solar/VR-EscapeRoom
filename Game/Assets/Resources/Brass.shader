Shader "Spring/Brass"{
Properties{ _Color("Tint",Color)=(1,1,1,1) _Polish("Polish",Float)=1 }
SubShader{ Pass{
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
struct input{float4 pos:POSITION;float3 normal:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID};
struct output{float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO};
float4 _Color;float _Polish;
output vert(input v){
 UNITY_SETUP_INSTANCE_ID(v);output o;UNITY_INITIALIZE_OUTPUT(output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(v.pos);o.n=UnityObjectToWorldNormal(v.normal);o.p=v.pos.xyz;return o;
}
float noise(float2 p){float3 t=frac(p.xyx*float3(.103,.113,.093));t+=dot(t,t.yzx+33.33);return frac((t.x+t.y)*t.z);}
fixed4 frag(output i):SV_Target{
 float3 n=normalize(i.n),v=float3(0,0,-1);
 float3 l=normalize(float3(-.43,.79,-.54)),r=reflect(-v,n);
 float3 base=_Color.rgb;
 float grain=noise(floor(i.p.xy*510))-.5;
 float brush=noise(floor(i.p.xy*float2(9,580)))-.5;
 float rim=pow(1-saturate(abs(n.z)),2.7);
 float3 c=base*(.53+.63*saturate(dot(n,l))+.12*brush+.07*grain+.18*n.y);
 float gloss=.41*pow(saturate(dot(n,normalize(l+v))),24)+.24*pow(saturate(dot(r,normalize(float3(.75,.14,-.64)))),10);
 c+=_Polish*((base+.32)*(gloss+.43*rim)+float3(.23,.32,.38)*smoothstep(.72,.96,r.y));
 return float4(c,1);
}
ENDCG
}}}
