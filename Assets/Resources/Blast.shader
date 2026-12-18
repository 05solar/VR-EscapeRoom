Shader "Spring/Blast" {
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Pass {
   Cull Off ZWrite Off ZTest LEqual
   Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float _Age;
   struct Output {float4 p:SV_POSITION; float2 uv:TEXCOORD0; float seed:TEXCOORD1;};
   Output vert(appdata_base v){
       Output o; o.p=UnityObjectToClipPos(v.vertex);
       o.uv=v.texcoord.xy*2-1;
       o.seed=unity_ObjectToWorld._m03+unity_ObjectToWorld._m23;
       return o;
   }
   float rnd(float2 p){float3 q=frac(p.xyx*float3(.1031,.1030,.0973));q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
   float field(float2 uv){
       float2 p=floor(uv),f=frac(uv);
       f=f*f*(3-2*f);
       return lerp(lerp(rnd(p),rnd(p+float2(1,0)),f.x),lerp(rnd(p+float2(0,1)),rnd(p+1),f.x),f.y);
   }
   fixed4 frag(Output i):SV_Target{
       float2 p=i.uv*2.2+float2(i.seed,-_Age*.64);
       float n=.48*field(p)+.27*field(p*2.13)+.15*field(p*4.1)+.07*field(p*8.6)+.03*field(p*18);
       float d=length(i.uv);
       float a=smoothstep(.03,.32,.41+.81*n-d)*(1-smoothstep(.77,1,d));
       float heat=saturate(1.47-.51*_Age-.73*d+1.75*(n-.48));
       float3 smoke=lerp(float3(.035,.039,.05),float3(.31,.295,.27),n);
       float3 flame=lerp(float3(.92,.11,.01),float3(1,.57,.04),smoothstep(.26,.72,heat));
       flame=lerp(flame,float3(1,.98,.74),smoothstep(.72,.98,heat));
       return fixed4(lerp(smoke,flame,smoothstep(.12,.32,heat)),a*(1-smoothstep(2.3,5.4,_Age)));
   }
   ENDCG
  }
 }
}
