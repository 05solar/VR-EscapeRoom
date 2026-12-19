Shader "Spring/Etching" {
Properties { _MainTex("Print",2D)="white"{} _Crop("Cell",Vector)=(0,0,1,1) _Cut("Aperture",Vector)=(0,2,0,0) _Tint("Tint",Color)=(1,1,1,1) }
SubShader { Pass {
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
sampler2D _MainTex;
float4 _Crop,_Cut,_Tint;
struct Input {float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Output {float4 pos:SV_POSITION;float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO};
Output vert(Input v){
 UNITY_SETUP_INSTANCE_ID(v);Output o; UNITY_INITIALIZE_OUTPUT(Output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.vertex.xy+.5;return o;
}
fixed4 frag(Output i):SV_Target{
 float2 p=i.uv-.5;
 float rad=length(p);
 clip(min(_Cut.y-rad,rad-_Cut.x));
 float2 uv=i.uv;
 if(_Cut.z>0)uv.x+=sin(uv.y*18+_Time.y*1.5)*_Cut.z;
 float3 c=tex2D(_MainTex,_Crop.xy+uv*_Crop.zw).rgb;
 if(_Cut.w>0){
    float border=1-smoothstep(.005,.012,abs(rad-_Cut.w));
    c=lerp(c,float3(.98,.78,.45),border);
 }
 return float4(c*_Tint.rgb,1);
}
ENDCG
}}}
