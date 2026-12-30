Shader "ClockOut/RoadLight"
{
    Properties
    {
        _MainTex("Texture",2D)="white"{}
        _Layer("Surface",Float)=0
        _Driving("Car view",Float)=0
        _Wet("Pavement texture",2D)="gray"{}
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
            TEXTURE2D(_Wet); SAMPLER(sampler_Wet);
            float _Layer,_Driving;
            struct V{float4 pos:POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;};
            struct F{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 tint:COLOR;float3 cam:TEXCOORD1;};
            F vert(V v)
            {
                F o; o.pos=TransformObjectToHClip(v.pos.xyz);
                o.cam=TransformWorldToView(TransformObjectToWorld(v.pos.xyz));
                o.uv=v.uv;o.tint=v.tint;
                if(_Layer==11)o.pos=float4(v.uv*2-1,UNITY_NEAR_CLIP_VALUE,1);
                return o;
            }
            // Two scales of the authored asphalt give stationary repairs and
            // puddles, even when the vehicle brakes or rolls backwards.
            half3 wetStreet(float2 q,float z,float headlights)
            {
                float x=abs(q.x);
                half3 grit=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,q*.127).rgb;
                half grain=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,q*float2(.32,1.24)).g;
                half depth=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,q*.037+grain*.014).r;
                half wet=smoothstep(.041,.115,depth*.82+grain*.36);
                float rut=abs(abs(frac(q.x/3.75+.5)-.5)*3.75-.77);
                half tracks=1-smoothstep(.095,.33,rut);
                half3 tar=grit*half3(.196,.274,.335)*(.96-.29*wet-.27*tracks);
                half lamp=1-abs(frac((q.y-4)/24)-.5)*2;
                half3 spill=half3(.14,.27,.35)*(.45*depth+.23*grain)*wet;
                float intersection=fmod(q.y+160,160);
                float dash=smoothstep(.54,.56,frac(q.y*.124))*(1-smoothstep(.97,1.,frac(q.y*.124)));
                float stripe=1-smoothstep(.046,.084+.0013*z,abs(x-1.875));
                float edge=1-smoothstep(.045,.084+.0012*z,abs(x-5.58));
                float zebra=step(.48,frac(q.x*1.11))*step(143,intersection)*step(intersection,145.5);
                half wear=saturate(.94-abs(grain-.056)*8-wet*.31);
                half3 paint=(1-step(143,intersection))*(stripe*dash*half3(.216,.218,.2)+edge*half3(.24,.163,.05))+zebra*.154;
                float studs=(1-smoothstep(.025,.063,abs(x-5.37)))*(1-smoothstep(.042,.1,abs(fmod(q.y+72,6)-3)));
                if(x>6.97)
                {
                    float2 tile=frac(q*float2(1.42,.87));
                    return grit*half3(.37,.43,.48)*(.51+.44*step(.028,min(tile.x,tile.y)));
                }
                return (tar+paint*wear)*(.59+lamp*lamp*.47+headlights*.72)+spill
                    +studs*half3(.88,.56,.24)*(headlights+.21)+half3(.003,.006,.009);
            }
            half4 rainfall(float2 uv,half2 car)
            {
                float2 p=uv*float2(car.x,1);
                float border=smoothstep(.21,.55,length((uv-.5)*float2(1.15,.82)));
                // Sparse beads cling to the outer glass. Vary cell size,
                // position, meniscus and speed instead of a uniform dot grid.
                float2 grid=p*59;
                grid.x+=sin(p.y*19)*.34;
                grid.y+=_Road.y*.087;
                float2 cell=floor(grid);
                float3 seed=frac(cell.xyx*float3(.1031,.103,.0973));
                seed+=dot(seed,seed.yzx+33.33);
                float3 rnd=frac((seed.xxy+seed.yzz)*seed.zyx);
                float2 beadPos=frac(grid)-.19-.62*rnd.xy;
                beadPos.y*=.58+.35*rnd.y;
                float radius=dot(beadPos,beadPos);
                half bead=(1-smoothstep(.001,.012+.022*rnd.x,radius))*step(.78,rnd.z)*border;
                float2 wind=uv-.5;
                float2 flow=p*float2(172,12);
                flow.x+=wind.x*flow.y*1.57;
                flow.y+=_Road.y*(9+car.y*16);
                half streak=smoothstep(.135,.27,SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,flow*.044).r);
                return half4(.46,.68,.79,bead*(.024+.21*smoothstep(-.06,.058,beadPos.y))+
                    streak*(.032+.064*border));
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
                if(_Driving>0)
                {
                    if(_Layer==11)return rainfall(uv,f.tint.xy);
                    // Rain and headlight haze pull the distant colours towards the
                    // cool garage exit. Retain the glow of fires at Canal Road.
                    mist=lerp(float3(.015,.037,.055),float3(.062,.055,.054),saturate(_Road.z));
                    fog=max(fog,.45*smoothstep(8,85,z));
                    if(_Layer==0)
                    {
                        half3 sky=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
                        return half4(sky*half3(.52,.63,.73)+mist*.47,1);
                    }
                    if(_Layer==1)return half4(lerp(wetStreet(uv,z,lights),mist,fog),1);
                    if(_Layer==9)
                    {
                        float3 world=mul(UNITY_MATRIX_I_V,float4(f.cam,1)).xyz;
                        float k=_WorldSpaceCameraPos.y/max(.1,_WorldSpaceCameraPos.y-world.y);
                        float2 ground=lerp(_WorldSpaceCameraPos.xz,world.xz,k);
                        float2 ripple=SAMPLE_TEXTURE2D(_Wet,sampler_Wet,ground*float2(.23,1.46)).rg;
                        float2 delta=(ripple-.052)*float2(.14,.47);
                        float2 local=frac(uv*2);
                        // Keep the sample in its source tile at atlas boundaries.
                        half4 reflection=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv+clamp(delta,-local*.46,(1-local)*.46));
                        return half4(reflection.rgb*half3(.68,.89,.98),
                            reflection.a*(1-fog)*saturate(.48-3.2*ripple.g)*(.37+.63*k));
                    }
                    if(_Layer==10)
                    {
                        float grain=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*float2(.51,5.32)).g;
                        float ripples=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv*float2(.41,.82)).r;
                        float band=abs(uv.x-.5+(grain-.056)*.97+(ripples-.056)*.42);
                        float core=exp2(-band*23)+.18*exp2(-band*7);
                        float shape=smoothstep(0,.72,uv.y)*(1-smoothstep(.89,1,uv.y));
                        return half4(f.tint.rgb,core*shape*smoothstep(.037,.106,grain+.21*ripples)*f.tint.a*(1-fog));
                    }
                }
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
                if(_Driving>0)
                {
                    if(_Layer==2)c*=float3(.54,.67,.75)*(.57+.27*lights);
                    if(_Layer==3)c*=float3(.8,.92,.98)*(.53+lights*.89);
                    if(_Layer==4)c*=.77+lights*.32;
                    return half4(lerp(c,mist,fog),1);
                }
                if(_Layer==2)c*=.71+lights*.69;
                if(_Layer==3)c*=.69+lights*1.28;
                if(_Layer==4)c*=.97+lights*.63;
                return half4(lerp(c,mist,fog),1);
            }
            ENDHLSL
        }
    }
}
