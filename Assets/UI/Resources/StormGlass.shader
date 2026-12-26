Shader "ClockOut/StormGlass"
{
    Properties { [PerRendererData] _MainTex ("Glass", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _Weather; // seconds, exposure, lightning, shadow on menu side
            float4 _Crop;
            struct V { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct F { float4 position : SV_POSITION; float2 uv : TEXCOORD0; };
            F vert(V v)
            {
                F o;
                o.position = TransformObjectToHClip(v.position.xyz);
                o.uv = v.uv;
                return o;
            }

            // Sparse fast streaks on two planes. Fixed glass and figures stay still.
            half Rain(float2 p, float time, float density)
            {
                p.x -= .034 * p.y;
                float x = p.x * density;
                float n = frac(frac(floor(x) * .618034) * 57.137);
                float y = frac(p.y * 2.2 + n * 19 + time * (1.4 + n));
                float tail = saturate(1 - 11 * y);
                return saturate(1 - abs(frac(x) - .5) * 9) * tail * tail * n;
            }

            half4 frag(F i) : SV_Target
            {
                float2 uv = i.uv * _Crop.xy + _Crop.zw;
                half3 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
                float t = _Weather.x;
                half flash = _Weather.z;
                half rain = Rain(uv, t, 225) + .65 * Rain(uv + .182, t * 1.26, 139);
                half menu = smoothstep(.16, .60, i.uv.x);
                half glint = saturate(1 - length((uv - float2(.63, .88)) * float2(3, 1.65)));
                half3 tint = half3(.48,.82,1);
                col = col * (_Weather.y + flash * 1.75) + glint * glint * tint * flash * .34;
                col += rain * tint * (.035 + flash * .32 + _Weather.y * .10);
                col *= lerp(1, .22 + .78 * menu, _Weather.w);
                col += half3(.001, .002, .003);
                return half4(col, 1);
            }
            ENDHLSL
        }
    }
}
