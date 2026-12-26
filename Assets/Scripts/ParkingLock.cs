using Tuning = ClockOut.Difficulty;
using System.Collections.Generic;
using UnityEngine;

namespace ClockOut
{
    // Origin is the top-left. Every slider occupies two cells. The pins are fixed at 0 and 24.
    public sealed class ParkingLock
    {
        static readonly int[] Start={10,13,1,9,3,21,16,2};
        public const int Count=8;
        readonly int[] cell=new int[Count];
        readonly Stack<(int piece,int from)> history=new();
        public int Moves=>history.Count;
        public int Cell(int piece)=>cell[piece];
        public static bool Vertical(int piece)=>piece==1 || piece==2 || piece==3 || piece==7;
        public bool Released=>cell[0]==13;
        public ParkingLock()=>Reset();
        public void Reset()
        {
            Tuning.ResetLock(Start,cell);
            history.Clear();
        }
        public void Undo()
        {
            if(history.Count==0 || Released)return;
            var last=history.Pop();
            cell[last.piece]=last.from;
        }
        public int At(int index)
        {
            if(index==0 || index==24)return -2;
            for(int i=0;i<Count;i++)
                if(index==cell[i] || index==cell[i]+(Vertical(i)?5:1))return i;
            return -1;
        }
        // Sweep every intervening cell, even when a touch crosses the board in a single frame.
        public int Limit(int piece,int delta)
        {
            int sign=delta>0?1:-1;
            int step=Vertical(piece)?5:1;
            int origin=cell[piece];
            int moved=0;
            while(moved!=delta)
            {
                int edge=origin+step*(moved+sign+(sign>0?1:0));
                if(edge<0 || edge>=25 || step==1 && edge/5!=origin/5 || At(edge)!=-1)break;
                moved+=sign;
            }
            return moved;
        }
        public bool Slide(int piece,int delta)
        {
            if(Released || piece<0 || piece>=Count || delta==0 || Limit(piece,delta)!=delta)return false;
            history.Push((piece,cell[piece]));
            cell[piece]+=delta*(Vertical(piece)?5:1);
            return true;
        }
    }
}
