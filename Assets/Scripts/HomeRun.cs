using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public struct RunInput
    {
        public bool left,right,climb,action,pause,swipe;
    }

    // The simulation owns distance, timing and collisions. The camera never moves a hitbox.
    public sealed class HomeRun
    {
        public enum Beat { Blackout, Memory, Wake, Wreck, Phone, Lure, Door, Exit, Run, Grab, Gate, Climb, Vault, Walk, Outside, Complete, Capture, Retry }
        public enum Kind { Sedan, Infected, Concrete, Block }
        public enum Cue { None, Knock, Growl, Impact, Glass, Breath, Ring, Step }
        public static int EscapeTaps=>Tuning.Escape;
        public static int ClimbTaps=>Tuning.Climb;
        public const float Length=620, WalkLength=26;
        public static float Struggle=>Tuning.Struggle;
        public static float ClimbTime=>Tuning.ClimbTime;
        // The camera sees the same authored lanes used by contact and the HUD.
        // Rows can block two lanes. Extra room precedes each forced lane switch.
        public readonly struct Hazard
        {
            public readonly float at;
            public readonly Kind kind;
            public readonly int lane,second;
            public Hazard(float metres,Kind type,int column,int other=2)
            {at=metres;kind=type;lane=column;second=other;}
            public bool Pair=>second!=2;
            public bool Occupies(int column)=>column==lane || Pair && column==second;
            public bool Hits(float position)=>Abs(position-lane)<Tuning.DodgeRadius || Pair && Abs(position-second)<Tuning.DodgeRadius;
            public int Exit(int current)
            {
                if(!Occupies(current))return current;
                if(!Occupies(0))return 0;
                return !Occupies(-1)?-1:1;
            }
        }
        static readonly Hazard[] Authored={
            new(23,Kind.Sedan,0),new(46,Kind.Concrete,-1),new(69,Kind.Block,1),
            new(91,Kind.Infected,0),new(116,Kind.Sedan,-1),new(136,Kind.Concrete,0),
            new(154,Kind.Sedan,0,1),new(176,Kind.Infected,-1),new(196,Kind.Block,-1,1),
            new(215,Kind.Concrete,0),new(235,Kind.Infected,1,0),new(256,Kind.Block,-1),
            new(276,Kind.Sedan,1,-1),new(293,Kind.Infected,0),new(312,Kind.Concrete,0,-1),
            new(342,Kind.Infected,1),new(360,Kind.Block,1,0),new(379,Kind.Sedan,-1),
            new(396,Kind.Infected,0,-1),new(414,Kind.Concrete,1,0),new(430,Kind.Sedan,-1,1),
            new(457,Kind.Block,0,-1),new(474,Kind.Infected,1),new(491,Kind.Concrete,-1,1),
            new(507,Kind.Infected,0,1),new(526,Kind.Block,-1),new(545,Kind.Sedan,0,-1),
            new(561,Kind.Infected,1,-1),new(578,Kind.Concrete,0,1),new(595,Kind.Block,-1,1)
        };
        // Keep the gate at 620 m. Build only once per variant, never in the render loop.
        static Hazard[] easy, hard;
        static Hazard[] Course => Tuning.Guided ? (easy ??= Arrange()) :
            Tuning.Minimal ? (hard ??= Arrange()) : Authored;

        static Hazard[] Arrange()
        {
            var rows=new System.Collections.Generic.List<Hazard>(40);
            for(int i=0;;i++)
            {
                var h=Authored[i%Authored.Length];
                float at=(h.at+595*(i/Authored.Length))*Tuning.Spacing;
                if(at>Length-15)break;
                int other=h.second;
                if(Tuning.Minimal && h.kind==Kind.Infected && !h.Pair)
                    other=h.lane==0?(i%2==0?-1:1):0;
                rows.Add(new Hazard(at,h.kind,h.lane,other));
            }
            return rows.ToArray();
        }
        internal static int RowCount=>Course.Length;
        internal static Hazard Row(int i)=>Course[i];
        public const float DreamDuration=1.95f;
        public Beat State {get;private set;}
        public int Save {get;private set;}
        public float Age,Clock,Metres,WalkX,Velocity,Depth,Energy=100,Lead=6,Stride;
        public int Count,Index,Memory,Lane,Look=1;
        public const int HitLimit=3;
        public int ObstacleHits {get;private set;}
        public float Stumble,Recoil,TapAge,Climbed;
        public Cue Sound;
        float lateral;
        public float Bank {get;private set;}
        public float Trail {get;private set;}
        public bool Passed;
        public Hazard Last=>Course[Index-1];
        public bool Recovering {get;private set;}
        public bool HasNext=>Index<Course.Length;
        public Hazard Next=>HasNext?Course[Index]:new Hazard(10000,Kind.Sedan,0);
        public float Gap=>Next.at-Metres;
        // The dash builds through the four districts. A tired runner still has a finishing kick.
        public float Pace=>Clamp01(Metres/Length);
        public float Speed=>Lerp(4.65f,6.55f,Pace)-.23f*Fatigue;
        public float CycleLength=>Lerp(2.88f,3.39f,Pace)-.09f*Fatigue;
        public const float TapWindow=.72f, TurnAt=606;
        public bool Turning=>Metres>=TurnAt && !HasNext;
        public int Primed {get;private set;}
        float tapRemaining;
#if UNITY_EDITOR
        public float TapAgeInLane=>TapWindow-tapRemaining;
#endif
        public float Intent=>Primed*Clamp01(tapRemaining*5);
        // At the fastest split allow four deliberate taps plus time for the feet
        // to cross the last lane. A new row can only warn after the previous one.
        public float Warning=>Max(Tuning.Warning,Speed*(Next.Pair?2.05f:1.42f));
        public float Fatigue=>Clamp01((39-Energy)/34);
        public float Deadline=>State==Beat.Grab?Struggle:ClimbTime;
        public bool FromGate;
        public float ClimbDuration {get;private set;}
        public HomeRun(int checkpoint)
        {
            Save=checkpoint;
            if(checkpoint==17)Memory=3;
            if(checkpoint==18){Metres=Length;Index=Course.Length;Memory=3;Enter(Beat.Gate);}
            else Enter(checkpoint==17?Beat.Run:Beat.Blackout);
        }
        internal void CancelTap()
        {
            Primed=0;
            tapRemaining=0;
        }
        void Enter(Beat state)
        {
            State=state;Age=0;Count=0;TapAge=1;CancelTap();
            if(state==Beat.Run)Save=17;
            if(state==Beat.Gate){Save=18;Depth=0;Lead=6;Lane=0;}
        }
        void Catch()
        {
            FromGate=State==Beat.Climb;
            Sound=Cue.Growl;Enter(Beat.Capture);
        }
        public void Tick(float dt,RunInput input)
        {
            Age+=dt;Clock+=dt;TapAge+=dt;
            switch(State)
            {
                case Beat.Blackout:
                    if(Age>=2.65f){Memory=1;Enter(Beat.Memory);}
                    break;
                case Beat.Memory:
                    if(Age>=DreamDuration)
                    {
                        if(Memory<3){Memory++;Enter(Beat.Memory);}
                        else {Sound=Cue.Impact;Enter(Beat.Wake);}
                    }
                    break;
                case Beat.Wake:
                    if(Age>=2.35f)Enter(Beat.Wreck);
                    break;
                case Beat.Wreck:
                    if(Age>=3.5f)Enter(Beat.Phone);
                    else if(Age>=1.51f && Age-dt<1.51f || Age>=2.68f && Age-dt<2.68f)Sound=Cue.Knock;
                    break;
                case Beat.Phone:
                    if(input.action){Sound=Cue.Ring;Enter(Beat.Lure);}
                    break;
                case Beat.Lure:
                    if(Age>=3.3f){Enter(Beat.Door);Sound=Cue.Knock;}
                    break;
                case Beat.Door:
                    if(input.action && TapAge>=.17f){
                        TapAge=0;Sound=Cue.Knock;
                        if(++Count==Tuning.Wreck){Sound=Cue.Glass;Enter(Beat.Exit);}
                    }
                    break;
                case Beat.Exit:
                    if(Age>=2.3f)Enter(Beat.Run);
                    break;
                case Beat.Run: Run(dt,input);break;
                case Beat.Grab:
                    Lead=Max(.85f,Lead-.41f*dt);
                    if(Age>=Struggle){Catch();break;}
                    if(input.action && TapAge>=.16f)
                    {
                        TapAge=0;Sound=Cue.Impact;Energy=Max(0,Energy-2);
                        if(++Count==EscapeTaps)
                        {
                            Lead=Min(6,Lead+Tuning.EscapeLead);
                            Recoil=.68f*Tuning.Recovery;
                            Enter(Beat.Run);
                        }
                    }
                    break;
                case Beat.Gate:
                    if(Age>=5.4f)Enter(Beat.Climb);
                    break;
                case Beat.Climb:
                    if(Age>=ClimbTime && Count<ClimbTaps){Catch();break;}
                    if(input.climb && TapAge>=.17f && Count<ClimbTaps)
                    {
                        Count++;TapAge=0;Sound=Cue.Knock;
                    }
                    Climbed=MoveTowards(Climbed,Count,dt*6.5f);
                    if(Climbed>=ClimbTaps){ClimbDuration=Age;Enter(Beat.Vault);}
                    break;
                case Beat.Vault:
                    if(Age>=1.6f && Age-dt<1.6f || Age>=3.2f && Age-dt<3.2f || Age>=5 && Age-dt<5)
                        Sound=Cue.Knock;
                    if(Age>=6.4f)Enter(Beat.Walk);
                    break;
                case Beat.Walk:
                    int dir=(input.right?1:0)-(input.left?1:0);
                    float pace=Lerp(3.73f,1.14f,SmoothStep(0,1,InverseLerp(21,26,WalkX)));
                    Velocity=MoveTowards(Velocity,dir*pace,dt*(dir==0?19:14));
                    if(Abs(Velocity)>.01f)Look=Velocity>0?1:-1;
                    float previous=WalkX;
                    WalkX=Clamp(WalkX+Velocity*dt,0,WalkLength);
                    if(previous==WalkX)Velocity=0;
                    Footsteps(Abs(WalkX-previous),2.95f);
                    if(WalkX>=WalkLength){Velocity=0;Enter(Beat.Outside);}
                    break;
                case Beat.Outside: if(Age>5.2f)Enter(Beat.Complete);break;
                case Beat.Capture:
                    if(Age>.58f && Age-dt<=.58f)Sound=Cue.Impact;
                    if(Age>2.3f)Enter(Beat.Retry);
                    break;
            }
        }
        void Footsteps(float distance,float cycle)
        {
            float next=Stride+distance/cycle;
            if(FloorToInt(next*2)!=FloorToInt(Stride*2))Sound=Cue.Step;
            Stride=next;
        }
        void Run(float dt,RunInput input)
        {
            Stumble=Max(0,Stumble-dt);Recoil=Max(0,Recoil-dt);
            // The deadline is exclusive. Absorb float subtraction error across substeps.
            if(Primed!=0 && ((tapRemaining-=dt)<=.00001f || Turning))CancelTap();
            if(input.left!=input.right && Stumble<.55f && !Turning)
            {
                int direction=input.left?-1:1;
                if(Lane==direction)CancelTap();
                else if(input.swipe || Primed==direction)
                {
                    Lane+=direction;
                    CancelTap();
                }
                else
                {
                    Primed=direction;
                    tapRemaining=TapWindow;
                }
            }
            float old=Depth;
            Depth=SmoothDamp(Depth,Lane,ref lateral,.194f,2.42f,dt);
            // Carry the hips across first, then settle the shoulders and trailing camera.
            float lean=Clamp(lateral*.41f-(Depth-Trail)*.61f+.17f*Intent,-1,1);
            Bank=Lerp(Bank,lean,1-Exp(-21*dt));
            Trail=Lerp(Trail,Depth,1-Exp(-14*dt));
            float dx=(Depth-old)*RoadRun.Lane;
            float distance=dt*Speed*(1-.78f*Stumble);
            Metres+=distance;
            // Side steps lengthen the bound. Do not sprint through a second gait cycle
            // just because the player crossed a full lane in a fraction of a second.
            Footsteps(distance*(1+.047f*Abs(Bank)),CycleLength);
            Recovering=Gap>21 && Index>0;
            Energy=Clamp(Energy+dt*(Recovering?1.75f:-.82f)-Abs(dx)*.066f,0,100);
            Lead=Min(6,Lead+dt*(.12f-.23f*Fatigue));
            if(Lead<=.64f){Catch();return;}
            if(Metres>=Length){Enter(Beat.Gate);return;}
            if(Gap>0)return;
            Hazard h=Next;
            bool safe=!h.Hits(Depth);
            Passed=safe;Index++;CancelTap();
            if(safe)return;
            if(h.kind==Kind.Infected && Abs(Depth-h.lane)<Tuning.DodgeRadius)
            {
                Sound=Cue.Growl;Lead=Max(1,Lead-.6f);Enter(Beat.Grab);return;
            }
            // A missed solid costs the lead. Stagger into the actual opening before
            // reaching the front of the obstruction instead of running through it.
            Lane=h.Exit(RoundToInt(Depth));lateral=0;
            Stumble=.95f;Energy=Max(0,Energy-9);Lead-=1.8f;Sound=Cue.Impact;
            ObstacleHits++;
            if(ObstacleHits>=HitLimit || Lead<=.64f)Catch();
        }
    }
}
