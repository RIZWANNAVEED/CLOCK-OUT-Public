Shader "ClockOut/Wet Floor"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _FloorY ("Floor contact", Float) = -3.115
        [Toggle(_CAST)] _Cast ("Project window shadow", Float) = 0
        _Color ("Tint", Color) = (0.32, 0.48, 0.58, 0.56)
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _CAST
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            float _EngineeringSpan;
            CBUFFER_START(UnityPerMaterial)
                float _FloorY;
                half4 _Color;
            CBUFFER_END

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };
            struct Varyings
            {
                COMMON_2D_OUTPUTS
                float2 world : TEXCOORD1;
                half4 tint : COLOR;
            };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 pos = TransformObjectToWorld(UnityFlipSprite(v.positionOS, unity_SpriteProps.xy));
                #if defined(_CAST)
                    // Side light from the windows, with a stronger opposing light by the exit.
                    float height = pos.y - _FloorY;
                    float bay = clamp(floor((pos.x + 8.12) / max(1, _EngineeringSpan)), 0, 3);
                    float lane = pos.x - bay * _EngineeringSpan;
                    pos.x += height * (.12 + .34 * clamp((lane + 2) * .38, -1, 1)
                        - .9 * smoothstep(4, 7, pos.x - 3 * _EngineeringSpan));
                    pos.y = _FloorY - .16 * height;
                #endif
                o.world = pos.xy;
                o.positionCS = TransformWorldToHClip(pos);
                o.uv = v.uv;
                o.tint = v.color * unity_SpriteColor * _Color;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                float depth = _FloorY - i.world.y;
                // Only the strip of tile between the shoes and the front edge of the office reflects.
                clip(min(depth + .008, .415 - depth));
                float t = saturate(depth / .415);
                #if defined(_CAST)
                    half shadow = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).a;
                    return half4(.008, .012, .016, shadow * (.42 - .36 * t));
                #else
                float row = floor(i.world.y * 89.0);
                float ripple = frac(52.982 * frac(dot(float2(floor(i.world.x*1.9),row), float2(.06711,.00584))));
                float2 uv = i.uv;
                uv.x += (ripple - .5) * (.002 + t * .016);
                half4 sample = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                half fade = (1.0 - t) * (1.0 - t);
                return sample * i.tint * half4(1, 1, 1, fade * (.52 + .48 * ripple));
                #endif
            }
            ENDHLSL
        }
    }
}
