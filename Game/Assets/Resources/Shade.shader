Shader "Spring/Shade"{
 SubShader{
 Tags {"Queue"="Transparent-10"}
 ZWrite Off
 Blend DstColor Zero
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct A {float4 vertex:POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct O {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
 O vert(A i){UNITY_SETUP_INSTANCE_ID(i);O o;UNITY_INITIALIZE_OUTPUT(O,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.uv;return o;}
 fixed4 frag(O i):SV_Target{float2 p=abs(2*i.uv-1);float a=smoothstep(.14,1.,pow(pow(p.x,3)+pow(p.y,3),.3333));return lerp(.35,1.,a);}
 ENDCG
 }
}
}
