Shader "ClockOut/Rain Glass"
{
    Properties
    {
        [PerRendererData] _MainTex ("Quad", 2D) = "white" {}
        _Mist ("Window haze", Range(0,1)) = .24
        _Drops ("Drop highlights", Range(0,1)) = .58
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha
        ColorMask RGB
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Mist;
                half _Drops;
            CBUFFER_END
            struct Attributes { COMMON_2D_INPUTS };
            struct Varyings { COMMON_2D_OUTPUTS };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = v.uv;
                return o;
            }
            float Random(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031, .11369, .13787));
                q += dot(q, q.yzx + 19.19);
                return frac((q.x + q.y) * q.z);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                // Static beads on the pane. A dark rim below each bead separates it from the sky.
                float2 pane = i.uv * float2(13.7, 3.98);
                float2 grid = pane * 16.5;
                grid.x += .39 * grid.y;
                float seed = Random(floor(grid));
                float2 bead = frac(grid) - .12 - .76 * frac(seed * float2(7, 34));
                bead.x -= .39 * bead.y;
                bead.y *= .81;
                float radius = dot(bead, bead);
                half edge = (1 - smoothstep(.001, .026, radius)) * seed * seed * seed;
                half shine = edge * saturate(.47 + 6 * bead.y);

                // Water moves in narrow channels. Each trail has a different speed and length.
                float2 cell = pane * float2(16, 1.43);
                float lane = Random(float2(floor(cell.x), 11));
                cell.y += lane * 21 + _Time.y * (.07 + .32*lane);
                float id = Random(floor(cell));
                float2 p = frac(cell) - float2(.18 + .64 * id, .12);
                float offsetX = abs(p.x + .042 * frac(11 * p.y + id));
                half trail = (1 - smoothstep(.01, .12, offsetX)) * smoothstep(-.015, .004, p.y)
                    * (1 - smoothstep(0, .29 + .5 * lane, p.y));
                half head = 1 - smoothstep(.03, .22, length(float2(offsetX, p.y * 7)));
                half water = (head + trail * .38) * id * lane;
                half margin = smoothstep(.025, .11, i.uv.y) * smoothstep(.06, .16, 1-i.uv.y);
                margin *= smoothstep(.02, .05, 1-abs(i.uv.x * 2-1));
                half haze = _Mist * (.24 + .38*i.uv.y);
                half glint = _Drops * (shine * .34 + water * 1.22);
                half3 light = half3(.014,.14,.26) * haze + half3(.49,.84,1) * glint;
                return half4(light, haze * .38 + edge * .36) * margin;
            }
            ENDHLSL
        }
    }
}
