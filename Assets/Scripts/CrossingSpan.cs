using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed partial class CrossingRun
    {
        public const float Rail=32, Landing=42, Glass=44.55f, Start=47.16f, Barrier=54, Panel=63, Door=74;
        public enum Floor { Mat, Steel, Water }
        public Floor Surface=>X is >4 and <8.5f or >13 and <18.6f or >23 and <28 or >=Rail and <Landing
            ? Floor.Steel:X is >=18.6f and <21.4f?Floor.Water:Floor.Mat;
        public static bool BehindPost(float x)=>Abs(x-12)<.5f;
        // The cabinet blocks the main walkway. Its two clear ends are also the only
        // places the maintenance Walker can come around to the near side.
        public const float CoverLeft=18.4f, CoverRight=23.5f, BayCentre=(CoverLeft+CoverRight)*.5f;
        public bool InCoverLane {get;private set;}
        public float CoverBlend {get;private set;}
        public bool CanTakeCover=>State==Beat.Rain && !InCoverLane &&
            (Side>0 && Abs(X-CoverLeft)<.55f || Side<0 && Abs(X-CoverRight)<.55f);
        float opening=CoverLeft;
        void CrossCabinet(CrossInput c,float dt)
        {
            if(CanTakeCover && c.act)
            {
                InCoverLane=true; Low=true;
                Say("Stay low. The rain will cover the splashes.",2.5f);
            }
            CoverBlend=MoveTowards(CoverBlend,InCoverLane?1:0,dt*3.4f);
            if(!InCoverLane)
            {
                if(X<BayCentre)Move(c,dt,.52f,CoverLeft);
                else Move(c,dt,CoverRight,Rail);
                return;
            }

            // Settle into cover before the first step. Either end also allows retreat.
            if(CoverBlend<1)return;
            Move(c,dt,.52f,Rail);
            if(X<CoverLeft && c.move<0 || X>CoverRight && c.move>0)InCoverLane=false;
        }
        public float RainClock,Wind,Stumble,ActionAge=5,Pack,DoorSlide,BoltSlide,SealedTime;
        public bool Heavy=>RainClock>=3.6f;
        public float RainLeft=>3.6f+Difficulty.Downpour-RainClock;
        public bool Easing=>Heavy && RainLeft<1;
        public const float RailY=1.57f, ServiceExit=77.8f, BarHeight=1.15f;
        public const float WalkOut=3.75f, AtBar=5.62f, PushAt=6.04f, Through=6.57f, TurnIn=7.01f, EnterAt=7.28f, Crossed=8.14f;
        public float EntryDepth=>State==Beat.Complete?1:State==Beat.Safe?Clamp01((Age-EnterAt)/(Crossed-EnterAt)):0;
        public float ExitOpen=>State==Beat.Complete?1:State==Beat.Safe?SmoothStep(0,1,(Age-PushAt)/.71f):0;
        public float BraceWeight {get;private set;}
        float approachX;
        public bool Brace,Jumped,Ducked,Noisy,Slipped;
        public int Impacts,Obstacle,Gust;
        public float ObstacleX=>Obstacle==0?Barrier:Obstacle==1?Panel:Door;
        public bool InReach=>Obstacle<2 && X>=ObstacleX-3.6f && Stumble<=0;
        public bool Ready=>X>=Door+.41f && State==Beat.Flight;
        public const float BreachFront=Glass+.86f;
        public float Emerging=>Impacts==3?Clamp01((runTime-.28f)/.69f):0;
        public float GustIn=>(Gust%3==1?3.72f:Gust%3==2?3.12f:3.3f)-Wind;
        public bool GustSoon=>GustIn<=Difficulty.GustWarning+.05f && GustIn>=-.37f;
        public float GripLeft=>Difficulty.GripWindow-Age;
        public bool OnRail=>State is Beat.Traverse or Beat.Slip or Beat.Recover or Beat.Mount or Beat.Land or Beat.Fall;
        public bool OnRun=>Save==Campaign.Breach;
        float echo,guardHold,secondTap,packStep,runTime,commit;
        int taps;
        void FootNoise(Floor f)
        {
            bool loud=Running || !Heavy && (f==Floor.Water || f==Floor.Steel && !Low);
            if(!loud || f==Floor.Mat && !Running || BehindPost(X) || X>=Rail-.4f)return;
            float range=(Running?14:f==Floor.Water?11:8)*Difficulty.Hearing;
            if(Abs(X-Keeper.x)>range)return;
            Noisy=true;
            var w=Keeper;
            w.last=X;
            if(w.Alert<.7f && echo<=0)
            {
                echo=1.22f;w.Alert=.38f;
                if(w.depth==1)w.face=X<w.x?-1:1;
                Say("It heard that. Stop moving.",1.22f);
                return;
            }
            // Leave enough reaction time to release a held direction on a phone.
            if(InCoverLane && w.Alert<.7f && echo>.55f)return;
            if(w.Alert<.7f)
            {
                if(w.depth==1)opening=InCoverLane?(Side>0?CoverRight:CoverLeft):(X<BayCentre?CoverLeft:CoverRight);
                Fx(Cue.Snarl,w.x);
                Say("It's coming around! Get back!",1.8f);
            }
            w.interest=5.4f*Difficulty.Search;
            w.Alert=1;
        }
        void Weather(float dt)
        {
            RainClock+=dt;
            if(RainLeft<=0)RainClock=0;
            if(LocalRetry || taps>=2)return;
            if(taps==0 && Age>.8f)
            {
                taps++;Keeper.face=-1;secondTap=Age+3.25f;
                Fx(Cue.Tap,5);Say("That loose grate… even he heard it.");
            }
            else if(taps==1 && Age>secondTap)
            {
                taps++;Fx(Cue.Tap,5);Say("Heavy rain masks footsteps.",3);
            }
            if(taps==1 && Age>2.6f && Keeper.Alert==0)Keeper.face=1;
            if(taps==2 && Age>6 && Keeper.depth==1 && Keeper.Alert==0)Keeper.face=-1;
        }
        void Maintenance(float dt)
        {
            var w=Keeper;
            echo=Max(0,echo-dt);
            bool occluded=BehindPost(X) || Between(X,w.x,12);
            float d=Abs(w.x-X);
            if(w.depth==0 && !occluded)
            {
                if(d<.45f){Caught(w);return;}
                if(d<4.5f*Difficulty.Sight && (d<.7f || (X-w.x)*w.face>0))
                {
                    w.Alert=1;w.last=X;w.interest=2.3f;
                }
            }
            if(w.interest>0)
            {
                w.interest=Max(0,w.interest-dt);
                if(w.depth==0)w.Walk(w.last,3.1f*Difficulty.Chase,dt);
                else if(w.x!=opening)w.Walk(opening,2.4f*Difficulty.Chase,dt);
                else
                {
                    w.face=X<w.x?-1:1;
                    w.StepThrough(0,dt*1.4f);
                }
                return;
            }
            // A single splash only draws attention. Give a stationary player time to recover.
            w.Alert=echo>0?.38f:0;
            if(w.depth==1)w.Walk(BayCentre,.85f,dt);
            else if(w.x!=opening)w.Walk(opening,1.15f,dt);
            else w.StepThrough(1,dt);
        }
        void Span(float dt,CrossInput c)
        {
            Weather(dt);ActionAge+=dt;
            BraceWeight=MoveTowards(BraceWeight,State==Beat.Traverse && c.brace?1:0,dt*5);
            if(DoorSlide>=1)SealedTime+=dt;
            switch(State)
            {
                case Beat.Rain:
                    CrossCabinet(c,dt);
                    Maintenance(dt);
                    if(State!=Beat.Rain)return;
                    if(X>=Rail-.4f && c.act)
                    {
                        LocalRetry=true;Side=1;Low=false;Go(Beat.Mount);Fx(Cue.Metal,X);
                    }
                    break;
                case Beat.Mount:
                    X=MoveTowards(X,Rail,dt*.7f);
                    if(Age>1){Go(Beat.Traverse);Say("Brace against the wind. Move when it passes.");}
                    break;
                case Beat.Traverse:
                    Brace=c.brace;Running=false;
                    if(!Brace)X=Clamp(X+c.move*.79f*dt,Rail,Landing);
                    if(X>=Landing){Brace=false;Go(Beat.Land);break;}
                    if(X<=Rail+.01f && c.move<0){Wind=0;Go(Beat.Rain);break;}
                    Wind+=dt;
                    if(GustSoon && guardHold==0){guardHold=1;Fx(Cue.Wind,X);}
                    if(GustIn<=0 && GustIn>-.36f && !Brace)
                    {
                        Slipped=true;Fx(Cue.Scuff,X);Go(Beat.Slip);return;
                    }
                    if(GustIn<=-.36f){Wind=guardHold=0;Gust++;}
                    break;
                case Beat.Slip:
                    if(c.act && Age>.08f){Fx(Cue.Metal,X);Go(Beat.Recover);}
                    else if(GripLeft<=0){Go(Beat.Fall);Fx(Cue.Scuff,X);}
                    break;
                case Beat.Recover:
                    if(Age>.94f){Wind=guardHold=0;Brace=false;Gust++;Go(Beat.Traverse);}
                    break;
                case Beat.Land:
                    X=MoveTowards(X,Start,1.78f*dt);
                    Stride=Repeat(Stride+dt*1.28f,1);
                    if(X>=Start)BreakIn();
                    break;
                case Beat.Fracture:
                    if(Impacts<2 && Age>.84f+Impacts*1.32f)
                    {
                        Impacts++;Fx(Cue.Crack,Glass);
                        Say(Impacts==1?"[Maintenance room glass cracking]":"Run right. Get to the fire door.",1.5f);
                    }
                    if(Age>3.35f){Side=1;Go(Beat.Flight);}
                    break;
                case Beat.Flight:
                    Flee(dt,c);break;
                case Beat.Pull:
                    DoorSlide=SmoothStep(0,1,Age/.85f);
                    Pursuit(dt);
                    if(State==Beat.Pull && DoorSlide>=1){Fx(Cue.Slam,Door);Go(Beat.Bolt);}
                    break;
                case Beat.Bolt:
                    if(c.act || c.bolt){Fx(Cue.Lock,Door);approachX=X;Go(Beat.Safe);}
                    break;
                case Beat.Safe:
                    BoltSlide=SmoothStep(0,1,Age/.47f);
                    if(Age>=1.25f && Age-dt<1.25f)Say("Please… just let them be okay.",2.3f);
                    if(Age>=PushAt && Age-dt<PushAt)Fx(Cue.Handle,ServiceExit);
                    if(Age>WalkOut)
                    {
                        Side=1;
                        float last=X;
                        // Stop in the centre of the aperture before moving away from the camera.
                        float t=Clamp01((Age-WalkOut)/(AtBar-WalkOut));
                        X=Lerp(approachX,ServiceExit-.72f,t+t*t*(1-t));
                        if(Age>Through)X=SmoothStep(ServiceExit-.72f,ServiceExit,(Age-Through)/(EnterAt-Through));
                        Speed=(X-last)/dt;
                        Stride=Repeat(Stride+(X-last)/1.48f,1);
                        steps-=X-last;
                        if(steps<=0 && X>last){Fx(Cue.QuietStep,X);steps=.74f;}
                        if(Age>=EnterAt+.43f && Age-dt<EnterAt+.43f)Fx(Cue.QuietStep,X);
                        if(EntryDepth==1 && ExitOpen==1 && X==ServiceExit)Go(Beat.Complete);
                    }
                    break;
            }
        }
        void BreakIn()
        {
            Save=Campaign.Breach;LocalRetry=false;Low=false;Side=-1;
            X=Start;Pack=BreachFront;Go(Beat.Fracture);Caption=null;
        }
        void Pursuit(float dt)
        {
            runTime+=dt;
            if(Impacts<3 && runTime>.28f)
            {
                Impacts=3;Fx(Cue.Shatter,Glass);
            }
            // Until the metal door closes, even a runner at its handle is reachable.
            // Initial lead includes the time it takes to squeeze through the broken partition.
            if(Impacts<3)return;
            float speed=3.93f;
            float first=Difficulty.BreachLead-(Start-BreachFront-.46f)/speed;
            float before=Pack;
            Pack=MoveTowards(Pack,X,dt*(Emerging<1 || runTime<first && X<Start+1?0:speed));
            packStep-=Abs(Pack-before);
            if(packStep<=0 && Pack>before){packStep=1.42f;Fx(Cue.PackStep,Pack);}
            if(X-Pack<=.46f)
            {
                var w=new Watch{x=Pack};Caught(w);
            }
        }
        void Flee(float dt,CrossInput c)
        {
            if(InReach && c.act && commit==0){commit=1.6f;Fx(Cue.Scuff,X);}
            if(commit<0 || Stumble>0)
            {
                float end=(Obstacle==1?Barrier:Panel)+.91f;
                X=MoveTowards(X,end,(Stumble>0?1.39f:4.1f)*dt);
                Running=Stumble<=0;
                Stumble=Max(0,Stumble-dt);
                if(X>=end-.001f)commit=0;
                Pursuit(dt);return;
            }
            else
            {
                Move(c,dt,Max(Start-.9f,Obstacle>=2?Panel+.04f:Obstacle==1?Barrier+.04f:Start-.9f),Door+.53f);
                if(Obstacle<2 && X>=ObstacleX-.97f)
                {
                    if(commit>0)
                    {
                        if(Obstacle==0)Jumped=true;else Ducked=true;
                        ActionAge=0;Fx(Cue.Metal,X);
                    }
                    else {Stumble=1.38f;Fx(Cue.Slam,X);Say("Lost my footing!",1);}
                    Obstacle++;commit=-1;
                }
                if(Ready && c.act){Side=-1;Go(Beat.Pull);Fx(Cue.Handle,Door);}
            }
            if(commit>0)commit=Max(0,commit-dt);
            Pursuit(dt);
        }
    }
}
