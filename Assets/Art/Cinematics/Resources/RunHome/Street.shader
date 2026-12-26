Shader "ClockOut/Street"
{
    Properties
    {
        [PerRendererData] _MainTex ("Surface", 2D) = "white" {}
        _Mode ("Pass", Float) = 0
        _Tint ("Light", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float _Mode;
            half4 _Tint;
            struct V {float4 pos:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR;};
            struct F {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR;};
            F vert(V v)
            {
                F o;o.pos=TransformObjectToHClip(v.pos.xyz);o.uv=v.uv;o.color=v.color;return o;
            }
            half4 frag(F i):SV_Target
            {
                // Mirror the narrow uninterrupted plaster sample between architectural bays.
                float2 uv=i.uv;
                if(_Mode==7) uv.x=.581+.033*abs(frac((uv.x-.581)*200)*2-1);
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
                if(_Mode==1) c.a=smoothstep(.847,.946,c.a);
                if(_Mode==2)
                {
                    float2 d=2*i.uv-1;
                    c.a=pow(saturate(1-dot(d,d)),2);
                }
                if(_Mode==3) c.a*=smoothstep(.135,.158,i.uv.x);
                if(_Mode==4)
                {
                    // Only the foreground ironwork crosses the survivor on the residential side.
                    c.a*=1-smoothstep(.002,.011,max(c.r,max(c.g,c.b)));
                }
                if(_Mode==5 || _Mode==6)
                {
                    // Trim both door layers to the same roofline and slanted A-pillar.
                    float2 p=float2(i.uv.x,1-i.uv.y);
                    if(_Mode==5) p=(p-float2(.46,.394))/float2(.101,.231);
                    clip(p.y-.047);
                    clip(p.y-.53*smoothstep(.21,1.08,p.x));
                }
                return c*i.color*_Tint;
            }
            ENDHLSL
        }
    }
}
