using Tuning = ClockOut.Difficulty;
using static UnityEngine.Mathf;
using static ClockOut.RescueRun;

namespace ClockOut
{
    // All positions live on a ground rail. Props on the far rail can block
    // contact without applying rigidbody forces to either survivor.
    public sealed class RescueCompanion
    {
        public enum Order { BehindGlass, Follow, Wait, Hide, Station, Struggle, Leaving }
        public Order Mode{get;private set;}
        public float X,Stride,Low,Speed;
        public int Side=-1;
        float goal,velocity;
        internal const float CrouchCycle=1.04f;
        public bool WaitingForGap{get;private set;}
        public bool Ready=>Mode==Order.Station && Abs(X-SwitchA)<.035f;
        public RescueCompanion(float x,bool joined)
        {
            X=x;Mode=joined?Order.Follow:Order.BehindGlass;
        }
        internal void Follow()=>Mode=Order.Follow;
        internal void Grab(){Mode=Order.Struggle;Speed=velocity=0;Side=1;}
        internal void Depart()=>Mode=Order.Leaving;
        internal void Command(bool hide,bool station,float player)
        {
            if(hide)
            {
                Mode=Order.Hide;
                goal=NearestCover(X,player-.72f);
            }
            else if(station){Mode=Order.Station;goal=SwitchA;}
            else { Mode=Order.Wait; goal=X; }
        }
        internal void Tick(float dt,RescueRun r,bool scared)
        {
            bool follow=Mode==Order.Follow;
            bool quiet=Mode==Order.Hide || Mode==Order.Station || r.Crouched || r.Low>.35f || scared && Covered(X);
            if(r.State==Beat.Chase || r.State==Beat.FinalRun)quiet=r.Low>.35f;
            Low=MoveTowards(Low,quiet?1:0,dt*5);
            float maxSpeed=quiet?2.2f:r.Sprinting?4.45f:2.55f;
            if(follow)
            {
                goal=r.X-(r.State==Beat.FinalRun?.86f:FollowDistance);
                if(!quiet && goal-X>1.7f)maxSpeed=Max(maxSpeed,4.6f);
            }
            float before=X;
            float target=Clamp(goal,15.65f,Min(r.X-.69f,r.Open?Crossing:Gate-.46f));
            // A trailing crouched companion can reach a gap later than Ayaan.
            // Pause on the last protected side while a visible patrol crosses it.
            WaitingForGap=false;
            if(follow && r.Companion && quiet && Low>.55f && target>X && Covered(X))
            {
                float edge=X;
                foreach(var c in Cover)
                    if(Abs(X-c.x)<=c.half)edge=Max(edge,c.x+c.half);
                if(target>edge && edge-X<.36f && !Covered(edge+.04f))
                {
                    float next=edge+1;
                    foreach(var c in Cover)
                        if(c.x-c.half>edge)next=Min(next,c.x-c.half);
                    for(int i=2;i<4;i++)
                    {
                        var guard=r.Infected[i];
                        // A guard just past the gap can reverse before Sana reaches shelter.
                        float sight=.91f*Tuning.Sight;
                        float behind=guard.Facing>0?sight+.12f:.76f;
                        if(guard.X<edge-behind || guard.X>next+sight+.36f)continue;
                        target=Max(X,edge-.09f);
                        WaitingForGap=true;
                        break;
                    }
                }
            }
            float delta=target-X;
            // Brake before changing direction. Backstep facing Ayaan, including on a short release.
            float desired=Sign(delta)*Min(maxSpeed,Sqrt(2*19*Abs(delta)));
            velocity=MoveTowards(velocity,desired,dt*(quiet?16:22));
            float step=velocity*dt;
            if(step*delta>=0 && Abs(step)>=Abs(delta)){step=delta;velocity=0;}
            X=Clamp(X+step,15.65f,r.X-.69f);
            float dx=X-before;
            Side=1;
            Speed=MoveTowards(Speed,Abs(dx)/dt,dt*18);
            float cycle=Lerp(1.48f,CrouchCycle,Low);
            Stride=Repeat(Stride+dx/Lerp(cycle,2.95f,Clamp01((Speed-2.51f)*.92f)),1);
        }
    }

