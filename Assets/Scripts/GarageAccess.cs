using UnityEngine;
using static UnityEngine.Mathf;
using Beat=ClockOut.OfficeEncounter.GarageBeat;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        public sealed partial class Garage
        {
            // The ignition uses a fictional three-channel signature. Each selector
            // passes the tracks straight through or exchanges one adjacent pair.
            public const float Bag=57;
            public bool Missing {get;private set;}
            public bool HasWire {get;private set;}
            public bool Routing {get;private set;}
            public bool Linked {get;private set;}
            public bool AtBag=>Missing && !HasWire && Abs(g.Player-Bag)<1.28f;
            readonly int[] switches=new int[4];
            public int Gates {get;}=Difficulty.IgnitionGates;
            public int Selector(int column)=>switches[column];
            public int Signature(int row)=>Gates switch
            {
                2=>row==2?2:1-row,
                3=>(row+1)%3,
                _=>2-row
            };
            public static int Cross(int selector,int row)
            {
                if(selector==0)return row;
                return row==selector?row-1:row==selector-1?row+1:row;
            }
            public int Channel(int column,int row)
            {
                while(column>0)row=Cross(switches[--column],row);
                return row;
            }
            public bool Aligned=>Channel(Gates,0)==Signature(0) && Channel(Gates,1)==Signature(1);
            public void Route(int column)
            {
                if(!Routing || State!=Beat.Dashboard || column<0 || column>=Gates)return;
                switches[column]=(switches[column]+1)%3;
                Failed=0;Cue=Sound.Step;
            }

            // Loose metal wheel trims sit on the near side of parked cars. Throwing
            // never moves the player into the patrol lane or pauses the patrols.
            public static readonly float[] Trims={3,39,75,87};
            readonly bool[] used=new bool[Trims.Length];
            readonly float?[] dropped=new float?[Trims.Length];
            public bool Loose(int i)=>!used[i];
            public float? Dropped(int i)=>dropped[i];
            public bool Carrying {get;private set;}
            public bool Aiming {get;private set;}
            public bool OnFoot=>State==Beat.Search || State==Beat.ToBooth || State==Beat.Return;
            public bool Free=>OnFoot && !Inspecting && !PickingLock && !Aiming && pick<0 && throwTime<0;
            public const float Release=.48f, Flight=.73f;
            public float ThrowTime=>throwTime;
            public float TossX {get;private set;}
            public float Landing {get;private set;}
            public float AirTime=>airTime;
            public float Ring {get;private set;}
            public float PickReach=>pick<0?0:SmoothStep(0,1,pick/.38f)*(1-SmoothStep(0,1,(pick-.47f)/.33f));
            public float TrimReach=>taken<0?0:Abs(g.Player-Trims[taken]);
            int taken=-1;
            float pick=-1,throwTime=-1,airTime=-1;
            int NearbyTrim
            {
                get
                {
                    if(Carrying || airTime>=0)return -1;
                    for(int i=0;i<Trims.Length;i++)if(!used[i] && Abs(g.Player-Trims[i])<.93f)return i;
                    return -1;
                }
            }
            public float AimPoint(int dir)=>Clamp(g.Player+dir*5.8f,-5.2f,89.6f);
            public bool CanThrow(int dir)=>Abs(AimPoint(dir)-g.Player)>2 && Sign(AimPoint(dir)-g.Player)==dir;
            public void Throw(int dir)
            {
                if(!Aiming || Abs(dir)!=1 || !CanThrow(dir))return;
                g.Look=dir;Aiming=false;throwTime=0;
                TossX=g.Player;Landing=AimPoint(dir);
            }
            public const float PassX=81.84f;
            public bool NeedPass {get;private set;}
            public bool HasPass {get;private set;}
            public bool AtPass=>NeedPass && !HasPass && State==Beat.ToBooth && Abs(g.Player-PassX)<1;
            public enum SearchSite { None, Bag, Belongings }
            public SearchSite Inspection {get;private set;}
            public bool Inspecting=>Inspection!=SearchSite.None;
            public int Examined {get;private set;}=-1;
            public string Observation {get;private set;}
            static readonly string[] bagItems={
                "A tape measure. The strip's too wide.", "Just one glove.", "Too thick. It won't fit.",
                "The torch is dead.", "A coil of wire. That might work.", "A wrench. No use here."
            };
            static readonly string[] guardItems={
                "Nothing but static.", "A parking receipt. No ID.", "Security access. This should open the booth.",
                "Empty. Someone's been through it.", "Just water.", "The guard's cap."
            };
            void Inspect(SearchSite site)
            {
                Inspection=site;Examined=-1;Observation="";
                velocity=0;g.LowMode=true;Cue=Sound.Step;Lines("");
            }
            public void ExamineItem(int item)
            {
                if(!Inspecting || item<0 || item>=6)return;
                bool bag=Inspection==SearchSite.Bag;
                Examined=item;Cue=Sound.Step;
                Observation=(bag?bagItems:guardItems)[item];
                if(item!=(bag?4:2))return;
                if(bag)HasWire=true;else HasPass=true;
                Inspection=SearchSite.None;
                Lines(Observation);
            }
            public bool PickingLock {get;private set;}
            public bool CarOpen {get;private set;}

            // Fictional cutaway. The wire follows a continuous path. Backtracking
            // retracts it while previously tripped catches stay raised.
            const string Channels="##...##"+"...#..#"+".#...#."+"...#..."+"#....##";
            readonly int[] wire=new int[35];
            public int WireLength {get;private set;}=1;
            public int WireCell(int i)=>wire[i];
            public int Tip=>wire[WireLength-1];
            public int PreviousTip {get;private set;}=14;
            float movedAt=-1;
            public float TipProgress=>Reduce?1:SmoothStep(0,1,(Time-movedAt)/.085f);
            public int Catches {get;private set;}
            public static int CatchAt(int cell)=>cell switch{2=>1,29=>2,12=>4,_=>0};
            public static bool Slot(int cell)=>cell>=0 && cell<Channels.Length && Channels[cell]=='.';
            public void Guide(int dx,int dy)
            {
                if(!PickingLock || Abs(dx)+Abs(dy)!=1)return;
                int dest=Tip+dx+dy*7;
                if(Tip%7+dx<0 || Tip%7+dx>6 || !Slot(dest)){Cue=Sound.Fail;return;}
                PreviousTip=Tip;movedAt=Time;
                int k=0;
                while(k<WireLength && wire[k]!=dest)k++;
                wire[k]=dest;WireLength=k+1;
                Catches|=CatchAt(dest);Cue=Sound.Step;
                if(dest!=20)return;
                if(Catches!=7){Cue=Sound.Jam;return;}
                PickingLock=false;CarOpen=true;
                OpenDriverDoor();
            }
            void OpenDriverDoor()
            {
                from=g.Player;Switch(Beat.EnterCar);
                g.Look=1;g.LowMode=false;Cue=Sound.Door;
                Lines(Final?"[Driver's door opens]":"[The lock clicks open]");
            }
            void Distraction()
            {
                if(Carrying){Aiming=true;return;}
                int nearby=NearbyTrim;
                if(nearby<0)return;
                taken=nearby;
                g.Look=g.Player<Trims[taken]?1:-1;
                pick=0;
            }
            void UpdateThrow(float dt)
            {
                Ring=Max(0,Ring-dt);
                if(pick>=0)
                {
                    pick+=dt;
                    if(pick>=.43f && !Carrying)
                    {
                        used[taken]=true;Carrying=true;Cue=Sound.Step;
                        Lines("A loose wheel trim. I can throw it to draw them away.");
                    }
                    if(pick>=.82f)pick=-1;
                }
                if(throwTime>=0)
                {
                    throwTime+=dt;
                    if(throwTime>=Release && Carrying){Carrying=false;airTime=0;}
                    if(throwTime>.78f)throwTime=-1;
                }
                if(airTime<0)return;
                airTime+=dt;
                if(airTime<Flight)return;
                airTime=-1;Ring=1.5f;Cue=Sound.Clatter;
                dropped[taken]=Landing;
                Lines("[Metal clatters on the concrete]");
                for(int i=0;i<WalkerCount;i++)
                {
                    var patrol=g.Patrols[i];
                    if(Abs(patrol.X-Landing)>10*Difficulty.Hearing || patrol.State==Guard.Chase)continue;
                    lure[i]=5.6f*Difficulty.PhoneSearch;
                    bait[i]=Landing;
                    alarm[i]=0;
                }
            }
        }
    }
}
