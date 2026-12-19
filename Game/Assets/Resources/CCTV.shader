Shader "LastSpring/CCTV" {
    Properties { _MainTex ("Source", 2D) = "white" {} }
    SubShader {
        Cull Off ZWrite Off ZTest Always
        Pass {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Playback;
            float grainHash(float2 p) {
                float3 q=frac(p.xyx*float3(.1031,.1030,.0973));
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            fixed4 frag(v2f_img i):SV_Target {
                float frame=floor(_Playback*24);
                float2 uv=i.uv, d=uv-.5;
                float radius=dot(d,d);
                uv=.5+d*(.958+.084*radius);
                float rowIndex=floor(uv.y*540);
                float grain=grainHash(floor(uv*float2(960,540))+frame*13);
                float band=1-smoothstep(.001,.014,abs(frac(uv.y+_Playback*.153)-.5));
                float jitter=grainHash(float2(rowIndex,frame))-.5;
                uv.x+=jitter*(.00085+band*.009);
                float3 raw=tex2D(_MainTex,uv).rgb;
                float y=dot(raw,float3(.299,.587,.114));
                float3 c=lerp(y.xxx,raw,.29)*float3(.9,1.07,1.08);
                c=c*(1.15-.78*radius)*(.95+.05*cos(rowIndex*3.14159));
                c+=.027+(grain-.5)*.115+jitter*.025+band*grain*.096;
                return fixed4(c,1);
            }
            ENDCG
        }
    }
}
