Shader "ClockOut/Runner"
{
    Properties
    {
        _Rig("Clothing",2D)="white"{}
        _Back("Rear",2D)="white"{}
        _Face("Portrait",2D)="white"{}
        _Lamp("Streetlight",Range(0,1))=1
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent+10"}
        Pass
        {
            Cull Back ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Rig); SAMPLER(sampler_Rig);
            TEXTURE2D(_Back); SAMPLER(sampler_Back);
            TEXTURE2D(_Face); SAMPLER(sampler_Face);
            float _Lamp;
            struct Input {float4 pos:POSITION;float3 normal:NORMAL;float3 uv:TEXCOORD0;half4 color:COLOR;};
            struct Output {float4 pos:SV_POSITION;half3 light:TEXCOORD0;float3 uv:TEXCOORD1;half4 color:COLOR;half3 edge:TEXCOORD2;};
            Output vert(Input v)
            {
                Output o;
                float3 p=TransformObjectToWorld(v.pos.xyz);
                o.pos=TransformWorldToHClip(p);
                float3 n=TransformObjectToWorldNormal(v.normal);
                float3 eye=GetWorldSpaceNormalizeViewDir(p);
                half sky=saturate(dot(n,half3(-.44,.66,-.61)));
                half warm=saturate(dot(n,half3(.72,.67,.18)));
                half rim=pow(1-saturate(dot(eye,n)),3);
                o.light=half3(.37,.42,.52)+sky*half3(.49,.58,.71)
                    +_Lamp*(half3(.29,.22,.15)+warm*half3(.91,.61,.30));
                o.edge=(rim*.052+.008)*saturate(n.y+.65)*
                    lerp(half3(.46,.66,.99),half3(1,.56,.24),warm*_Lamp);
                o.color=v.color;o.uv=v.uv;
                return o;
            }
            half4 frag(Output f):SV_Target
            {
                half4 tex=half4(0,0,0,0);
                if(f.uv.z<.5)tex=SAMPLE_TEXTURE2D(_Rig,sampler_Rig,f.uv.xy);
                else if(f.uv.z<1.5)tex=SAMPLE_TEXTURE2D(_Back,sampler_Back,f.uv.xy);
                else if(f.uv.z<2.5)tex=SAMPLE_TEXTURE2D(_Face,sampler_Face,f.uv.xy);
                half3 albedo=lerp(f.color.rgb,tex.rgb,smoothstep(.25,.93,tex.a)*f.color.a);
                return half4(albedo*f.light+f.edge,1);
            }
            ENDHLSL
        }
    }
}
