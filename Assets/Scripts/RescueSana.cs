using UnityEngine;
using static UnityEngine.Mathf;
using Beat=ClockOut.RescueRun.Beat;

namespace ClockOut
{
    // Independent joint rig, with the same floor, stride and interaction timing as Ayaan.
    sealed partial class RescueStage
    {
        readonly SpriteRenderer[] sana=new SpriteRenderer[10];
        readonly GameObject female=new("Sana Iqbal");
        void RigSana()
        {
            female.transform.SetParent(root.transform,false);
            var tex=Resources.Load<Texture2D>("Rescue/Sana");
            var mat=Ink(0,new Color(.79f,.86f,.94f));
            mat.mainTexture=tex;
            Sprite Cut(int x,int y,int w,int h,float px,float py)
            {
                var sp=Sprite.Create(tex,new Rect(x,tex.height-y-h,w,h),new Vector2(px,py),w,0,SpriteMeshType.FullRect);
                art.Add(sp);return sp;
            }
            var head=Cut(43,18,424,483,.48f,.09f);
            var torso=Cut(613,10,326,496,.478f,.05f);
            var sleeve=Cut(1132,13,257,485,.48f,.855f);
            var hand=Cut(172,534,184,484,.38f,.94f);
            var thigh=Cut(619,532,268,483,.51f,.905f);
            var boot=Cut(1144,532,290,483,.39f,.94f);
            void Bone(int i,Sprite image)
            {
                var p=Part("Sana",i+11,image,mat);
                p.transform.SetParent(female.transform,false);
                if(i<4)p.color=new Color(.69f,.72f,.76f);
                sana[i]=p;
            }
            Bone(0,sleeve);Bone(1,hand);Bone(2,thigh);Bone(3,boot);
            Bone(4,thigh);Bone(5,boot);Bone(6,torso);Bone(7,head);Bone(8,sleeve);Bone(9,hand);
        }
        static Vector2 Offset(float x,float y,float angle)
        {
            float a=angle*Deg2Rad;
            return new Vector2(x*Cos(a)-y*Sin(a),y*Cos(a)+x*Sin(a));
        }
        void Colleague(RescueRun r)
        {
            var s=r.Sana;var b=r.State;
            float a=r.Age,t=r.Clock,u=s.Stride*PI*2;
            bool stairs=b==Beat.Stairs;
            bool glass=r.SanaDepth>.5f;
            float retreat=stairs?1:0;
            bool caught=b==Beat.Capture && r.SanaCaught;
            float stumble=b==Beat.Crash?Sin(PI*S(a/.78f)):0;
            float y=stairs?Lerp(.02f,.38f,S(a/.72f))+r.StairStep*RescueRun.StepRise:Lerp(.02f,CabinFloor,r.SanaDepth);
            float x=s.X+.105f*stumble;
            if(b==Beat.Chase || b==Beat.FinalRun || caught)y+=RescueRun.Detour(x);
            female.SetActive(b<Beat.Exit && (!stairs || a<6.36f) || b==Beat.Capture && r.SanaCaught);
            if(!female.activeSelf)return;
            var tr=female.transform;
            tr.localPosition=new Vector2(x,y);
            float size=Lerp(1,.946f,r.SanaDepth);
            // Keep her profile facing the escape route while being grabbed from behind.
            tr.localScale=new Vector3(s.Side*size,size,1);
            float fade=stairs?1-S((a-5.54f)/.8f):1;
            for(int i=0;i<10;i++)
            {
                sana[i].sortingOrder=i+(glass?-13:11);
                var c=sana[i].color;c.a=fade;sana[i].color=c;
            }
            Contact(1,x,y,glass?-14:9,fade);
            void Place(int i,Vector2 anchor,float angle,float width,float length)
            {
                var bone=sana[i].transform;
                bone.SetLocalPositionAndRotation(anchor,Quaternion.Euler(0,0,angle));
                bone.localScale=new Vector3(width,length/sana[i].sprite.bounds.size.y,1);
            }
            bool panic=b==Beat.Grab || caught;
            bool rescued=b==Beat.Free;
            float press=b==Beat.CountIn?S((a-.9f)*2.1f):b==Beat.Sync?1:b==Beat.Lift?1-S((a-.55f)*2):0;
            float move=(r.Moving || stairs || b==Beat.Rejoin)?Clamp01(s.Speed/1.2f):0;
            float run=move*Clamp01((s.Speed-2.51f)*.92f);
            float crouch=s.Low;
            float strain=panic?S(a/.22f):rescued?1-S(a/.46f):0;
            float shake=strain*(.65f*Sin(t*11)+.35f*Sin(t*17));
            float gasp=b==Beat.Drop?Sin(a*PI/2.5f):rescued?1-Clamp01(a):0;
            bool conversation=b is Beat.GlassRoom or Beat.Rescue or Beat.Goodbye;
            float rock=conversation?0:Sin(t*5)*.008f;
            float response=conversation?r.Gesture:0;
            float speak=r.Caption.Speaker=="SANA"?response:0;
            float incline=3*response-8*speak-(6+run*16+crouch*18+shake*6+rock*94)+gasp*14-14*stumble+9*strain;
            if(conversation)incline=-2+.52f*Sin(t*3)+response-3*speak;
            float hipY=.94f-.345f*crouch-.09f*run-.12f*gasp-.1f*stumble-.09f*strain+rock+(.036f-.019f*crouch)*move*Sin(u*2);
            var hip=new Vector2(-.04f*gasp,hipY);
            Place(6,hip,incline,.335f,.591f);
            var neck=hip+Offset(.004f,.48f,incline);
            float nod=conversation?response*(-4+1.1f*Sin(t*3))+speak*6:r.Caption.Speaker=="SANA"?Sin(t*8)*2.4f:0;
            Place(7,neck,nod+3+rock*176+shake*9-7*run-7*gasp,.315f,.367f);
            for(int i=0;i<2;i++)
            {
                int j=i*2;float sign=i*2-1;
                float phase=Repeat(s.Stride+.5f*i,1);
                float support=Lerp(.56f+.057f*crouch,.32f,run);
                float swing=Clamp01((phase-support)/(1-support));
                float rise=Sin(swing*PI);
                float sweep=phase<support?.5f-phase/support:SmoothStep(-.5f,.5f,swing);
                float span=Lerp(Lerp(1.48f,RescueCompanion.CrouchCycle,crouch),2.95f,run)*support;
                var heel=new Vector2(Lerp(sign*(.138f+.048f*crouch),sweep*span,move),
                    .093f+rise*move*(.13f-.06f*crouch+run*.27f+retreat*.15f));
                if(stairs && a>=.72f)
                {
                    // One foot stays planted while the other steps onto the next tread.
                    int n=FloorToInt(r.StairStep);
                    float progress=r.StairStep-n;
                    bool lifting=n%2==i;
                    float step=lifting?Lerp(Max(0,n-1),n+1,S(progress)):n;
                    float relative=step-r.StairStep;
                    heel.x=-s.Side*relative*RescueRun.TreadWidth+sign*.026f;
                    heel.y=.092f+relative*RescueRun.StepRise+(lifting?.108f*Sin(PI*progress):0);
                }
                Vector2 leg=Vector2.ClampMagnitude(heel-hip,.895f);
                Vector2 knee=hip+leg*.5f+new Vector2(-leg.y,leg.x).normalized*Sqrt(Max(.0001f,.45f*.45f-leg.sqrMagnitude*.25f));
                float Angle(Vector2 d)=>Atan2(d.x,-d.y)*Rad2Deg;
                Place(2+j,hip,Angle(knee-hip),.224f,.544f);
                Place(3+j,knee,Angle(hip+leg-knee),.285f,.577f);
                var shoulder=hip+Offset(-sign*.016f,.45f,incline);
                float upper=-8-sign*Cos(u-.9f)*move*(20+run*24-10*crouch)+crouch*8;
                float lower=upper+42+38*run+22*crouch;
                float raised=b==Beat.GlassRoom?S((a-2)/.94f)*(1-S((a-6)/1.1f)):0;
                upper=Lerp(upper,37+sign*6,gasp);
                lower=Lerp(lower,126+sign*8,gasp);
                upper=Lerp(upper,36+sign*31,stumble);
                lower=Lerp(lower,100+sign*37,stumble);
                upper=Lerp(upper,24+sign*12+shake*10,strain);
                lower=Lerp(lower,151+sign*17-shake*13,strain);
                if(press>0 && i==1)
                {
                    // Both hands and switch art use the same world-space button coordinates.
                    Vector2 aim=new Vector2(RescueRun.ButtonX(0)-x-(r.LeftOn?0:.076f),RescueRun.ButtonHeight-y)-shoulder;
                    const float sleeveLength=.301f,palmLength=.331f;
                    float d=Clamp(aim.magnitude,.031f,sleeveLength+palmLength);
                    float elbow=Acos(Clamp((d*d+sleeveLength*sleeveLength-palmLength*palmLength)/
                        (2*d*sleeveLength),-1,1))*Rad2Deg;
                    float shoulderAngle=Angle(aim)-elbow;
                    upper=LerpAngle(upper,shoulderAngle,press);
                    lower=LerpAngle(lower,Angle(aim-Offset(0,-sleeveLength,shoulderAngle)),press);
                }
                if(conversation && i==1)
                {
                    upper=Lerp(upper+speak*11,44,raised);
                    lower=Lerp(lower+speak*58,146+5*speak,raised);
                }
                Place(j*4,shoulder,upper,.198f,.406f);
                Place(j*4+1,shoulder+Offset(0,-.301f,upper),lower,.15f,.389f);
            }
        }
    }
}
