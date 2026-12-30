using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;
using Beat=ClockOut.OfficeEncounter.GarageBeat;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        public Garage Parking {get;private set;}
        public void BeginParking(int checkpoint)
        {
            ClearLines();Floor=null;Phase=LiftPhase.Landing;Age=0;
            LowMode=Running=Walking=false;Crouch=0;
            // Add only the basement patrols. The lobby and floor 02 still have five.
            if(Patrols.Length!=Garage.WalkerCount)
            {
                var guards=new Patrol[Garage.WalkerCount];
                System.Array.Copy(Patrols,guards,Patrols.Length);
                for(int i=Patrols.Length;i<guards.Length;i++)guards[i]=new Patrol(0,0,Garage.Gate);
                Patrols=guards;
            }
            Parking=new Garage(this,checkpoint);
        }
        public enum GarageBeat
        {
            Arrival, Search, EnterCar, Dashboard, Started, LeaveCar, ToBooth,
            Booth, Opening, Return, Besieged, Drive, Street, Next
        }
        public sealed partial class Garage
        {
            readonly OfficeEncounter g;
            public const float Car=69, Handle=Car+.23f, Booth=96.30f, Gate=101.8f;
            public const int Bays=15, Capacity=100;
            public static int Ignition=>Tuning.Ignition;
            public static readonly int[] Watts={20,30,15,10};
            public readonly ParkingLock Bolt=new();
            public int Save {get;private set;}
            public int Accessories {get;private set;}=15;
            public int Available
            {
                get
                {
                    int n=Capacity;
                    for(int i=0;i<4;i++)if((Accessories&(1<<i))!=0)n-=Watts[i];
                    return n;
                }
            }
            public GarageBeat State {get;private set;}
            public float Time,Age,Failed,GateLift,BoothDepth;
            float siege;
            public bool AtWindow=>State==Beat.Besieged && siege>0;
            public float Impact=>AtWindow?Pow(Max(0,Sin(siege*7)),5):0;
            public bool Jammed,Pause,Reduce;
            public float Strike(Patrol p)=>(State==Beat.Besieged || State==Beat.Started && Motor) && Abs(p.X-Car)<2.2f?
                Pow(Max(0,Sin(Time*7+p.X*2)),3):0;
            public bool Final=>Save==13;
            public const int WalkerCount=7;
            const int Driver=WalkerCount-2,Responders=Driver-1;
            public bool Motor=>State==Beat.Started && Age<8.3f || State==Beat.Besieged || State==Beat.Drive;
            public bool Headlights=>Motor && ((Accessories&1)!=0 || Final);
            public bool Locked=>Final && (State==Beat.EnterCar && Age>=1.8f || InCar);
            public float EngineAge {get;private set;}
            public bool InCar=>State==Beat.Dashboard || State==Beat.Started || State==Beat.Besieged || State==Beat.Drive;
            public bool AtCar=>Abs(g.Player-Handle)<1.52f;
            public bool AtBooth=>Abs(g.Player-Booth)<1.16f;
            public bool InCover=>Solid(g.Player) && (g.Crouch>.63f || Column(g.Player));
            public bool LockVisible=>State==Beat.Booth && Age>=.88f;
            public bool PowerVisible=>State==Beat.Dashboard && (Final?Age>.6f:Age>2.45f);
            public float Door
            {
                get
                {
                    float t=State==Beat.LeaveCar?1.95f-Age:State==Beat.EnterCar?Age:0;
                    return SmoothStep(0,1,(t-.32f)/.45f)*(1-SmoothStep(0,1,(t-1.37f)/.42f));
                }
            }
            public float Sit=>State==Beat.EnterCar?SmoothStep(0,1,(Age-.75f)/.76f):
                State==Beat.LeaveCar?1-SmoothStep(0,1,(Age-.4f)/.77f):InCar?1:0;
            public float Travel=>State==Beat.Drive?Min(42,1.47f*Age*Age):0;
            public float CarX=>Car+Travel;
            public float CameraX=>State==Beat.Drive?Min(100.8f,CarX+1.9f):
                State==Beat.Booth?Booth-4.6f:State==Beat.Opening?98.4f:
                Clamp(g.Player+(Free?g.Look*1.28f:0),0,98);
            public string Objective=>State switch
            {
                Beat.Search=>HasWire?AtCar?"OPEN THE CAR LOCK":"RETURN TO B-12   →":
                    Missing?AtBag?"INSPECT THE BAG":g.Player>Bag?"LOOK FOR SOMETHING USEFUL   ←":"LOOK FOR SOMETHING USEFUL   →":
                    AtCar?"CHECK YOUR CAR":Tuning.Guided?"FIND YOUR CAR   /   B-12   →":"FIND YOUR CAR",
                Beat.Return=>AtCar?"ENTER YOUR CAR":"RETURN TO YOUR CAR",
                Beat.ToBooth=>HasPass?AtBooth?"USE THE ACCESS CARD":"RETURN TO THE BOOTH   →":
                    NeedPass?AtPass?"INSPECT THE BELONGINGS":g.Player>PassX?"LOOK FOR AN ACCESS CARD   ←":"LOOK FOR AN ACCESS CARD   →":
                    AtBooth?"CHECK THE BOOTH DOOR":"OPEN THE PARKING EXIT GATE",
                _=>""
            };
            public string Action=>AtPass || AtBag?"INSPECT":
                State==Beat.ToBooth && AtBooth?(HasPass?"SWIPE ID":"CHECK"):
                AtCar && State!=Beat.ToBooth?(Final?"ENTER CAR":HasWire?"USE WIRE":!Missing?"CHECK":""):
                Carrying?"AIM":NearbyTrim>=0?"PICK UP":"";
            public string Warning
            {
                get
                {
                    if(g.Chase && !InCover)return "INFECTED  /  RUN";
                    bool search=false,investigate=false;
                    for(int i=0;i<WalkerCount;i++)
                    {
                        if(Abs(g.Patrols[i].X-g.Player)>10)continue;
                        search|=g.Patrols[i].State==Guard.Search;
                        investigate|=g.Patrols[i].State==Guard.Investigate;
                    }
                    if(search)return InCover?"IN COVER  /  SEARCHING":"SEARCHING";
                    if(investigate)return InCover?"IN COVER  /  INVESTIGATING":"INVESTIGATING";
                    return InCover?"IN COVER":"";
                }
            }
            public enum Sound { None,Door,Fail,Start,Stop,Step,Jam,Motor,Strike,Drive,Clatter }
            public Sound Cue;
            static readonly float[] home={10,22,34,46,55,64,81};
            readonly float[] alarm=new float[WalkerCount],memory=new float[WalkerCount],contact=new float[WalkerCount];
            readonly float[] lure=new float[WalkerCount],bait=new float[WalkerCount];
            float from,velocity;
            bool found,remembered,panic,almost,unsafeWarning;
            readonly string[] captions=new string[12];
            int next,last;
            float hold;
            public string Caption=>next<last?captions[next]:"";
            public float Opacity=>Clamp01(Min(hold,3.25f-hold)*5);
            void Lines(string a,string b=null,string c=null)
            {
                hold=0;next=last=0;captions[last++]=a;
                if(b!=null)captions[last++]=b;
                if(c!=null)captions[last++]=c;
            }
            void Append(string line){if(last<captions.Length)captions[last++]=line;}
            public static float Bay(int i)=>3+6*i;
            public static bool Column(float x)=>x>=-.55f && x<=90.55f && Abs(x-18*Round(x/18))<.49f;
            public static bool Solid(float x)
            {
                int i=RoundToInt((x-3)/6);
                return Column(x) || i>=0 && i<Bays && Abs(x-Bay(i))<2.17f || x>=90 && x<=Booth+1;
            }

            void Switch(Beat beat){State=beat;Age=0;velocity=0;}
            public Garage(OfficeEncounter owner,int checkpoint)
            {
                g=owner;Save=checkpoint;
                g.Look=Final?-1:1;
                g.Player=checkpoint==11?-6.05f:Final?Booth:Handle;
                if(checkpoint>11)
                {
                    Accessories=0;found=remembered=Missing=HasWire=CarOpen=Linked=true;HasPass=Final;
                    g.Crouch=1;g.LowMode=true;
                }
                for(int i=0;i<WalkerCount;i++)
                {
                    float x=home[i];
                    if(checkpoint==12 && i>=Responders)x=i==Responders?56:i==Driver?67:74;
                    if(Final && i>=Responders)x=i==Responders?70:i==Driver?79:87;
                    g.Patrols[i].PlaceFloor(x);
                }
                if(checkpoint==11)
                {
                    Switch(Beat.Arrival);
                    Lines("Finally... The basement.","My car should be somewhere around here.","I need to find it and get out.");
                }
                else if(Final)
                {
                    Jammed=true;GateLift=1;Switch(Beat.Return);
                    Lines("Now I just need to get back to the car.");
                }
                else
                {
                    Switch(Beat.ToBooth);
                    Lines("Keep low. Don't let them see me.");
                }
            }
            public void Power(int button)
            {
                if(!PowerVisible || Failed>0)return;
                if(Routing && button!=4)return;
                if(button>=0 && button<4 && !Final){Accessories^=1<<button;Cue=Sound.Step;return;}
                if(button!=4)return;
                if(Available<Ignition && !Final)
                {
                    Failed=1.05f;Cue=Sound.Fail;
                    Lines("[Ignition failed]   Only "+Available+" units available.");
                    return;
                }
                if(!Final && !Linked)
                {
                    if(!Routing){Routing=true;Cue=Sound.Step;Lines("I need to match the ignition signals.");return;}
                    if(!Aligned){Failed=.65f;Cue=Sound.Fail;Lines("The channels don't match.");return;}
                    Linked=true;Routing=false;
                }
                EngineAge=0;Cue=Sound.Start;
                System.Array.Clear(lure,0,lure.Length);
                if(Final)
                {
                    Switch(Beat.Besieged);
                    Lines("[Engine starts]");
                }
                else
                {
                    Switch(Beat.Started);
                    Lines("[Engine starts]   Yes! Finally!","The exit gate's still closed.","I'll have to open it from the security booth.");
                }
            }
            public void ClosePanel()
            {
                if(Inspecting){Inspection=SearchSite.None;return;}
                if(PickingLock){PickingLock=false;return;}
                if(Aiming){Aiming=false;return;}
                if(Routing){Routing=false;Failed=0;return;}
                if(State!=Beat.Booth || Bolt.Released)return;
                Switch(Beat.ToBooth);g.LowMode=true;Cue=Sound.Door;
            }
            void Enter()
            {
                if(AtBag){Inspect(SearchSite.Bag);return;}
                if(AtPass){Inspect(SearchSite.Belongings);return;}
                if(State==Beat.ToBooth && AtBooth)
                {
                    if(!HasPass)
                    {
                        NeedPass=true;Cue=Sound.Jam;
                        Lines("Locked. I should look for an access card nearby.");
                        return;
                    }
                    from=g.Player;Switch(Beat.Booth);g.Look=1;Cue=Sound.Jam;
                    if(!Jammed)Lines("The gate won't open.","Something's jammed the locking mechanism.","There must be a manual release.");
                    Jammed=true;unsafeWarning=false;
                }
                else if(State!=Beat.ToBooth && AtCar)
                {
                    if(!HasWire)
                    {
                        Missing=true;Cue=Sound.Jam;
                        Lines("My key... I must have dropped it.","I need to look around for something I can use.");
                        return;
                    }
                    if(CarOpen)OpenDriverDoor();
                    else {PickingLock=true;wire[0]=14;velocity=0;g.LowMode=true;Lines("");}
                }
                else Distraction();
            }

            public void Tick(float dt,int dir,bool run,bool use,bool low)
            {
                Time+=dt;Age+=dt;Failed=Max(0,Failed-dt);
                if(next<last && (hold+=dt)>3.25f){next++;hold=0;}
                if(Inspecting || PickingLock){g.Crouch=MoveTowards(g.Crouch,1,dt*4.2f);g.Walking=g.Running=false;return;}
                if(Motor)EngineAge+=dt;
                UpdateThrow(dt);
                bool inside=State==Beat.Booth || State==Beat.Opening && Age<3;
                BoothDepth=MoveTowards(BoothDepth,inside?1:0,dt*1.23f);
                g.Running=g.Walking=false;
                if(OnFoot && !Free)
                {
                    velocity=0;
                    if(pick>=0)g.Crouch=MoveTowards(g.Crouch,1,dt*4.2f);
                }
                else if(Free)
                {
                    g.Crouch=MoveTowards(g.Crouch,low?1:0,4.2f*dt);
                    if(dir!=0)g.Look=dir;
                    g.Running=run && !low && g.Crouch<.1f && dir!=0;
                    float pace=g.Running?3.86f:Lerp(1.83f,1.23f,g.Crouch);
                    velocity=MoveTowards(velocity,dir*pace,dt*(dir==0?25:18));
                    g.Player=Clamp(g.Player+velocity*dt,-6.25f,Booth+.7f);
                    g.Walking=Abs(velocity)>.04f;
                    if(!remembered && g.Player>7){remembered=true;Append("I parked in B-12. It should be further ahead.");}
                    if(!found && AtCar){found=true;Lines("There it is.");}
                    if(Final && !panic && g.Player<90){panic=true;Lines("They're everywhere!","I need to get to the car!");}
                    if(Final && !almost && g.Player<75){almost=true;Lines("Almost there!");}
                    if(use)Enter();
                }
                else switch(State)
                {
                    case Beat.Arrival:
                        g.Player=SmoothStep(-6.05f,-4.45f,(Age-.7f)/1.6f);
                        if(Age>=3.2f)Switch(Beat.Search);
                        break;
                    case Beat.EnterCar:
                        if(Final && Locked && Age-dt<1.8f){Cue=Sound.Door;Lines("[Driver's door locks]");}
                        g.Player=SmoothStep(from,Handle,Age/.6f);
                        g.Crouch=MoveTowards(g.Crouch,0,dt*3);
                        if(Age>=1.95f)
                        {
                            Switch(Beat.Dashboard);
                            if(!Final){Lines("Come on...","Please don't do this now.","The battery's weak. I need to switch everything unnecessary off.");Cue=Sound.Fail;}
                        }
                        break;
                    case Beat.Started:
                        if(Age>=8.3f && Age-dt<8.3f)Cue=Sound.Stop;
                        if(Age>=9.65f)Switch(Beat.LeaveCar);
                        break;
                    case Beat.LeaveCar:
                        if(Age>=1.95f)
                        {
                            g.LowMode=true;g.Crouch=1;Save=12;
                            Switch(Beat.ToBooth);Lines("Keep low. Don't let them see me.");Cue=Sound.Door;
                        }
                        break;
                    case Beat.Booth:
                        g.Player=SmoothStep(from,Booth,Age/.5f);
                        g.Crouch=MoveTowards(g.Crouch,0,dt*3);
                        if(BoothDepth>.5f)g.Look=-1;
                        if(!unsafeWarning && Age>10 && g.Patrols[WalkerCount-1].X>87){unsafeWarning=true;Lines("[Infected approaching]","[Movement outside the security booth]");}
                        if(Bolt.Released){Switch(Beat.Opening);Cue=Sound.Motor;Lines("[Parking gate opening]","That's it! The gate's open!","Now I just need to get back to the car.");}
                        break;
                    case Beat.Opening:
                        g.Crouch=MoveTowards(g.Crouch,Age>3.8f?1:0,dt*4);
                        GateLift=SmoothStep(0,1,(Age-.52f)/3);
                        if(Age>=4.1f)
                        {
                            Save=13;Switch(Beat.Return);g.Look=-1;g.LowMode=true;g.Crouch=1;
                        }
                        break;
                    case Beat.Besieged:
                        if(siege==0 && Abs(g.Patrols[Driver].X-Car)<1.4f){Lines("[Infected surrounding the vehicle]","Get away from me!");siege=dt;}
                        else if(siege>0)siege+=dt;
                        if(siege>=4.7f){Switch(Beat.Drive);Cue=Sound.Drive;}
                        break;
                    case Beat.Drive:
                        if(Age>=5.55f){Switch(Beat.Street);Lines("I have to get home.");}
                        break;
                    case Beat.Street:
                        if(Age>=6)Switch(Beat.Next);
                        break;
                    case Beat.Next:
                        if(Age>=4.3f)g.Outcome=Result.Escaped;
                        break;
                }
                for(int i=0;i<WalkerCount;i++)MoveWalker(i,dt);
            }

            void MoveWalker(int i,float dt)
            {
                var p=g.Patrols[i];
                float dx=g.Player-p.X,dist=Abs(dx);
                bool hidden=InCover || !OnFoot;
                bool loud=g.Running && dist<(Final?9.4f:5.1f)*Tuning.Hearing;
                bool sees=!hidden && (dx*p.Facing>=0 && dist<(g.Crouch>.63f?1.55f:3.8f)*Tuning.Sight || dist<.72f);
                float target=home[i]+Sin(Time*.36f+i*1.65f)*5.25f;
                // Different patrol cadences, with the same spacing and alert overrides.
                float speed=(.84f+.085f*Sin(Time*1.52f+i*2.19f))*Tuning.Patrol;
                Guard state=Guard.Patrol;
                if(i>=Responders && (State==Beat.Started || State==Beat.Besieged || State==Beat.Drive || State==Beat.LeaveCar))
                {
                    // A crank is a sound at a fixed bay. Stagger responses, then
                    // search around the stopped engine. The getaway is a visible chase.
                    bool attack=State==Beat.Besieged || State==Beat.Drive;
                    float response=(.12f+Abs(home[i]-Car)*.023f)*Tuning.Reaction;
                    if(EngineAge>=response)
                    {
                        float point=CarX+(i-Driver)*(attack?1.16f:1.55f);
                        bool close=Abs(p.X-point)<.55f;
                        target=attack?point:Patrol.Sweep(point,EngineAge+i,.28f);
                        speed=attack?4.08f:close?.83f:2.86f*Tuning.Chase;
                        state=attack?Guard.Chase:!Motor || close?Guard.Search:Guard.Investigate;
                    }
                }
                else if(State==Beat.Booth && i>=Driver)
                {
                    target=Booth-.8f-(WalkerCount-1-i)*4.5f+Sin(Time*.66f)*1.1f;speed=1.55f;state=Guard.Investigate;
                }
                else if((State==Beat.Opening || Final && Age<13) && i>=Responders)
                {
                    target=Gate-2-(WalkerCount-1-i)*1.63f;state=Guard.Investigate;speed=1.96f;
                }
                else if(Save==12 && i>=Responders && Age<11)
                {
                    target=Car-3+(i-Driver)*1.7f;state=Guard.Search;speed=1.24f;
                }
                if(!OnFoot)alarm[i]=lure[i]=0;
                bool spotted=OnFoot && p.Notices(sees,dt);
                if(spotted || loud)
                {
                    lure[i]=0;
                    memory[i]=g.Player;alarm[i]=1.9f*Tuning.Search;
                }
                if(lure[i]>0)
                {
                    lure[i]=Max(0,lure[i]-dt);
                    float age=5.6f*Tuning.PhoneSearch-lure[i];
                    bool close=Abs(p.X-bait[i])<1;
                    target=close?Patrol.Sweep(bait[i],age,.54f):bait[i];
                    state=close?Guard.Search:Guard.Investigate;
                    speed=(close?1.05f:2.96f)*Tuning.Chase;
                }
                else if(alarm[i]>0)
                {
                    alarm[i]=Max(0,alarm[i]-dt);
                    float age=1.9f*Tuning.Search-alarm[i];
                    target=spotted?memory[i]:Patrol.Sweep(memory[i],age,.38f);
                    speed=Min(3.79f,(Final?3.68f:3.48f)*Tuning.Chase);
                    state=spotted?Guard.Chase:loud?Guard.Investigate:Guard.Search;
                }
                // Front and rear lanes only connect in exposed gaps.
                if(i>0)target=Max(target,g.Patrols[i-1].X+.83f);
                if(i<WalkerCount-1)target=Min(target,g.Patrols[i+1].X-.83f);
                p.FloorMove(target,dt*speed,state);
                if(Motor && State!=Beat.Drive && Abs(p.X-Car)<2.2f)p.FloorMove(Car,0,state);
                bool reach=OnFoot && !Solid(p.X) && !Solid(g.Player) && Abs(p.X-g.Player)<.65f;
                contact[i]=reach?contact[i]+dt:0;
                if(g.Captor==null && contact[i]>=(g.Crouch>.63f?.56f: .105f)*Tuning.Attack)
                {Aiming=false;g.Captor=p;g.Outcome=Result.Caught;}
            }
        }
    }
}
