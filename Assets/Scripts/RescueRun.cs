using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
using Order=ClockOut.RescueCompanion.Order;
using Patrol=ClockOut.OfficeEncounter.Patrol;

namespace ClockOut
{
    public struct RescueInput
    {
        public bool left,right,run,duck,action,climb,follow,wait,hide,activate,pause;
        public RescueInput Held()=>new(){left=left,right=right,run=run};
    }

    public sealed partial class RescueRun
    {
        public enum Beat { GlassRoom, Cabinet, Climb, Crawl, Drop, Rescue, Rejoin, Escort, Settle, Briefing,
            Controls, CountIn, Sync, Lift, Passage, Crash, Chase, Grab, Free, FinalRun, Goodbye, Stairs, Exit, Complete, Capture, Retry, GrilleFall }
        public enum Sound { None, Metal, Vent, Alarm, Impact, Growl, Foot }
        public const float Vent=5.85f,Grille=11.45f,Hatch=15.8f,SwitchA=26,SwitchB=31.25f,Gate=33.15f,
            Chair=36.25f,Snare=45.7f,Extension=23.6f,Crossing=55.4f+Extension,Reception=60.55f+Extension;
        public static int Pushes=>Tuning.Sana;
        public const float FollowDistance=1.1f;
        public const float Threshold=16.12f, BriefCover=23.46f, FireDoor=Crossing-6.45f;
        public const float StationReach=.66f,ButtonHeight=1.01f;
        public static float ButtonX(int index)=>(index==0?SwitchA:SwitchB)+StationReach;
        public bool Pounding=>State==Beat.Goodbye && Caption.Speaker=="";
        public const float FirstTread=78.6f,TreadWidth=.274f,StepRise=.155f;
        public float StairStep=>Age<.72f?0:Age<1.84f?3*(Age-.72f)/1.12f:
            Age<3.12f?3:3+13*Clamp01((Age-3.12f)/3.38f);
        public float ClosedTime{get;private set;}
        public float Strike=>Seal<1?0:Pow(Max(0,Sin(ClosedTime*6.8f)),5);
        public float DoorSlide=>State==Beat.Rejoin?SmoothStep(0,1,Age/.65f):State>=Beat.Escort && !BrokenGrille?1:0;
        public float HeroDepth=>State<Beat.Rejoin?1:State==Beat.Rejoin?1-SmoothStep(0,1,(Age-.74f)/.53f):0;
        public float SanaDepth=>State<Beat.Rejoin?1:State==Beat.Rejoin?1-SmoothStep(0,1,(Age-2.25f)/.55f):0;
        public float Seal {get;private set;}
        public int Attacker {get;private set;}=-1;
        public bool PackNear=>State==Beat.FinalRun && Seal==0 && Sana.X-Infected[5].X<6;
        public bool BothLow=>Protected && Sana.Low>.55f && Covered(Sana.X);
        public static float Window=>3*Tuning.Window;
        public static readonly (float x,float half,int type)[] Cover={
            (.24f,.79f,3),(2.33f,1.1f,4),(7.85f,.66f,3),(19.34f,1.18f,4),
            (22.21f,1.57f,3),(25.97f,1.55f,4),(29.43f,1.4f,3),(31.45f,.83f,0),
            (34.99f,1.22f,3),(39.67f,1.56f,4),(42.7f,1.03f,3),(48.85f,1.32f,3),(50.97f,.69f,0),(55f,1.4f,4),(60.6f,1.52f,3),(65.24f,.7f,0),(70.7f,1.47f,4),(74.97f,1.03f,3)};
        public static bool Covered(float x)
        {
            foreach(var c in Cover)if(Abs(x-c.x)<=c.half)return true;
            return false;
        }
        internal static float NearestCover(float x,float ahead)
        {
            float best=18.6f;
            foreach(var c in Cover)
                if(c.x>=17 && c.x<=ahead && Abs(x-c.x)<Abs(x-best))best=c.x;
            return Min(best,ahead);
        }

