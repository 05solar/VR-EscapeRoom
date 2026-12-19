Shader "Spring/LakePrint"{
Properties{
    _MainTex("Etching",2D)="white"{}
    _Crop("UV region",Vector)=(0,0,1,1)
    _Pulse("Signal",Vector)=(0,0,0,0)
    _Eye("Eye",Vector)=(0,0,0,0)
    _Water("Water",Float)=0
    _Lift("Selection",Float)=0
    _Watcher("Watcher",Float)=0
}
SubShader{ Pass{
Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
struct vIn{float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID};
struct vOut{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;UNITY_VERTEX_OUTPUT_STEREO};
sampler2D _MainTex;
float4 _Crop,_Pulse,_Eye;
float _Water,_Lift,_Watcher;
vOut vert(vIn v){
    UNITY_SETUP_INSTANCE_ID(v);vOut o;UNITY_INITIALIZE_OUTPUT(vOut,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.vertex.xy+.5;return o;
}
float beacon(float2 p,float2 origin){
    float d=length((p-origin)*float2(1.5,1));
    return .75*exp(-11*d)+1.6*exp(-42*d)+1.1*(1-smoothstep(.014,.019,d));
}
// Inverted, ink-black visitor sitting on the otherwise empty swing.
float3 visitor(float3 c,float2 p){
    float2 a=(p-float2(.232,.583))*float2(1.5,1);
    float grain=sin(986*p.y+sin(300*p.x))*cos(310*p.y+_Time.y);
    a.x+=.0011*grain;
    float2 head=(a-float2(.003*sin(_Time.y),.124));
    float hood=length(head*float2(1.08,.87))-.041;
    float body=max(max(-a.y,a.y-.097),abs(a.x)-(.037-.097*a.y+.004*cos(a.y*42)));
    float legs=max(abs(abs(a.x)-.016)-.009,abs(a.y+.024)-.036);
    float cover=1-smoothstep(-.002,.002,min(legs,min(hood,body)));
    float3 coat=float3(.025,.034,.036)+.021*grain+.024*cos(a.x*384+a.y*28);
    float2 face=(head+float2(0,.005))/float2(.026,.034);
    face.x*=1-.21*face.y;
    float mask=1-smoothstep(.91,1,length(face));
    float sockets=smoothstep(.18,.31,length(float2(abs(face.x)-.404,(face.y-.141)*1.41)));
    float seam=smoothstep(.014,.052,abs(face.x));
    float3 ivory=float3(.94,.837,.61)*(.91+.085*grain-.13*face.x)*(.6+.4*seam);
    coat=lerp(coat,ivory*sockets,mask);
    return lerp(c,coat,_Watcher*cover);
}
fixed4 frag(vOut i):SV_Target{
    float2 st=i.uv;
    float2 uv=_Crop.xy+st*_Crop.zw;
    float2 p=uv;
    if(_Water>.5){
        p.y=1-p.y;
        float h=uv.y*297;
        uv.x+=.0016*sin(h+_Time.y*1.84)*cos(h*.37+_Time.y)*saturate((.5-uv.y)*8);
    }
    float3 c=tex2D(_MainTex,uv).rgb;
    if(_Watcher>0)c=visitor(c,float2(uv.x,p.y));
    float edge=min(min(st.x,1-st.x),min(st.y,1-st.y));
    float signal=_Pulse.x*beacon(p,float2(.232,.617))+_Pulse.y*beacon(p,float2(.503,.603))+_Pulse.z*beacon(p,float2(.872,.78));
    float3 amber=float3(1,.54,.13);
    c=c*(1+.85*signal)+amber*signal;
    if(_Water>.5){
        c+=_Lift*(.1*c+amber*(1-smoothstep(.002,.016,edge)));
        c+=_Pulse.w*float3(.43,.17,.054)*pow(saturate(cos(uv.y*150+_Time.y*7)),8);
    }else if(_Eye.x>0){
        float2 e=(uv-float2(.503,.740))*float2(48,32);
        float r=length(e);
        float opening=_Eye.x*(1-e.x*e.x)*.66;
        float shadow=1-smoothstep(.94,1.01,r);
        float3 eye=float3(.025,.036,.032);
        float2 iris=e-_Eye.yz;
        float radius=length(iris);
        float3 ivory=float3(.99,.884,.67)*(.71+.29*saturate(1-r));
        float3 ring=float3(.62,.247,.062)*(.84+.16*sin(atan2(iris.y,iris.x)*26));
        ivory=lerp(ivory,ring,1-smoothstep(.411,.449,radius));
        ivory*=.06+.94*smoothstep(.21,.256,radius);
        ivory+=1-smoothstep(.049,.086,length(iris-float2(-.116,.15)));
        eye=lerp(eye,ivory,smoothstep(-.05,.04,opening-abs(e.y)));
        c=lerp(c,eye,shadow);
        c+=amber*_Eye.w*exp(-1.68*abs(r-1.16));
    }
    return float4(c,1);
}
ENDCG
}}}
