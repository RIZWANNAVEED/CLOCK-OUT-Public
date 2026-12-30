using ClockOut;
using UnityEngine;
namespace ClockOut.Editor
{
    public static class RelayReview
    {
        static int Count(int mask){int n=0;while(mask!=0){n+=mask&1;mask>>=1;}return n;}
        public static int Solve(RelayBoard board)
        {
            for(int bits=1;bits<=511;bits++)
            {
                int v=board.Initial;
                for(int i=0;i<9;i++)if((bits&(1<<i))!=0)v=RelayBoard.Toggle(v,i);
                if(v==511)return bits;
            }
            throw new System.Exception("Unreachable relay");
        }
        public static void Verify()
        {
            for(int k=0;k<9;k++)
            for(int i=0;i<9;i++)
            {
                int distance=Mathf.Abs(k%3-i%3)+Mathf.Abs(k/3-i/3);
                if(((RelayBoard.Toggle(0,k)>>i)&1)!=(distance<=1?1:0))throw new System.Exception("Adjacency");
            }
            // Enumerate independent press subsets, not the runtime distance table.
            var seen=new bool[512];
            for(int mask=0;mask<512;mask++)
            {
                int state=RelayBoard.All;
                for(int i=0;i<9;i++)if((mask&(1<<i))!=0)state=RelayBoard.Toggle(state,i);
                if(seen[state])throw new System.Exception("Duplicate relay solution");
                seen[state]=true;
                int remaining=mask;
                while(remaining!=0)
                {
                    int key=RelayBoard.Recommend(state);
                    if(key<0 || key>8 || (remaining&(1<<key))==0)throw new System.Exception("Bad hint at "+state);
                    remaining^=1<<key;
                    state=RelayBoard.Toggle(state,key);
                }
                if(state!=RelayBoard.All || RelayBoard.Recommend(state)!=-1)throw new System.Exception("Solved hint");
            }
            for(int k=0;k<100;k++)
            {
                var b=new RelayBoard(false);
                int n=Count(Solve(b));
                b.Hint=true;
                int next=RelayBoard.Recommend(b.Bits);
                int footprint=Difficulty.Minimal?0:Difficulty.Guided?1<<next:RelayBoard.Toggle(0,next);
                if(b.HintFootprint!=footprint || string.IsNullOrEmpty(b.Guidance) || b.Bits!=b.Initial)
                    throw new System.Exception("Wrong hint display");
                if(n!=b.Minimum || n<Difficulty.RelayMin || n>Difficulty.RelayMax)throw new System.Exception("Difficulty");
            }
            foreach(int rate in new[]{24,30,60,90,120})
            {
                VerifyLift(rate);
                VerifyReach(rate,false);
                VerifyReach(rate,true);
            }
            var g=new OfficeEncounter(OfficeEncounter.Area.Lobby);
            for(int i=0;i<420 && g.Outcome==OfficeEncounter.Result.Playing;i++)
                g.Tick(1/60f,1,true,false,false);
            if(g.Outcome!=OfficeEncounter.Result.Caught)throw new System.Exception("Run bypass");
        }

        static void VerifyReach(int rate,bool run)
        {
            var g=new OfficeEncounter(OfficeEncounter.Area.Lobby);
            for(int frame=0;frame<20*rate && g.Outcome==OfficeEncounter.Result.Playing;frame++)
                g.Tick(1f/rate,1,run,false,false);
            if(g.Captor==null || !g.CanReachAcrossLobby(g.Captor.X) || Mathf.Abs(g.Player-g.Captor.X)<.48f)
                throw new System.Exception("Lobby contact "+rate+" Hz, run "+run+" at "+g.Player);
        }

        // From the solved-panel checkpoint, walk immediately as the doors open.
        // Exercise fast but distinct presses with the current mode's timing.
        static void VerifyLift(int rate)
        {
            var g=new OfficeEncounter(OfficeEncounter.Area.Lift,true);
            float dt=1f/rate;
            void Step(int dir=0,bool b=false,bool push=false)=>g.Tick(dt,dir,false,false,false,false,b,push);
            g.Tick(dt,0,false,true,false);
            for(int i=0;i<rate*8 && !g.Inside;i++)
            {
                Step(1);
                if(g.Doors<=.76f && g.Player>-2.02f)throw new System.Exception("Closed lift entry");
            }
            if(!g.Inside)throw new System.Exception("Lift unavailable "+rate);
            for(int j=0;j<Difficulty.Basement;j++)
            {
                Step(b:true);
                for(int i=1;i<Mathf.CeilToInt(rate*.26f);i++)Step();
            }
            for(int i=0;i<rate*6 && g.Phase==OfficeEncounter.LiftPhase.BasementButton;i++)Step();
            for(int j=0;j<Difficulty.Defence;j++)
            {
                Step(push:true);
                if(g.Hits!=j+1)throw new System.Exception("Lift push "+j+" at "+rate+" Hz");
                for(int i=1;i<Mathf.CeilToInt(rate*.39f);i++)Step();
            }
            for(int i=0;i<rate*3;i++)Step();
            if(g.Doors!=0 || g.Phase!=OfficeEncounter.LiftPhase.Descend)
                throw new System.Exception("Lift descent "+rate);
        }
    }
}
