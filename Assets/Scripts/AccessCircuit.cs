using Tuning = ClockOut.Difficulty;
using System.Collections.Generic;
using UnityEngine;

namespace ClockOut
{
    // Zero-based row-major storage. A drag can begin at either end of a circuit.
    public sealed class AccessCircuit
    {
        public readonly int Width, Damage;
        public readonly int[] Ends;
        public readonly List<int>[] Wires;
        public int Active {get;private set;}=-1;
        int destination;
        public bool Complete(int i)=>Wires[i].Count>1 && Terminal(Wires[i][^1])==i;
        public bool Powered
        {
            get { for(int i=0;i<Wires.Length;i++)if(!Complete(i))return false;return true; }
        }
        public AccessCircuit(int width=5,int damage=15,int[] ends=null)
        {
            Width=width; Damage=damage;
            Ends=ends??new[]{5,9,10,24,1,13};
            Wires=new List<int>[Ends.Length/2];
            for(int i=0;i<Wires.Length;i++)Wires[i]=new List<int>(width*width);
        }
        public int Terminal(int cell)
        {
            int i=System.Array.IndexOf(Ends,cell);
            return i<0?-1:i/2;
        }
        public void Release()
        {
            if(Active>=0)Wires[Active].Clear();
            Active=-1;
        }
        public void Start(int cell)
        {
            Release();
            int k=System.Array.IndexOf(Ends,cell);
            if(k<0 || Powered)return;
            Active=k/2;
            destination=Ends[k^1];
            Wires[Active].Clear();
            Wires[Active].Add(cell);
        }
        public bool Extend(int cell)
        {
            if(Active<0 || cell<0 || cell>=Width*Width || cell==Damage)return false;
            var path=Wires[Active];
            int prev=path[^1];
            if(Mathf.Abs(prev%Width-cell%Width)+Mathf.Abs(prev/Width-cell/Width)!=1)return false;
            if(path.Count>1 && path[^2]==cell){path.RemoveAt(path.Count-1);return true;}
            if(Terminal(cell)>=0 && cell!=destination)return false;
            foreach(var wire in Wires)if(wire.Contains(cell))return false;
            path.Add(cell);
            if(cell==destination)Active=-1;
            return true;
        }
    }

    public sealed partial class OfficeEncounter
    {
        public enum View { Closed, Circuit, Desk, Pad, Gate, Furniture, Scanner, Reception, Alarm, Relays }
        public View Panel { get;private set; }
        public bool Records=>Section==Area.PrintRoom;
        public const float Extra=4.6f;
        public int DeskIndex=>Mathf.Clamp(Mathf.RoundToInt((Player+5.46f)/4.51f),0,3);
        public static float Station(int i)=>-5.46f+i*4.51f;
        public AccessCircuit Circuit {get;private set;}=Tuning.Wiring();
        internal void RetuneUnstarted(float seconds,int presses)
        {
            if(Engineering && TimeLeft<0)
            {
                Circuit=Tuning.Wiring();
                Limit=seconds*Tuning.TimeBudget;
            }
            // A fault makes the board accessible. After that its state belongs to the player.
            if(InLiftArea && Floor==null && Parking==null && Phase==LiftPhase.Landing &&
                Relays.Changes==0 && !Relays.Solved)Relays=new RelayBoard(false);
            if(Lobby && Pushes==0 && !Broken)RequiredPushes=Tuning.Trolley(presses);
        }
        public readonly ShiftProfile File;
        public float TimeLeft {get;private set;}=-1;
        public float Limit=35*Tuning.TimeBudget;
        public bool Timed=>Engineering && Locked && TimeLeft>=0;
        public bool NearBox=>Engineering && Locked && Mathf.Abs(Player-(ExitX-.94f))<.73f;
        public bool PanelRetry {get;private set;}
        public float Lift {get;private set;}
        public float UnlockedAge {get;private set;}
        public float Denied {get;private set;}
        public int Failures {get;private set;}
        public string Digits {get;private set;}="";
        public bool Searched {get;private set;}
        public bool RegisterRead {get;private set;}
        float startX, anchor;
        bool raised;
        public void Close()
        {
            Panel=View.Closed;
            Turn=0;
            Circuit.Release();
            Digits="";
            raised=false;
            Lift=0;
        }
        public void Inspect()
        {
            if(!CanInspect || Busy || Outcome!=Result.Playing || Panel!=View.Closed)return;
            if(AtDesk)Panel=View.Desk;
            else if(ByFurniture)Panel=View.Furniture;
            else EmptyNotice=1.25f;
        }
        public void Examine(){if(Panel==View.Desk || Panel==View.Furniture || Panel==View.Reception)raised=!raised;}
        public void Key(int k)
        {
            if(Panel!=View.Pad || !Locked || Denied>0)return;
            if(k==10)Digits="";
            else if(k==11 && Digits.Length==4)
            {
                if(Digits==File.access.ToString())Locked=false;
                else
                {
                    Denied=.68f;
                    Digits="";
                    if(++Failures%3==0)Lead.Alarm(Player);
                }
            }
            else if(k>=0 && k<=9 && Digits.Length<4)Digits+=k;
        }
        void Connect()
        {
            Panel=View.Circuit;
            if(TimeLeft>=0)return;
            TimeLeft=Limit;
            PanelRetry=true;
            startX=Local.X;
            anchor=Player;
        }
        void AccessTick(float dt)
        {
            Denied=Mathf.Max(0,Denied-dt);
            GateTick(dt);
            if(Panel==View.Desk || Panel==View.Furniture || Panel==View.Reception)
            {
                Lift=Mathf.MoveTowards(Lift,raised?1:0,dt*2.6f);
                if(Records && Panel==View.Desk && Lift>.9f && DeskIndex==0)RegisterRead=true;
                if(Records && Panel==View.Desk && Lift>.9f && DeskIndex==File.slip && !File.found){File.found=true;File.Save();}
            }
            if(Timed)
            {
                if(Circuit.Powered)Locked=false;
                else TimeLeft=Mathf.Max(0,TimeLeft-dt);
            }
            if(!Locked)
            {
                UnlockedAge+=dt;
                if(UnlockedAge>.54f && Panel!=View.Closed)Close();
            }
        }
    }
}
