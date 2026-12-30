using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
namespace ClockOut
{
 public sealed partial class OfficeEncounter
 {
    public DetourFloor Floor {get;private set;}
    public bool Returned {get;private set;}
    public void BeginFloor(int checkpoint)
    {
        head=tail=0;spoken=0;lineAge=0;Age=0;Phase=LiftPhase.Landing;
        Crouch=0;LowMode=false;Running=false;Look=1;
        Floor=new DetourFloor(this,checkpoint);
    }
    public sealed class DetourFloor
    {
        readonly OfficeEncounter g;
        public const float Storage=18,Barrier=34,Console=55;
        public int Save,Feed=-1;
        public bool Pause,Terminal,Boarded,Restored,OpenA,OpenB,Seen;
        public float A,B,Speaker,Progress,Noise,Time,Seal,ChaseTime,Alert;
        public float Hearing=.39f;
        public float Agitation {get;private set;}
        public float Impact {get;private set;}
        float storageMemory,storageSound,knockDelay;
        public bool Pounding=>knockDelay>0 && Trapped;
        void RespondBehindShutter(float dt)
        {
            Impact=0;
            knockDelay=Max(0,knockDelay-dt);
            if(!Trapped){Agitation=storageMemory=knockDelay=0;return;}
            // The storage bay runs from 11 to 18 behind the corridor, on its own rail.
            float distance=Abs(g.Player-Clamp(g.Player,Storage-7,Storage));
            if(Noise*Tuning.Hearing*Clamp01(1-distance/4.5f)>.075f)
            {
                storageSound=Clamp(g.Player,Storage-7,Storage);
                storageMemory=2.1f*Tuning.Search;
            }
            else storageMemory=Max(0,storageMemory-dt);
            Agitation=MoveTowards(Agitation,storageMemory>0?1:0,dt*(storageMemory>0?3.8f:1.2f));
        }
        public const float GlassStart=45,GlassEnd=54;
        public bool OnGlass=>g.Player>=GlassStart && g.Player<GlassEnd;
        public float CabinDepth=>SmoothStep(0,1,Seal/.56f);
        public float Closed=>SmoothStep(0,1,(Seal-.48f)/1.4f);
        float glassStride;
        // Both encoders report signed ticks from the landing. Common drive moves both,
        // differential trim moves them oppositely. Reject a whole step at the limit:
        // clipping one side alone would change parity and could make zero unreachable.
        public const int RailLimit=6;
        public int LeftLevel {get;private set;}
        public int RightLevel {get;private set;}
        public bool Levelled=>LeftLevel==0 && RightLevel==0;
        public float Interlock {get;private set;}
        public string Guidance=>Levelled?"Aligned at floor 02. Restart the lift.":
            Tuning.Guided?LeftLevel!=RightLevel?(LeftLevel>RightLevel?"Use TRIM - until the two readings match.":"Use TRIM + until the two readings match."):
                LeftLevel>0?"Use DRIVE - to bring both marks to zero.":"Use DRIVE + to bring both marks to zero.":
            Tuning.Minimal?"Zero both landing sensors. Drive is common. Trim is differential.":
            "Move both with DRIVE. TRIM + raises left and lowers right. Aim for zero.";
        void Calibrate(int id)
        {
            if(Progress>0)return;
            if(id==8)
            {
                if(Levelled){Progress=.01f;Cue=5;}
                else Interlock=1.3f;
                return;
            }
            if(id<10 || id>13)return;
            int step=(id&1)==0?-1:1;
            int left=LeftLevel+step,right=RightLevel+(id<12?step:-step);
            if(Max(Abs(left),Abs(right))>RailLimit){Interlock=1.3f;return;}
            LeftLevel=left;RightLevel=right;Interlock=0;Cue=7;
        }


