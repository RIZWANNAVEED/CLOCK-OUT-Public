using UnityEngine;
using static UnityEngine.Mathf;
using static ClockOut.FinaleRun;

namespace ClockOut
{
    sealed partial class FinaleStage
    {
        static float Arc(float t,float start,float length)=>Sin(PI*Clamp01((t-start)/length));
        static float Pulse(float t,float start,float length)=>Pow(Arc(t,start,length),4);

        // Targets are in metres, relative to the feet. Only the arms use tremor.
        static void Hands(ref StreetPose p,float strength,Vector2 near,Vector2 far)
        {
            p.grip=strength;p.nearGoal=near;p.farGoal=far;
        }
        static float Effort(FinaleRun r)
        {
            float a=r.Age;
            if(r.State==Beat.Knock)return Pulse(a,1.1f,.83f)+Pulse(a,2.36f,1.01f)+Pulse(a,4.87f,.52f);
            if(r.State==Beat.Blocked)return Pulse(a,.21f,.83f)+Pulse(a,3,.62f)+Pulse(a,3.73f,.56f)+Pulse(a,5.4f,.68f);
            if(r.State!=Beat.Push || r.Stroke<=0)return 0;
            float t=1-r.Stroke/r.Duration;
            return r.Attempts switch
            {
                1=>Arc(t,.03f,.84f),
                2=>Pulse(t,0,.48f)+Pulse(t,.42f,.57f),
                3=>Pulse(t,.08f,.42f)+Pulse(t,.49f,.44f),
                4=>S(t/.46f)*(1-S((t-.67f)/.33f)),
                5=>Pulse(t,.15f,.76f),
                _=>S((t-.3f)/.7f)
            };
        }

