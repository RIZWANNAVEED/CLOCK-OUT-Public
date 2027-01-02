Shader "ClockOut/Phosphor"
{
    Properties {
        [PerRendererData] _MainTex("Texture",2D)="white"{}
        _Feed("Camera",2D)="black"{}
        _Flow("Flow",Vector)=(0,0,0,0)
    }
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Feed); SAMPLER(sampler_Feed);
            float4 _Flow;
            struct V {float4 pos:POSITION;float2 uv:TEXCOORD0;};
            struct F {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
            F vert(V v){F o;o.pos=TransformObjectToHClip(v.pos.xyz);o.uv=v.uv;return o;}
            half4 frag(F i):SV_Target {
                half3 col=SAMPLE_TEXTURE2D(_Feed,sampler_Feed,i.uv).rgb;
                float2 uv=(i.uv-.5)*2;
                float a=1-.24*dot(uv,uv);
                return half4((col*half3(.55,.95,.83)+half3(.008,.02,.015))*a*(.88+.12*cos(i.uv.y*322)),1);
            }
            ENDHLSL
        }
    }
}
