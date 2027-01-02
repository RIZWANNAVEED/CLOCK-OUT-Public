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
        readonly RunningMan[] pack=new RunningMan[2];
        readonly RearStride[] flatPack=new RearStride[2];
#if UNITY_EDITOR
        internal static bool UseFlatRunner {get;set;}
#endif
        Batch entrance,barriers;
        // Continue the road beyond each pavement break. All detail stays off the playable lanes.
        void SideStreet(int side,float z)
        {
            Wall(walls,side*29,z,20,12,new Rect(.005f,.51f,.49f,.48f),Gray(.44f));
            for(int j=0;j<6;j++)
            {
                float x=side*(8.5f+j*3);
                Ground(steel,x,z+9.95f,1.52f,.095f,Whole,Gray(.42f));
                Ground(steel,side*8.25f,z+3.8f+2.35f*j,2.1f,.64f,Whole,Gray(.48f));
            }
            for(int j=0;j<2;j++)
            {
                float curb=z+(j==0?2:17.9f);
                Ground(steel,side*18,curb,21,.14f,Whole,Gray(.37f));
                Column(side*12.6f,curb,.13f,4.55f,Gray(.065f));
                Bloom(side*12.6f,4.46f,curb,2.6f,Amber);
            }
        }

        // The last 14 metres turn into a driveway. Canal Road runs straight on.
        // Turn only beyond the last possible Hard row (604.35 metres).
        static Vector2 Driveway(float travel,float lane,out float angle)
        {
            float d=travel-HomeRun.TurnAt;
            angle=InverseLerp(2,12,d)*PI*.5f;
            const float radius=20/PI;
            return new Vector2(Lerp(lane,1,SmoothStep(0,1,d/10))+radius*(1-Cos(angle))+Max(0,d-12),
                Min(travel,HomeRun.TurnAt+2)+radius*Sin(angle));
        }
        void Society()
        {
            // Match the gate's centre to the tangent of the turn. The right of
            // the photographed gate faces back down the street when viewed here.
            var a=P(12.9f,-.02f,627.46f);
            var b=P(12.9f,-.02f,603.46f);
            var top=Vector3.up*6.96f;
            entrance.Face(a,b,b+top,a+top,new Rect(0,.318f,1,.682f),Gray(.94f));
            // Continue the garden boundary to the neighbouring plots. Sample
            // the ivy and brick return, never the gate itself or the parked car.
            var ivy=new Rect(.76f,.318f,.238f,.682f);
            Wall(entrance,12.9f,599.87f,3.64f,6.96f,ivy,Gray(.82f));
            Wall(entrance,12.9f,627.4f,6.42f,6.96f,ivy,Gray(.81f));
            Wall(entrance,12.9f,633.8f,6.35f,6.96f,new Rect(.998f,.318f,-.238f,.682f),Gray(.68f));
            Tree(9.12f,631.2f,7.21f,.56f);
            Tree(8.92f,638.2f,6.52f,.47f);
            for(int side=-1;side<=1;side+=2)
            {
                float at=614.32f+side*4.61f;
                Ground(light,10.84f,at-1.64f,4.16f,3.28f,Whole,new Color(1,.44f,.14f,.37f),.032f);
                // Short striped curbs flank the driveway, clear of the runner.
                for(int j=0;j<7;j++)
                {
                    var tone=Gray(j%2==0?.026f:.21f);
                    Board(steel,7.51f+.78f*j,0,at,.79f,.16f,Whole,tone);
                    Board(steel,7.51f+.78f*j,0,at+.19f,.79f,.16f,Whole,tone);
                    Ground(steel,7.51f+.78f*j,at,.79f,.2f,Whole,tone,.16f);
                }
            }
        }

        void ReleaseChase()
        {
            foreach(var infected in pack)infected?.Dispose();
            foreach(var infected in flatPack)infected?.Dispose();
            model?.Dispose();runner?.Dispose();entrance?.Dispose();barriers?.Dispose();
        }
        internal void RenderChase(HomeRun r,CharacterMotion source,Material cloth,Texture gate,bool reduced)
        {
            if(runner==null && model==null)
            {
                root.name="10 • Run through Lahore";
                view.name="Chase camera";
                var skin=Resources.Load<Shader>("RunHome/Runner");
#if UNITY_EDITOR
                if(UseFlatRunner)skin=null;
#endif
                for(int i=0;i<2;i++)
                {
                    if(skin && skin.isSupported)pack[i]=new RunningMan(root.transform,Layer,source,skin,2*i-1);
                    else flatPack[i]=new RearStride(root.transform,Layer,source,cloth,2*i-1);
                }
                if(skin && skin.isSupported)model=new RunningMan(root.transform,Layer,source,skin);
                else runner=new RearStride(root.transform,Layer,source,cloth);
                entrance=new Batch(this,"Society entrance",2,2,false,gate);
                barriers=new Batch(this,"Concrete",8,6,false,Resources.Load<Texture2D>("RunHome/Hazards"));
            }
            time=r.Clock;reduce=reduced;
            float travel=r.Metres, x=r.Depth*RoadRun.Lane;
            Vector2 path=Driveway(travel,x,out float angle);
            night=SmoothStep(.08f,.83f,travel/HomeRun.Length);
            bool grabbed=r.State==HomeRun.Beat.Grab;
            float close=grabbed?SmoothStep(0,1,r.Age*3.8f):SmoothStep(0,1,r.Recoil*1.5f);
            float kick=grabbed?Clamp01(1-r.TapAge*4):r.Stumble;
            float sway=reduce?0:Sin(time*41)*kick*.052f;
            float trail=Lerp(4.91f-.21f*r.Pace,3.05f,close);
            eyeZ=travel-trail;
            float follow=Lerp(r.Depth,r.Trail,reduce?.24f:.70f)*RoadRun.Lane;
            float offset=Lerp(follow*.93f,x*.8f-.9f,close);
            float y=Lerp(2.85f,1.74f,close)+sway+(reduce?0:.012f*Sin(r.Stride*4*PI));
            Vector3 cam=P(offset,y,eyeZ);
            var look=P(x*.74f+.42f*close,0,travel+9);
            var flat=look-cam;flat.y=0;
            float bearing=Atan2(flat.x,flat.z)*Rad2Deg;
            float roll=reduce?0:-.93f*r.Bank+sway*5;
            if(r.Turning)
            {
                float bend=SmoothStep(0,1,(travel-HomeRun.TurnAt)/4);
                // Let the camera trail the turn, then square up to the wall.
                float yaw=angle-.14f*Sin(2*angle);
                Vector3 target=P(path.x,y,path.y)-new Vector3(Sin(yaw),0,Cos(yaw))*trail;
                cam=Vector3.Lerp(cam,target,bend);
                bearing=LerpAngle(bearing,yaw*Rad2Deg,bend);
                eyeZ=cam.z;
                if(!reduce)roll-=1.5f*Sin(angle*2);
            }
            view.transform.SetPositionAndRotation(cam,Quaternion.Euler(Lerp(model!=null?14.1f:12.8f,8.9f,close),bearing,roll));
            view.fieldOfView=Clamp(88/view.aspect,46,58);
            view.backgroundColor=new Color(.048f,.068f,.092f);
            Board(sky,0,-27,eyeZ+172,590,193,Whole,Color.white);
            int first=FloorToInt(eyeZ/4);
            for(int i=first-(r.Turning?6:1);i<first+38;i++)
                Ground(street,0,i*4,112,4,new Rect(-56,4*i,112,4),Color.white,0);
            int cell=FloorToInt(eyeZ/20);
            impactTree=-300;
            for(int i=cell-(r.Turning?2:1);i<=cell+7;i++)
            {
                int district=i<7?2:i<15?1:i<23?0:3;
                Block(i,-1,district);
                if(i!=30 && i!=31)Block(i,1,district);
                if(i>=0 && i%8==7 && i<31)
                {
                    if(district!=3)SideStreet(-1,i*20);
                    SideStreet(1,i*20);
                }
            }
            int lamp=FloorToInt(eyeZ/24);
            for(int i=lamp;i<=lamp+6;i++){
                float z=i*24+16;
                Lamp(z,-1,i);
                if(z<600 || z>630)Lamp(z,1,i);
            }
            if(travel>HomeRun.Length-120)
                Society();
            for(int i=Max(0,r.Index-1);i<HomeRun.RowCount;i++)
            {
                var h=HomeRun.Row(i);
                if(h.at>travel+93)break;
                float at=h.at+1.69f;
                if(at<eyeZ+.15f)continue;
                if(h.Pair)Vehicle(h.kind==Obstacle.Block?1:i%2==1?3:4,h.second*RoadRun.Lane,at+.81f,false,0);
                float hx=h.lane*RoadRun.Lane;
                switch(h.kind)
                {
                    case Obstacle.Infected:
                        // Give the distant runner a short gathering stride. The feet
                        // accelerate into the attack without changing lane or impact time.
                        int face=(i/2)%4;
                        float phase=time*1.67f+i*.37f;
                        if(i==r.Index-1 && !r.Passed)
                        {
                            if(grabbed || r.Recoil>0)
                            {
                                float away=grabbed?0:1-Clamp01(r.Recoil/(.68f*Tuning.Recovery));
                                float contact=.77f+kick*.21f;
                                StreetRunner(x+.22f+away*1.8f,travel+contact+away*.62f,face,phase,.4f*away,false);
                            }
                        }
                        else
                        {
                            float d=h.at-travel;
                            float intercept=travel+.8f+d+Clamp(d*Tuning.Intercept,-2.7f,7*Tuning.Approach);
                            float gather=SmoothStep(0,1,InverseLerp(15,31,d));
                            if(intercept>eyeZ+.5f)StreetRunner(hx,intercept,face,phase+.47f*gather,0,true);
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
            // Follow Ayaan around the bend. Enter from below the camera as the gap closes.
            for(int i=0;i<pack.Length;i++)
            {
                var infected=pack[i];
                bool show=r.Lead<4.6f && !grabbed && close<.1f;
                infected?.Visible(show);
                flatPack[i]?.Visible(show);
                if(!show)continue;
                float side=2*i-1;
                float gap=Lerp(.93f,3.65f,InverseLerp(.6f,4.6f,r.Lead))+.14f*side;
                var behind=Driveway(travel-gap,Lerp(x,follow,.68f),out float turn);
                behind+=new Vector2(Cos(turn),-Sin(turn))*(side*(.74f+.095f*gap));
                Vector3 origin=P(behind.x,.018f,behind.y);
                Vector3 aim=P(path.x,0,path.y)-origin;
                float yaw=LerpAngle(turn*Rad2Deg,Atan2(aim.x,aim.z)*Rad2Deg,.55f);
                infected?.Pose(r,origin,yaw,0,0);
                flatPack[i]?.Pose(r,origin,bearing,0,0,cam);
                Ground(light,behind.x,behind.y-.31f,1.15f,1,Whole,new Color(0,0,0,.76f));
            }
            Ground(light,path.x,path.y-.47f,1.37f,1.18f,Whole,new Color(0,0,0,.91f));
            Ground(light,path.x+.18f,path.y-1.84f,.86f,2.17f,Whole,new Color(0,0,0,.46f));
            if(model!=null)
            {
                model.Pose(r,P(path.x,.018f,path.y),bearing,close,kick);
                for(int i=0;i<2;i++)
                {
                    Vector3 foot=model.Foot(i);
                    float contact=1-InverseLerp(.11f,.39f,foot.y);
                    if(contact>0)Ground(light,foot.x-Curve(foot.z),foot.z-.16f,.32f,.44f,Whole,
                        new Color(0,0,0,.89f*contact),.022f);
                }
            }
            else runner.Pose(r,P(path.x,.016f,path.y),bearing,close,kick,cam);
            var state=new Vector4(eyeZ,time,night,0);
            foreach(var batch in all)batch.Commit(state);
            barriers.Commit(state);entrance.Commit(state);
        }
    }
}
