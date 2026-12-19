Shader "Spring/Regalia" {
Properties { _Part("Garment",Float)=0 _Cloth("Cloth",2D)="white"{} }
SubShader { Cull Off
Pass {
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma target 3.0
#pragma multi_compile_instancing
#include "UnityCG.cginc"
float _Part,_Scene,_Exposure,_Soot;
sampler2D _Cloth;
struct In {float4 vertex:POSITION;float3 normal:NORMAL;float2 uv:TEXCOORD0;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct Out {float4 vertex:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;UNITY_VERTEX_OUTPUT_STEREO};
Out vert(In v){
    UNITY_SETUP_INSTANCE_ID(v);
    Out o;UNITY_INITIALIZE_OUTPUT(Out,o);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.vertex=UnityObjectToClipPos(v.vertex);
    o.p=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.n=UnityObjectToWorldNormal(v.normal);
    o.uv=v.uv;
    return o;
}
float stroke(float d,float size){
    float aa=max(.001,fwidth(d)*.55);
    return 1-smoothstep(size-aa,size+aa,abs(d));
}
float cinderHash(float2 p){
    float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
    q+=dot(q,q.yzx+33.33);
    return frac((q.x+q.y)*q.z);
}
float cinderNoise(float2 p){
    float2 q=floor(p),f=frac(p);
    f=f*f*(3-2*f);
    return lerp(lerp(cinderHash(q),cinderHash(q+float2(1,0)),f.x),
                lerp(cinderHash(q+float2(0,1)),cinderHash(q+1),f.x),f.y);
}
fixed4 frag(Out i):SV_Target{
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    bool studio=i.p.x>60;
    float3 n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-i.p);
    if(dot(n,v)<0)n=-n;
    float3 lamp=normalize(studio?float3(.63,.74,.58):float3(.44,.89,-.31));
    float diffuse=saturate(dot(n,lamp));
    float rim=pow(1-saturate(dot(v,n)),2.5);
    float spec=pow(saturate(dot(n,normalize(v+lamp))),28);
    float3 blue=float3(.43,.66,.89);
    float3 col=float3(.007,.008,.012);
    if(_Part<.5){
        float cloth=tex2D(_Cloth,i.uv).g;
        float hem=stroke(i.uv.y-.026,.005)+.45*stroke(i.uv.y-.045,.002);
        col=float3(.065,.074,.089)*(.47+diffuse*.83+.23*cloth);
        col+=blue*(.106*rim+.059*spec+.039*hem);
        if(studio)col=col*1.08+blue*.15*rim;
    }else if(_Part>1.5){
        float2 p=i.uv*2-1;
        p.x*=sqrt(saturate(1-p.y*p.y));
        float x=abs(p.x),y=p.y;
        float2 socket=float2((x-.458)/.317,(y-.08-.219*(x-.45))/.108);
        float cavity=length(socket);
        float slit=1-smoothstep(.82,1.08,cavity+.5*abs(socket.x*socket.y));
        float stain=(1-smoothstep(.04,.064,abs(x-.51-.098*y+.028*sin(5*y))))*
                    smoothstep(-.83,-.25,y)*(1-smoothstep(-.04,.06,y));
        float2 dial=float2(p.x,(y-.569)*1.46);
        float r=length(dial),theta=atan2(dial.x,dial.y);
        float teeth=stroke(sin(theta*6),.15)*smoothstep(.10,.134,r)*(1-smoothstep(.205,.238,r));
        float seal=stroke(r-.144,.014)+teeth+stroke(r,.044);
        float branch=p.x-.32-.26*y-.022*sin(23*y)-.007*sin(51*y);
        float seam=stroke(branch,.010)*smoothstep(-.99,-.72,y);
        float cut=abs(x-.12+.29*y);
        float etching=stroke(cut,.02)*(1-smoothstep(-.48,-.31,y));
        if(_Part==2)seal=stroke(abs(dial.x)-.106,.026)*(1-smoothstep(.14,.23,abs(dial.y)));
        if(_Part==3)seal=stroke(abs(dial.x)+abs(dial.y)-.209,.024);
        float border=stroke(length(p)-.947,.013);
        float gild=saturate(seal+seam+border);
        float ceramic=.97-.38*smoothstep(.75,1,length(p))-.30*(1-smoothstep(1,1.65,cavity));
        float3 bone=float3(.819,.774,.672)*ceramic;
        bone=lerp(bone,float3(.09,.066,.049),saturate(etching+stain));
        bone=lerp(bone,float3(.83,.51,.144),gild);
        float3 key=studio?float3(1,.91,.78):float3(.52,.65,.78);
        col=bone*(float3(.30,.34,.40)+key*(.65*diffuse+.17*saturate(dot(n,v))));
        col+=.15*spec+blue*.087*rim;
        col*=1-.47*smoothstep(.55,1,y);
        col=lerp(col,float3(.008,.006,.009),slit);
    }
    if(studio){
        if(i.p.x<105)col*=lerp(1,.39,smoothstep(.22,.8,-i.p.z));
    }else{
        if(_Scene==2){
            float dist=distance(i.p,_WorldSpaceCameraPos);
            float haze=1-exp2(-max(0,dist-1.5)*(.085+.065*saturate(1.5-i.p.y)));
            col=lerp(col,float3(.098,.161,.212),haze);
        }
        col*=_Exposure;
    }
    if(_Soot>0){
        bool mask=_Part>1.5;
        float2 coord=i.uv*(mask?float2(3.2,4.7):float2(9,12))+_Soot*11;
        float dust=.57*cinderNoise(coord)+.28*cinderNoise(coord*2.8)+.15*cinderNoise(coord*9.4);
        float burn=smoothstep(.33,.75,dust);
        float3 warmth=float3(.22,.099,.043)*saturate(dot(n,float3(.12,.37,.91)));
        if(mask){
            float edge=smoothstep(.28,.95,length(i.uv*2-1));
            float ash=saturate(.035+.6*burn+.21*edge);
            col=lerp(col*1.64,float3(.042,.037,.034),ash)+.24*warmth;
        }else{
            col=lerp(col*1.36,float3(.04,.035,.035),.52*burn);
            col+=.069*blue*rim+warmth*(.42+rim)+.079*smoothstep(.55,.79,dust);
        }
    }
    return float4(col,1);
}
ENDCG
}
}
}
