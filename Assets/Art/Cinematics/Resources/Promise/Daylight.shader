Shader "ClockOut/Daylight"
{
    Properties
    {
        [PerRendererData] _MainTex ("Frame",2D) = "white" {}
        _Portrait ("Family portrait",2D) = "black" {}
    }
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_Portrait); SAMPLER(sampler_Portrait);
            float _Desk, _Midnight;
            float4 _Gate; // left, top, width, height in a single shot
            float4 _Lens; // sheet origin, sheet height, focus plane, rack amount
            float4 _Light; // elapsed, caption shade, contact glow, airborne dust
            struct V { float4 pos:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct F { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float alpha:TEXCOORD1; };
            F vert(V v)
            {
                F o;
                o.pos = TransformObjectToHClip(v.pos.xyz);
                o.uv = float2(v.uv.x,1-v.uv.y);
                o.alpha=v.color.a;
                return o;
            }
            float mote(float2 uv, float age, float grid)
            {
                float2 p = uv * float2(2,1) * grid + float2(-age*.19,age*.22);
                float2 cell = floor(p);
                float3 n = frac(cell.xyx * float3(.1031,.1030,.0973));
                n += dot(n,n.yzx+33.33);
                float seed = frac((n.x+n.y)*n.z);
                float2 gap = frac(p)-.18-.64*frac(n.xy);
                float density = saturate(1-dot(gap,gap)*1700);
                return density*density*saturate(3*seed-1.9) * (.65+.35*sin(seed*91+age*1.5));
            }
            // The same print is visible in the establishing shot and the focus pull.
            // Project the print into the wooden frame using its two local axes in Morning.
            float3 deskPhoto(float3 scene, float2 uv)
            {
                float2 p=uv*float2(1881,836)-float2(1504,592);
                float2 local=float2(dot(p,float2(144,28)),dot(p,float2(10,111)))/15704.;
                float2 inset=min(local,1-local)*float2(111,144);
                float border=min(inset.x,inset.y);
                if (border<0.) return scene;
                float2 printUV=(float2(836,107)+local*float2(745,544))/float2(1881,836);
                printUV.y=1-printUV.y;
                float3 printColor=SAMPLE_TEXTURE2D_LOD(_Portrait,sampler_Portrait,printUV,2.65).rgb;
                float stand=smoothstep(77.,80.,p.x-.12*p.y)*smoothstep(90.,94.,p.y);
                float contact=.42+.58*smoothstep(0.,9.,border);
                float3 paper=printColor*float3(.43,.32,.235)*contact+float3(.019,.011,.007);
                return lerp(scene,paper,smoothstep(0.,1.4,border)*(1-stand));
            }
            float4 frag(F f) : SV_Target
            {
                float2 uv = _Gate.xy + f.uv*_Gate.zw;
                // A rack between the nearer computer and the more distant photo, or phone and eyes.
                float depth = _Lens.w<0 ? smoothstep(.32,.411,uv.x) : smoothstep(.46,.70,uv.x);
                float blur = abs(depth-_Lens.z)*abs(_Lens.w);
                float2 coord = float2(uv.x,1-(_Lens.x+_Lens.y*uv.y));
                float3 rgb;
                if (blur>.25)
                {
                    // Average adjacent taps to soften the out-of-focus edges of the photograph.
                    float level=max(0,blur-.8);
                    float2 offset=(exp2(blur)-1)*float2(.000187,.000421);
                    rgb=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,coord+offset,level).rgb;
                    rgb+=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,coord-offset,level).rgb;
                    offset.y=-offset.y;
                    rgb+=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,coord+offset,level).rgb;
                    rgb+=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,coord-offset,level).rgb;
                    rgb*=.25;
                }
                else rgb=SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,coord,0).rgb;
                if (_Desk>.5) rgb=deskPhoto(rgb,uv);
                float2 edge = f.uv-.5;
                rgb *= 1-.49*dot(edge,edge);
                float lower = smoothstep(.48,1.,f.uv.y) * (1-smoothstep(.24,.72,f.uv.x));
                rgb *= 1-.86*lower*_Light.y;
                if (_Light.w>0)
                {
                    float dust = mote(f.uv,_Light.x,8.) + .55*mote(f.uv,_Light.x,14.);
                    rgb += float3(1,.81,.47)*dust*_Light.w*.32 * (1-f.uv.x);
                }
                float2 contact = (uv-float2(.419,.478))*float2(2,1);
                rgb += float3(.18,.34,.32)*_Light.z*saturate(1-7*length(contact));
                if(_Midnight>.5)rgb=rgb*float3(.12,.13,.22)+float3(.15,.002,.003)*uv.x;
                return float4(rgb,f.alpha);
            }
            ENDHLSL
        }
    }
}
