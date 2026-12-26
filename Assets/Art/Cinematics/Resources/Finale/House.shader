Shader "ClockOut/HouseCutaway"
{
    Properties
    {
        [PerRendererData] _MainTex ("Surface", 2D) = "white" {}
        _Cut ("Opening", Vector) = (0,0,0,0)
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
            float4 _Cut;
            half4 _Tint;
            struct V {float4 pos:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR;};
            struct F {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; float2 world:TEXCOORD1;};
            F vert(V v)
            {
                F o;o.world=TransformObjectToWorld(v.pos.xyz).xy;
                o.pos=TransformObjectToHClip(v.pos.xyz);o.uv=v.uv;o.color=v.color;return o;
            }
            half4 frag(F i):SV_Target
            {
                half4 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                if(_Cut.w>1.5)
                {
                    // Extract the stained wood of the near banister from the original stair plate.
                    float y=i.uv.y-.59*i.uv.x;
                    clip(min(min(y-.101,.239-y),min(i.uv.x-.078,.963-i.uv.x)));
                    c.a*=1-smoothstep(.058,.18,c.r);
                }
                else
                {
                    float d=abs(i.world.x-_Cut.x);
                    if(_Cut.w < -1.5 && i.uv.y>.307 && i.uv.y<.528)clip(d-.596);
                    clip(_Cut.w<0?d-_Cut.y:min(_Cut.y-d,i.world.y-_Cut.z));
                }
                return c*i.color*_Tint;
            }
            ENDHLSL
        }
    }
}
