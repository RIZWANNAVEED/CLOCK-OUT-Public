Shader "ClockOut/Runoff"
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
                float x=(i.uv.x*14+_Flow.z+i.uv.y*.035)*39;
                float id=frac(sin(floor(x)*12.9)*1283.5);
                float y=frac(i.uv.y*4+id*83+_Flow.x*(1+id*1.6));
                float trail=(1-smoothstep(.01,.16,abs(frac(x)-.5)))*smoothstep(.82,1.,y);
                float alpha=smoothstep(.09,.14,i.uv.y)*(.018+trail*lerp(.13,.52,_Flow.y)*step(.78-_Flow.y*.71,id));
                return half4(.45,.77,.93,alpha);
            }
            ENDHLSL
        }
    }
}