        public bool Modal=>Feed>=0 || Terminal || Boarded;
        public bool Trapped=>A==0 && Count==4;
        public int Count {get{int n=0;for(int i=0;i<4;i++)if(g.Patrols[i].X<Storage)n++;return n;}}
        public bool Cover=>g.Crouch>.65f && Under(g.Player);
        public static readonly float[] Seats={4,12,21,28,32,38,44,49,53};
        static bool Under(float x){foreach(float s in Seats)if(Abs(x-s)<1.23f)return true;return false;}
        public float CameraX=>Feed switch{0=>27,1=>17,2=>1,3=>54,_=>Clamp(g.Player+(Restored?-1:1),0,54)};
        public string Goal=>Boarded?"SYSTEM ONLINE   /   PRESS B":Restored?"RETURN TO THE ELEVATOR   ←":Terminal?"LEVEL THE LIFT":g.Player>=42?"REACH THE TERMINAL QUIETLY":Save>=9?"REACH THE MAINTENANCE ROOM   →":Feed>=0?Tuning.Guided?CameraHelp:Tuning.Minimal?"SECURE STORAGE AND CLEAR THE ROUTE":Trapped?"OPEN SHUTTER B":"TRAP THE INFECTED IN STORAGE":Seen?"ACCESS SECURITY   /   DESK AT 08":"FIND THE MAINTENANCE ROOM   →";
        string CameraHelp=>Trapped?"OPEN B FOR MAINTENANCE":Feed!=1?"SELECT CAM 02   /   STORAGE":
            !OpenA?"OPEN SHUTTER A":Count==4?"CLOSE A WHEN CLEAR":Speaker>0?"WAIT FOR ALL FOUR":"USE THE SPEAKER";
        public string Action=>Restored && g.Player<1?"ENTER":Abs(g.Player-8)<1.3f?"CCTV":Abs(g.Player-Console)<1?"PANEL":"USE";
        public int Cue;
        void Say(int i,int count=1)=>g.Say(i,count);
        public DetourFloor(OfficeEncounter game,int cp)
        {
            g=game;Save=cp;Seen=cp>=9;
            LeftLevel=Tuning.LandingDrive+Tuning.LandingTrim;
            RightLevel=Tuning.LandingDrive-Tuning.LandingTrim;
            g.Player=cp==10?Console:cp==9?8:0;
            OpenB=cp>=9;B=OpenB?1:0;
            for(int i=0;i<5;i++)g.Patrols[i].PlaceFloor(i==4?58:OpenB?13+i:21+3*i);
            if(cp==8)Say(24,2);
            if(cp==9)Say(34,2);
            if(cp==10){Terminal=true;Say(41,2);}
        }
        public void Command(int id)
        {
            if(Boarded){if(id==9 && Seal==0){Seal=.01f;Say(49);Cue=5;}return;}
            if(id==4 && Progress==0)
            {
                if(Feed>=0 && Save>=9){g.ClearLines();Say(36);Say(34,2);}
                Feed=-1;Terminal=false;return;
            }
            if(Terminal){Calibrate(id);return;}
            if(Feed<0)return;
            if(id>=0 && id<4)Feed=id;
            if(id==5 && Feed==1 && Save<9)
            {
                OpenA=!OpenA;Cue=1;if(OpenA)Say(30);
            }
            if(id==6 && Feed==1 && A==1 && OpenA && Speaker<=0 && Save<9)
            {Speaker=Tuning.Speaker;Cue=2;Say(31);}
            if(id==7 && Save<9){OpenB=!OpenB;Cue=1;}
        }
        float heardAt,listen;
        public void Tick(float dt,int dir,bool run,bool use,bool low)
        {
            Time+=dt;
            Interlock=Max(0,Interlock-dt);
            if(Modal){dir=0;run=use=false;}
            g.Crouch=MoveTowards(g.Crouch,low || Terminal?1:0,4*dt);
            g.Running=run && dir!=0 && g.Crouch<.1f;
            float speed=g.Running?3.6f:Lerp(1.58f,1.06f,g.Crouch);
            float old=g.Player;
            if(dir!=0)g.Look=dir;
            g.Player=Clamp(old+dir*dt*speed,-.6f,Save<9 || B<1?Barrier-.7f:56);
            g.Walking=g.Player!=old;
            if(!Seen && g.Player>5){Seen=true;Say(26,2);}
            if(use && !Restored && Abs(g.Player-8)<1.3f){Feed=0;if(Save<9)Say(28,2);}
            if(use && Save>=9 && !Restored && Abs(g.Player-Console)<1)
            {if(Save<10)g.ClearLines();Save=10;Terminal=true;Say(41,2);}
            if(use && Restored && g.Player<1){Boarded=true;g.ClearLines();}
            if(Seal>0)
            {
                // Step into the car before the doors meet. Do not leave the contact
                // shadow or the shoes on the landing during the exterior hold.
                if(Abs(g.Player)>.01f)g.Look=g.Player>0?-1:1;
                g.Player=MoveTowards(g.Player,0,dt*2);
                g.Walking=CabinDepth<1;
                g.Patrols[4].FloorMove(2.1f,3.42f*dt,Guard.Chase);
                Seal+=dt;
                if(Seal>3.65f){g.Floor=null;g.Returned=true;g.Player=-.6f;g.NextLift(LiftPhase.Descend);g.ClearLines();Say(50);}
                return;
            }
            Speaker=Max(0,Speaker-dt);
            // Interlock the moving blades. Let anyone in the threshold finish crossing.
            bool clearA=true,clearB=true;
            for(int i=0;i<4;i++){float x=g.Patrols[i].X;clearA&=Abs(x-Storage)>.46f;clearB&=Abs(x-Barrier)>.46f;}
            if(OpenA || clearA)A=MoveTowards(A,OpenA?1:0,dt);
            if(OpenB || clearB)B=MoveTowards(B,OpenB?1:0,dt);
            if(Trapped && !OpenA)
            {
                Speaker=0;Say(32,2);
                if(B==1 && OpenB && Save<9){Save=9;}
            }
            bool glass=OnGlass;
            if(g.Player>=42 && Save<10 && (g.spoken&(1L<<38))==0){g.ClearLines();Say(38,2);}
            Noise=!g.Walking?0:(glass?1:.26f)*(g.Running?1:Lerp(.59f,.07f,g.Crouch));
            RespondBehindShutter(dt);
            var guard=g.Patrols[4];
            // Travel, not elapsed time, drives the sound. Reversing and backing
            // across the same shards is audible, but standing still never is.
            if(!glass)glassStride=0;
            else if(Noise>.35f)
            {
                if(!Restored)Say(40);
                glassStride-=Abs(g.Player-old);
                if(glassStride<=0){glassStride=.89f;if(Cue==0)Cue=3;}
            }
            if(!Restored && Noise*Clamp01(1-Abs(guard.X-g.Player)/32)*Tuning.Hearing>Hearing)
            {listen=4*Tuning.Search;heardAt=g.Player;}
            listen=Max(0,listen-dt);
            if(Terminal && Progress>0 && (Progress+=dt/Tuning.Interaction)>=3.5f)
            {Terminal=false;Restored=true;Cue=4;g.ClearLines();g.LowMode=false;Say(43,3);}
            if(Restored)
            {
                ChaseTime+=dt;
                if(g.Player<39)Say(46);
                if(g.Player<23)Say(47);
                if(g.Player<10)Say(48);
            }
            for(int i=0;i<5;i++)
            {
                var p=g.Patrols[i];bool sentinel=i==4;
                bool stored=!sentinel && p.X<Storage;
                p.Pound=p.Windup=0;
                if(stored && Agitation>0)
                {
                    float phase=Time*(5.7f+i*.39f)+i*1.83f;
                    // Stay in separate parts of the bay. Let the planted foot follow
                    // the direction of travel, even when the sound passes behind them.
                    float lane=12+i*1.52f;
                    float bay=lane+Clamp(storageSound-lane,-.35f,.35f);
                    p.FloorMove(bay,dt*2.42f,Guard.Investigate);
                    p.Windup=Agitation*Pow(Max(0,Cos(phase)),2);
                    p.Pound=Agitation*Pow(Max(0,Sin(phase)),3);
                    Impact=Max(Impact,p.Pound);
                    if(p.Pound>.78f && knockDelay<=0 && Cue==0)
                    {Cue=6;knockDelay=.73f;}
                    continue;
                }
                float delta=g.Player-p.X;
                bool sameSide=!stored && (B==1 || (p.X<Barrier)==(g.Player<Barrier));
                bool sees=sameSide && !Cover && Abs(delta)<(g.Crouch>.65f?1.25f:4f)*Tuning.Sight && (delta*p.Facing>=0 || Abs(delta)<.6f);
                bool pursuit=sentinel && Restored || sees;
                // On Hard an open shutter stops containing them when the PA falls silent.
                bool stay=stored && (!Tuning.Minimal || !OpenA || A<1);
                bool searching=sentinel && listen>0 && Abs(p.X-heardAt)<.5f;
                float target=sentinel?listen>0?Patrol.Sweep(heardAt,4*Tuning.Search-listen,.42f):58+.55f*Sin(Time*.6f):Speaker>0 || stay?
                    12.8f+i*1.19f+.29f*Sin(Time*2+i):21+i*3.1f+1.6f*Sin(Time*(.48f+.048f*(i%4))+i)+(OpenB && i==3?6:0);
                if(pursuit)target=g.Player;
                if(!sentinel && A<1)target=stored?Min(target,17.4f):Max(target,18.6f);
                if(B<1)target=p.X<Barrier?Min(target,33.4f):Max(target,34.6f);
                float rate=pursuit?(Restored?(ChaseTime<1.1f*Tuning.Reaction?.42f:Tuning.Sentinel):2.35f*Tuning.Chase):sentinel?(listen>0?1.65f:.5f):Speaker>0?2.15f:.84f*Tuning.Patrol;
                p.FloorMove(target,dt*rate,pursuit?Guard.Chase:searching?Guard.Search:sentinel && listen>0 || !sentinel && Speaker>0?Guard.Investigate:Guard.Patrol);
                if(sameSide && !Cover && !Under(g.Player) && !Under(p.X) && Abs(p.X-g.Player)<.52f)
                {g.Captor=p;g.Outcome=Result.Caught;Feed=-1;Terminal=Boarded=false;return;}
            }
            Alert=listen;
        }
    }
    public sealed partial class Patrol
    {
        public float Pound {get;internal set;}
        internal float Windup {get;set;}
        internal void PlaceFloor(float x){X=x;State=Guard.Patrol;Facing=1;Stumble=Pound=Windup=exposure=0;}
        internal void FloorMove(float target,float step,Guard state)
        {
            // The reset guard tracks a slow moving target. Its frame delta can be
            // smaller than a centimetre even for a whole backwards half-cycle.
            float next=MoveTowards(X,target,step);
            if(Abs(next-X)>.00001f)Facing=next>X?1:-1;
            X=next;State=state;
        }
    }
 }
}