    public sealed partial class OfficeEncounter
    {
        public sealed partial class Patrol
        {
            internal const float RearScale=.84f;
            internal float gait,moving,StrideScale=1,LaneScale=1,RunBlend;
            internal float Cycle=>Lerp(1.48f,2.52f,RunBlend)*StrideScale;
            internal void Track(float dt,float destination,float speed,float depthScale=1)
            {
                float old=X;
                X=MoveTowards(X,destination,speed*dt);
                if(X!=old)Facing=X>old?1:-1;
                moving=MoveTowards(moving,X==old?0:1,dt*6);
                // Drive the pose and foot travel from the same distance, including
                // the staggered launch and braking as the pack bunches up.
                LaneScale=MoveTowards(LaneScale,depthScale,dt*.56f);
                float actual=dt>0?Abs(X-old)/dt:0;
                RunBlend=MoveTowards(RunBlend,SmoothStep(0,1,InverseLerp(1.58f,2.62f,actual)),dt*5);
                gait=Repeat(gait+Abs(X-old)/(Cycle*LaneScale),1);
            }
            // Shared sight distances, phone investigation and patrol state. The
            // partition, duct floor and shutter split this stage into distinct lanes.
            internal int Hunt(RescueRun r,float dt,float low,float high,bool active,bool both)
            {
                float best=100,heard=100,sound=0;int victim=0;
                void Observe(float x,bool bent,bool loud,int who)
                {
                    // Cabinet patrol spacing constrains movement only. Both still hear the same lane.
                    if((both?x<low || x>high:x<-.5f || x>12.1f) || bent && Covered(x))return;
                    float distance=Abs(x-X);
                    if(loud && distance<heard && distance<4.5f*Tuning.Hearing){sound=x;heard=distance;}
                    if(r.State==RescueRun.Beat.Cabinet && x<r.Case && r.Case<X)return;
                    if(distance<best && (distance<=Reach ||
                        (x-X)*Facing>=0 && distance<=(bent?.91f:3.3f)*Tuning.Sight))
                    {
                        best=distance;victim=who;Go(Guard.Chase,x);
                    }
                }
                if(active)
                {
                    Observe(r.X,r.Low>.55f,r.Sprinting,1);
                    if(both)Observe(r.Sana.X,r.Sana.Low>.55f,r.Sana.Speed>2.85f,2);
                }
                if(victim==0 && heard<100)Alarm(sound);
                else if(victim==0 && State==Guard.Chase)Alarm(target);
                if(State==Guard.Search)
                {
                    searchAge+=dt;
                    Track(dt,Clamp(Sweep(target,searchAge,.35f),low,high),.84f,both?RearScale:1);
                    if((searchTime-=dt)<=0)Go(Guard.Return,Abs(X-left)<Abs(X-right)?right:left);
                }
                else
                {
                    bool closing=State==Guard.Chase && best<1.8f;
                    Track(dt,Clamp(target,low,high),State==Guard.Chase?2.43f*Tuning.Chase:State==Guard.Investigate?1.62f:pace*Tuning.Patrol,
                        both && !closing?RearScale:1);
                    if(Abs(X-Clamp(target,low,high))<.01f && State!=Guard.Chase)
                    {
                        if(State==Guard.Investigate)StartSearch(1.6f*Tuning.Search,X);
                        else Go(Guard.Patrol,Abs(X-left)<.1f?right:left);
                    }
                }
                // Sight over a backrest can start a chase, but hands need a gap.
                if(best>Reach || victim==0)return 0;
                float contact=victim==1?r.X:r.Sana.X;
                return !Covered(contact) && !Covered(X) && Abs(contact-X)<=Reach?victim:0;
            }
        }
    }
}
