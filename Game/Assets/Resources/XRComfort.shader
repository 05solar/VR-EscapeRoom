Shader "Spring/XRComfort" {
 Properties {
    _Blackout ("Transition", Range(0,1)) = 0
    _Shade ("Peripheral dimming", Range(0,1)) = 0
 }
 SubShader {
 Tags {"Queue"="Overlay+80" "RenderType"="Transparent" "IgnoreProjector"="True"}
 Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 float _Blackout,_Shade;
 struct Input { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct Output { float4 pos:SV_POSITION; float3 view:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
 Output vert(Input v){
    UNITY_SETUP_INSTANCE_ID(v);
    Output o;UNITY_INITIALIZE_OUTPUT(Output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.view=UnityObjectToViewPos(v.vertex);
    return o;
 }
 fixed4 frag(Output i):SV_Target{
    // View-space angles stay consistent with asymmetric stereo projections.
    float radius=length(i.view.xy)/max(.001,abs(i.view.z));
    float edge=smoothstep(lerp(.68,.34,_Shade),lerp(1.05,.78,_Shade),radius);
    return float4(.004,.008,.012,lerp(edge*_Shade,1,_Blackout));
 }
 ENDCG
 }
 }
}
