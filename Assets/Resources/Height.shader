Shader "Spring/Height" {
 SubShader {Pass{
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct Pixel{float4 pos:SV_POSITION;float height:TEXCOORD0;};
 Pixel vert(float4 p:POSITION){
    Pixel o;o.pos=UnityObjectToClipPos(p);o.height=mul(unity_ObjectToWorld,p).y;return o;
 }
 float frag(Pixel i):SV_Target{return i.height;}
 ENDCG
 }}
}
