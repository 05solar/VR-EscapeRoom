Shader "Spring/Spray"{
SubShader{ Tags{"Queue"="Transparent" "RenderType"="Transparent"}
Pass{ ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
struct app{float4 pos:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct vary{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
vary vert(app a){UNITY_SETUP_INSTANCE_ID(a);vary o;UNITY_INITIALIZE_OUTPUT(vary,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.pos=UnityObjectToClipPos(a.pos);o.uv=a.uv;return o;}
fixed4 frag(vary i):SV_Target{
 float drop=frac(sqrt(i.uv.y+.03)*13-_Time.y*(13+frac(i.uv.x*.645)*5)+i.uv.x*.383);
 return float4(.74,.91,.99,.065+.45*smoothstep(.53,.99,drop));
}
ENDCG
}}}
