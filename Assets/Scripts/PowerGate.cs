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
        public bool KeyVisible=>SearchingKey && Panel==View.Desk && Lift>.86f && DeskIndex+1==File.keyDesk;
        public float Turn {get;private set;}
        public float EmptyNotice {get;private set;}
        public int Rattles {get;private set;}
        public float RattleAge {get;private set;}
        public bool ByFurniture=>Mathf.Abs(Player-(Station(DeskIndex)+1.5f))<.57f;
        public void TakeKey()
        {
            if(Lobby){CollectOverride();return;}
            if(!KeyVisible || Outcome!=Result.Playing)return;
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
