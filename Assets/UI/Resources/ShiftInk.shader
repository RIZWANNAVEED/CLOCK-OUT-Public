Shader "ClockOut/ShiftInk"
{
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 pos : POSITION; float4 col : COLOR; float2 uv : TEXCOORD0; };
            struct F { float4 pos : SV_POSITION; float4 col : COLOR; float2 uv : TEXCOORD0; };
            F vert(V v)
            {
                F o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.uv = v.uv;
                o.col = v.col;
                return o;
            }
            float Grain(float2 uv)
            {
                float3 p = frac(float3(uv.xyx) * float3(.1031,.1030,.0973));
                p += dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            float4 frag(F i) : SV_Target
            {
                float2 p = i.uv * float2(976,200);
                float dotInk = Grain(floor(p));
                float worn = Grain(floor(p * .18));
                float streak = Grain(floor(float2(p.x*.045,p.y+ .09*p.x)));
                float scratch = step(.976,streak) * step(.25,dotInk);
                float fade = .7 * max(scratch,step(.987,dotInk)) + .12 * dotInk + .08 * worn;
                return float4(i.col.rgb * (1 - fade), i.col.a);
            }
            ENDHLSL
        }
    }
}