        public Beat State{get;private set;}
        public int Save{get;private set;}
        public Sound CueSound;
        public RescueCompanion Sana;
        public Patrol[] Infected;
        public float X,Speed,Low,Stride,Clock,Age,Case=2.86f,Work,Heat,Signal,Pulse,Alert,ChairAge=-1;
        public int Side=1,Hits;
        public bool Open,LeftOn,RightOn,Sprinting,SanaCaught,Crouched;
        bool warned,seen,stage,shuffle,whisper,chairNoise;
        float lastStep,delay;
        public bool FromBridge {get;private set;}
        public float ArrivalTime {get;private set;}
        public const float StepOut=.86f, ClearDoor=1.23f;
        public float ArrivalDepth=>Arriving?1-Clamp01(ArrivalTime/StepOut):0;
        public bool Arriving=>FromBridge && ArrivalTime<2.72f;
        internal void EnterWorkshop(CrossingRun crossing)
        {
            FromBridge=true;
            X=ServiceDoor.InsideX;
            Stride=crossing.Stride;Speed=0;
        }
        void StepInside(float dt)
        {
            float before=ArrivalTime;
            ArrivalTime+=dt;
            float last=X;
            if(ArrivalTime>=ClearDoor)X=MoveTowards(X,0,dt*1.38f);
            Speed=(X-last)/dt;
            Stride=Repeat(Stride+(X-last)/1.48f,1);
            if((before<.43f && ArrivalTime>=.43f) || (before<.86f && ArrivalTime>=.86f) ||
                (before<2.18f && ArrivalTime>=2.18f))CueSound=Sound.Foot;
            if(before<1.81f && ArrivalTime>=1.81f)CueSound=Sound.Metal;
        }
        public bool Moving=>State is Beat.Cabinet or Beat.Crawl or Beat.Escort or Beat.Controls or Beat.Passage or Beat.Chase or Beat.FinalRun or Beat.Exit;
        public bool Companion=>State is Beat.Escort or Beat.Controls or Beat.Passage;
        public bool Pair=>State==Beat.Controls && Sana.Ready && Abs(X-SwitchB)<.66f;
        public bool CanWait=>State==Beat.Controls && Abs(Sana.X-SwitchA)<.65f && X>SwitchA+.72f;
        public bool AtCabinet=>State==Beat.Cabinet && Abs(X-(Case-1.34f))<.48f;
        public bool AtVent=>Case>=Vent-.001f;
        public bool Close=>Abs(X-Sana.X)<=.99f && Age>=.36f;
        public float Stress{get;private set;}
        public const float WeakStart=9.55f,WeakEnd=11.25f,DuctRetry=8.55f;
        public bool BrokenGrille=>State==Beat.GrilleFall || State==Beat.Retry && Stress>=1;
        public float ClimbStart{get;private set;}
        public static float Detour(float x)=>-.245f*Clamp01(1-Abs(x-40.92f)/1.15f);
        public bool Protected=>Low>.55f && Covered(X);
        public bool Danger=>Alert>0;
        public string Objective=>State switch
        {
            Beat.GlassRoom when Sentence<6=>"RESCUE SANA",
            <=Beat.Climb=>"REACH THE VENTILATION SHAFT",
            Beat.Crawl or Beat.Drop or Beat.GrilleFall=>"CRAWL TO THE CONFERENCE ROOM",
            Beat.Rescue or Beat.Rejoin or Beat.Escort=>"ESCAPE WITH SANA",
            <=Beat.Lift=>"ACTIVATE BOTH SHUTTER CONTROLS",
            Beat.Passage=>"PASS THROUGH TOGETHER",
            Beat.Grab=>"HELP SANA BREAK FREE",
            Beat.Goodbye or Beat.Stairs=>"THE JUNCTION",
            Beat.Exit or Beat.Complete=>"REACH THE RECEPTION AREA",
            _=>"ESCAPE FROM THE INFECTED"
        };
        public RescueRun(int checkpoint,bool retry=false,bool ventRetry=false)
        {
            Save=checkpoint;
            // Canonical restart poses, including patrols, are shared by checkpoint
            // entry and reload. No timers, held inputs or dialogue queues survive.
            Infected=new[]{new Patrol(9.3f,6.9f,9.42f),new Patrol(11.36f,10.51f,12.1f),
                new Patrol(25.4f,20.94f,25.4f),new Patrol(32.6f,28.65f,32.6f),
                new Patrol(35.15f,34,35),new Patrol(Snare-.95f,44,47)};
            Sana=new RescueCompanion(17.42f,checkpoint>=20);
            if(checkpoint==19)
            {
                if(retry && ventRetry)
                {
                    // Transient retry point only. Continue still restores the real slot 19.
                    Case=Vent;X=DuctRetry;Enter(Beat.Crawl);
                    Say(Cue("[Weak grille ahead. Move in short bursts.]"));
                }
                else if(retry)Enter(Beat.Cabinet);
                else Dialogue(Beat.GlassRoom,Glass);
            }
            else {Case=Vent;Restore(checkpoint);}
            for(int i=0;i<Infected.Length;i++)
            {
                Infected[i].StrideScale=WalkerCast.Stride(WalkerCast.Rescue(i));
                if(i>=2 && i<=4)Infected[i].LaneScale=Patrol.RearScale;
            }
        }
        void Restore(int id)
        {
            Save=id;Side=1;Speed=Stride=Low=0;Crouched=Sprinting=false;Clear();Alert=0;warned=false;
            Sana.Follow();Sana.Speed=Sana.Stride=Sana.Low=0;Sana.Side=1;
            switch(id)
            {
                case 20:
                    X=18.18f;Sana.X=17.08f;Enter(Beat.Escort);break;
                case 21:
                    X=BriefCover;Sana.X=X-FollowDistance;
                    HoldCover();Infected[2]=new Patrol(21,20.94f,25.4f);
                    Enter(Beat.Controls);break;
                case 22:
                    X=37.51f;Sana.X=36.41f;Open=LeftOn=RightOn=true;ChairAge=-1;
                    Infected[2]=new Patrol(29.4f,20.94f,29.4f);
                    Infected[3]=new Patrol(31.5f,28.65f,32.6f);
                    Infected[4]=new Patrol(33.77f,33.77f,35);
                    Dialogue(Beat.Crash,Noise);break;
            }
        }
        void Enter(Beat next){State=next;Age=0;Speed=0;Sprinting=false;}
        void HoldCover()
        {
            Crouched=true;
            Low=Sana.Low=1;
            Speed=Sana.Speed=0;
            Sana.Follow();
            Sana.Side=1;
        }

