using Tuning = ClockOut.Difficulty;
using UnityEngine;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        public const float PowerExtra=5.8f;
        public bool Power=>Section==Area.MeetingSuite;
        public bool GateSeen {get;private set;}
        public bool SearchingKey {get;private set;}
        public bool HasKey {get;private set;}
        public bool GateOpen=>Power && !Locked;
        public bool CanInspect=>Records || SearchingKey;
        public const int Supervisor=3;
        // Retain existing saves and keep the small key away from its own box.
        public int BoxKeyDesk=>File.keyDesk==4 ? File.slip-1 : File.keyDesk-1;
        public bool LockboxSeen {get;private set;}
        public bool HasBoxKey {get;private set;}
        public bool LockboxOpen {get;private set;}
        public int SearchTarget=>LockboxSeen && !HasBoxKey && !LockboxOpen ? BoxKeyDesk : Supervisor;
        bool DeskExposed=>SearchingKey && Panel==View.Desk && Lift>.86f;
        public bool BoxVisible=>DeskExposed && DeskIndex==Supervisor;
        public bool BoxKeyVisible=>DeskExposed && DeskIndex!=Supervisor && DeskIndex==SearchTarget;
        public bool KeyVisible=>BoxVisible && LockboxOpen;
        const float ThoughtDelay=1.25f;
        float checkedAt;
        public const string BoxThought="Maybe the gate key’s in there. I need to find the box key first.";
        public bool ShowBoxThought=>LockboxSeen && !HasBoxKey && !LockboxOpen && Elapsed-checkedAt>=ThoughtDelay;
        public bool RecentBoxThought=>ShowBoxThought && Elapsed-checkedAt<ThoughtDelay+4;
        public void TryOpenBox()
        {
            if(!BoxVisible || LockboxOpen || Outcome!=Result.Playing)return;
            if(!HasBoxKey)
            {
                if(!LockboxSeen)checkedAt=Elapsed;
                LockboxSeen=true;
                return;
            }
            HasBoxKey=false;
            LockboxOpen=true;
        }
        public float Turn {get;private set;}
        public float EmptyNotice {get;private set;}
        public int Rattles {get;private set;}
        public float RattleAge {get;private set;}
        public bool ByFurniture=>Mathf.Abs(Player-(Station(DeskIndex)+1.5f))<.57f;
        public void TakeKey()
        {
            if(Lobby){CollectOverride();return;}
            if(Outcome!=Result.Playing)return;
            if(BoxKeyVisible)
            {
                HasBoxKey=true;
                Close();
                return;
            }
            if(!KeyVisible)return;
            HasKey=true;
            SearchingKey=false;
            Close();
        }
        void TryGate()
        {
            Look=1;
            Panel=View.Gate;
            if(HasKey)return;
            Rattles++;
            RattleAge=0;
            GateSeen=SearchingKey=true;
            Lead.InvestigateGate(ExitX-.15f);
            Second.InvestigateGate(ExitX-1.1f);
        }
        void GateTick(float dt)
        {
            EmptyNotice=Mathf.Max(0,EmptyNotice-dt);
            if(GateSeen)RattleAge+=dt;
            if(Panel!=View.Gate || !HasKey)return;
            Turn=Mathf.Min(3,Turn+dt/Tuning.Interaction);
            if(Turn>=3)
            {
                Locked=HasKey=false;
                Close();
            }
        }
    }
}
