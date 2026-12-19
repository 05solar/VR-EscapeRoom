Shader "Spring/RoomMist" {
 SubShader {
 Tags {"Queue"="Transparent-2" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "UnityCG.cginc"
 float _Age;
 struct Input {float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Output {float4 pos:SV_POSITION;float4 screen:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO};
 Output vert(Input v){
    UNITY_SETUP_INSTANCE_ID(v);Output o;UNITY_INITIALIZE_OUTPUT(Output,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.vertex);o.screen=ComputeScreenPos(o.pos);return o;
 }
 float hash(float2 p){float3 a=frac(p.xyx*float3(.1031,.103,.0973));a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
 float noise(float2 q){
    float2 p=floor(q),u=frac(q);u=u*u*(3-2*u);
    return lerp(lerp(hash(p),hash(p+float2(1,0)),u.x),lerp(hash(p+float2(0,1)),hash(p+1),u.x),u.y);
 }
 float cloud(float2 q){
    float2x2 m=float2x2(1.6,1.25,-1.25,1.6);
    float a=.53*noise(q);q=mul(m,q);a+=.27*noise(q);q=mul(m,q);
    return a+.134*noise(q)+.066*noise(mul(m,q));
 }
 fixed4 frag(Output i):SV_Target{
    float2 uv=i.screen.xy/i.screen.w;float t=_Age;
    float2 q=float2(uv.x*5,uv.y*3-t*.63);
    float f=cloud(q+float2(t*.35,0));
    float d=cloud(q*1.78+float2(2*f-.63*t,-.46*t+f));
    float side=abs(uv.x-.5)*1.5;
    float a=t*.45-uv.y+side*.54+f*.64+d*.83-1.04;
    return float4(lerp(float3(.13,.23,.23),float3(.74,.81,.75),saturate(.78*d+.43*f)),smoothstep(0,.74,a)*smoothstep(0,.6,t)*(.58+.41*f));
 }
 ENDCG
 }
 }
}
