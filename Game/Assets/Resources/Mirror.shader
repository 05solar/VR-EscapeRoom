Shader "Spring/BathroomMirror" {
 Properties { _MainTex ("Left",2D)="black"{} _RightTex ("Right",2D)="black"{} }
 SubShader { Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 struct Input {float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Output {float4 pos:SV_POSITION;float2 uv:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO};
 sampler2D _MainTex,_RightTex;
 Output vert(Input v){
    UNITY_SETUP_INSTANCE_ID(v);
    Output o;UNITY_INITIALIZE_OUTPUT(Output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.uv=v.vertex.xy+.5;
    return o;
 }
 fixed4 frag(Output i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float3 c=tex2D(_MainTex,i.uv).rgb;
    #if defined(USING_STEREO_MATRICES)
      if(unity_StereoEyeIndex==1)c=tex2D(_RightTex,i.uv).rgb;
    #endif
    float2 edge=min(i.uv,1-i.uv);
    float rim=1-smoothstep(0,.012,min(edge.x,edge.y));
    return float4(c*float3(.948,.98,.993)+float3(.009,.016,.019)+rim*.14,1);
 }
 ENDCG
 }}
}
