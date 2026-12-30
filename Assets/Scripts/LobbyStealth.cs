using UnityEngine;
using static UnityEngine.Mathf;
namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        public float Crouch {get;private set;}
        public bool Walking {get;private set;}
        public static readonly float[] Sofas={-2.62f,3.90f,6.94f,9.98f,13.02f};
        public bool Screened=>Lobby && (Hidden || Crouch>.65f && BehindSofa(Player));
        internal const float LobbyFloor=-3.335f, LandingX=15.39f, LandingFloor=-2.04f;
        // ServiceKit cell 8 spans pixels 10–393 of 418 at backrest height.
        internal const float SeatSize=2.82f, SeatOffset=7f/418*SeatSize;
        const float BackHalfWidth=192f/418*SeatSize;
        public float Refuge
        {
            get
            {
                float nearest=Sofas[0];
                foreach(float x in Sofas)if(Abs(x-Player)<Abs(nearest-Player))nearest=x;
                return nearest;
            }
        }
        public static bool BehindSofa(float x)
        {
            foreach(float seat in Sofas)if(Abs(x-seat)<BackHalfWidth)return true;
            return false;
        }
        // A standing head is visible over a backrest, but arms cannot reach through it.
        public bool CanReachAcrossLobby(float source)
        {
            if(!Lobby)return true;
            if(Occluded(source))return false;
            return !CrossesSeat(source,Player);
        }
        static bool CrossesSeat(float a,float b)
        {
            foreach(float seat in Sofas)
                if(Min(a,b)<seat+BackHalfWidth && Max(a,b)>seat-BackHalfWidth)return true;
            return false;
        }
        public bool Occluded(float source)
        {
            if(Screened)return true;
            // The marble return beside the scanner hides the recessed doorway.
            if(Player>14.33f && source<14.15f && !Broken)return true;
            return Crouch>.65f && CrossesSeat(source,Player);
        }
        static readonly string[] lines={
            "I need to get to that door.",
            "The scanner's broken. I can't open the door.",
            "There might be an emergency key at reception.",
            "But there are too many of them. I need to distract them.",
            "That trolley... If I push it into the glass, the noise should draw them away.",
            "Then I can get to reception.",
            "Now's my chance.",
            "Damn it! They're coming back!",
            "I've got the key, but they're blocking the exit.",
            "That noise brought them all back.",
            "I need to get them away from the door.",
            "The emergency alarm might work.",
            "The stairs are crawling with them.",
            "I'll have to take the lift.",
            "The lift has power, but the call circuit isn't responding.",
            "Maybe I can reset it from this panel.",
            "That worked. Now come on...",
            "Come on... Hurry up.",
            "No, no, no...",
            "Just a little further...",
            "Come on... That's it. Keep moving.",
            "[Elevator malfunction]   What's happening?","No... Come on. I was almost out of here.","I need to find a way to restart the lift.",
            "There must be a maintenance control room on this floor.","I can't get past all of them.",
            "The security system is still working.","Maybe I can use these cameras to clear the corridor.",
            "If I can get them inside the storage room, I can lock them in.","The speaker might attract them.",
            "[Storage room shutter opening]","[Announcement speaker activated]","Got them.","Now I can open the maintenance corridor.",
            "That should hold them for a while.","I need to get to the maintenance room.","[Maintenance corridor unlocked]",
            "[Infected banging against the shutter]","There's broken glass everywhere.","If I make too much noise, it'll hear me.",
            "[Glass cracking underfoot]   Too loud... I need to slow down.","This controls the elevator.","I just need to restart the system.",
            "[Maintenance system alert]   It's working!","Wait... Damn it!","I need to get back to the lift!",
            "Keep moving!","Almost there!","Come on!","Please work this time.","[Elevator descending]"
        };
        long spoken;
        int head,tail;
        readonly int[] queue=new int[54];
        float lineAge;
        public string Subtitle=>head<tail?lines[queue[head]]:"";
        public float Opacity=>head==tail?0:Clamp01(Min(lineAge,3.6f-lineAge)*3.5f);
        void Say(int index,int count=1)
        {
            for(int i=index;i<index+count;i++)
            {
                if((spoken&(1L<<i))!=0)continue;
                spoken|=1L<<i;
                queue[tail++]=i;
            }
        }
        void ClearLines(){head=tail=0;lineAge=0;}
        void Narrate(float dt)
        {
            if(head<tail && (lineAge+=dt)>=3.6f){head++;lineAge=0;}
            if(!Lobby)return;
            Say(0);
            if(ScannerOffline)Say(1,3);
            if(ByCart || Gripping)Say(4,2);
            if(ClearDesk)Say(6);
            if(HasKey && Panel==View.Closed && !AlarmUsed && Delay<=0)
            {
                if(SpillAge<2)Say(7);
                if(SpillAge>6 && (Hidden || Screened))Say(8,3);
            }
            if(AlarmUsed)Say(20);
        }
    }
}
