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
            float y=stairs?Lerp(.045f,.49f,S(a/.72f))+(a>=.72f?Max(0,RescueRun.Crossing-.3f-s.X)*.53f:0):Lerp(.045f,.34f,r.SanaDepth);
            float x=s.X;
            if(b==Beat.Chase || b==Beat.FinalRun)y+=RescueRun.Detour(x);
            if(b==Beat.Drop)x+=.18f*Sin(a/2.5f*PI);
            female.SetActive(b<Beat.Exit && (!stairs || a<6.36f) || b==Beat.Capture && r.SanaCaught);
            if(!female.activeSelf)return;
            var tr=female.transform;
            tr.localPosition=new Vector2(x,y);
            float size=Lerp(1,.946f,r.SanaDepth);
            tr.localScale=new Vector3((b==Beat.Capture && r.SanaCaught?(r.Infected[r.Attacker].X<x?-1:1):s.Side)*size,size,1);
            float fade=stairs?Clamp01((6.36f-a)*1.08f):1;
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
            bool panic=b==Beat.Grab || b==Beat.Capture && r.SanaCaught;
            bool rescued=b==Beat.Free;
            bool signal=b==Beat.Sync && r.LeftOn || b==Beat.Lift && a<1.1f;
            float move=(r.Moving || stairs || b==Beat.Rejoin)?Clamp01(s.Speed/1.2f):0;
            float run=move*Clamp01((s.Speed-2.51f)*.92f);
            float crouch=s.Low;
            float shake=panic?Sin(t*19):0;
            float gasp=b==Beat.Drop?Sin(a*PI/2.5f):rescued?1-Clamp01(a):0;
            float rock=Sin(t*5)*.012f;
            float incline=-(6+run*16+crouch*28+shake*9+rock*94)+gasp*14;
            if(b==Beat.Goodbye)incline=-3+Sin(t*3)-4*Sin(PI*r.Opacity*.5f);
            float hipY=.94f-.43f*crouch-.09f*run-.12f*gasp-.08f*Abs(shake)+rock+.036f*move*Sin(u*2);
            var hip=new Vector2(-.04f*gasp,hipY);
            Place(6,hip,incline,.335f,.591f);
            var neck=hip+Offset(.004f,.48f,incline);
            float nod=r.Caption.Speaker=="SANA"?Sin(t*8)*2.4f:0;
            Place(7,neck,nod+3+rock*176+shake*9-7*run-7*gasp,.315f,.367f);
            for(int i=0;i<2;i++)
            {
                int j=i*2;float sign=i*2-1;
                float phase=Repeat(s.Stride+.5f*i,1);
                float support=Lerp(.56f,.32f,run);
                float swing=Clamp01((phase-support)/(1-support));
                float rise=Sin(swing*PI);
                float sweep=phase<support?.5f-phase/support:SmoothStep(-.5f,.5f,swing);
                var heel=new Vector2(Lerp(sign*.138f,sweep*.81f,move),.093f+rise*move*(.13f+run*.27f+retreat*.15f));
                Vector2 leg=Vector2.ClampMagnitude(heel-hip,.895f);
                Vector2 knee=hip+leg*.5f+new Vector2(-leg.y,leg.x).normalized*Sqrt(Max(.0001f,.45f*.45f-leg.sqrMagnitude*.25f));
                float Angle(Vector2 d)=>Atan2(d.x,-d.y)*Rad2Deg;
                Place(2+j,hip,Angle(knee-hip),.224f,.544f);
                Place(3+j,knee,Angle(hip+leg-knee),.285f,.577f);
                var shoulder=hip+Offset(-sign*.016f,.45f,incline);
                float upper=-8-sign*Cos(u-.9f)*move*(20+run*24)-crouch*10;
                float lower=upper+42+38*run+19*crouch;
                if(panic || signal || glass && b==Beat.GlassRoom || gasp>.3f)
                {
                    upper=(signal?44:36)+sign*12+shake*13;
                    lower=(signal?97:123)+sign*11-shake*16;
                }
                Place(j*4,shoulder,upper,.198f,.406f);
                Place(j*4+1,shoulder+Offset(0,-.301f,upper),lower,.15f,.389f);
            }
        }
    }
}
