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
        float goal;
        public bool Ready=>Mode==Order.Station && Abs(X-SwitchA)<.035f;
        public RescueCompanion(float x,bool joined)
        {
            X=x;Mode=joined?Order.Follow:Order.BehindGlass;
        }
        internal void Follow()=>Mode=Order.Follow;
        internal void Grab()=>Mode=Order.Struggle;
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
            bool quiet=Mode==Order.Hide || Mode==Order.Station || r.Low>.35f || scared && Covered(X);
            if(r.State==Beat.Chase || r.State==Beat.FinalRun)quiet=r.Low>.35f;
            Low=MoveTowards(Low,quiet?1:0,dt*5);
            float maxSpeed=quiet?2.2f:r.Sprinting?4.45f:2.55f;
            if(follow)
            {
                goal=r.X-(r.State==Beat.FinalRun?.86f:FollowDistance);
                if(goal-X>1.7f)maxSpeed=Max(maxSpeed,4.6f);
                if(Abs(goal-X)<.07f)goal=X;
            }
            float before=X;
            X=MoveTowards(X,Clamp(goal,15.65f,r.Open?Crossing:Gate-.46f),maxSpeed*dt);
            // Personal space on the near side. A stationary ally never shoves the player.
            X=Min(X,r.X-.69f);
            float dx=X-before;
            if(Abs(dx)>.0001f)Side=dx>0?1:-1;
            else if(Mode==Order.Station || r.X>X)Side=1;
            Speed=MoveTowards(Speed,Abs(dx)/dt,dt*18);
            Stride=Repeat(Stride+Abs(dx)/(Speed>2.8f?2.95f:1.48f),1);
        }
    }

    public sealed partial class OfficeEncounter
    {
        public sealed partial class Patrol
        {
            internal float gait,moving;
            internal void Track(float dt,float destination,float speed)
            {
                float old=X;
                X=MoveTowards(X,destination,speed*dt);
                if(X!=old)Facing=X>old?1:-1;
                moving=MoveTowards(moving,X==old?0:1,dt*6);
                gait=Repeat(gait+Abs(X-old)/(speed>2.5f?2.95f:1.48f),1);
            }
            // Shared sight distances, phone investigation and patrol state. The
            // partition, duct floor and shutter split this stage into distinct lanes.
            internal int Hunt(RescueRun r,float dt,float low,float high,bool active,bool both)
            {
                float best=100;int victim=0;
                void Observe(float x,bool bent,bool loud,int who)
                {
                    if(x<low || x>high || bent && Covered(x))return;
                    float distance=Abs(x-X);
                    if(distance<best && (distance<=Reach || loud && distance<4.5f*Tuning.Hearing ||
                    !(Tuning.CabinetScreens && r.State==RescueRun.Beat.Cabinet && x<r.Case && r.Case<X) &&
                    (x-X)*Facing>=0 && distance<=(bent?.91f:3.3f)*Tuning.Sight ||
                        State==Guard.Chase && distance<3.9f*Tuning.Sight))
                    {
                        best=distance;victim=who;Go(Guard.Chase,x);
                    }
                }
                if(active)
                {
                    Observe(r.X,r.Low>.55f,r.Sprinting,1);
                    if(both)Observe(r.Sana.X,r.Sana.Low>.55f,r.Sana.Speed>2.85f,2);
                }
                if(victim==0 && State==Guard.Chase){searchTime=1.35f*Tuning.Search;Go(Guard.Search,X);}
                if(State==Guard.Search)
                {
                    if((searchTime-=dt)<=0)Go(Guard.Return,Abs(X-left)<Abs(X-right)?right:left);
                }
                else
                {
                    Track(dt,Clamp(target,low,high),State==Guard.Chase?2.43f*Tuning.Chase:State==Guard.Investigate?1.39f:pace*Tuning.Patrol);
                    if(Abs(X-Clamp(target,low,high))<.01f && State!=Guard.Chase)
                    {
                        if(State==Guard.Investigate){searchTime=1.6f*Tuning.Search;Go(Guard.Search,X);}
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
