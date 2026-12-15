Shader "Spring/Studio"{
Properties{_Base("Albedo",2D)="white"{} _Bump("Normal",2D)="bump"{} _Mask("Occlusion",2D)="white"{} _Repeat("Repeat",Float)=1 _Map("Mapping",Float)=2 _Part("Part",Float)=0}
SubShader{Pass{
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _Base,_Bump,_Mask;
float _Part;
struct attributes{float4 pos:POSITION;float3 norm:NORMAL;float4 tangent:TANGENT;float2 uv:TEXCOORD0;float3 local:TEXCOORD1;};
struct output{float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;float2 uv:TEXCOORD2;float3 local:TEXCOORD3;float4 tangent:TEXCOORD4;};
output vert(attributes v){
 output o;o.pos=UnityObjectToClipPos(v.pos);o.p=mul(unity_ObjectToWorld,v.pos).xyz;
 o.n=UnityObjectToWorldNormal(v.norm);o.local=v.local;o.uv=v.uv;
 o.tangent=float4(UnityObjectToWorldDir(v.tangent.xyz),v.tangent.w);
 if(_Part==1)o.local=v.pos.xyz;
 return o;
}
fixed4 frag(output i):SV_Target{
 float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.p);
 float3 c=tex2D(_Base,i.uv).rgb;float gloss=.05;
 if(_Part==3)return float4(c*float3(.35,.44,.49),1);
 if(_Part==1){
    float2 xy=i.local.xy-float2(.035,1.751);
    float seam=abs(xy.x-.017+.26*xy.y+.002*sin(xy.y*221)+.0006*sin(xy.y*640));
    float gold=max(1-smoothstep(.00035,.0013,seam),1-smoothstep(.017,.052,min(i.uv.x,1-i.uv.x)));
    c=lerp(float3(.85,.8,.67),float3(.56,.29,.088),gold);
    gloss=.45;
 }else{
    float3 t=normalize(i.tangent.xyz);
    float3 m=tex2D(_Bump,i.uv).xyz*2-1;
    n=normalize(n+.68*(m.x*t+m.y*cross(n,t)*i.tangent.w));
    if(_Part==0){
        float grey=dot(c,float3(.25,.58,.17));
        float suit=(1-smoothstep(1.53,1.58,i.local.y))*smoothstep(.01,.08,c.b-c.r);
        c=lerp(c,float3(.89,.97,1.0)*(grey*1.32+.055),suit);
        if(i.local.y<1.66&&c.g>c.b+.13)c=grey*float3(.32,.34,.36);
        c*=lerp(.77,1,tex2D(_Mask,i.uv).r);
    }else c=c*float3(.48,.59,.65)+.018;
 }
 float3 light=normalize(float3(-.56,.59,.63));
 float edge=pow(1-saturate(dot(n,v)),2);
 float3 result=c*(float3(.28,.33,.38)+float3(.96,.89,.76)*saturate(dot(n,light)));
 result+=gloss*pow(saturate(dot(n,normalize(v+light))),27);
 result+=edge*float3(.27,.49,.58)*saturate(.18+n.x+.41*n.y);
 if(_Part==2)result*=.73;
 return float4(result,1);
}
ENDCG
}}}
