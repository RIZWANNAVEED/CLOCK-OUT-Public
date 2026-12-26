Shader "ClockOut/Monsoon"
{
    Properties
    {
        [PerRendererData] _MainTex ("Cloud bank", 2D) = "black" {}
        [Toggle(_TILE)] _Tile ("Wet tiles", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend One OneMinusSrcAlpha
        ColorMask RGB
        ZWrite Off
        Cull Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local _TILE
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings { COMMON_2D_OUTPUTS half level : TEXCOORD1; };
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = v.uv;
                o.level = v.color.a * unity_SpriteColor.a;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.uv;
                half fade = smoothstep(0,.23,uv.y) * smoothstep(0,.11,1-uv.y);
                #if defined(_TILE)
                    // Break the reflected cloud bank into uneven strips on the glossy tile.
                    float stripIndex = floor(uv.y * 152);
                    float row = frac(52.982 * frac(stripIndex*.00584));
                    float x = uv.x + .024*row;
                    float3 grainSeed = frac(float3(floor(508*x),stripIndex,stripIndex) * float3(.1031,.11369,.13787));
                    grainSeed += dot(grainSeed,grainSeed.yzx + 19.19);
                    float grain = frac((grainSeed.x+grainSeed.y)*grainSeed.z);
                    half bay = smoothstep(.59,.73,uv.x) * smoothstep(.06,.22,1-uv.x);
                    uv.x += (grain-.5) * .057;
                    uv.y = 1-uv.y + (row-.5)*.102;
                    half3 sky = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
                    half3 light = half3(.009,.027,.051) + sky * half3(.11,.24,.38);
                    return half4(light * i.level * fade * bay * (.13 + .87*grain*grain), 0);
                #else
                    // Attenuate the brightest filament between distant strikes.
                    half3 bank = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).rgb;
                    half3 ambient = min(bank, half3(.062,.087,.12)) * .41;
                    half3 storm = bank * half3(.78,.94,1.14) + half3(.018,.038,.061);
                    half opacity = .58h;
                    fade *= smoothstep(.21,.29,1-uv.y) * smoothstep(0,.04,1-abs(2*uv.x-1));
                    return half4(ambient + i.level * storm, opacity) * fade;
                #endif
            }
            ENDHLSL
        }
    }
}
