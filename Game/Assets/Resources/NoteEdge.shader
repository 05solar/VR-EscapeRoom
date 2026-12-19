Shader "Spring/NoteEdge" {
 SubShader {
  Tags { "Queue"="Transparent+2" "RenderType"="Transparent" }
  Pass {
   Cull Off ZWrite Off ZTest LEqual
   Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "UnityCG.cginc"
   struct Input { float4 vertex:POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Varyings { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
   Varyings vert(Input v) {
       UNITY_SETUP_INSTANCE_ID(v);
       Varyings o;
       UNITY_INITIALIZE_OUTPUT(Varyings,o);
       UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
       o.pos=UnityObjectToClipPos(v.vertex);
       o.uv=v.uv;
       return o;
   }
   fixed4 frag(Varyings i):SV_Target {
       // A 15 mm border surrounds the paper on the quad. Keep the stroke
       // legible in perspective, including notes lying flat on a table.
       float2 dist=abs(i.uv-.5)-.5*float2(.194/.224,.229/.259);
       float2 px=dist/max(fwidth(i.uv),.00001);
       float d=abs(max(px.x,px.y));
       float core=1-smoothstep(.65,1.65,d);
       float glow=(1-smoothstep(1,4.5,d))*(.38+.07*sin(4*_Time.y));
       float fade=saturate(1-max(abs(i.uv.x-.5),abs(i.uv.y-.5))*2);
       return fixed4(lerp(float3(.02,.36,1),float3(.106,.68,1),core),max(core,glow)*saturate(fade*9));
   }
   ENDCG
  }
 }
}