        void Capture(bool sana,int attacker)
        {
            Attacker=attacker;
            SanaCaught=sana;CueSound=Sound.Growl;Enter(Beat.Capture);Clear();
            Say(Cue(sana?"[Sana was caught]":"[Overrun by the infected]"));
        }
        void Move(float dt,RescueInput key,float left,float right)
        {
            if(key.duck && State!=Beat.Crawl)Crouched=!Crouched;
            Low=MoveTowards(Low,Crouched?1:0,dt*6);
            int dir=(key.right?1:0)-(key.left?1:0);
            bool crawl=State==Beat.Crawl;
            float limit=crawl?1.35f:Low>.45f?1.64f:key.run || State is Beat.Chase or Beat.FinalRun?4.1f:2.35f;
            if(crawl && X>WeakStart && X<WeakEnd)limit=.54f;
            Speed=MoveTowards(Speed,dir*limit,dt*(dir==0?24:16));
            float before=X;
            X=Clamp(X+dt*Speed,left,right);
            float dx=Abs(X-before);
            if(dx<.00001f)Speed=0;
            if(crawl)Side=1;
            else if(Speed!=0)Side=Speed>0?1:-1;
            else if(dir!=0)Side=dir;
            Sprinting=Abs(Speed)>2.75f;
            Stride=Repeat(Stride+(crawl?(X-before)/.85f:dx/(Sprinting?2.95f:1.48f)),1);
            lastStep+=dx;
            if(lastStep>.8f){lastStep=0;if(!crawl && Low<.45f)CueSound=Sound.Foot;}
        }
        void Corridor(float dt,RescueInput k)
        {
            if(Companion)
            {
                if(k.follow)Sana.Follow();
                else if(k.wait)Sana.Command(false,CanWait,X);
                else if(k.hide)Sana.Command(true,false,X);
            }
            float bound=Sana.Mode==Order.Follow?17.81f:Sana.X+.72f;
            Move(dt,k,bound,Open?37.62f:State==Beat.Escort?BriefCover:Gate-.58f);
            Sana.Tick(dt,this,Danger);
            if(State==Beat.Escort && X>=BriefCover && Sana.X>=X-FollowDistance-.1f)
            {
                Side=-1;Crouched=true;
                Sana.Follow();Sana.Speed=0;Sana.Side=1;
                Enter(Beat.Settle);
            }
            else if(State==Beat.Controls)
            {
                if(!stage && Sana.Ready){stage=true;Say(S("I'm ready."));}
                if(!Sana.Ready)stage=false;
                if(Pair && k.activate)
                {
                    Side=1;Crouched=true;Dialogue(Beat.CountIn,Count);
                }
            }
            else if(State==Beat.Passage && X>37.44f && Sana.X>36.33f)
            {
                Save=22;Crouched=false;Sana.Follow();Side=-1;
                Dialogue(Beat.Crash,Noise);
            }
            if(X-Sana.X>4.2f && !warned && !Sana.Ready)
            {warned=true;Say(S("Ayaan! Wait!"));}
        }
        void Threat(float dt)
        {
            bool early=State==Beat.Cabinet;
            bool stealth=State==Beat.Escort || State==Beat.Controls || State==Beat.Passage;
            for(int i=0;i<4;i++)
            {
                var p=Infected[i];
                bool live=i<2?early:stealth;
                // Keep the corridor occupied through scripted beats. No new sensory input
                // until control returns, and no progression through a locked shutter.
                if(i>=2 && State<Beat.Escort)continue;
                if(i<2 && State is Beat.Climb or Beat.Crawl)
                {
                    // Approach the rattling duct on the lower rail without stacking.
                    float goal=i==0?7.47f:9.93f;
                    p.Track(dt,goal,i==0?1.23f:1.56f);
                    continue;
                }
                // Only the front walker can advance into the cabinet lane unimpeded.
                float low=i==0?-.5f:i==1?Infected[0].X+1.04f:i==3?Max(20.45f,Infected[2].X+1.04f):20.45f;
                float high=i==0?Min(10.92f,Infected[1].X-1.04f):i==1?12.1f:
                    i==2?Min(31.6f,Infected[3].X-1.04f):Open?35:Gate-.48f;
                int victim=p.Hunt(this,dt,low,high,live,i>=2);
                if(live && p.State==OfficeEncounter.Guard.Chase)Alert=.68f;
                if(victim!=0){Capture(victim==2,i);return;}
            }
        }
        float ClimbPosition(float a)
        {
            return Lerp(ClimbStart,Vent-.93f,SmoothStep(0,1,a/.36f))
                +.63f*SmoothStep(0,1,(a-.45f)/1.19f)+.30f*SmoothStep(0,1,(a-2.21f)/1.17f);
        }
        void Push(float dt,RescueInput k)
        {
            delay=Max(0,delay-dt);
            if(AtCabinet && AtVent && (k.climb || k.action))
            {Side=1;Crouched=false;ClimbStart=X;Work=0;Enter(Beat.Climb);return;}
            if(AtCabinet && !AtVent && k.action && delay<=0)
            {
                Side=1;delay=.31f;Work=.31f;Heat=Min(1,Heat+.25f*Tuning.Hearing);Crouched=false;Speed=0;
                if(!shuffle){shuffle=true;Say(Cue("[Metal cabinet moving]"));}
                CueSound=Sound.Metal;
                if(Heat>.75f && !seen)
                {
                    Infected[0].Alarm(Case-.9f);seen=true;Say(Cue("[Infected investigating]"));
                }
            }
            if(Work>0)
            {
                Low=MoveTowards(Low,0,dt*6);
                float step=Min(dt,Work);
                Work-=step;
                float dx=Min(Vent-Case,step*1.22f/Tuning.Interaction);
                Case+=dx;X=MoveTowards(X,Case-1.34f,dt*3);
                Stride=Repeat(Stride+dx/1.48f,1);
            }
            else Move(dt,k,-1.35f,Case-1.34f);
            Heat=Max(0,Heat-dt*.23f);
            if(Heat<.18f)seen=false;
        }
        void Pursuit(float dt,RescueInput k)
        {
            if(State!=Beat.Grab)
            {
                // Let Sana's follow target reach the snare even with her stopping tolerance.
                Move(dt,k,Seal>0?FireDoor+1.16f:36,State==Beat.Chase?Snare+FollowDistance:Crossing);
                Sana.Tick(dt,this,false);
                if(State==Beat.Chase && Sana.X>=Snare-.2f)
                {
                    Enter(Beat.Grab);Sana.Grab();Crouched=false;Side=-1;Clear();Say(S("Ayaan! Help me!"));
                    delay=0;CueSound=Sound.Growl;return;
                }
                if(State==Beat.FinalRun && Sana.X>FireDoor+.52f && Seal==0)
                {
                    Seal=.001f;CueSound=Sound.Metal;Clear();Say(Cue("[Fire door swinging shut]",1.2f));
                }
                if(State==Beat.FinalRun && X>=Crossing && Sana.X>Crossing-1.5f && Seal>=1)
                {
                    Side=-1;Sana.Speed=0;Sana.Side=1;Crouched=false;Dialogue(Beat.Goodbye,Farewell);
                    Say(Cue("[Infected pounding on the fire door]"));return;
                }
            }
            else
            {
                delay-=dt;
                Low=MoveTowards(Low,0,dt*5);
                Sana.Low=MoveTowards(Sana.Low,0,dt*5);
                Infected[5].Track(dt,Sana.X-.74f,1.6f);
                // Momentum carries Ayaan past her. He must turn back before he can reach.
                if(Age<.36f){X+=dt*4.1f*(1-Age/.36f);Stride+=dt*1.27f;}
                else if(!Close)Move(dt,new RescueInput{left=k.left,right=k.right},Sana.X+.86f,Snare+2);
                else Speed=0;
                Side=-1;
                if(Close && k.action && delay<=0)
                {
                    Pulse=.31f;delay=.22f;Hits++;CueSound=Sound.Impact;
                    if(Hits>=Pushes)
                    {
                        Sana.Follow();Sana.Speed=0;Sana.Side=1;
                        Dialogue(Beat.Free,Safe);return;
                    }
                }
                if(Age>Tuning.RescueSeconds){Capture(true,5);return;}
            }
            if(State==Beat.FinalRun){StairPursuit(dt);return;}
            for(int i=2;i<=4;i++)
            {
                var p=Infected[i];
                float victim=Sana.X;
                if(Covered(victim) && Sana.Low>.55f && State!=Beat.Grab)victim=X;
                if(Protected && Sana.Low>.55f && Covered(Sana.X))
                {
                    // A patrol following the last sound searches the far side of the desk.
                    p.Track(dt,Sana.X-1.68f-.35f*(4-i),1.5f);
                    continue;
                }
                // The pack hesitates at the chair and the fallen attacker. A single
                // assailant owns the timed grab, even on a last-second rescue.
                if(State==Beat.Grab)
                {
                    p.Track(dt,Min(victim-Tuning.StairGap-1.3f-1.12f*(4-i),victim),2.85f-.14f*(4-i));
                    continue;
                }
                float speed=2.81f-(4-i)*.12f;
                p.Track(dt,victim,speed*Tuning.Pack*SmoothStep(0,1,(Age-.54f*Tuning.Reaction)/.83f));
                if(victim-p.X<1.65f)
                {
                    Alert=.5f;
                    if(!warned){warned=true;Say(S("Ayaan! Keep running!",1.35f));Say(A("Keep moving!",1.35f));Say(A("I won't leave you!"));}
                }
                if(Abs(p.X-victim)<.48f && !(victim==X && Protected)){Capture(victim!=X,i);return;}
            }
        }
        // The dislodged attacker recovers at the head of the pack. All movement
        // uses the actual patrol rail, including the run-up during the struggle.
        void StairPursuit(float dt)
        {
            bool recovering=State==Beat.Free;
            float elapsed=recovering?0:Age;
            for(int i=5;i>=3;i--)
            {
                var p=Infected[i];
                float target=Sana.X;
                float speed=Tuning.StairPace-(5-i)*.055f;
                if(recovering && i==5)
                {
                    target=Sana.X-Tuning.StairGap;
                    speed=5.2f*(1-SmoothStep(0,1,(Age-.42f)/.42f));
                }
                else if(recovering || elapsed<Tuning.StairRecovery)
                {
                    target=Min(target,Sana.X-Tuning.StairGap);
                    speed*=Lerp(.85f,1,elapsed/Tuning.StairRecovery);
                    if(i<5)speed=2.65f;
                }
                if(Seal>0)target=FireDoor-1.03f;
                else if(BothLow)target=Sana.X-1.36f;
                else if(Sana.Low>.55f && Covered(Sana.X))target=X;
                if(i<5)target=Min(target,Infected[i+1].X-1.09f);
                p.Track(dt,target,speed);
                if(recovering || Seal>0 || i!=5)continue;
                if(Abs(p.X-Sana.X)<1.65f)Alert=.5f;
                if(Abs(p.X-Sana.X)<.52f && !(Sana.Low>.55f && Covered(Sana.X)))
                    Capture(true,i);
                else if(Abs(p.X-X)<.52f && !Protected)Capture(false,i);
            }
        }

