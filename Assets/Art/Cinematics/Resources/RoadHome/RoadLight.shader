Shader "ClockOut/RoadLight"
{
    Properties
    {
        _MainTex("Texture",2D)="white"{}
        _Layer("Surface",Float)=0
        _Z("Depth",Float)=1
        _Road("Road",Vector)=(0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Cull Off ZWrite [_Z] ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            float4 _Road;
            float _Layer;
            struct V{float4 pos:POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;};
            struct F{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;float3 cam:TEXCOORD1;};
            F vert(V v)
            {
                F o; o.pos=TransformObjectToHClip(v.pos.xyz);
                o.cam=TransformWorldToView(TransformObjectToWorld(v.pos.xyz));
                o.uv=v.uv;o.tint=v.tint;return o;
            }
            half4 frag(F f):SV_Target
            {
                float2 uv=f.uv;
                float z=max(.1,-f.cam.z);
                float cone=1-smoothstep(.12,.49,abs((f.cam.x-z*_Road.w)/(z+6)));
                float lights=cone*(1-smoothstep(10,52,z));
                float fog=smoothstep(12,130,z)*.88;
                float3 mist=lerp(float3(.032,.057,.079),float3(.14,.085,.053),saturate(_Road.z));
                fog=max(fog,smoothstep(10,62,z)*saturate((_Road.z-1)*2.4));
                if(_Layer==0)return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv);
                if(_Layer==7)
                {
                    float4 blades=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*.28);
                    float variation=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*.09).r;
                    float3 lawn=blades.rgb*float3(.53,.63,.77)*(.68+2.1*variation)*(.48+1.44*lights);
                    return half4(lerp(lawn,mist,fog),1);
                }
                if(_Layer==1)
                {
                    float2 asphalt=uv*.136;
                    float3 a=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,asphalt).rgb;
                    float n=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,asphalt*float2(.31,1.9)).g;
                    float2 q=uv;
                    float stripe=1-smoothstep(.055,.11+.001*z,abs(abs(q.x)-1.875));
                    stripe*=step(.48,frac(q.y*.124));
                    float edge=1-smoothstep(.062,.103+.001*z,abs(abs(q.x)-5.58));
                    float junction=step(143,fmod(q.y+160,160));
                    float zebra=step(.48,frac(q.x*1.11))*step(143,fmod(q.y+160,160))*step(fmod(q.y+160,160),145.5);
                    float3 paint=(1-junction)*(stripe*.37+edge*float3(.54,.34,.08))+zebra*.24;
                    float wet=saturate(.83+3.1*(n-.06));
                    float3 base=a*float3(.5,.66,.83)+paint*(.57+wet*.63);
                    float pool=pow(1-abs(frac((q.y-4)/24)-.5)*2,2);
                    float3 c=base*(.32+pool*.69+lights*1.46)+lights*float3(.015,.029,.042);
                    if(abs(q.x)>6.97)
                    {
                        float2 tile=frac(q*float2(1.42,.87));
                        float joint=step(.027,min(tile.x,tile.y));
                        c=base*float3(.88,.85,.76)*(.29+joint*.59);
                    }
                    float spec=pow(saturate(1-abs(abs(q.x+(n-a.g)*9)-3.9)*.55),4);
                    c+=spec*(.09+pool)*wet*float3(.26,.46,.58);
                    float lane=abs(abs(q.x)-4.11+(n-.042)*11);
                    float shimmer=exp2(-lane*6)*saturate((n-.015)*15);
                    c+=shimmer*(.5+pool)*lerp(float3(.25,.44,.65),float3(.84,.39,.1),step(.52,frac(q.y/72)));
                    // Water collects in the two wheel tracks of each lane. The wet
                    // patches, repairs and worn paint remain anchored to world metres.
                    float rut=abs(abs(frac(q.x/3.75+.5)-.5)*3.75-.77);
                    float tracks=1-smoothstep(.105,.31,rut);
                    float grain=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*float2(.68,.28)).g;
                    float depth=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*.039+grain*.022).r;
                    float puddle=smoothstep(.056,.123,depth*.72+grain*.36+n*.12);
                    float paintWear=saturate((.066-grain)*9.5);
                    c*=1-.18*tracks-.26*puddle;
                    c*=1-min(.63,(edge+stripe+zebra)*paintWear);
                    float band=abs(abs(q.x+.83*(grain-.08))-4.07);
                    float streak=exp2(-band*2.15)*saturate((grain-.02)*8+.46*puddle);
                    float phase=fmod(q.y+240,24);
                    float3 lamp=lerp(float3(.21,.43,.59),float3(.99,.39,.11),
                        max(1-step(24,fmod(q.y+216,72)),step(.57,_Road.z)*(1-step(0,q.x))));
                    c+=lamp*streak*(.16+.84*smoothstep(1,16,phase)*(1-smoothstep(16,21,phase)));
                    c+=float3(.21,.3,.35)*puddle*(.08+.32*lights+.11*tracks);
                    float seam=abs(frac((q.y+grain*.17)*.079)-.5);
                    c*=.76+.24*smoothstep(.0004,.004+z*.0001,seam);
                    float studs=(1-smoothstep(.035,.08,abs(abs(q.x)-5.37)))*(1-smoothstep(.07,.13,abs(fmod(q.y+72,6)-3)));
                    c+=studs*float3(1.4,.72,.13)*(lights+.27);
                    c+=float3(.004,.008,.012);
                    return half4(lerp(c,mist,fog),1);
                }
                if(_Layer==5)
                {
                    float2 d=2*uv-1;
                    float r=saturate(1-dot(d,d));
                    return half4(f.tint.rgb,f.tint.a*r*r*r*(1-fog));
                }
                if(_Layer==6)
                {
                    float s=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*float2(.55,.27)-_Road.y*float2(.038,.14)).g;
                    float2 p=(uv-.5)*2; p.x+=sin(uv.y*17+_Road.y*7)*.11;
                    float m=saturate(1-dot(p,p))*(.32+s*6);
                    return half4(f.tint.rgb,saturate(m*m)*f.tint.a*(1-fog));
                }
                half4 tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*f.tint;
                if(_Layer==8)tex.a=smoothstep(.847,.946,tex.a);
                clip(tex.a-.25);
                float3 c=tex.rgb;
                if(_Layer==2)c*=.71+lights*.69;
                if(_Layer==3)c*=.69+lights*1.28;
                if(_Layer==4)c*=.97+lights*.63;
                return half4(lerp(c,mist,fog),1);
            }
            ENDHLSL
        }
    }
}
