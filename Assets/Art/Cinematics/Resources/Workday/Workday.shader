Shader "ClockOut/Workday"
{
    Properties
    {
        [PerRendererData] _MainTex("Art",2D)="white"{}
        _Tint("Tint",Color)=(1,1,1,1)
        _Late("After hours",2D)="black"{}
        _Kind("Layer",Float)=0
        _Silhouette("Portrait silhouette",2D)="white"{}
        _Floor("Adjoining floor",2D)="black"{}
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_Floor); SAMPLER(sampler_Floor);
            TEXTURE2D(_Silhouette); SAMPLER(sampler_Silhouette);
            float4 _Tint;
            TEXTURE2D(_Late); SAMPLER(sampler_Late);
            float4 _Shift;
            float _Kind, _Swing, _Age, _Blink, _Swivel;
            float _StaffExit;
            struct V {float4 pos:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            struct F {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            F vert(V v)
            {
                F o;
                o.pos=TransformObjectToHClip(v.pos.xyz);
                o.uv=v.uv;
                o.color=v.color;
                return o;
            }
            float rect(float2 p, float4 edges)
            {
                float2 d=min(p-edges.xy,edges.zw-p);
                return saturate(min(d.x,d.y));
            }
            float rounded(float2 p,float2 halfSize,float radius)
            {
                float2 d=abs(p)-halfSize+radius;
                return length(max(d,0))+min(max(d.x,d.y),0)-radius;
            }
            float4 chairBack(float2 uv)
            {
                // The existing chair carries its wheel base through the swivel.
                // Project its curved mesh, lumbar rail and two pads from behind.
                float t=smoothstep(.12,.94,_Swivel);
                float2 p=(uv-float2(.5,0))*float2(1.24,1.04);
                float x=(p.x+.345*(1-t))/(.19+.81*t);
                float y=p.y-.036*(1-t)*x;
                float width=.306+.026*cos(9*y);
                float rim=rounded(float2(x,y-.381),float2(width,.35),.087);
                float pad=rounded(float2(abs(p.x)-.435*t,p.y-.525),float2(.092,.034),.028);
                float stem=rounded(float2(abs(p.x)-(.383+.076*p.y)*t,p.y-.306),float2(.028,.234),.019);
                float seat=rounded(float2(p.x,p.y-.117),float2(.43,.088),.063);
                float bound=min(min(pad,stem),min(seat,rim));
                clip(.005-bound);
                float mesh=smoothstep(.032,.049,-rim);
                float grain=sin(204*x)*sin(183*y);
                float sheen=.033*exp(-abs(rim+.014)*140)+.019*max(0.,y-.36);
                float3 c=float3(.009,.013,.019)*(1+.52*grain*mesh-.42*cos(9*x))+sheen;
                float lumbar=rounded(float2(x,y-.255-.13*x*x),float2(.255,.044),.029);
                c=lerp(c,float3(.012,.019,.028)+.033*smoothstep(.024,.035,y-.255),
                    smoothstep(.012,0.,lumbar));
                c+=float3(.012,.018,.024)*smoothstep(.018,0.,abs(rim+.042));
                c+=float3(.034,.036,.042)*smoothstep(.015,0.,abs(p.y-.544))*step(pad,0.);
                c+=float3(.055,.032,.015)*smoothstep(.014,0.,abs(bound+.01))*saturate(p.x*3);
                return float4(c,smoothstep(.006,-.005,bound)*smoothstep(.14,.5,_Swivel));
            }
            float4 frag(F f):SV_Target
            {
                float2 uv=f.uv;
                if (_Kind==4)
                {
                    float2 r=uv*2-1;
                    float falloff=saturate(1-dot(r,r));
                    return float4(.038,.018,.009,.52*falloff*falloff);
                }
                if (_Kind==8)return chairBack(uv)*f.color;
                if (_Kind==7)
                {
                    float4 chair=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*_Tint;
                    chair.a*=1-smoothstep(.14,.5,_Swivel)*smoothstep(.37,.405,uv.y);
                    return chair;
                }
                if (_Kind==6)
                {
                    float2 pos=float2(uv.x,1-uv.y);
                    float pad=rect(pos*1000,float4(393,315,723,383));
                    float stem=rect(float2(pos.x+.24*(pos.y-.38),pos.y)*1000,float4(492,363,571,596));
                    clip(max(pad,stem)-.5);
                    float4 padColor=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*f.color;
                    padColor.a*=1-smoothstep(.14,.5,_Swivel);
                    return padColor;
                }
                if (_Kind==0)return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*f.color*_Tint;
                if (_Kind==5)
                {
                    // Only the neutral portrait joint uses this texture window.
                    float2 eye=(uv-float2(.369,.803))*float2(85,110);
                    if(_Blink>0 && dot(eye,eye)<1)uv.y-=.013*_Blink;
                    float2 local=(uv*float2(1881,836)-float2(422,475))/float2(344,357);
                    float4 face=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv)*f.color*_Tint;
                    face.a*=SAMPLE_TEXTURE2D(_Silhouette,sampler_Silhouette,local).r;
                    return face;
                }
                bool west=_Kind==2;
                float2 size=float2(west?1882:1881,836);
                float2 p=float2(uv.x,1-uv.y)*size;
                if(!west)
                {
                    // Align the shared desk plane with the seated wrist height and fixed ground.
                    float span=smoothstep(20.,70.,p.x)*(1-smoothstep(1012.,1090.,p.x));
                    float weight=min(saturate((p.y-300)/248),saturate((665-p.y)/117));
                    p.y+=9*span*weight;
                    uv.y=1-p.y/size.y;
                }
                if (_Kind==3)
                {
                    // Hide the background walkers behind the real desk edge, screens and divider.
                    float surface=max(rect(p,float4(67,511,1012,653)),rect(p,float4(545,419,976,519)));
                    surface=max(surface,max(rect(p,float4(693,403,850,515)),rect(p,float4(252,407,393,518))));
                    clip(surface-.5);
                }
                if (west && _Swing>0 && rect(p,float4(603,184,798,625))>.01)
                {
                    // The left hinge stays fixed. Perspective shortens the wood panel as it swings inward.
                    float2 d=(p-float2(603,184))/float2(195,441);
                    // Room stays stationary as the door swings. Sample an unoccupied
                    // window, printer and filing cabinets from the office plate at native aspect.
                    float2 room=float2(1377,91)+d*float2(270,611);
                    float edge=1-.91*_Swing;
                    d.x/=edge;
                    float opening=1-.12*_Swing*d.x;
                    d.y=(d.y-.5)/max(.01,opening)+.5;
                    if(d.x>1 || d.y>1 || d.y<0)
                    {
                        float3 office=SAMPLE_TEXTURE2D_LOD(_Floor,sampler_Floor,float2(room.x/1881,1-room.y/836),0).rgb;
                        float recess=smoothstep(0,17,min(798-p.x,p.y-184))*smoothstep(0,12,625-p.y);
                        return float4(office*lerp(.22,.68,recess),1);
                    }
                    float2 source=(float2(603,184)+d*float2(195,441))/size;
                    return float4(SAMPLE_TEXTURE2D_LOD(_MainTex,sampler_MainTex,float2(source.x,1-source.y),0).rgb*(1-.51*_Swing),1);
                }
                float3 c=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
                if(!west && _Shift.x>0)
                {
                    float hour=_Shift.x;
                    float gold=smoothstep(1,2.6,hour);
                    float angle=uv.x*7.2-uv.y*2.8+hour*.63;
                    float shadow=smoothstep(.12,.21,frac(angle))*(1-smoothstep(.46,.58,frac(angle)));
                    float sunlight=smoothstep(.38,.03,uv.y);
                    c*=lerp(float3(1,1,1),float3(1.32,.79,.46),gold);
                    c*=1-shadow*sunlight*(.15+.27*gold);
                    float3 late=SAMPLE_TEXTURE2D(_Late,sampler_Late,uv).rgb;
                    // Preserve the editor window on the same desk after dark.
                    float display=rect(p,float4(697,409,844,483));
                    float3 code=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,uv).rgb;
                    late=lerp(late,code*float3(.85,1.18,1.48),display);
                    // Empty the rows in order during the closing montage.
                    float row=step(3.35,hour);
                    float sky=smoothstep(3.1,4.88,hour);
                    float background=smoothstep(145.,255.,p.y)*(1-smoothstep(580.,738.,p.y));
                    float change=max(sky,row*background);
                    // The staff change happens during the full-frame goodbye insert.
                    // Keep the interior practicals on until the alarm, independent of the sky.
                    float indoor=smoothstep(190.,340.,p.y);
                    float afterHours=(1-_Shift.w)*indoor;
                    float3 room=late*(1+1.5*(1-sky));
                    float3 warm=pow(max(room,.0001),.69)*float3(1.38,1.08,.82);
                    float pool=.55+.45*pow(abs(cos(uv.x*9.-.46)),2.);
                    room=lerp(room,warm*pool+float3(.025,.018,.011),afterHours);
                    c=lerp(c,room,change);
                    float lamp=pow(saturate(1-length((uv-float2(.41,.41))*float2(6,4))),2);
                    c+=float3(.015,.055,.105)*lamp*sky;
                    float red=_Shift.y*saturate(.26+uv.x+uv.y*.26);
                    c+=float3(.39,.012,.005)*red*(.22+c.r);
                    float cast=smoothstep(.28,.0,abs(uv.x-_Shift.z+.22*uv.y));
                    c*=1-cast*smoothstep(.39,.22,uv.y)*.84;
                }
                if(west)
                {
                    if(p.y>643 && p.x>1742)
                    {
                        float2 neighbour=float2((1882-p.x)*142./133.,168.-(p.y-643.)*142./133.)/float2(1881,836);
                        float3 next=SAMPLE_TEXTURE2D_LOD(_Floor,sampler_Floor,neighbour,0).rgb;
                        c=lerp(c,next,smoothstep(1742.,1882.,p.x)*smoothstep(643.,667.,p.y));
                    }
                    // Scanner passing under the copier lid, followed by the ejected page.
                    float phase=frac(_Age/5.5);
                    c+=rect(p,float4(1068,381,1190,389))*float3(.31,.64,.7)*saturate(1-abs(uv.x-.567-.064*phase*3)*134);
                    float paper=smoothstep(.3,.52,phase)*(1-smoothstep(.83,.98,phase));
                    c=lerp(c,float3(.73,.66,.55),rect(p,float4(1084,422,1160,421+paper*19)));
                }
                return float4(c,1);
            }
            ENDHLSL
        }
    }
}
