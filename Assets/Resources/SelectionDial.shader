Shader "Spring/SelectionDial" {
Properties { _Tone("Dial tint",Color)=(.48,.92,.84,1) _Front("Sweep",Float)=0 }
SubShader {
    Tags { "Queue"="Transparent" "RenderType"="Transparent" }
    Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
    Pass {
    CGPROGRAM
    #pragma vertex vert
    #pragma fragment frag
    #pragma target 3.0
    #include "UnityCG.cginc"
    struct Varyings {float4 pos:SV_POSITION; float2 p:TEXCOORD0;};
    float4 _Tone, _Motion, _Energy;
    float _Front, _Turn;
    Varyings vert(appdata_base v){
        Varyings o;
        o.pos=UnityObjectToClipPos(v.vertex);
        o.p=v.vertex.xy*float2(-.856,1);
        return o;
    }
    float noise(float2 p){
        float3 s=frac(p.xyx*float3(.1031,.1030,.0973));
        s+=dot(s,s.yzx+33.33);
        return frac((s.x+s.y)*s.z);
    }
    float fineRule(float d,float w){return 1-smoothstep(w,w+.0013,abs(d));}
    fixed4 frag(Varyings i):SV_Target{
        float2 p=i.p;
        float t=_Motion.x, stage=_Motion.y, side=_Motion.z, strength=_Motion.w;
        float3 tint=_Tone.rgb;
        float x=p.x*side+p.y*.24+stage*1.36-.68;
        float band=exp(-abs(x)*14);
        float gold=_Energy.x, forceLevel=_Energy.y, age=_Energy.z;
        float2 border=float2(.428,.5)-abs(p);
        float dist=min(border.x,border.y);
        float corner=max(border.x,border.y);
        float flare=pow(saturate(.5+.5*cos(11*dot(p,float2(1,.83))-age*3)),9);
        if(_Front>.5){
            float ray=fineRule(x,.002)+.48*fineRule(x-.026,.0008)+.22*fineRule(x+.041,.001);
            float edge=band*.31+ray*.62;
            float streak=floor((p.y-.12*p.x*side)*106);
            float seed=noise(streak.xx);
            float glint=fineRule(frac((p.y-.12*p.x*side)*106)-.5,.056)*step(.76,seed);
            float sweep=saturate(edge+glint*exp(-abs(x+.35-seed*.61)*9))*strength;
            float frame=fineRule(dist-.006,.0045)+fineRule(dist-.015,.0009);
            frame+=step(corner,.096)*(fineRule(dist-.022,.0016)+fineRule(border.x+border.y-.074,.002));
            float curl=sin(41*p.y-age*7)*.012+sin(94*p.y+age*8)*.006+sin(217*p.y-age*5)*.003;
            float bolt=fineRule(abs(p.x)-.33-curl-.041*sin(p.y*12+age*3),.0011);
            bolt*=forceLevel*_Energy.w*(.6+.4*sin(age*6+16*p.y));
            float spark=gold*saturate(frame+bolt+exp(-dist*62)*(.45+flare));
            float3 foil=lerp(float3(.91,.63,.17),float3(1,.99,.78),saturate(flare+.46*frame+bolt));
            return float4(lerp(lerp(tint,1,.46),foil,spark),saturate(sweep+spark));
        }
        // A brass clock face under the studio light. The dial winds one notch per change.
        float2 q=p-float2(0,.119);
        float r=length(q);
        float a=atan2(q.x,q.y)/6.2831853+_Motion.x*.004+_Turn/12;
        float3 col=float3(.033,.063,.074)+tint*(.25*exp(-4.2*r*r)+.088*exp(-abs(r-.285)*9));
        float big=step(.40,frac(12*a+.5))*step(frac(12*a+.5),.60);
        float ticks=fineRule((frac(60*a+.5)-.5)*.032,.00032+.00062*big);
        float notches=ticks*step(.288-.022*big,r)*step(r,.303);
        float rim=fineRule(r-.307,.0003)*.3+fineRule(r-.319,.00018)*.16+fineRule(r-.252,.00017)*.18;
        float arcs=step(.51,frac(3*a+.04))*fineRule(r-.312,.0013);
        col+=tint*(notches*(.22+.42*big)+rim+arcs*.34);
        float dust=0;
        for(int j=0;j<2;j++){
            float2 cell=(p+float2(.008*t,-.026*t)*(1+j))*float2(13,14)+j*10;
            float h=noise(floor(cell));
            float2 d=frac(cell)-float2(h,frac(h*34))*.8-.1;
            dust+=step(.69,h)*exp(-dot(d,d)*840)*(.48+.46*sin(31*h+t));
        }
        col+=tint*(.39*dust+.42*band*strength);
        if(gold>.001){
            float u=abs(p.x+.016*sin(23*p.y+age*4)+.011*sin(49*p.y-age*5));
            float rise=p.y+.43;
            float width=.136+.094*sin(rise*3.55)+.058*forceLevel;
            float strands=.5+.5*cos(116*u-9*age+15*p.y+sin(47*u+age));
            float flame=exp(-abs(u-width)*14)*(.65+.35*strands);
            float shaft=pow(strands,12)*exp(-abs(u-width)*11);
            float2 grainCell=(p-float2(0,age*.38))*float2(21,6);
            float mote=noise(floor(grainCell));
            float2 fleck=(frac(grainCell)-.5)*float2(1,1.3);
            float ember=step(.65,mote)*exp(-dot(fleck,fleck)*106);
            float burst=frac((age+.32)/1.2);
            float wave=exp(-abs(r-.6*burst)*108)*(1-burst)*forceLevel;
            float glow=(flame+.4*shaft)*(.37+.81*forceLevel)*smoothstep(0,.17,rise)*(1-smoothstep(.6,.96,rise));
            col+=gold*(float3(1,.61,.084)*glow+float3(1,.88,.42)*(ember*1.5+wave)*_Energy.w);
        }
        col*=1-.68*smoothstep(.29,.64,length(p));
        float2 floorP=(p-float2(0,-.416))*float2(1,9);
        col+=tint*.14*exp(-9*dot(floorP,floorP));
        col*=1-.8*exp(-dot(floorP,floorP)*34);
        col+=(noise(floor(p*1000))-.5)*.023;
        return float4(col,1);
    }
    ENDCG
    }
}
}
