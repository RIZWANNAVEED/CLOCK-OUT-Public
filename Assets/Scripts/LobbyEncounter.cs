using Tuning = ClockOut.Difficulty;
using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        public bool Lobby=>Section==Area.Lobby;
        public const float Cart=-2.65f, Glass=-6.4f, Bell=1.03f, Reception=6.28f;
        public int RequiredPushes=Tuning.Trolley(15);
        public bool ScannerOffline {get;private set;}
        public bool Gripping {get;private set;}
        public int Pushes {get;private set;}
        public float Depth {get;private set;}
        public float CartX {get;private set;}=Cart;
        public float Effort=>Gripping?Sin(PI*Clamp01(stroke)):0;
        public bool Broken {get;private set;}
        public float CrashAge {get;private set;}
        public float SpillAge {get;private set;}
        public int Winds {get;private set;}
        public int Clicks {get;private set;}
        public float Needle {get;private set;}
        public float Penalty {get;private set;}
        public bool InZone=>Abs(DeltaAngle(Needle,68))<=Tuning.AlarmArc;
        public float Delay {get;private set;}
        public float Ring {get;private set;}
        public bool AlarmUsed {get;private set;}
        public bool ByCart=>Lobby && ScannerOffline && !Broken && Abs(Player-(CartX+.94f))<.8f;
        public bool ByBell=>Lobby && HasKey && Ring<=0 && Delay<=0 && Abs(Player-Bell)<.82f;
        public bool ByDrawer=>Lobby && Broken && !HasKey && Locked && Abs(Player-Reception)<.85f;
        public bool ClearDesk=>Broken && Patrols[4].X< -3.86f;
        public bool LobbyNoise=>Broken && (!HasKey && Locked || HasKey && !AlarmUsed && SpillAge<18 || Ring>0);
        public bool KeyStaged {get;private set;}
        public bool DrawerKey=>Panel==View.Reception && Lift>.87f && !HasKey;
        // World dimensions measured on the wheeled ServiceKit cells, including transparent gutters.
        internal const float CartSize=1.81f, CartCenterY=LobbyFloor+.39f*CartSize;
        internal const float GripOffset=1.52f, HandleX=.395f*CartSize, HandleHeight=.737f*CartSize;
        float stroke=1,from,momentum,coast;
        public void Push()
        {
            if(!Lobby || Busy || Hidden || Panel!=View.Closed || Outcome!=Result.Playing || Broken)return;
            if(!Gripping)
            {
                if(!ByCart)return;
                Gripping=true;Look=-1;from=Player;return;
            }
            if(Depth<1 || stroke<1 || Pushes>=RequiredPushes)return;
            stroke=0;
            Pushes++;
            momentum=Min(1,momentum+.21f);
        }
        public void Wind()
        {
            if(Panel!=View.Alarm || Penalty>0)return;
            Clicks++;
            if(!InZone){Penalty=.54f;return;}
            Needle=118;
            if(++Winds<3)return;
            Winds=0;Delay=4;
            Close();
        }
        void Noise(float source,float spacing)
        {
            for(int i=0;i<5;i++)Patrols[i].Divert(source+i*spacing);
        }
        void CollectOverride()
        {
            if(!DrawerKey || Outcome!=Result.Playing)return;
            Close();
            KeyStaged=true;
        }
        void TakeCounterKey()
        {
            KeyStaged=false;
            HasKey=true;
            // Don't queue the escape plan behind the scanner or trolley monologue.
            ClearLines();
            Say(11);
            Noise(6.85f,1.83f);
        }
        void LobbyUse()
        {
            if(AtDoor && Locked)
            {
                Look=1;
                ScannerOffline=true;
                Panel=HasKey && AlarmUsed?View.Gate:View.Scanner;
            }
            else if(ByBell){ClearLines();Panel=View.Alarm;}
            else if(ByDrawer && ClearDesk)
            {
                if(KeyStaged)TakeCounterKey();
                else Panel=View.Reception;
            }
            else if(AtDesk)entering=true;
        }
        bool LobbyTick(float dt)
        {
            if(Broken)CrashAge+=dt;
            if(HasKey)
            {
                float previous=SpillAge;
                SpillAge+=dt;
                // A slow player gets a roaming threat instead of a permanent wall of sentries.
                if(previous<18 && SpillAge>=18 && !AlarmUsed && Delay<=0)
                    foreach(var p in Patrols)p.ResumeLobby();
            }
            if(Panel==View.Alarm)
            {
                Penalty=Max(0,Penalty-dt);
                if(Penalty<=0)Needle=Repeat(Needle+(126+27*Winds)*dt,360);
            }
            if(Delay>0)
            {
                Delay=Max(0,Delay-dt);
                if(Delay==0){AlarmUsed=true;Ring=18;Noise(Bell-1.7f,.74f);}
            }
            else Ring=Max(0,Ring-dt);
            if(!Gripping)return false;
            if(Broken)
            {
                Depth=MoveTowards(Depth,0,dt*2.8f);
                if(Depth==0)Gripping=false;
                return true;
            }
            if(Depth<1)
            {
                Depth=MoveTowards(Depth,1,dt*2);
                Player=SmoothStep(from,Cart+GripOffset,Depth);
                return true;
            }
            momentum=Max(0,momentum-dt*.25f);
            if(stroke<1)
            {
                stroke=Min(1,stroke+dt*(3.3f+momentum*2));
                CartX=Cart-1.65f*(Pushes-1+SmoothStep(0,1,stroke))/RequiredPushes;
                Player=CartX+GripOffset;
            }
            else if(Pushes>=RequiredPushes)
            {
                coast+=dt;
                CartX=MoveTowards(CartX,Glass+.73f,dt*(2.4f+coast*3));
                if(CartX<=Glass+.731f){Broken=true;Noise(Glass,.55f);}
            }
            return true;
        }
        public string LobbyGoal=>!ScannerOffline?"REACH THE MAIN ENTRANCE":
            !Broken?Gripping?"Push the trolley into the glass partition.":"FIND A WAY TO DISTRACT THE INFECTED":
            !Locked?"Walk through the main entrance.":
            KeyStaged?"TAKE THE KEY FROM THE COUNTER":
            !HasKey?ClearDesk?"RETRIEVE THE EMERGENCY KEY":"Hide behind the sofa. Let them pass.":
            SpillAge<2.6f?"They're coming back!":Delay>0?"Get to cover. The bell is about to ring.":
            AlarmUsed?"UNLOCK THE MAIN ENTRANCE":"REACH THE EMERGENCY ALARM";
    }
}