        void LeaveCabin(float dt)
        {
            // Both cross the same opening, one at a time, before turning along the corridor.
            float old=X,other=Sana.X;
            X=Lerp(Hatch,Threshold,SmoothStep(0,1,(Age-.32f)/.56f))
                +2.06f*SmoothStep(0,1,(Age-1.03f)/1.65f);
            Sana.X=Lerp(17.42f,Threshold,SmoothStep(0,1,(Age-1.27f)/1.12f))
                +.96f*SmoothStep(0,1,(Age-2.6f)/.99f);
            // Include the forward steps through the opening in each walk cycle.
            float step=Abs(X-old)+.52f*(SmoothStep(0,1,(Age-.74f)/.53f)-SmoothStep(0,1,(Age-dt-.74f)/.53f));
            float follow=Abs(Sana.X-other)+.52f*(SmoothStep(0,1,(Age-2.25f)/.55f)-SmoothStep(0,1,(Age-dt-2.25f)/.55f));
            Speed=MoveTowards(Speed,step/dt,dt*9);
            Sana.Speed=MoveTowards(Sana.Speed,follow/dt,dt*9);
            Stride=Repeat(Stride+step/1.48f,1);
            Sana.Stride=Repeat(Sana.Stride+follow/1.48f,1);
            if(Age>=2.48f)Sana.Side=1;
            if(Age<3.68f)return;
            Save=20;Sana.Follow();Enter(Beat.Escort);
        }

