Shader "ClockOut/Office Figure"
{
    Properties
    {
        [PerRendererData] _MainTex ("Character piece", 2D) = "white" {}
        _MaskTex ("Mask", 2D) = "white" {}
        _NormalMap ("Normal", 2D) = "bump" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/ShapeLightShared.hlsl"
            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings
            {
                COMMON_2D_LIT_OUTPUTS
                float2 lane : TEXCOORD2;
                half4 tint : COLOR;
            };
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Lit2DCommon.hlsl"

            half _OfficeStorm;
            float _EngineeringSpan;
            Varyings Vert(Attributes v)
            {
                SetUpSpriteInstanceProperties();
                v.positionOS = UnityFlipSprite(v.positionOS, unity_SpriteProps.xy);
                Varyings o = CommonLitVertex(v);
                o.tint = v.color * unity_SpriteColor;
                o.lane = TransformObjectToWorld(v.positionOS).xy;
                return o;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half4 lit = CommonLitFragment(i, i.tint);
                // Sample towards the fixtures in world space even on mirrored,
                // articulated sprites. Keep the lower legs in the floor shadow.
                float bay = clamp(floor((i.lane.x + 8.12) / max(1, _EngineeringSpan)),0,3);
                float x = i.lane.x - bay * _EngineeringSpan;
                half warm = 1-smoothstep(.2,2.35,abs(x+6.23));
                half red = smoothstep(4.15,7.6,i.lane.x - 3 * _EngineeringSpan);
                half high = smoothstep(-2.48,-1.26,i.lane.y);
                float source = lerp(-1.4,-6.23,warm) + red*9.3;
                float2 dx = ddx(i.uv) * clamp(source-x,-1,1);
                float2 dy = ddy(i.uv) * sign(ddy(i.lane.y));
                float2 rim = (dx + 1.25*dy) * clamp(.010 * _ScreenParams.y / unity_OrthoParams.y,.65,2.1);
                half open = 1 - SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + rim).a;
                half soft = 1 - SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv + 2.5*rim).a;
                half3 light = lerp(half3(.10,.245,.37), half3(.58,.245,.061), warm);
                light = lerp(light,half3(.5,.061,.025),red);
                half energy = .25 + _OfficeStorm * .62 + .12 * warm;
                lit.rgb += light * (open*.72 + soft*.28) * high * energy * saturate(.24 + 4*lit.g);
                return lit;
            }
            ENDHLSL
        }
    }
}