        void Performance(FinaleRun r,ref StreetPose p,ref float x,float y,float force)
        {
            var b=r.State;float a=r.Age;
            note.enabled=r.Upstairs && !r.Inside && (b<Beat.Give || b==Beat.Give && a<1.14f || b==Beat.Embrace && a>5);
            float fold=0,tilt=0;
            Vector2 paper=new(NoteX-x,.065f);
            if(b==Beat.Pickup || b==Beat.Letter || b==Beat.Grief)
            {
                float pick=b==Beat.Pickup?a:4.08f;
                float t=b==Beat.Grief?a*.45f:0;
                float bend=S((pick-1.16f)/1.09f)*(1-S((pick-2.54f)/1.32f));
                float reach=S((pick-1.33f)/.94f);
                float lift=S((pick-2.39f)/1.43f);
                float sink=S((t-4.8f)/2.49f)*(1-S((t-10.1f)/1.45f));
                float glance=Arc(t,2.68f,2.45f);
                float sob=Pulse(t,6,.86f)+.76f*Pulse(t,6.69f,.56f)+.64f*Pulse(t,8.1f,1.03f)+Pulse(t,9.32f,.64f);
                float release=S((t-6.26f)/1.86f);
                float shake=(.006f+.011f*S(t/5))*Sin(t*26+Sin(12*t));
                float heave=Pulse(a,14,1.18f)+Pulse(a,15.2f,.73f)+Pulse(a,18.8f,1.43f)+Pulse(a,20.57f,.85f);
                sob=.48f*sob+.69f*heave;
                p.crouch=bend+.13f*sink;p.bow=20*bend+sink*17+sob*3;
                p.drop=bend*.055f+sink*.135f+.027f*sob;
                p.nod=15*S((pick-.86f)/.56f)-23*glance+sink*12+sob*4;
                p.effort=.36f+sob;
                fold=lift;
                paper=Vector2.Lerp(paper,new Vector2(.63f+shake,1.42f-.19f*glance-.065f*S(t/3)-.73f*release+shake),lift);
                tilt=Lerp(-8,55,lift)-33*release+shake*130;
                var hand=paper-new Vector2(.065f,.046f);
                var wipe=new Vector2(.44f,1.53f-.093f*sink-.021f*sob);
                float hide=S((t-5.57f)/1.44f)*(1-S((t-9.66f)/1.46f));
                Hands(ref p,reach*(1-S((t-9.8f)/1.55f)),Vector2.Lerp(hand,wipe,hide),hand+new Vector2(.076f,.026f));
                if(t>8.53f)
                {
                    float fall=Clamp01((t-8.53f)/.85f);
                    paper.x+=.17f*Sin(PI*fall);
                    paper.y=Lerp(.63f,.035f,fall*fall);
                    tilt=Lerp(22,-8,fall)+39*Sin(PI*2*fall);
                    fold=1-fall;
                }
            }
            if(b==Beat.Knock || b==Beat.Blocked || b==Beat.Push || b==Beat.Give)
            {
                float ready=b==Beat.Knock?S((a-.54f)/.47f):b==Beat.Give?1-S(a/.4f):1;
                bool fist=b==Beat.Push?r.Attempts==3:b==Beat.Knock?a>4.25f:b==Beat.Blocked && a>2;
                bool brace=b==Beat.Push && r.Attempts>=4 || b==Beat.Give;
                float shoulder=brace && r.Attempts>=5?1:0;
                float drive=b==Beat.Give?1-S(a/.66f):force;
                // Carry the last shoulder lunge into the step instead of recoiling through the jamb.
                if(b==Beat.Give)x+=.215f*(1-S((x-Grip)/2.08f));
                else x+=brace?drive*(.12f+.095f*shoulder):-.067f*force;
                p.bow=ready*3+drive*(brace?12+shoulder*6:fist?5:-7);
                p.drop=ready*.057f+drive*.078f;
                p.nod=ready*(7-9*force);
                float slump=b==Beat.Blocked?Arc(a,1.32f,2.53f):0;
                p.bow+=slump*16;
                p.nod+=slump*14;
                p.effort=.69f+drive*.31f;
                if(b==Beat.Push)
                {
                    float accent=Pulse(r.SongTime,r.AccentTime,.55f);
                    p.drop+=.043f*accent;
                    p.bow+=4*accent;
                    p.nod-=6*accent;
                }
                var grip=new Vector2(47.61f-x,1.463f-.044f*force);
                var knuckle=new Vector2(.28f+.42f*force,1.56f);
                Hands(ref p,ready,brace?new Vector2(.58f-.15f*drive,1.39f):fist?knuckle:grip,
                    brace?new Vector2(.59f-.16f*drive,1.18f):grip+new Vector2(0,.055f));
                if(b==Beat.Give){p.slip=.31f*Pulse(a,.34f,1.2f);p.reach=.47f*Arc(a,.29f,1.36f);}
            }
            if(b>=Beat.Reach && b<=Beat.Stand)
            {
                float t=r.SongTime;
                float knees=S((t-88.55f)/1.42f)*(1-S((t-102.2f)/2.39f));
                float hand=S((t-71.66f)/1.4f)*(1-S((t-83.6f)/4.19f));
                float tremor=Sin(26*t+Sin(8*t))*.019f;
                float sob=Pulse(t,89.86f,.97f)+Pulse(t,90.94f,.69f)+.73f*Pulse(t,91.92f,.68f);
                p.kneel=knees;
                p.drop=.049f*sob;
                p.bow=hand*7+knees*(3+sob*5);
                p.nod=Arc(t,67.86f,4.15f)*11-13*hand+16*Arc(t,78.6f,8.1f)+knees*(12+sob*7)-9*Arc(t,102.3f,4.52f);
                p.effort=.52f+.16f*Sin(t*3+Sin(1.4f*t));
                Hands(ref p,hand,new Vector2(.76f+tremor,1.58f+tremor-.14f*S((t-76)/2)),new Vector2(.44f,.95f));
            }
            if(b>Beat.Grief){paper=new Vector2(NoteX+.03f-x,Height-y+.04f);tilt=-8;}
            noteShadow.enabled=note.enabled && y+paper.y-Height<.13f;
            if(noteShadow.enabled)Fit(noteShadow,x+paper.x-.013f,Height+.016f,.45f,.125f,-8);
            if(note.enabled)Fit(note,x+paper.x,y+paper.y,.31f,.095f+.108f*fold,tilt);
        }
    }
}
