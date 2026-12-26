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
            Controls, CountIn, Sync, Lift, Passage, Crash, Chase, Grab, Free, FinalRun, Goodbye, Stairs, Exit, Complete, Capture, Retry }
        public enum Sound { None, Metal, Vent, Alarm, Impact, Growl, Foot }
        public const float Vent=5.85f,Grille=11.45f,Hatch=15.8f,SwitchA=26,SwitchB=31.25f,Gate=33.15f,
            Chair=36.65f,Snare=45.7f,Extension=23.6f,Crossing=55.4f+Extension,Reception=60.55f+Extension;
        public static int Pushes=>Tuning.Sana;
        public const float FollowDistance=1.1f;
        public const float Threshold=16.12f, BriefCover=23.46f, FireDoor=Crossing-2.85f;
        public float DoorSlide=>State==Beat.Rejoin?SmoothStep(0,1,Age/.65f):State>=Beat.Escort?1:0;
        public float HeroDepth=>State<Beat.Rejoin?1:State==Beat.Rejoin?1-SmoothStep(0,1,(Age-.74f)/.53f):0;
        public float SanaDepth=>State<Beat.Rejoin?1:State==Beat.Rejoin?1-SmoothStep(0,1,(Age-2.25f)/.55f):0;
        public float Seal {get;private set;}
        public int Attacker {get;private set;}=-1;
        public bool PackNear=>State==Beat.FinalRun && Seal==0 && Sana.X-Infected[5].X<6;
        public bool BothLow=>Protected && Sana.Low>.55f && Covered(Sana.X);
        public static float Window=>3*Tuning.Window;
        public static readonly (float x,float half,int type)[] Cover={
            (-.45f,1.15f,3),(2.33f,1.1f,4),(7.85f,.66f,3),(19.34f,1.18f,4),
            (22.21f,1.57f,3),(25.97f,1.55f,4),(29.43f,1.4f,3),(31.45f,.83f,0),
            (34.99f,1.22f,3),(39.67f,1.56f,4),(42.7f,1.03f,3),(48.85f,1.32f,3),(50.97f,.69f,0),(55f,1.4f,4),(60.6f,1.52f,3),(65.24f,.7f,0),(70.7f,1.47f,4),(74.17f,1.21f,3)};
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
        public bool Moving=>State is Beat.Cabinet or Beat.Crawl or Beat.Escort or Beat.Controls or Beat.Passage or Beat.Chase or Beat.FinalRun or Beat.Exit;
        public bool Companion=>State is Beat.Escort or Beat.Controls or Beat.Passage;
        public bool Pair=>State==Beat.Controls && Sana.Ready && Abs(X-SwitchB)<.66f;
        public bool CanWait=>State==Beat.Controls && Abs(Sana.X-SwitchA)<.65f && X>SwitchA+.72f;
        public bool AtCabinet=>State==Beat.Cabinet && Abs(X-(Case-1.34f))<.48f;
        public bool AtVent=>Case>=Vent-.001f;
        public bool Close=>Abs(X-Sana.X)<=1.38f && Age>=.36f;
        public float Stress{get;private set;}
        public bool Brace{get;private set;}
        public static float Detour(float x)=>-.245f*Clamp01(1-Abs(x-40.92f)/1.15f);
        public bool Protected=>Low>.55f && Covered(X);
        public bool Danger=>Alert>0;
        public string Objective=>State switch
        {
            Beat.GlassRoom when Sentence<6=>"RESCUE SANA",
            <=Beat.Climb=>"REACH THE VENTILATION SHAFT",
            Beat.Crawl or Beat.Drop=>"CRAWL TO THE CONFERENCE ROOM",
            Beat.Rescue or Beat.Rejoin or Beat.Escort=>"ESCAPE WITH SANA",
            <=Beat.Lift=>"ACTIVATE BOTH SHUTTER CONTROLS",
            Beat.Passage=>"PASS THROUGH TOGETHER",
            Beat.Grab=>"HELP SANA BREAK FREE",
            Beat.Goodbye or Beat.Stairs=>"THE JUNCTION",
            Beat.Exit or Beat.Complete=>"REACH THE RECEPTION AREA",
            _=>"ESCAPE FROM THE INFECTED"
        };
        public RescueRun(int checkpoint)
        {
            Save=checkpoint;
            // Canonical restart poses, including patrols, are shared by checkpoint
            // entry and reload. No timers, held inputs or dialogue queues survive.
            Infected=new[]{new Patrol(9.3f,6.9f,11.2f),new Patrol(11.36f,8.5f,12.1f),
                new Patrol(25.4f,20.94f,25.4f),new Patrol(32.6f,28.65f,32.6f),
                new Patrol(35.15f,34,35),new Patrol(Snare-.57f,45,47)};
            Sana=new RescueCompanion(17.42f,checkpoint>=20);
            if(checkpoint==19){Dialogue(Beat.GlassRoom,Glass);return;}
            Case=Vent;
            Restore(checkpoint);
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
            if(dir!=0)Side=dir;
            bool crawl=State==Beat.Crawl;
            float limit=crawl?1.35f:Low>.45f?1.64f:key.run || State is Beat.Chase or Beat.FinalRun?4.1f:2.35f;
            if(crawl && X>9.55f && X<11.25f)limit=.54f;
            Speed=MoveTowards(Speed,dir*limit,dt*(dir==0?24:16));
            float before=X;
            X=Clamp(X+dt*Speed,left,right);
            float dx=Abs(X-before);
            if(dx<.00001f)Speed=0;
            Sprinting=Abs(Speed)>2.75f;
            Stride=Repeat(Stride+dx/(Sprinting?2.95f:crawl?.92f:1.48f),1);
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
            else if(State==Beat.Passage && X>37.44f && Sana.X>36.33f)Restore(22);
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
                if(i>=2 && !live || i==1 && State==Beat.Crawl && X>9.25f)continue;
                int victim=p.Hunt(this,dt,i<2?-.5f:20.45f,i<2?12:Open?35:Gate-.48f,live,i>=2);
                if(live && p.State==OfficeEncounter.Guard.Chase)Alert=.68f;
                if(victim!=0){Capture(victim==2,i);return;}
            }
        }
        void Push(float dt,RescueInput k)
        {
            delay=Max(0,delay-dt);
            if(AtCabinet && AtVent && (k.climb || k.action))
            {Side=1;Crouched=false;Enter(Beat.Climb);return;}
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
                Move(dt,k,Seal>0?FireDoor+1.3f:36,State==Beat.Chase?Snare+FollowDistance:Crossing);
                Sana.Tick(dt,this,false);
                if(State==Beat.Chase && Sana.X>=Snare-.2f)
                {
                    Enter(Beat.Grab);Sana.Grab();Side=-1;Clear();Say(S("Ayaan! Help me!"));
                    delay=0;CueSound=Sound.Growl;return;
                }
                if(State==Beat.FinalRun && Sana.X>FireDoor+.32f && Seal==0)
                {
                    Seal=.001f;CueSound=Sound.Metal;
                }
                if(State==Beat.FinalRun && X>=Crossing && Sana.X>Crossing-1.5f && Seal>=1)
                {
                    Side=-1;Sana.Speed=0;Sana.Side=1;Dialogue(Beat.Goodbye,Farewell);
                    Say(Cue("[Infected pounding on the stairwell shutter]"));return;
                }
            }
            else
            {
                delay-=dt;
                // Momentum carries Ayaan past her. He must turn back before he can reach.
                if(Age<.36f){X+=dt*4.1f*(1-Age/.36f);Stride+=dt*1.27f;}
                else if(!Close)Move(dt,k,Sana.X+.98f,Snare+2);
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
                if(Seal>0)target=FireDoor-1.06f;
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
            Clock+=dt;Age+=dt;Pulse=Max(0,Pulse-dt);Alert=Max(0,Alert-dt);
            if(ChairAge>=0)ChairAge+=dt;
            if(Seal>0 && Seal<1)Seal=MoveTowards(Seal,1,dt*2.8f);
            if(Seal>0 && State is Beat.Goodbye or Beat.Stairs or Beat.Exit)StairPursuit(dt);
            bool talking=Speaking(dt);
            if(State<=Beat.Passage)Threat(dt);
            switch(State)
            {
                case Beat.GlassRoom:if(!talking)Enter(Beat.Cabinet);break;
                case Beat.Cabinet:Push(dt,k);break;
                case Beat.Climb:
                    Low=MoveTowards(Low,0,dt*5);
                    X=Vent-1.34f+1.34f*SmoothStep(0,1,(Age-.24f)/2.7f);
                    if(!whisper && Age>1.81f){whisper=true;Say(Cue("[Ventilation cover opening]"));CueSound=Sound.Vent;}
                    if(Age>=3.45f){X=Vent;Enter(Beat.Crawl);}break;
                case Beat.Crawl:
                    if(X>9.55f && X<11.25f)
                    {
                        bool pressing=k.right || k.left;
                        Stress=Clamp01(Stress+dt*(pressing?.48f/Tuning.Window:-1.82f));
                        if(Stress>=1 && !Brace){Brace=true;CueSound=Sound.Metal;}
                        if(Stress<.14f || k.left)Brace=false;
                        if(Brace)k.right=false;
                    }
                    else Stress=0;
                    Move(dt,k,Vent,Hatch);
                    if(X>9.25f && !warned){warned=true;Say(Cue("[Loose metal grille]"));Say(A("Stay quiet... Keep moving."));}
                    if(X>9.25f)Infected[1].Track(dt,Grille,1.3f);
                    if(X>=Hatch){Enter(Beat.Drop);CueSound=Sound.Vent;Say(Cue("[Ventilation cover opening]"));}break;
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
                    if(!chairNoise){chairNoise=true;ChairAge=0;CueSound=Sound.Impact;}
                    for(int i=2;i<=4;i++)
                    {
                        var p=Infected[i];if(p.State!=OfficeEncounter.Guard.Investigate)p.Alarm(Chair);
                        p.Track(dt,30.1f+.94f*(i-2),.6f);
                    }
                    if(!talking){warned=false;Enter(Beat.Chase);}break;
                case Beat.Chase:case Beat.Grab:case Beat.FinalRun:Pursuit(dt,k);break;
                case Beat.Free:
                    StairPursuit(dt);
                    if(Age>=.84f){Enter(Beat.FinalRun);Side=1;CueSound=Sound.Growl;}break;
                case Beat.Goodbye:
                    if(!talking){Enter(Beat.Stairs);Sana.Depart();}break;
                case Beat.Stairs:
                    Sana.Side=Age<.72f || Age>1.84f && Age<3.12f?1:-1;
                    float dx=Age<.72f?dt*1.12f:Age<1.84f || Age>3.12f?-dt*1.16f:0;
                    Sana.X+=dx;Sana.Stride+=Abs(dx)/1.27f;Sana.Speed=Abs(dx)/dt;
                    if(Age>6.5f){Side=1;Enter(Beat.Exit);Say(A("Just a little further."));}break;
                case Beat.Exit:
                    Move(dt,k,Crossing-.6f,Reception);
                    if(X>=Reception)Enter(Beat.Complete);break;
                case Beat.Capture:if(Age>=2.3f)Enter(Beat.Retry);break;
            }
        }
    }
}
