Shader "Spring/Pickup" {
 SubShader {
 Tags { "Queue"="Transparent+2" "RenderType"="Transparent" }
 Cull Off ZWrite Off ZTest LEqual
 CGINCLUDE
 #include "UnityCG.cginc"
 struct app { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct clipOut { float4 pos:SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };
 clipOut shifted(app v,float2 pixels) {
    UNITY_SETUP_INSTANCE_ID(v);
    clipOut o; UNITY_INITIALIZE_OUTPUT(clipOut,o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.pos=UnityObjectToClipPos(v.vertex);
    o.pos.xy+=pixels*o.pos.w*2.0/_ScreenParams.xy*clamp(_ScreenParams.y/800,.88,1.7)*(1+.092*sin(4*_Time.y));
    return o;
 }
 clipOut mask(app v){return shifted(v,0);}
 clipOut v00(app v){return shifted(v,float2(4.500,0.000));}
 clipOut v01(app v){return shifted(v,float2(3.182,3.182));}
 clipOut v02(app v){return shifted(v,float2(0.000,4.500));}
 clipOut v03(app v){return shifted(v,float2(-3.182,3.182));}
 clipOut v04(app v){return shifted(v,float2(-4.500,0.000));}
 clipOut v05(app v){return shifted(v,float2(-3.182,-3.182));}
 clipOut v06(app v){return shifted(v,float2(-0.000,-4.500));}
 clipOut v07(app v){return shifted(v,float2(3.182,-3.182));}
 clipOut v10(app v){return shifted(v,float2(2.000,0.000));}
 clipOut v11(app v){return shifted(v,float2(1.414,1.414));}
 clipOut v12(app v){return shifted(v,float2(0.000,2.000));}
 clipOut v13(app v){return shifted(v,float2(-1.414,1.414));}
 clipOut v14(app v){return shifted(v,float2(-2.000,0.000));}
 clipOut v15(app v){return shifted(v,float2(-1.414,-1.414));}
 clipOut v16(app v){return shifted(v,float2(-0.000,-2.000));}
 clipOut v17(app v){return shifted(v,float2(1.414,-1.414));}
 fixed4 core():SV_Target{return fixed4(.106,.648,1,.96);}
 fixed4 haze():SV_Target{return fixed4(.02,.36,1,.35+.09*sin(4*_Time.y));}
 ENDCG
 Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
 Pass {
  ColorMask 0 Stencil { Ref 1 WriteMask 1 Comp Always Pass Replace }
  CGPROGRAM
  #pragma vertex mask
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v00
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v01
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v02
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v03
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v04
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v05
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v06
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 3 WriteMask 2 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v07
  #pragma fragment haze
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v10
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v11
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v12
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v13
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v14
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v15
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v16
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 Pass {
  Stencil { Ref 0 ReadMask 5 WriteMask 4 Comp Equal Pass Invert }
  CGPROGRAM
  #pragma vertex v17
  #pragma fragment core
  #pragma multi_compile_instancing
  ENDCG
 }
 }
}
