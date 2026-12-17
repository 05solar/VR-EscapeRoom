Shader "Spring/Studio"{
Properties { _MainTex("Wall",2D)="white"{} }
SubShader { Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _MainTex;
struct Out { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
Out vert(appdata_base v){
    Out o;
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.texcoord.xy;
    return o;
}
fixed4 frag(Out i):SV_Target{
    float3 wall=tex2D(_MainTex,i.uv).rgb;
    float glow=1-smoothstep(.05,.64,length((i.uv-.5)*float2(1.25,1)));
    return float4(wall*float3(.31,.39,.46)*(.26+.84*glow),1);
}
ENDCG
}}}
