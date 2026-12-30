Shader "ClockOut/GarageLight"
{
    Properties
    {
        [PerRendererData] _MainTex("Surface",2D)="white"{}
        _Mode("Layer",Float)=0
        _Shade("Colour",Color)=(1,1,1,1)
        _Clock("Time",Float)=0
        _Drive("Travel",Float)=0
        _Door("Hinge",Float)=0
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
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float _Mode,_Clock,_Drive,_Door;
            half4 _Shade;
            struct V {float4 pos:POSITION; float2 uv:TEXCOORD0;};
            struct F {float4 pos:SV_POSITION; float2 uv:TEXCOORD0;};
            F vert(V v)
            {
                F o; o.pos=TransformObjectToHClip(v.pos.xyz);o.uv=v.uv;return o;
            }
            // Vehicle atlas coordinates measured in the source art, with a top-left origin.
            float2 wheel(float2 p,float2 centre)
            {
                float2 d=p-centre;
                if(dot(d,d)>54*54)return p;
                float s,c;sincos(-_Drive/.38,s,c);
                return centre+float2(c*d.x-s*d.y,s*d.x+c*d.y);
            }
            half4 frag(F f):SV_Target
            {
                float2 uv=f.uv;
                if(_Mode==1)
                {
                    float2 d=2*uv-1;
                    return half4(_Shade.rgb,_Shade.a*pow(saturate(1-dot(d,d)),3));
                }
                if(_Mode==2)
                {
                    float h=abs(uv.y-.5)/(.035+.45*uv.x);
                    return half4(_Shade.rgb,_Shade.a*saturate(1-h*h)*pow(1-uv.x,2));
                }
                if(_Mode==3)
                {
                    uv.x+=.0014*sin(uv.y*582+_Clock*1.65);
                    half4 col=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
                    return col*_Shade;
                }
                float2 p=float2(uv.x,1-uv.y)*float2(1774,887);
                if(_Mode==6)
                {
                    float2 d=p-float2(196,316);
                    clip(49*49-dot(d,d));
                    return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*_Shade;
                }
                if(_Mode==4)
                {
                    p=wheel(wheel(p,float2(196,316)),float2(716,316));
                    if(p.x>403+.064*(p.y-110) && p.x<625 && p.y>109 && p.y<322)
                    {
                        float edge=min(625.,465.+(p.y-105)*1.84);
                        if(p.x<edge && _Door>.001)return half4(.006,.011,.014,1);
                    }
                }
                if(_Mode==5)
                {
                    clip(p.x-403-.064*(p.y-110));
                    clip(min(625.,465.+(p.y-105)*1.84)-p.x);
                }
                half4 body=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,float2(p.x/1774.,1-p.y/887.));
                float shine=pow(saturate(1-abs(frac(_Drive*.12+uv.x*.72+uv.y*.23)-.5)*10),3);
                body.rgb+=half3(.085,.115,.14)*shine*saturate(_Drive)*smoothstep(0.64,.85,uv.y);
                return body*_Shade;
            }
            ENDHLSL
        }
    }
}
