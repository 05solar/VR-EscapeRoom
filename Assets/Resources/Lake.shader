Shader "Spring/Lake" {
 SubShader {
 Tags {"Queue"="Geometry" "RenderType"="Opaque"}
 Cull Off
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float _Age;
 struct Output {float4 pos:SV_POSITION;float3 w:TEXCOORD0;};
 Output vert(appdata_base v){Output o;o.pos=UnityObjectToClipPos(v.vertex);o.w=mul(unity_ObjectToWorld,v.vertex).xyz;return o;}
 float random2(float2 p){float3 a=frac(p.xyx*float3(.1031,.103,.0973));a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
 float wave(float2 q){
   float2 p=floor(q),u=frac(q);u=u*u*(3-2*u);
   return lerp(lerp(random2(p),random2(p+float2(1,0)),u.x),lerp(random2(p+float2(0,1)),random2(p+1),u.x),u.y);
 }
 float4 frag(Output i):SV_Target{
    float2 p=i.w.xz;float2 q=p*float2(4.4,1.63);float t=_Age;
    float2 view=normalize(float2(1,.51));
    float ridges=wave(q+view*t*.68)+.42*wave(q*3.27-view*t)+.18*wave(q*8+view*t*1.82);
    float shine=smoothstep(.81,1.35,ridges);
    float3 v=normalize(_WorldSpaceCameraPos-i.w);
    float fres=pow(1-saturate(v.y),3);
    float3 col=lerp(float3(.026,.075,.106),float3(.124,.243,.32),fres+.21*ridges);
    col+=float3(.18,.32,.43)*shine*(.32+fres)*(.46+.54*sin(p.y*1.14+.4*ridges));
    float distanceToHit=length((p-float2(0,9.24))*float2(1,.83));
    float age=max(0,t-12.36);
    float d=distanceToHit+.065*(ridges-.8)-age*1.36;
    float crest=pow(saturate(.5+.5*cos(d*22)),4)*exp(-2.8*abs(d));
    float foam=smoothstep(.27,1.24,ridges)*(1-smoothstep(.1,1.36+age*.44,distanceToHit));
    col+=smoothstep(0,.08,age)*float3(.66,.85,.9)*(crest+.9*foam)*exp(-.75*age);
    col*=.74+.26*smoothstep(0,1,max(abs(p.x)-1.35,p.y-7.15));
    return float4(lerp(col,float3(.098,.161,.212),smoothstep(11,34,length(i.w-_WorldSpaceCameraPos))),1);
 }
 ENDCG
 }
 }
}
