Shader "Spring/House"{
Properties{_Color("Color",Color)=(1,1,1,1) _Kind("Kind",Float)=0
_Base("Albedo",2D)="white"{}
_Bump("Normal",2D)="bump"{}
_Mask("Surface",2D)="white"{}
_Repeat("Meters",Float)=1
_Map("Mapping",Float)=0
_Role("Costume",Float)=0
_CullMode("Cull",Float)=2
}
SubShader{
Cull [_CullMode]
Pass{
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_instancing
#include "UnityCG.cginc"
float4 _Color,_VanRear,_AlleyLayout,_BlastLight,_Siren;
float _Role,_Kind,_Exposure,_Scene,_Map,_Repeat;
sampler2D _Base,_Bump,_Mask,_RoomDepth;
float _HasDepth;
float blocked(float2 uv,float y){
 return smoothstep(.037,.24,tex2D(_RoomDepth,uv).r-y);
}
struct input{float4 vertex:POSITION;float3 normal:NORMAL;float4 tangent:TANGENT;float2 uv:TEXCOORD0;float3 bind:TEXCOORD1;UNITY_VERTEX_INPUT_INSTANCE_ID};
struct pixel{float4 pos:SV_POSITION;float3 w:TEXCOORD0;float3 n:TEXCOORD1; float2 uv:TEXCOORD2; float4 t:TEXCOORD3;float3 local:TEXCOORD4; UNITY_VERTEX_OUTPUT_STEREO};
pixel vert(input i){
 UNITY_SETUP_INSTANCE_ID(i);
 pixel o; UNITY_INITIALIZE_OUTPUT(pixel,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.local=i.bind;o.pos=UnityObjectToClipPos(i.vertex);o.w=mul(unity_ObjectToWorld,i.vertex).xyz;o.n=UnityObjectToWorldNormal(i.normal);o.uv=i.uv;o.t=float4(UnityObjectToWorldDir(i.tangent.xyz),i.tangent.w*unity_WorldTransformParams.w);return o;
}
float hash(float2 p){
 float3 a=frac(float3(p.xyx)*float3(.1031,.1030,.0973));a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);
}
float grain(float2 p){float2 a=floor(p),f=frac(p); f=f*f*(3-2*f);
 return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);}
float pool(float3 p,float3 at){float3 d=p-at;return 1/(.42+dot(d,d));}
// Soft projected window bars, evaluated in world space so both eyes agree.
fixed4 frag(pixel i):SV_Target{
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 p=i.w,n=normalize(i.n),v=normalize(_WorldSpaceCameraPos-p);
 float2 uv=abs(n.y)>.65?p.xz:(abs(n.x)>.65?p.zy:p.xy);
 float3 c=_Color.rgb;
 float gloss=0,ao=1,metal=0,tailLamp=0;
 if(_Map<.5){
 float rough=grain(uv*140)-.5, patch=grain(uv*2.7)-.5;
 #if defined(UNITY_STEREO_INSTANCING_ENABLED)
 // Suppress subpixel grain as it recedes. Avoid noisy, unstable edges during head turns.
 float2 footprint=fwidth(uv);
 float fineDetail=1-smoothstep(.35,1.15,140*max(footprint.x,footprint.y));
 rough*=fineDetail;
 #endif
 c*=1+.09*rough+.09*patch;
 if(_Kind==1||_Kind==2){
    float2 board=uv*float2(.75,6);
    board.x+=hash(floor(board.y).xx);
    float2 edge=min(frac(board),1-frac(board))/float2(.75,6);
    float veins=grain(float2(uv.x*3,uv.y*180+sin(uv.x*4+uv.y*6)*1.6+patch*4));
    #if defined(UNITY_STEREO_INSTANCING_ENABLED)
    veins=lerp(.5,veins,fineDetail);
    #endif
    c*=.84+.32*veins;
    if(_Kind==2)c*= (.82+.32*hash(floor(board)))*(.55+.45*smoothstep(0,.003,min(edge.x,edge.y)));
 }
 if(_Kind==3){
    float stripe=frac(uv.x*10);
    c*=.94+.06*step(.04,stripe)+.14*patch+.06*rough;
    c*=1-.16*smoothstep(.3,0.,abs(stripe-.5))*pow(abs(sin(uv.y*9.42)),22);
 }
 if(_Scene==1&&_Kind==4){
    float2 t=uv*(abs(n.y)>.5?float2(2.5,2.5):float2(2,4));
    float2 e=min(frac(t),1-frac(t));
    float seam=smoothstep(.002,.012,min(e.x,e.y));
    c=_Color.rgb*lerp(.71,.98+.035*hash(floor(t))+.012*rough,seam);
    gloss=.36*seam;
 }else if(_Kind==4){
    float2 t=uv*float2(5,abs(n.y)>.5?5:10);
    float2 e=min(frac(t),1-frac(t));c*=(.94+.12*hash(floor(t)))*(.55+.45*smoothstep(0,.016,min(e.x,e.y)));
 }
 if(_Kind==5)c*=.9+.10*sin(uv.x*490)*sin(uv.y*490)+.18*rough;
 if(_Kind==15){
    float2 brick=uv*float2(3.8,10.65);
    brick.x+=floor(brick.y)*.5;
    float2 rim=min(frac(brick),1-frac(brick));
    float mortar=smoothstep(.008,.048,min(rim.x,rim.y*.5));
    c=lerp(float3(.353,.32,.305),c*(.63+.51*hash(floor(brick))),mortar);
    c*=.89+.27*rough+.22*patch+.15*grain(uv*float2(11,.56));
 }
 if(_Kind==16)c*=.53+.46*smoothstep(.05,.3,frac(uv.y*14))+.22*sin(uv.y*88);
 if(_Kind==7)c*=.58+.42*step(.13,frac(uv.x*21));
  }else{
    float3 t=normalize(i.t.xyz),b=cross(n,t)*i.t.w;
    if(_Map>1.5){
        uv=i.uv;
    }else{
        uv/=_Repeat;
        t=abs(n.y)>.65||abs(n.x)<.65?float3(1,0,0):float3(0,0,1);
        b=abs(n.y)>.65?float3(0,0,1):float3(0,1,0);
    }
    float3 norm=tex2D(_Bump,uv).xyz*2-1;
    n=normalize(n*max(.4,norm.z)+(t*norm.x+b*norm.y)*(_Map>1.5?.78:1.24));
    c*=tex2D(_Base,uv).rgb;
    // Only illuminate the red lenses in the van's original paint map.
    if(_Kind==10)tailLamp=smoothstep(.085,.32,c.r-max(c.g,c.b));
    float3 mask=tex2D(_Mask,uv).rgb;
    gloss=1-(_Map>1.5?mask.g:mask.r);
    if(_Map>1.5){ao=lerp(.76,1,mask.r);metal=mask.b;}
 }
 float3 local=i.local;
 if(_Role==5&&local.y>1.02&&local.y<1.54)c*=1-.47*smoothstep(.36,.49,abs(frac(local.x*29)-.5));
 if(_Role>=5){metal=0;gloss=.13;}
 if(_Role==3&&local.y>.17&&local.y<.89&&abs(local.x)<.21)c=c*float3(.86,1,1.1)+float3(.035,.077,.126);
 if(_Role==3&&local.z>.031&&length((local.xy-float2(.095,1.274))*float2(1,1.2))<.035)c=lerp(c,float3(.94,.77,.51),step(.44,frac(local.x*131))*.74);
 if(_Role==1&&local.y>.58&&local.y<.88&&abs(local.x)<.24)c=lerp(c,float3(.21,.25,.30)*(.84+grain(local.xy*100)*.3),.57);
 if(_Role==4&&local.z>.038&&local.y>1.47){
    float2 q=(float2(abs(local.x),local.y)-float2(.033,1.636))*float2(39,106);
    c=lerp(c,c*float3(.53,.6,.76),.6*saturate(1-dot(q,q)));
 }
 if(_Role==6.5 && local.y<1.505){
    float cloth=dot(c,float3(.25,.60,.15));
    c=float3(.045,.089,.167)*(.68+cloth);
    if(local.y>1.29 && local.y<1.317)c=float3(.73,.85,.51);
 }
 if(_Role>=7){
    float cloth=dot(c,float3(.25,.60,.15));
    float3 black=(_Role==7?float3(.16,.178,.205):_Role==8?float3(.2,.18,.195):float3(.165,.19,.19));
    c=black*pow(max(cloth,.001),.78)+.015;
    gloss=.08;
 }
 float floorY=p.y<-.1?-2.8:(p.y>3?3.1:0);
 float3 q=p-float3(0,floorY,0);
 // The inventory, character portrait and close-up instruments have their own studio lighting.
 bool preview=p.x>40&&(_Scene!=1||_WorldSpaceCameraPos.x>40);
 bool alley=_Scene==4||(_Scene==1&&p.x>5.99&&!preview);
 float3 street=_Scene==1?float3(-p.z-.65,p.y,p.x-6):p;
 float3 streetN=_Scene==1?float3(-n.z,n.y,n.x):n;
 float3 bulb=float3(2+4*floor(p.x/4),2.208+floorY,p.z<5?2.5:(p.z<7?6:9.5));
 float3 light=float3(.24,.307,.37)*(.96+.19*n.y+.07*n.x);
 float3 lampTint=float3(1,.701,.402);
 float beam=0;
 if(preview){
    // Match the tucked shirt hem to the trousers when the preview stance separates the legs.
    if(_Role==5&&local.y<1.016)c=float3(.505,.51,.535);
    light=float3(.86,.92,.94)+.15*n.y+.075*n.x;
 }else if(alley){
    float3 a=street;
    float pole=clamp(floor((a.z-_AlleyLayout.y)/_AlleyLayout.z+.5),0,floor((_AlleyLayout.x-_AlleyLayout.y)/_AlleyLayout.z));
    float lampZ=_AlleyLayout.y+pole*_AlleyLayout.z;
    float3 keyPos=float3(1.54,3.67,lampZ);
    float3 toLamp=keyPos-a;
    float3 toShop=float3(.63,2.65,_AlleyLayout.x-.7)-a;
    float poolMask=1-smoothstep(1.3,5.6,length(toLamp.xz));
    float warmth=poolMask*saturate(.34+.66*dot(streetN,normalize(toLamp)))/(1+.33*dot(toLamp,toLamp));
    float spill=saturate(.64+.36*dot(streetN,normalize(toShop)))/(1+.17*dot(toShop,toShop));
    float rim=pow(1-saturate(dot(n,v)),3);
    light=float3(.083,.134,.209)*(.77+.34*streetN.y)+float3(.095,.145,.21)*rim;
    light+=(fmod(pole,2)<1?float3(1.74,.92,.38):float3(.47,1.16,1.79))*warmth;
    light+=float3(1.2,1.87,1.77)*spill;
    // Cold spill from the side street catches the masks and outlines the figures.
    float crossLight=exp(-.103*pow(abs(a.z-_AlleyLayout.w-3.68),2));
    light+=float3(.23,.30,.4)*crossLight*saturate(1.17-abs(a.x)*.27);
    float door=length(float2(frac((a.z-6.6)/8.9+.5)*8.9-4.45,a.y-2.45));
    light+=float3(.59,.27,.095)*exp(-1.9*door)*saturate(a.x*.53);
    float2 rel=a.xz-_VanRear.xy;
    float2 tailUV=float2(abs(dot(rel,float2(_VanRear.w,-_VanRear.z)))-.76,dot(rel,_VanRear.zw));
    light+=float3(.86,.037,.015)*exp(-3*tailUV.x*tailUV.x-1.37*(tailUV.y+.5)*(tailUV.y+.5))*saturate(streetN.y);
    if(_Kind==10)light+=float3(.125,.125,.118);
    bulb=_Scene==1?float3(keyPos.z+6,keyPos.y,-keyPos.x-.65):keyPos;
 }else if(_Scene==2){
    // A break in the canopy lights the path and separates the figures from the trees.
    float leaf=grain(p.xz*.86+p.y*.35);
    float sky=.33+.67*smoothstep(.25,.78,leaf);
    float moon=saturate(dot(n,normalize(float3(.38,.83,-.39))));
    float track=1-smoothstep(.55,2.9,abs(p.x-.32*sin(p.z*.63)));
    float facing=pow(1-saturate(dot(n,v)),3);
    light=float3(.168,.25,.348)+float3(.288,.379,.515)*(moon*sky+.38*track);
    light+=float3(.116,.18,.254)*facing;
    light*=.77+.23*max(track,smoothstep(.07,.74,p.y));
    if(_Kind==10){
        float silver=dot(light,float3(.24,.63,.13));
        light=lerp(light,silver.xxx,.62)+.055;
    }else if(_VanRear.w>0 && p.y<1.7){
        // Project the two running lights onto the gravel behind the parked van.
        float2 rel=p.xz-_VanRear.xy;
        float across=abs(dot(rel,float2(_VanRear.w,-_VanRear.z)))-.76;
        float along=dot(rel,_VanRear.zw)+.63;
        float spill=saturate(1-across*across*1.6-along*along*.53);
        light+=float3(.47,.021,.012)*spill*spill*saturate(n.y);
    }
    c=lerp(c,dot(c,float3(.25,.62,.13)).xxx,.38);
 }else{
    float strength=.91;
    if(_Scene==1){
        bulb=p.z<-.99?float3(2,2.26,-3.48):float3(1.9,2.208,1.4);
        if(p.z<-.99)lampTint=float3(.50,.814,.91);
        if(p.z<=0&&p.z> -1.35)light+=float3(.105,.11,.118)*pool(p,float3(5.65,1.58,-.59));
        strength=.82;
    }else if(floorY==0){
        if(p.z<5&&p.x<8)bulb.y=2.408;
        if(p.z>=7&&p.x<3.5){
            lampTint=float3(.58,.834,.88);
            light+=float3(.10,.21,.26)*pool(p,float3(.36,2.18,8.67));
        }
        light+=float3(.057,.22,.333)*pool(p,float3(1,1.26,2.4));
    }else{
        bulb.x=8+3*clamp(floor((p.x-6.5)/3),0,floorY<0?1:2);
        strength=floorY<0?.86:.8;
        if(floorY<0)light+=float3(.05,.116,.16)*pool(p,float3(8,-1.42,7.6));
    }
    if(_Scene!=1&&p.x>12.5&&p.z>8.12){
        bulb=float3(15.68,.5,p.z<9.95?8.99:10.92);
        strength=.78;
    }
    float3 toLamp=bulb-p;
    float d2=dot(toLamp,toLamp);
    float3 L=toLamp*rsqrt(max(.0001,d2));
    float incidence=.33+.67*saturate(dot(n,L));
    float cone=.39+.61*smoothstep(.21,.88,L.y);
    beam=strength*(.28+incidence*cone)/(.64+.755*d2);
    // Roll off the hottest part of the cone on nearby hands and fixtures.
    beam=beam/(1+.51*beam);
    light+=lampTint*beam;
    // The mirror's strip casts a soft fill in front of the glass.
    if(_Scene==1&&p.z< -1.32){
        float faceLight=pool(p,float3(2,1.57,-2.88))*saturate(-n.z);
        light+=float3(.172,.152,.129)*faceLight;
    }else if(_Scene!=1&&p.z>7&&p.x<3.5){
        light+=float3(.108,.098,.09)*pool(p,float3(.86,1.55,8.67))*saturate(-n.x);
    }
    // Cool light from the TV on the worn wall and low cabinet.
    if(_Scene!=1&&floorY==0&&p.x<3&&p.z<5)
        light+=float3(.045,.122,.175)*pool(p,float3(.45,1.22,2.42));
    light*=.83+.17*smoothstep(.0,.39,q.y);
    if(_Scene==1)light+=float3(.124,.113,.095);
    if(_Scene==0){
        light*=float3(.78,.79,.815);
        if(p.x>12.5&&p.z<5&&floorY==0)light+=float3(.19,.16,.12)*pool(p,float3(15.65,1.72,2.4))*saturate(n.x);
    }
    if(_Scene==3)light*=float3(.86,.90,.96);
    if(_Map==1){
        float value=dot(c,float3(.26,.62,.12));
        float wall=1-smoothstep(.32,.68,abs(n.y));
        float centre=smoothstep(.0,.68,q.y)*(1-smoothstep(1.89,2.73,q.y));
        light*=1-.274*wall*(1-centre);
        light+=lampTint*wall*beam*.52*smoothstep(.52,1.23,q.y);
        c=lerp(c,value.xxx,_Kind==4?.42:.215);
        if(_Kind==4){
            float damp=grain(uv*3.3)*.65+grain(uv*12.2)*.35;
            c*=.794+.35*damp;
            gloss=saturate(gloss+.24*damp);
        }
    }
 }
 if(_Map>.5){
    if(_Scene==2)bulb=p+float3(.38,.83,-.39);
    if(preview)bulb=float3(p.x>70?74:44,2.9,2.4);
    float3 dir=normalize(bulb-p);
    float nl=saturate(dot(dir,n));
    float nh=saturate(dot(normalize(dir+v),n));
    float fres=pow(1-saturate(dot(n,v)),4);
    float3 key=preview?float3(1,.87,.72):(_Scene==2?float3(.46,.71,1):lampTint);
    light*=.84+nl*.37;
    if(preview)light=float3(.74,.74,.76)+.42*nl*key+.14*saturate(dot(n,float3(.8,.3,-.51)));
    if(_Map==1&&abs(n.y)<.5)light*=.76+.24*smoothstep(0,.54,q.y);
    float spec=pow(nh,lerp(9,78,gloss))*nl;
    c*=ao;
    c+=key*(spec*(.048+.34*gloss+.1*metal)+fres*gloss*.095);
    if(!preview&&_Map==1&&_Kind==4){
        float reflection=pow(nh,42)*(.32+gloss)*saturate(beam*8);
        c+=key*reflection*.36;
    }
 }
 if(!alley&&_HasDepth>.5&&p.x<20&&q.y<2.2&&_Scene!=2){
    float2 s=(p.xz-float2(8,5)+n.xz*.045)*.05+.5;
    float2 a=float2(.0034,.0016),b=float2(-a.y,a.x);
    float occNear=(blocked(s+a,p.y)+blocked(s-a,p.y)+blocked(s+b,p.y)+blocked(s-b,p.y))*.25;
    float occFar=(blocked(s+3*a,p.y)+blocked(s-3*a,p.y)+blocked(s+3*b,p.y)+blocked(s-3*b,p.y))*.25;
    float sh=occNear*.62+occFar*.38;
    light*=1-sh*(.29+.20*saturate(n.y))*(1-smoothstep(1.6,2.15,q.y));
 }

 if(_Role==4&&abs(local.x)>.11&&local.y> .908&&local.y<1.18&&c.r>c.b*1.14)c=float3(.21,.27,.34);
 if(_Role< -1.5)c=float3(.12,.073,.054)+min(.14,dot(c,float3(.38,.46,.16))*.47)*float3(1,.77,.63);
 if(_Role<-.5){
    float key=saturate(dot(n,normalize(float3(-.52,.78,.67))));
    light*=.62+.52*key+.08*saturate(n.y);
    if(_Kind==5)light*=.96+.045*sin(local.x*1100.)*cos(local.y*740.);
 }
 float edgeLight=pow(1-saturate(dot(n,v)),3);
 c=c*light+edgeLight*(preview?.042:.021);
 if(_Kind==10)c+=float3(.83,.026,.011)*tailLamp;
 if(_Kind==11){
    float mould=grain(uv*16)*.65+grain(uv*90)*.35;
    c=lerp(c*float3(.82,1.1,.74),float3(.21,.305,.16),smoothstep(.51,.72,mould));
 }
 if(_Kind==12)c=lerp(c*1.26,float3(.68,.812,.89),.06+.16*smoothstep(.5,.86,grain(uv*220)));
 if(_Kind==13)c=c*1.56+float3(.082,.087,.091)*pow(saturate(dot(n,normalize(v+float3(-.36,.63,.48)))),9);
 if(_Kind==14){
    float2 a=street.xz;
    float water=grain(a*float2(3,15))*.47+grain(a*float2(11,138))*.53;
    float rain=smoothstep(.37,.72,water)*(.32+.68*grain(a*3));
    float x=a.x+(water-.5)*.95;
    if(!alley){
        // The escape road has its own lamps and can load without visiting the alley.
        float dz=a.y-8*floor(a.y/8)-2;
        float lamp=exp(-3.3*abs(abs(x)-2.16)-.13*dz*dz);
        c+=rain*(float3(.23,.3,.41)*.32+float3(.91,.56,.32)*lamp);
    }else{
    float store=exp(-.45*abs(x-.63)-.15*max(0,_AlleyLayout.x-.86-a.y));
    float pole=clamp(floor((a.y-_AlleyLayout.y+2.1)/_AlleyLayout.z+.5),0,floor((_AlleyLayout.x-_AlleyLayout.y)/_AlleyLayout.z));
    float dz=a.y-_AlleyLayout.y-pole*_AlleyLayout.z+2.1;
    float lamp=exp(-3.6*abs(x-1.54)-.129*dz*dz);
    float tail=exp(-4*abs(abs(x-_VanRear.x)-.76)-.43*abs(a.y-_VanRear.y+1.2))*step(a.y,_VanRear.y+.15);
    float3 tint=fmod(pole,2)<1?float3(.91,.49,.21):float3(.27,.56,.82);
    c+=rain*(float3(.23,.86,.94)*store+tint*lamp+float3(.88,.035,.009)*tail);
    }
    c*=.51+.58*water;
 }
 if(_Kind==17){
    float2 packs=street.xy*float2(8,2.8);
    float2 q1=frac(packs);
    float k=hash(floor(packs));
    float3 package=lerp(float3(.93,.31,.13),float3(.1,.69,.87),step(.48,k));
    package=lerp(package,float3(.98,.76,.12),step(.79,k));
    c=lerp(float3(.86,1,.94),package,step(.11,q1.x)*step(q1.x,.91)*step(q1.y,.74+.15*k));
    c*=.6+.38*sin(q1.x*2.92);
    if(q1.y<.083)c=float3(.07,.23,.28);
    if(q1.y>.32&&q1.y<.46)c=lerp(c,1,.77);
 }
 if(_Kind==6)c=_Color.rgb;
 if(_Kind==8)c+=(preview?1:.6)*(.28*edgeLight+.14*pow(abs(dot(reflect(v,n),normalize(float3(.2,1,-.3)))),8));
 if(_Kind==9){
    float cloud=grain(uv*2.6);
    float streak=grain(uv*float2(78,3.8));
    c=_Color.rgb*(.35+.37*cloud+.17*streak+.09*n.y);
 }
 float dist=length(_WorldSpaceCameraPos-p);
 if(alley){
    if(_Kind==6&&street.z<_AlleyLayout.x-2)c*=.59;
    c=lerp(c,float3(.033,.062,.099),saturate(dist*.012)*(1-step(16.9,_Kind))*(_Kind==6?.24:1));
    c+=float3(.03,.101,.097)*exp(-.46*length(street-float3(.63,2.41,_AlleyLayout.x-.32)));
 }else if(_Scene==2&&!preview){
    float mist=1-exp2(-max(0,dist-1.5)*(.085+.065*saturate(1.5-p.y)));
    c=lerp(c,float3(.098,.161,.212),mist);
    if(_BlastLight.w>0){
        float3 delta=_BlastLight.xyz-p;
        c+=float3(1,.39,.068)*_BlastLight.w*(.16+saturate(dot(n,normalize(delta))))/(1+.09*dot(delta,delta));
    }
 }else c=lerp(c,float3(.036,.067,.096),saturate(dist*.012));
 if(_Siren.x>90 && p.x>80 && _WorldSpaceCameraPos.x>80 && _Kind!=6){
    float3 delta=_Siren.xyz-p;
    float pulse=abs(_Siren.w);
    float3 spill=lerp(float3(.06,.19,1),float3(1,.068,.045),step(0,_Siren.w));
    float lamp=pow(saturate(dot(n,normalize(float3(-.2,.88,.4)))),2);
    c=lerp(c,dot(c,float3(.23,.61,.16)).xxx,.35)*float3(.32,.443,.59)*(.88+.51*lamp);
    c+=spill*pulse*(.33+.4*saturate(dot(normalize(delta),n)))/(1+.11*dot(delta,delta));
    c=lerp(c,float3(.079,.116,.158),smoothstep(5,16,dist)*.85);
 }
 #if defined(UNITY_STEREO_INSTANCING_ENABLED)
 // A screen-space dither swims against the reprojected world on Link.
 return float4(c*_Exposure,1);
 #else
 return float4(c*_Exposure+(hash(i.pos.xy)-.5)*.022,1);
 #endif
}
ENDCG
}
}
}