        public void Tick(float dt,RescueInput k)
        {
            // Only a live crossing plays the entrance. Direct loads and retries keep
            // their original patrol, dialogue and checkpoint timing.
            if(Arriving){StepInside(dt);return;}
            Clock+=dt;Age+=dt;Pulse=Max(0,Pulse-dt);Alert=Max(0,Alert-dt);
            if(ChairAge>=0)ChairAge+=dt;
            if(Seal>0 && Seal<1)
            {
                Seal=MoveTowards(Seal,1,dt*1.59f);
                if(Seal>=1)CueSound=Sound.Impact;
            }
            if(Seal>=1)
            {
                float last=Strike;ClosedTime+=dt;
                if(Pounding && last<.65f && Strike>=.65f)CueSound=Sound.Impact;
            }
            if(Seal>0 && State is Beat.Goodbye or Beat.Stairs or Beat.Exit)StairPursuit(dt);
            bool talking=Speaking(dt);
            if(State<=Beat.Passage)Threat(dt);
            switch(State)
            {
                case Beat.GlassRoom:if(!talking)Enter(Beat.Cabinet);break;
                case Beat.Cabinet:Push(dt,k);break;
                case Beat.Climb:
                    Low=MoveTowards(Low,0,dt*5);
                    X=ClimbPosition(Age);
                    if(!whisper && Age>1.81f){whisper=true;Say(Cue("[Ventilation cover opening]"));CueSound=Sound.Vent;}
                    if(Age>=3.45f){X=Vent;Stride=0;Enter(Beat.Crawl);}break;
                case Beat.Crawl:
                    if(X>WeakStart && X<WeakEnd)
                    {
                        bool pressing=k.right!=k.left;
                        Stress=Clamp01(Stress+dt*(pressing?.48f/Tuning.Window:-1.82f));
                        if(Stress>=1)
                        {
                            seen=false;Clear();Say(Cue("[The grille gives way!]",1.3f));
                            CueSound=Sound.Metal;Enter(Beat.GrilleFall);break;
                        }
                    }
                    else Stress=0;
                    Move(dt,k,Vent,Hatch);
                    if(X>9.25f && !warned){warned=true;Say(Cue("[Loose metal grille]"));Say(A("Stay quiet... Keep moving."));}
                    if(X>=Hatch){Enter(Beat.Drop);CueSound=Sound.Vent;Say(Cue("[Ventilation cover opening]"));}break;
                case Beat.GrilleFall:
                    Infected[1].Track(dt,Clamp(X-.52f,9.63f,10.43f),1.95f);
                    Infected[0].Track(dt,Infected[1].X-1.05f,2.18f);
                    if(!seen && Age>.65f){seen=true;CueSound=Sound.Growl;}
                    if(Age>2.35f)Enter(Beat.Retry);
                    break;
                case Beat.Drop:
                    if(Age>2.5f)Dialogue(Beat.Rescue,Meeting);break;
                case Beat.Rescue:
                    if(!talking){Enter(Beat.Rejoin);Side=1;CueSound=Sound.Vent;}break;
                case Beat.Rejoin:
                    LeaveCabin(dt);break;
                case Beat.Escort:case Beat.Controls:case Beat.Passage:Corridor(dt,k);break;
                case Beat.Settle:
                    Low=MoveTowards(Low,1,dt*6);
                    Sana.Low=MoveTowards(Sana.Low,1,dt*5);
                    if(Age>=.26f){HoldCover();Dialogue(Beat.Briefing,Plan);}
                    break;
                case Beat.Briefing:
                    if(!talking){HoldCover();Side=1;Save=21;Enter(Beat.Controls);}
                    break;
                case Beat.CountIn:
                    // Settle into reach of the fixed lever while counting down.
                    float before=X;
                    X=MoveTowards(X,SwitchB,dt*1.18f);
                    Speed=dt>0?Abs(X-before)/dt:0;
                    Stride=Repeat(Stride+Abs(X-before)/1.48f,1);
                    Low=MoveTowards(Low,1,dt*5);
                    if(!talking){Enter(Beat.Sync);Signal=Window;}break;
                case Beat.Sync:
                    if(k.action && Abs(X-SwitchB)<.66f){RightOn=true;Pulse=.29f;CueSound=Sound.Metal;}
                    if(k.activate && Sana.Ready){LeftOn=true;Pulse=.29f;CueSound=Sound.Metal;}
                    if(LeftOn && RightOn)
                    {
                        Dialogue(Beat.Lift,Opened);CueSound=Sound.Alarm;
                    }
                    else if((Signal-=dt)<=0)
                    {
                        LeftOn=RightOn=false;Enter(Beat.Controls);Say(Cue("[Out of sync. Signal again.]"));
                    }
                    break;
                case Beat.Lift:
                    Open=Age>=2.05f;
                    if(!talking){Enter(Beat.Passage);Sana.Follow();}break;
                case Beat.Crash:
                    Low=MoveTowards(Low,0,dt*5);
                    Sana.Low=MoveTowards(Sana.Low,0,dt*5);
                    Sana.Speed=MoveTowards(Sana.Speed,0,dt*10);
                    if(ChairAge<0)ChairAge=0;
                    if(!chairNoise && ChairAge>=.45f){chairNoise=true;CueSound=Sound.Impact;}
                    for(int i=2;i<=4;i++)
                    {
                        var p=Infected[i];if(p.State!=OfficeEncounter.Guard.Investigate)p.Alarm(Chair);
                        p.Track(dt,Min(31.2f+1.23f*(i-2),i==4?34.1f:Infected[i+1].X-1.04f),1.72f);
                    }
                    if(!talking){warned=false;Enter(Beat.Chase);Say(A("Forget it. We need to move!",1.86f));}break;
                case Beat.Chase:case Beat.Grab:case Beat.FinalRun:Pursuit(dt,k);break;
                case Beat.Free:
                    StairPursuit(dt);
                    if(Age>=.84f){Enter(Beat.FinalRun);Side=1;CueSound=Sound.Growl;}break;
                case Beat.Goodbye:
                    // Leave the bottom tread clear for Sana. The shallow step back finishes
                    // during the first line and preserves the manual walk to reception.
                    Low=MoveTowards(Low,0,dt*5);
                    Sana.Low=MoveTowards(Sana.Low,0,dt*5);
                    float lastX=X;
                    X=Crossing+.69f*SmoothStep(0,1,Age/.82f);
                    Speed=dt>0?Abs(X-lastX)/dt:0;
                    Stride=Repeat(Stride-(X-lastX)/1.48f,1);
                    if(!talking){Enter(Beat.Stairs);Sana.Depart();}break;
                case Beat.Stairs:
                    Sana.Side=Age<.72f || Age>1.84f && Age<3.12f?1:-1;
                    float start=Sana.X;
                    Sana.X=Age<.72f?MoveTowards(start,FirstTread,dt*1.15f):FirstTread-StairStep*TreadWidth;
                    Sana.Stride=Repeat(Sana.Stride+Abs(Sana.X-start)/1.27f,1);
                    Sana.Speed=Abs(Sana.X-start)/dt;
                    if(Age>6.5f){Side=1;Enter(Beat.Exit);Say(A("Just a little further."));}break;
                case Beat.Exit:
                    Move(dt,k,Crossing-.6f,Reception);
                    if(X>=Reception)Enter(Beat.Complete);break;
                case Beat.Capture:if(Age>=2.3f)Enter(Beat.Retry);break;
            }
        }
    }
}
