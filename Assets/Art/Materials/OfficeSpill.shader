Shader "ClockOut/Office Spill"
{
    Properties
    {
        [PerRendererData] _MainTex ("Quad", 2D) = "white" {}
        [Toggle(_THRESHOLD)] _Threshold ("Door threshold", Float) = 0
        [Toggle(_CEILING)] _Ceiling ("Fluorescent fixture", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend One One
        ColorMask RGB
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _ _THRESHOLD _CEILING
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            struct Attributes
            {
                COMMON_2D_INPUTS
                half4 color : COLOR;
            };
            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 tint : COLOR;
            };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = v.uv;
                o.tint = v.color * unity_SpriteColor;
                return o;
            }
            float Noise(float2 tile)
            {
                float3 q = frac(tile.xyx * float3(.1031, .11369, .13787));
                q += dot(q, q.yzx + 19.19);
                return frac((q.x + q.y) * q.z);
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2 - 1;
                #if defined(_CEILING)
                    // Suspended fluorescent tube. Dust is visible only inside the soft cone.
                    float d = .96 - i.uv.y;
                    float spread = .34 + .58 * max(0, d);
                    float side = abs(p.x) / spread;
                    float cone = smoothstep(0, .055, d) * (1-smoothstep(.15, 1.01, side))
                        * exp2(-3.5 * abs(d)) * smoothstep(0, .36, i.uv.y);
                    float halo = exp2(-abs(d)*64) * (1-smoothstep(.26, .61, abs(p.x)));
                    float2 dust = i.uv * float2(14,16) + _Time.y * float2(.028,.069);
                    float seed = Noise(floor(dust));
                    float2 drift = frac(dust) - (.15 + .70*frac(seed * float2(31, 17)));
                    float mote = (1-smoothstep(.004,.046,length(drift))) * seed * seed;
                    half energy = .48 * halo + cone * (.109 + 1.2 * mote);
                #elif defined(_THRESHOLD)
                    // Exit light through a narrow gap, reflected in broken streaks on wet tile.
                    float y = .72 - i.uv.y;
                    float x = abs(p.x);
                    float gap = (1 - smoothstep(.49, .53, x)) * exp2(-abs(y) * 315);
                    float glow = exp2(-abs(y)*26 - x*x*6);
                    float2 tile = float2(i.uv.x * 41, y * 168);
                    float band = Noise(float2(floor(tile.y), 19));
                    float grain = Noise(floor(tile + float2(17 * band, 0)));
                    float ripple = Noise(floor(tile * float2(2.4, 1.7)));
                    float width = .53 + .23*y;
                    float scatter = 1 - smoothstep(.19, width, x + .27*(grain-.5));
                    scatter *= step(0, y) * exp2(-y * 6.3) * (.022 + grain * band * (.16 + .58 * ripple));
                    half energy = (gap*1.55 + glow*.32 + scatter) * smoothstep(0, .25, 1-abs(p.y));
                #else
                    half energy = max(0, exp2(-dot(p,p)*7) - .008);
                #endif
                return half4(i.tint.rgb * (i.tint.a * energy), 0);
            }
            ENDHLSL
        }
    }
}
