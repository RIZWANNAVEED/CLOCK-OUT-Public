using Tuning = ClockOut.Difficulty;
using System;
using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        public RoadRun Road {get;private set;}
        internal void Drive(RoadRun run)
        {
            Parking=null; Road=run; Outcome=Result.Playing; Elapsed=0;
        }
        internal void EndDrive(bool alive)=>Outcome=alive?Result.Escaped:Result.Caught;
    }

    // All distances are metres. Tick is the only campaign clock. Presentation, pause and
    // results never contribute to the 3,600 driving steps. The same state is saved at 30 s.
    [Serializable]
    public sealed class RoadRun
    {
        public const int Hz=60, Half=30*Hz, Finish=60*Hz;
        public const float Lane=3.75f, Edge=4.98f, StepTime=1f/Hz;
        public enum Beat { Drive, Overrun, Wrecked, Blockade, Crash, End }
        public enum Kind { Car, SUV, Lorry, Ambulance, Overturned, Bike, Barrier, Scrap, Crossing }
        public enum Sound { Silent, Hit, Window, Crack, Grab, Brakes, Smash }
        [Serializable] public struct Hazard
        {
            public Kind kind;
            public float x,z,slide,hitAge;
            public bool struck;
            public float Radius=>kind switch
            {
                Kind.Lorry=>1.32f,Kind.Ambulance=>1.13f,Kind.Bike=>.55f,
                Kind.Scrap=>.72f,Kind.Barrier=>1.17f,Kind.Crossing=>.31f,_=>1.03f
            };
            public bool Solid=>kind<=Kind.Overturned;
        }
        [Serializable] public struct Runner
        {
            public float x,z;
            public bool active,sprinting,headingLeft;
            public int slot;
        }
        public Beat State;
        public int Ticks,Glass=1,Row,Stage,Side,Impacts,Contacts;
        public float Speed=45,X,Z,Wheel,Lateral,Body=100,Age,Hit,Low,Grip,GlassHit,Roll,Skid,CrashZ,BlockZ;
        public float Acceleration=14,Braking=28,Sensitivity=1;
        public bool Midtown;
        public float ShopsAt=9999,HospitalAt=9999,CanalAt=9999;
        public Hazard[] Items=new Hazard[12];
        public Runner[] Mob=new Runner[12];
        public int Foe=-1;
        [SerializeField] int nextSlot;
        [SerializeField] float nextZ=78, knock, retreat;
        [SerializeField] bool bumped;
        [SerializeField] string warning;
        [SerializeField] float warningTime;
        [NonSerialized] public Sound Cue;
        public float Seconds=>Ticks*StepTime;
        public int District=>Min(3,Ticks/(15*Hz));
        public int Checkpoint=>Midtown?15:14;
        public bool SavingFrame=>Midtown && saveTick==Ticks;
        [SerializeField] int saveTick;
        // Never save a retry one frame from a grab or an unavoidable collision.
        bool ClearToSave()
        {
            if(Near || FallingAway || retreat>0 || Speed<=RiskSpeed)return false;
            foreach(var h in Items)
                if(h.z-Z>-.2f && h.z-Z<Speed/3.6f+.9f && Abs(h.x-X)<.98f+h.Radius)return false;
            return true;
        }
        public bool Driving=>State==Beat.Drive;
        public bool Failed=>State==Beat.Wrecked || State==Beat.Overrun;
        public bool Done=>State==Beat.End || Failed && Age>2.1f;
        public bool Near=>Foe>=0 || Riders>0;
        public float Speed01=>Speed/110;
        public string Caption
        {
            get
            {
                if(State==Beat.Overrun)return "[Engine stalled • Overrun]";
                if(State==Beat.Wrecked)return "[Vehicle impact]";
                if(State==Beat.Blockade)return Age<StrikeAt?"[Infected on the road]":
                    Age<2.48f?"[Windshield struck]":Age<3.55f?"I can't see!":Age<4.25f?"What the—!":"Oh no!";
                if(State==Beat.Crash)return Age<1?"[Impact • Tree]":Age>4.15f && Age<6.98f?"No...":"";
                if(warningTime>0)return warning;
                if(Riders==4)return "[Engine stalling]";
                if(Riders>1)return "They're slowing me down!";
                if(Riders==1)return "I need to speed up!";
                if(Low>Tuning.RiderWarning && Near)return "[Infected approaching the vehicle]";
                if(Low>.25f && Near)return "I'm going too slow!";
                if(Ticks<230)return "I just need to keep moving.";
                if(Ticks>=900 && Ticks<1110)return "What happened to this city?";
                if(Ticks>=1800 && Ticks<2010)return "Come on... I need to get home.";
                if(Ticks>=3260 && Ticks<3510)return Glass>=4?"I can barely see the road!":"I need to get home.";
                return "";
            }
        }
        public RoadRun()
        {
            for(int i=0;i<Mob.Length;i++)
                Mob[i]=new Runner{x=(i%2==0?1:-1)*(6.6f+i%3*.3f),z=i*10-8,active=true};
            for(int i=0;i<Items.Length;i++)Items[i].z=-100;
            Populate();
        }

        // The open lane changes by at most one lane between groups. Crossers stay within
        // the other two lanes. Placement is deterministic, even after a retry.
        static readonly int[] corridor={0,1,0,-1,0,1,1,0,-1,-1,0,1,0,-1,0,0};
        public static int Gap(int row)=>corridor[row%corridor.Length];
        void Place(Kind k,int lane,float z,float cross=0)
        {
            Items[nextSlot]=new Hazard{kind=k,x=lane*Lane,z=z,slide=cross};
            nextSlot=(nextSlot+1)%Items.Length;
        }
        void Populate()
        {
            while(nextZ<Z+153)
            {
                int safe=Gap(Row),a=safe==-1?0:-1,b=safe==1?0:1;
                if(Row%2==1)(a,b)=(b,a);
                int district=District;
                Kind first=(Kind)((Row*3+1)%8);
                if(Row==1)first=Kind.Car;
                if(Driving && Ticks<Finish-195)
                {
                    Place(first,a,nextZ);
                    if(district>=2 || Row%3==1)
                    {
                        bool crossing=Row%3==1 || district>=2 && Row%2==0;
                        Place(crossing?Kind.Crossing:(Kind)((Row*5+2)%8),b,nextZ+1.3f,crossing?(b<0?1:-1):0);
                    }
                }
                nextZ+=Tuning.RoadSpacing*(district switch {0=>86,1=>75,2=>66,_=>61}); Row++;
            }
        }
        // A preview for the driver. Only physical actors in the active pool can attack.
        public void Advance(int steer,bool throttle,bool brake)
        {
            const float dt=StepTime;
            if(Done)return;
            Hit=Max(0,Hit-2.7f*dt);GlassHit=Max(0,GlassHit-2.1f*dt);
            if(!Driving){Story();return;}
            warningTime-=dt;
            float power=brake?-Braking:throttle?Acceleration:-Min(Speed*.026f,2.92f);
            Speed=Clamp(Speed+(power-Drag)*dt,0,110);
            Wheel=MoveTowards(Wheel,steer,dt*(steer==0?5.8f:4.9f)*Sensitivity);
            float side=Lerp(6.25f,4.5f,Speed01)*Wheel*Clamp01((Speed+(retreat>0?4:0))*.08f);
            Lateral=MoveTowards(Lateral,side,dt*(steer==0?21:15));
            Roll=Lerp(Roll,-Lateral*.36f,.1f);
            X=Clamp(X+Lateral*dt,-Edge,Edge);
            if(Abs(X)>=Edge)Lateral=0;
            float before=Z;
            if(retreat>0)
            {
                retreat-=dt;
                Speed=0;Z-=dt*3.25f;
            }
            else Z+=Speed*dt/3.6f;
            Populate();
            for(int i=0;i<Items.Length;i++)
            {
                ref Hazard h=ref Items[i];
                if(h.z<before-14)continue;
                if(h.struck)h.hitAge+=dt;
                if(h.slide!=0 && !h.struck && h.z-Z<49)
                {
                    float start=Round(h.x/Lane)*Lane;
                    h.x+=h.slide*dt*2.16f;
                    if(Abs(h.x-start)>1.28f)h.slide=-h.slide;
                }
                if(retreat>0 || h.z-Z>2.72f || h.z-before<-.28f || h.struck && !h.Solid)continue;
                float dx=X-h.x;
                if(Abs(dx)>Tuning.Bumper+h.Radius)continue;
                if(!h.struck || h.Solid && Speed>16)Collision(ref h,dx);
                if(h.Solid)
                {
                    // Stop before the obstacle face, then roll back for another steering attempt.
                    Z=Min(Z,h.z-2.74f);Speed=0;retreat=.67f;
                    if(!Failed)Tell("Steer clear, then accelerate.",1.35f);
                }
                if(Failed)return;
            }
            Chase();
            if(Failed)return;
            Ticks++;
            if(!Midtown && Ticks>=Half && ClearToSave()){Midtown=true;saveTick=Ticks;}
            // Keep each city block fixed. Only upcoming blocks change district.
            if(Ticks==900)ShopsAt=Z+58;
            if(Ticks==1800)HospitalAt=Z+58;
            if(Ticks==2700)CanalAt=Z+58;
            if(Ticks>=Finish)
            {
                // Four grips already overpower full throttle. Do not clear them on the last tick.
                if(Riders==4)Stall();
                else BeginBlockade();
            }
        }
        void Tell(string message,float duration){warning=message;warningTime=duration;}
        void Crack(int level)
        {
            Glass=Clamp(level,1,5);GlassHit=1;Cue=Sound.Crack;
        }
        void Collision(ref Hazard h,float dx)
        {
            float direct=1-.46f*Clamp01(Abs(dx)/(Tuning.Bumper+h.Radius));
            float mass=h.kind switch {Kind.Crossing=>.24f,Kind.Scrap=>.3f,Kind.Bike=>.41f,
                Kind.Barrier=>.55f,Kind.Lorry=>1.28f,_=>1};
            float damage=Tuning.Damage*mass*direct*(5+Speed*Speed*.0095f)*(1+(100-Body)*.004f);
            if(h.kind==Kind.Crossing && Speed>RiskSpeed)FrontHit=.62f;
            h.struck=true;Impacts++;Hit=Clamp(.21f+damage*.014f,.24f,1);
            Body=Max(0,Body-damage);
            Cue=Sound.Hit;
            if(Speed>49 && (h.kind==Kind.Crossing || damage>=12))
                Crack(Glass+(damage>60?2:1));
            Speed*=1-Clamp(mass*.48f,.12f,.85f);
            if(Body<=0){State=Beat.Wrecked;Age=0;Speed=0;return;}
            Tell(Body<27?"[Severe vehicle damage]":GlassHit>0?"[Windshield damaged]":"[Vehicle impact]",1.65f);
        }
        // Every grip belongs to an existing runner. Slot 1 is the first attacker.
        // Falling frames remain attached to that runner until it clears the hood.
        public const float RiskSpeed=40;
        public int Riders;
        public float Falling,FrontHit;
        public bool Stalled;
        public float Drag=>Riders switch {1=>2.2f,2=>4.65f,3=>7.1f,4=>21f,_=>0};
        public bool FallingAway=>Falling>0;
        public float AttachTime=>nextGrab;
        float JoinDelay=>Tuning.RiderDelay*(Riders==0?2.5f:2.05f);
        [SerializeField] float nextGrab;
        void ShakeFree()
        {
            for(int i=0;i<Mob.Length;i++)
            {
                ref Runner w=ref Mob[i];
                if(w.slot>0){w.slot=-w.slot;Falling=.71f;}
            }
            if(Near || Riders>0)Tell("[Infected falling behind]",1.25f);
            Riders=0;Foe=-1;Low=Grip=nextGrab=knock=0;Stage=0;
        }

        void Chase()
        {
            const float dt=StepTime;
            Falling=Max(0,Falling-dt);
            FrontHit=Max(0,FrontHit-dt);
            if(Speed>RiskSpeed && Near)ShakeFree();
            if(Foe>=0 && (!Mob[Foe].active || Mob[Foe].z<Z-22))Foe=-1;
            int closest=-1;
            float best=46*46;
            for(int i=0;i<Mob.Length;i++)
            {
                ref Runner w=ref Mob[i];
                if(!w.active)continue;
                float sign=i%2==0?1:-1;
                if(w.slot>0)
                {
                    w.x=X+((w.slot&1)==0?1:-1)*.57f;
                    w.z=Z+1.7f;continue;
                }
                if(w.slot<0)
                {
                    if(Falling>0){w.x+=sign*dt*3.8f;continue;}
                    w.slot=0;
                }
                if(w.z<Z-24 && i!=Foe)
                {
                    w.z+=Mob.Length*10;
                    w.x=sign*7.46f;
                }
                float dz=w.z-Z;
                if(i==Foe)continue;
                // A runner on the pavement veers onto the asphalt in the headlights.
                // Stagger their runs. A fast car passes between reaching runners.
                // Only a pursuer that can keep up may claim a place on the hood.
                float approach=SmoothStep(0,1,(41-dz)/36)*SmoothStep(0,1,(dz+9)/10);
                float lane=Max(i%3==0?4.66f:2.23f,sign*X+2.3f);
                float targetX=sign*Lerp(7.48f,lane,approach);
                float stride=targetX-w.x;
                w.sprinting=Abs(stride)>.035f;
                // Even at a slow approach continue running as the gap narrows.
                if(dz>3 && approach>.02f){w.sprinting=true;w.headingLeft=sign>0;}
                else if(w.sprinting)w.headingLeft=stride<0;
                w.x=MoveTowards(w.x,targetX,dt*4.22f);
                w.z+=w.sprinting && dz>5?-dt*1.6f:Sin(Seconds*1.45f+i)*dt*.57f;
                float dx=w.x-X;
                float d=dx*dx+dz*dz;
                // Favour a runner in front of a moving car over one falling behind it.
                if(dz<0)d+=Speed*-dz*2.1f;
                if(d<best && dz>-19){best=d;closest=i;}
            }
            if(Speed<=RiskSpeed && Riders<4 && Foe<0 && closest>=0)
            {
                Foe=closest;Side=Mob[Foe].x<X?-1:1;
            }
            if(!Near)return;
            Low+=dt;nextGrab+=dt;
            if(Foe>=0)
            {
                ref Runner runner=ref Mob[Foe];
                // Intercept the bonnet. Ease the approach so the initial warning is visible.
                float warning=Clamp01((JoinDelay-nextGrab)/JoinDelay);
                var target=new Vector2(X+Side*(.52f+3.1f*warning),Z+1.96f+5.2f*warning);
                var step=Vector2.ClampMagnitude(target-new Vector2(runner.x,runner.z),dt*12.85f);
                runner.x+=step.x;runner.z+=step.y;runner.sprinting=true;
                if(Abs(step.x)>.0001f)runner.headingLeft=step.x<0;
                Stage=Riders+1;
                if(nextGrab>=JoinDelay && Abs(runner.z-Z-1.96f)<.41f && Abs(runner.x-X)<1.18f)
                {
                    runner.slot=++Riders;
                    Foe=-1;nextGrab=0;Hit=.58f;knock=Grip+.75f;
                    Contacts++;Crack(Max(Glass,Riders+1));
                    Tell(Riders==1?"They're on the windshield!":Riders==4?"[Engine stalling]":"Another one! Speed up!",1.16f);
                }
            }
            if(Riders==0)return;
            Grip+=dt;
            if(Grip>=knock)
            {
                knock=Grip+(.94f-.105f*Riders);Cue=Sound.Window;Contacts++;Hit=.32f;
            }
            if(Riders==4 && Speed<=.01f && nextGrab>=1.32f)Stall();
        }
        void Stall()
        {
            Stalled=true;State=Beat.Overrun;Age=0;Speed=0;Cue=Sound.Grab;
        }

        // The same shot plays even on a perfect run. A runner crosses from the
        // shoulder, hits the glass, falls away and reveals the blocked carriageway.
        public const float StrikeAt=1.55f,BrakeAt=3.12f,TreeAt=5.04f;
        public const float TreeX=-9.7f;
        public float StrikeZ;
        public bool FrontStrike;
        float approachSpeed,approachX,approachZ;
        void BeginBlockade()
        {
            State=Beat.Blockade;Age=0;ShakeFree();
            approachSpeed=Speed;approachZ=Z;approachX=X;
            StrikeZ=Z+(Speed+66)*StrikeAt/7.2f;
            CrashZ=StrikeZ+((BrakeAt-StrikeAt)*59+(TreeAt-BrakeAt)*40)/3.6f+2.36f;
            BlockZ=CrashZ+6.45f;
        }
        void Story()
        {
            const float dt=StepTime;
            Age+=dt;
            Falling=Max(0,Falling-dt);
            FrontHit=Max(0,FrontHit-dt);
            if(Failed)return;
            if(State==Beat.Blockade)
            {
                if(Age<StrikeAt)
                {
                    float p=Age/StrikeAt;
                    Speed=Lerp(approachSpeed,66,p);
                    Z=approachZ+(approachSpeed+Speed)*Age/7.2f;
                    X=SmoothStep(approachX,0,p);
                    Wheel=MoveTowards(Wheel,-approachX*.14f*Sin(p*PI),dt*4);
                    Roll=Lerp(Roll,-Wheel*1.5f,.14f);Lateral*=.9f;
                    return;
                }
                if(!FrontStrike)
                {
                    FrontStrike=true;Hit=.93f;Crack(5);FrontHit=1.55f;
                }
                float braking=Clamp01((Age-BrakeAt)/(TreeAt-BrakeAt));
                if(Age>=BrakeAt && !bumped){bumped=true;Cue=Sound.Brakes;}
                Speed=Lerp(59,21,braking);
                Z=StrikeZ+(59*Min(Age-StrikeAt,BrakeAt-StrikeAt)+(59+Speed)*.5f*braking*(TreeAt-BrakeAt))/3.6f;
                float turn=SmoothStep(0,1,braking*1.62f);
                Wheel=-turn*(2.76f-.74f*braking);
                Roll=turn*(5.8f-2*braking);
                Skid=turn*(23+8*braking);
                X=(TreeX+1.18f)*Pow(braking,1.54f);
                if(Age>=TreeAt)
                {
                    Age=0;State=Beat.Crash;Speed=0;Hit=1;Body=0;Crack(5);Cue=Sound.Smash;
                }
            }
            else if(State==Beat.Crash)
            {
                Roll=Lerp(Roll,-4,.06f);Wheel=Lerp(Wheel,-1,.05f);
                if(Age>=7.5f)State=Beat.End;
            }
        }
    }
}
