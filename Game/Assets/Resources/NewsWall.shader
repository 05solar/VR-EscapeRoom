Shader "Spring/NewsWall"{
SubShader{Pass{
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct output{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
output vert(float4 p:POSITION){
    output o;o.pos=UnityObjectToClipPos(p);o.uv=p.xy*4+.5;return o;
}
float grid(float x,float w){return 1-smoothstep(w,w+.012,abs(frac(x+.5)-.5));}
fixed4 frag(output i):SV_Target{
    float t=_Time.y;
    float2 uv=i.uv;
    float2 p=(uv-float2(.24,.56))*float2(1.7778,1);
    float r=length(p);
    float wave=uv.x-.45*uv.y;
    float3 c=lerp(float3(.013,.089,.28),float3(.035,.41,.72),saturate(.2+uv.y*.53+.19*cos(wave*10-t*.43)));
    c+=float3(.03,.09,.11)*smoothstep(.07,.11,frac(wave*3.1));
    c+=float3(.25,.62,.79)*exp(-24*abs(r-.33))*.55;
    c+=float3(.32,.57,.72)*grid(r*2.1+.195,.001)*.35;
    if(r<.33){
        float3 n=float3(p/.33,sqrt(saturate(1-r*r/.1089)));
        float2 map=float2(atan2(n.x,n.z)-.12*t,asin(n.y));
        float lines=max(grid(map.x*3.82,.009),grid(map.y*3.82,.009));
        float2 q=floor(map*41)/41;
        float land=sin(6*q.x+cos(4*q.y))+cos(q.x*3-5*q.y)+.53*sin(11*q.x+14*q.y)+.35*cos(q.x*17-9*q.y);
        float dots=(1-smoothstep(.22,.4,length(frac(map*41)-.5)))*smoothstep(-.15,.25,land);
        c=lerp(float3(.018,.092,.31),float3(.059,.47,.81),1-n.z*n.z);
        c+=float3(.14,.48,.57)*(.34*lines+.57*dots);
    }
    float ribbon=uv.y-.19-.337*uv.x*uv.x;
    c+=float3(.16,.63,.98)*(.38*exp(-18*abs(ribbon))+.55*exp(-300*abs(ribbon))+.23*exp(-245*abs(ribbon-.036)));
    c+=float3(.6,.77,1)*exp(-38*abs(ribbon)-14*abs(uv.x-frac(t*.18)*1.4+.2));
    return float4(c,1);
}
ENDCG
}}}
