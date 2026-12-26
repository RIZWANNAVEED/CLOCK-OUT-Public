using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
using Obstacle=ClockOut.HomeRun.Kind;

namespace ClockOut
{
    // Forward travel uses the road's metre scale, bend function, wet carriageway and
    // existing street meshes. This camera and the runner only live during the chase.
    sealed partial class RoadCity
    {
        RearStride runner;
        RunningMan model;
#if UNITY_EDITOR
        internal static bool UseFlatRunner {get;set;}
#endif
        Batch entrance,barriers;
        void ReleaseChase()
        {
            model?.Dispose();runner?.Dispose();entrance?.Dispose();barriers?.Dispose();
        }
        internal void RenderChase(HomeRun r,CharacterMotion source,Material cloth,Texture gate,bool reduced)
        {
            if(runner==null && model==null)
            {
                root.name="09 • Run through Lahore";
                view.name="Chase camera";
                var skin=Resources.Load<Shader>("RunHome/Runner");
#if UNITY_EDITOR
                if(UseFlatRunner)skin=null;
#endif
                if(skin && skin.isSupported)model=new RunningMan(root.transform,Layer,source,skin);
                else runner=new RearStride(root.transform,Layer,source,cloth);
                entrance=new Batch(this,"Society entrance",2,2,false,gate);
                barriers=new Batch(this,"Concrete",8,6,false,Resources.Load<Texture2D>("RunHome/Hazards"));
            }
            time=r.Clock;reduce=reduced;
            float travel=r.Metres, x=r.Depth*RoadRun.Lane;
            night=SmoothStep(.08f,.83f,travel/HomeRun.Length);
            bool grabbed=r.State==HomeRun.Beat.Grab;
            float close=grabbed?SmoothStep(0,1,r.Age*3.8f):SmoothStep(0,1,r.Recoil*1.5f);
            float kick=grabbed?Clamp01(1-r.TapAge*4):r.Stumble;
            float sway=reduce?0:Sin(time*41)*kick*.052f;
            float trail=Lerp(5.13f,3.05f,close);
            eyeZ=travel-trail;
            float follow=Lerp(r.Depth,r.Trail,reduce?.24f:.70f)*RoadRun.Lane;
            float offset=Lerp(follow*.93f,x*.8f-.9f,close);
            float y=Lerp(2.85f,1.74f,close)+sway+(reduce?0:.012f*Sin(r.Stride*4*PI));
            Vector3 cam=P(offset,y,eyeZ);
            var look=P(x*.74f+.42f*close,0,travel+9);
            var flat=look-cam;flat.y=0;
            float bearing=Atan2(flat.x,flat.z)*Rad2Deg;
            float roll=reduce?0:-.93f*r.Bank+sway*5;
            view.transform.SetPositionAndRotation(cam,Quaternion.Euler(Lerp(model!=null?14.1f:12.8f,8.9f,close),bearing,roll));
            view.fieldOfView=Clamp(88/view.aspect,46,58);
            view.backgroundColor=new Color(.048f,.068f,.092f);
            Board(sky,0,-27,eyeZ+172,590,193,Whole,Color.white);
            int first=FloorToInt(eyeZ/4);
            for(int i=first-1;i<first+38;i++)
                Ground(street,0,i*4,112,4,new Rect(-56,4*i,112,4),Color.white,0);
            int cell=FloorToInt(eyeZ/20);
            impactTree=-300;
            for(int i=cell-1;i<=cell+7 && i<=31;i++)
            {
                int district=i<7?2:i<15?1:i<23?0:3;
                Block(i,-1,district);Block(i,1,district);
            }
            int lamp=FloorToInt(eyeZ/24);
            for(int i=lamp;i<=lamp+6;i++){
                float z=i*24+16;
                if(z>HomeRun.Length)break;
                Lamp(z,-1,i);Lamp(z,1,i);
            }
            if(travel>HomeRun.Length-120)
                Board(entrance,-1.23f,-.02f,HomeRun.Length+2.4f,27,7.86f,new Rect(0,.318f,1,.682f),Gray(.94f));
            for(int i=Max(0,r.Index-1);i<HomeRun.RowCount;i++)
            {
                var h=HomeRun.Row(i);
                if(h.at>travel+93)break;
                float at=h.at+1.69f;
                if(at<eyeZ+.15f)continue;
                if(h.Pair)Vehicle(i%2==1?1:4,h.second*RoadRun.Lane,at,false,0);
                float hx=h.lane*RoadRun.Lane;
                switch(h.kind)
                {
                    case Obstacle.Infected:
                        if(i==r.Index-1 && !r.Passed)
                        {
                            if(grabbed || r.Recoil>0)
                            {
                                float away=grabbed?0:1-r.Recoil/.68f;
                                float contact=.77f+kick*.21f;
                                Runner(x+.22f+away*1.8f,travel+contact+away*.62f,false,false,away);
                            }
                        }
                        else
                        {
                            float d=h.at-travel;
                            float intercept=travel+.8f+d+Clamp(d*Tuning.Intercept,-2.7f,7*Tuning.Approach);
                            if(intercept>eyeZ+.5f)Runner(hx,intercept,false,h.lane>0,0);
                        }
                        break;
                    case Obstacle.Concrete:
                        Ground(light,hx,at-1.23f,4.72f,2.8f,Whole,new Color(0,0,0,.94f));
                        Board(barriers,hx,.01f,at,2.76f,1.13f,new Rect(.676f,.079f,.314f,.174f),Gray(.75f));
                        for(int side=-1;side<=1;side+=2)
                        {
                            Board(steel,hx+side*1.08f,1.04f,at-.02f,.16f,.12f,Whole,Amber);
                            Bloom(hx+side*1.08f,1.12f,at,1.14f,Amber);
                        }
                        break;
                    case Obstacle.Block: Vehicle(i%3==0?2:4,hx,at,false,0);break;
                    default: Vehicle(i%2==0?0:1,hx,at,false,0);break;
                }
            }
            // Low pursuer separation brings shoulders into the edges of the frame.
            if(r.Lead<4.4f && !grabbed)
            {
                float distance=Lerp(1.63f,4.35f,InverseLerp(.6f,4.4f,r.Lead));
                for(int s=-1;s<=1;s+=2)
                {
                    float gap=distance+.12f*s;
                    float side=Clamp(x+s*(1.24f+.14f*gap),-5.61f,5.61f);
                    Runner(side,travel-gap,true,s<0,0);
                }
            }
            Ground(light,x,travel-.47f,1.37f,1.18f,Whole,new Color(0,0,0,.91f));
            Ground(light,x+.18f,travel-1.84f,.86f,2.17f,Whole,new Color(0,0,0,.46f));
            if(model!=null)
            {
                model.Pose(r,P(x,.018f,travel),bearing,close,kick);
                for(int i=0;i<2;i++)
                {
                    Vector3 foot=model.Foot(i);
                    float contact=1-InverseLerp(.11f,.39f,foot.y);
                    if(contact>0)Ground(light,foot.x-Curve(foot.z),foot.z-.16f,.32f,.44f,Whole,
                        new Color(0,0,0,.89f*contact),.022f);
                }
            }
            else runner.Pose(r,P(x,.016f,travel),bearing,close,kick,cam);
            var state=new Vector4(eyeZ,time,night,0);
            foreach(var batch in all)batch.Commit(state);
            barriers.Commit(state);entrance.Commit(state);
        }
    }
}
