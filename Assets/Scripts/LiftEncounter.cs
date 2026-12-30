using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed class RelayBoard
    {
        public const int All=511;
        public readonly int Initial;
        public int Bits {get;private set;}
        public bool Hint;
        public int Changes {get;private set;}
        public bool Solved=>Bits==All;
        public static int Toggle(int bits,int i)
        {
            int mask=1<<i;
            if(i>=3)mask|=1<<(i-3);
            if(i<6)mask|=1<<(i+3);
            if(i%3!=0)mask|=1<<(i-1);
            if(i%3!=2)mask|=1<<(i+1);
            return bits^mask;
        }
        static int[] BuildDistances()
        {
            var d=new int[512];
            var q=new int[512];
            q[0]=All;
            int tail=1;
            for(int h=0;h<tail;h++)
                for(int i=0;i<9;i++)
                {
                    int b=Toggle(q[h],i);
                    if(b==All || d[b]!=0)continue;
                    d[b]=1+d[q[h]];
                    q[tail++]=b;
                }
            return d;
        }
        static readonly int[] distance=BuildDistances();
        public int Minimum=>distance[Initial];
        static readonly string[] steps={
            "Try row 1, column 1.","Try row 1, column 2.","Try row 1, column 3.",
            "Try row 2, column 1.","Try row 2, column 2.","Try row 2, column 3.",
            "Try row 3, column 1.","Try row 3, column 2.","Try row 3, column 3."};
        // Patterns describe the actual clipped cross at each switch. Pick a shortest
        // path first, then prefer a move which leaves fewer red lamps on screen.
        static readonly string[] patterns={
            "Top left L","Top edge T","Top right L",
            "Left edge T","Centre cross","Right edge T",
            "Bottom left L","Bottom edge T","Bottom right L"};
        static int CountLamps(int mask)
        {
            int count=0;
            while(mask!=0){mask&=mask-1;count++;}
            return count;
        }
        public static int Recommend(int bits)
        {
            int best=-1,fewest=10;
            for(int i=0;i<9;i++)
            {
                int next=Toggle(bits,i);
                if(distance[next]>=distance[bits])continue;
                int red=CountLamps(All^next);
                if(red<fewest){fewest=red;best=i;}
            }
            return best;
        }
        int cachedBits=-1,recommended;
        string pattern;
        void RefreshHint()
        {
            if(cachedBits==Bits)return;
            cachedBits=Bits;
            recommended=Recommend(Bits);
            if(recommended<0)return;
            int mask=Toggle(0,recommended);
            int red=CountLamps(mask & ~Bits);
            int green=CountLamps(mask & Bits);
            pattern=patterns[recommended]+" flips "+red+" red and "+green+" green.";
        }
        public int HintFootprint
        {
            get
            {
                if(!Hint || Solved || Tuning.Minimal)return 0;
                RefreshHint();
                return Tuning.Guided?1<<recommended:Toggle(0,recommended);
            }
        }
        public string Guidance
        {
            get
            {
                if(Solved)return "CALL CIRCUIT RESTORED";
                if(Tuning.Minimal)return "A switch flips itself and its direct neighbours.";
                RefreshHint();
                return Tuning.Guided?steps[recommended]:pattern;
            }
        }
        public RelayBoard(bool restored)
        {
            int b=All;
            if(!restored)
            {
                int moves=Random.Range(Tuning.RelayMin,Tuning.RelayMax+1);
                for(int i=0;i<moves;i++)
                {
                    int first=Random.Range(0,9);
                    for(int j=0;j<9;j++)
                    {
                        int next=Toggle(b,(first+j)%9);
                        if(distance[next]!=i+1)continue;
                        b=next;break;
                    }
                }
                if(distance[b]<Tuning.RelayMin || distance[b]>Tuning.RelayMax)throw new System.InvalidOperationException("Invalid relay layout");
            }
            Initial=Bits=b;
        }
        public void Press(int i)
        {
            if(Solved || i<0 || i>9)return;
            Bits=i==9?Initial:Toggle(Bits,i);
            Changes++;
        }
    }

    public sealed partial class OfficeEncounter
    {
        public enum LiftPhase { Landing, Fault, Ready, Calling, Enter, BasementButton, Defend, Closing, Descend, Basement }
        public bool InLiftArea=>Section==Area.Lift;
        public LiftPhase Phase {get;private set;}
        public RelayBoard Relays {get;private set;}
        public float Age {get;private set;}
        public int Hits {get;private set;}
        public int Buttons {get;private set;}
        public float PulseAge {get;private set;}=10;
        public float Doors {get;private set;}
        public bool AtPanel=>Abs(Player+3.58f)<.64f;
        public bool AtLift=>Abs(Player+2.28f)<.68f;
        public bool Inside=>InLiftArea && Phase>=LiftPhase.BasementButton;
        internal const float LiftFloor=-3.115f,BankX=-1.16f,ButtonY=-1.64f;
        internal float LiftFeet=>LiftFloor+.12f*SmoothStep(0,1,InverseLerp(-1.88f,-.42f,Player));
        public float Strike=>Inside?Sin(PI*Clamp01(PulseAge/(Phase==LiftPhase.BasementButton?.21f:.35f))):0;
        public string LiftGoal=>Phase switch
        {
            LiftPhase.Landing=>"REACH THE ELEVATOR",
            LiftPhase.Fault=>"RESTORE THE ELEVATOR CALL CIRCUIT",
            LiftPhase.Ready=>"CALL THE ELEVATOR",
            LiftPhase.Calling=>"Wait for the lift.",
            LiftPhase.Enter=>"GET INSIDE THE ELEVATOR",
            LiftPhase.BasementButton=>Buttons<Tuning.Basement?"PRESS B REPEATEDLY!":"BRACE FOR THE INFECTED",
            LiftPhase.Defend=>"KEEP THEM OUT!",
            _=>"B   /   BASEMENT"
        };
        void StartLift(bool restored)
        {
            Player=restored?-2.28f:-5.7f;
            Broken=true;ScannerOffline=true;Locked=false;AlarmUsed=true;
            Pushes=RequiredPushes;CartX=Glass+.73f;
            Relays=new RelayBoard(restored);
            Phase=restored?LiftPhase.Ready:LiftPhase.Landing;
            if(!restored)Say(12,2);
        }
        void NextLift(LiftPhase phase){Phase=phase;Age=0;}
        void LiftTick(float dt,int dir,bool run,bool use,bool basement,bool push)
        {
            Age+=dt;PulseAge+=dt;
            if(Panel!=View.Closed){dir=0;run=use=false;}
            Running=run && dir!=0 && !Inside;
            if(!Inside && dir!=0)
            {
                Look=dir;
                Player=Clamp(Player+dir*dt*(run?3.6f:1.58f),-5.7f,Phase==LiftPhase.Enter && Doors>.76f?-.26f:-2.03f);
            }
            if(Phase==LiftPhase.Landing && AtLift && use){NextLift(LiftPhase.Fault);Say(14,2);}
            else if(Phase==LiftPhase.Fault)
            {
                if(AtPanel && use){Relays.Hint=false;Panel=View.Relays;}
                if(Relays.Solved){NextLift(LiftPhase.Ready);Say(16);}
            }
            else if(Phase==LiftPhase.Ready)
            {
                if(Panel==View.Relays && Age>.85f)Close();
                if(use && AtLift){NextLift(LiftPhase.Calling);Say(17);}
            }
            else if(Phase==LiftPhase.Calling)
            {
                if(dir==0)Look=1;
                if(Age>=5){NextLift(LiftPhase.Enter);Say(18);}
            }
            else if(Phase==LiftPhase.Enter)
            {
                Doors=SmoothStep(0,1,Age/.82f);
                if(Player>=-.42f){Running=false;Look=-1;NextLift(LiftPhase.BasementButton);}
            }
            else if(Phase==LiftPhase.BasementButton)
            {
                if(basement && Buttons<Tuning.Basement && PulseAge>=.21f){Buttons++;PulseAge=0;}
                if(Buttons>=Tuning.Basement && PulseAge>.17f)Look=1;
                if(Buttons>=Tuning.Basement)Doors=MoveTowards(Doors,.73f,dt*.34f);
                if(Buttons>=Tuning.Basement && Age>=1.7f && Lead.X<=.97f)
                {
                    NextLift(LiftPhase.Defend);Look=1;PulseAge=.42f;
                }
            }
            else if(Phase==LiftPhase.Defend)
            {
                if(push && PulseAge>=.36f && Lead.X<=1.32f)
                {
                    Hits++;PulseAge=0;
                    Lead.Recoil(1);
                    if(Hits==Tuning.Defence)NextLift(LiftPhase.Closing);
                }
                Doors=MoveTowards(Doors,.73f-Tuning.DoorStep*Hits,dt*.62f);
            }
            else if(Phase==LiftPhase.Closing)
            {
                Doors=MoveTowards(Doors,0,dt*.36f);
                if(Age>2.35f)NextLift(LiftPhase.Descend);
            }
            else if(Phase==LiftPhase.Descend)
            {
                // The interior shot reverses the camera. Its doors and button bank are on the left.
                Look=-1;
                Crouch=0;LowMode=false;Running=false;Walking=false;
                Player=MoveTowards(Player,-1.04f,dt*.35f);
                if(Returned)
                {
                    if(Age>=6)Say(19);
                    if(Age>=11)NextLift(LiftPhase.Basement);
                }
                else
                {
                    if(Age>=5 && Age-dt<5){head=tail=0;Say(21,3);}
                    if(Age>=8 && Age-dt<8){PulseAge=0;Look=-1;}
                    Doors=SmoothStep(0,1,(Age-13)/2);
                    if(Age>=16){BeginFloor(8);return;}
                }
            }
            else if(Phase==LiftPhase.Basement && Age>2){BeginParking(11);return;}
            for(int i=0;i<Patrols.Length;i++)Patrols[i].LiftMove(this,dt,i);
        }
    }
}
