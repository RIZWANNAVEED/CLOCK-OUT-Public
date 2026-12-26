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
                if(_Cut.w>4.5)
                {
                    // Blend only the plaster surrounding the original framed photos.
                    float2 p=(i.uv-float2(.27,.449))/float2(.151,.548);
                    c.a*=smoothstep(0,.085,min(p.x,1-p.x))*smoothstep(0,.15,p.y);
                }
                else if(_Cut.w>3.5)
                {
                    // Keep a continuous world-space plaster finish across construction spans.
                    float2 tile=abs(frac(i.world*float2(.32,.29))*2-1);
                    c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,float2(.298,.453)+tile*float2(.065,.063));
                    c.rgb*=(.52+.48*smoothstep(.45,.565,i.uv.y))*(.91+.09*cos(i.world.x*1.53));
                }
                else if(_Cut.w>2.5)
                {
                    // Feather just the stone across the floor join, never the wall or furnishings.
                    float depth=saturate((_Cut.z+.1-i.world.y)*3);
                    c.a*=smoothstep(-.012-.33*depth,0,(i.world.x-_Cut.x)*_Cut.y);
                }
                else if(_Cut.w>1.5)
                {
                    // Extract the stained wood of the near banister from the original stair plate.
                    float y=i.uv.y-.59*i.uv.x;
                    clip(min(min(y-.101,.239-y),min(i.uv.x-.078,.963-i.uv.x)));
                    c.a*=1-smoothstep(.058,.18,c.r);
                }
                else
                {
                    float d=abs(i.world.x-_Cut.x);
                    if(_Cut.w<0)
                    {
                        // The porch remains solid above the lintel and below the step.
                        if(_Cut.w < -1.5)
                            clip(max(abs(i.world.x)-_Cut.y,max(_Cut.z-i.world.y,i.world.y-_Cut.x)));
                    }
                    else clip(min(_Cut.y-d,i.world.y-_Cut.z));
                }
                return c*i.color*_Tint;
            }
            ENDHLSL
        }
    }
}
