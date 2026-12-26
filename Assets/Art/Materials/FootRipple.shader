Shader "ClockOut/Foot Ripple"
{
    Properties { [PerRendererData] _MainTex ("Tile quad", 2D) = "white" {} }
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
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            struct Attributes { COMMON_2D_INPUTS half4 color : COLOR; };
            struct Varyings
            {
                COMMON_2D_OUTPUTS
                half4 tint : COLOR;
            };
            half _OfficeStorm;
            Varyings Vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS);
                o.uv = v.uv;
                o.tint = v.color * unity_SpriteColor;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 p = i.uv*2-1;
                half t = i.tint.a;
                // Two broken crests and a trough, flattened by the grazing view.
                float2 cell = floor(i.uv*float2(37,24));
                half grain = frac(52.982 * frac(dot(cell,float2(.06711,.00584))));
                float r = length(p) + .044*(grain-.5);
                float d = r - (.12 + .82*t*(1.6-.6*t));
                float width = max(.024, .62*fwidth(d));
                half crest = 1-smoothstep(0,width,abs(d));
                half echo = 1-smoothstep(0,width,abs(d+.19));
                half dip = 1-smoothstep(0,width,abs(d+.08));
                half weight = (1-t)*(1-t) * (.18+.82*grain) * smoothstep(.09,.42,abs(p.y)+.2*t);
                half3 shine = i.tint.rgb * (crest+.43*echo) * (.57 + _OfficeStorm*.4);
                return half4(shine, dip*.48)*weight;
            }
            ENDHLSL
        }
    }
}
