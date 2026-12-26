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
            for(int k=0;k<100;k++)
            {
                var b=new RelayBoard(false);
                int n=Count(Solve(b));
                if(n!=b.Minimum || n<Difficulty.RelayMin || n>Difficulty.RelayMax)throw new System.Exception("Difficulty");
            }
            var g=new OfficeEncounter(OfficeEncounter.Area.Lobby);
            for(int i=0;i<420 && g.Outcome==OfficeEncounter.Result.Playing;i++)
                g.Tick(1/60f,1,true,false,false);
            if(g.Outcome!=OfficeEncounter.Result.Caught)throw new System.Exception("Run bypass");
        }
    }
}
