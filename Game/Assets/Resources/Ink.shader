Shader "Spring/Ink" {
Properties { _MainTex ("Font",2D)="white"{} }
SubShader {
 Tags {"Queue"="Transparent"}
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 struct A {float4 v:POSITION;float2 uv:TEXCOORD0;fixed4 c:COLOR;UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct B {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;fixed4 c:COLOR;UNITY_VERTEX_OUTPUT_STEREO};
 B vert(A a){UNITY_SETUP_INSTANCE_ID(a);B o;UNITY_INITIALIZE_OUTPUT(B,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);o.pos=UnityObjectToClipPos(a.v);o.c=a.c;o.uv=a.uv;return o;}
 fixed4 frag(B i):SV_Target{return fixed4(i.c.rgb,i.c.a*tex2D(_MainTex,i.uv).a);}
 ENDCG
 }
}
}
