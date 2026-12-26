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
        public bool OnGlass=>g.Player>=45 && g.Player<54;

        public bool Modal=>Feed>=0 || Terminal || Boarded;
        public bool Trapped=>A==0 && Count==4;
        public int Count {get{int n=0;for(int i=0;i<4;i++)if(g.Patrols[i].X<Storage)n++;return n;}}
        public bool Cover=>g.Crouch>.65f && Under(g.Player);
        public static readonly float[] Seats={4,12,21,28,32,38,44,49,53};
        static bool Under(float x){foreach(float s in Seats)if(Abs(x-s)<1.23f)return true;return false;}
        public float CameraX=>Feed switch{0=>27,1=>17,2=>1,3=>54,_=>Clamp(g.Player+(Restored?-1:1),0,54)};
        public string Goal=>Boarded?"SYSTEM ONLINE   /   PRESS B":Restored?"RETURN TO THE ELEVATOR   ←":Terminal?"RESTART THE LIFT":g.Player>=42?"REACH THE TERMINAL QUIETLY":Save>=9?"REACH THE MAINTENANCE ROOM   →":Feed>=0?Tuning.Guided?CameraHelp:Tuning.Minimal?"SECURE STORAGE AND CLEAR THE ROUTE":Trapped?"OPEN SHUTTER B":"TRAP THE INFECTED IN STORAGE":Seen?"ACCESS SECURITY   /   DESK AT 08":"FIND THE MAINTENANCE ROOM   →";
        string CameraHelp=>Trapped?"OPEN B FOR MAINTENANCE":Feed!=1?"SELECT CAM 02   /   STORAGE":
            !OpenA?"OPEN SHUTTER A":Count==4?"CLOSE A WHEN CLEAR":Speaker>0?"WAIT FOR ALL FOUR":"USE THE SPEAKER";
        public string Action=>Restored && g.Player<1?"ENTER":Abs(g.Player-8)<1.3f?"CCTV":Abs(g.Player-Console)<1?"PANEL":"USE";
        public int Cue;
        void Say(int i,int count=1)=>g.Say(i,count);
        public DetourFloor(OfficeEncounter game,int cp)
        {
            g=game;Save=cp;Seen=cp>=9;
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
            if(Terminal){if(id==8 && Progress==0)Progress=.01f;return;}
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
            if(Modal){dir=0;run=use=false;}
            g.Crouch=MoveTowards(g.Crouch,low?1:0,4*dt);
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
            if(Save==9 && g.Player>13)Say(37);
            bool glass=OnGlass;
            if(g.Player>=42 && Save<10 && (g.spoken&(1L<<38))==0){g.ClearLines();Say(38,2);}
            Noise=!g.Walking?0:(glass?1:.26f)*(g.Running?1:Lerp(.59f,.07f,g.Crouch));
            var guard=g.Patrols[4];
            if(glass && Noise>.35f && !Restored){Say(40);if(listen<=0)Cue=3;}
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
                float delta=g.Player-p.X;
                bool sameSide=!stored && (B==1 || (p.X<Barrier)==(g.Player<Barrier));
                bool sees=sameSide && !Cover && Abs(delta)<(g.Crouch>.65f?1.25f:4f)*Tuning.Sight && (delta*p.Facing>=0 || Abs(delta)<.6f);
                bool pursuit=sentinel && Restored || sees;
                // On Hard an open shutter stops containing them when the PA falls silent.
                bool stay=stored && (!Tuning.Minimal || !OpenA || A<1);
                float target=sentinel?listen>0?heardAt:58+.55f*Sin(Time*.6f):Speaker>0 || stay?
                    12.8f+i*1.19f+.29f*Sin(Time*2+i):21+i*3.1f+1.6f*Sin(Time*.55f+i)+(OpenB && i==3?6:0);
                if(pursuit)target=g.Player;
                if(!sentinel && A<1)target=stored?Min(target,17.4f):Max(target,18.6f);
                if(B<1)target=p.X<Barrier?Min(target,33.4f):Max(target,34.6f);
                float rate=pursuit?(Restored?(ChaseTime<1.1f*Tuning.Reaction?.42f:Tuning.Sentinel):2.35f*Tuning.Chase):sentinel?(listen>0?1.65f:.5f):Speaker>0?2.15f:.84f*Tuning.Patrol;
                p.FloorMove(target,dt*rate,pursuit?Guard.Chase:sentinel && listen>0 || !sentinel && Speaker>0?Guard.Investigate:Guard.Patrol);
                if(sameSide && !Cover && !Under(g.Player) && Abs(p.X-g.Player)<.52f)
                {g.Captor=p;g.Outcome=Result.Caught;Feed=-1;Terminal=Boarded=false;return;}
            }
            Alert=listen;
        }
    }
    public sealed partial class Patrol
    {
        internal void PlaceFloor(float x){X=x;State=Guard.Patrol;Facing=1;Stumble=0;}
        internal void FloorMove(float target,float step,Guard state)
        {
            if(Abs(target-X)>.01f)Facing=target>X?1:-1;
            X=MoveTowards(X,target,step);State=state;
        }
    }
 }
}
