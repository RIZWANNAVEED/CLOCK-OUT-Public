using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // Positions are metres along the walkable lane. A positive depth is inside a side room.
    public struct CrossInput
    {
        public int move,feed,zone,delay,clear,page;
        public bool notes,help,zoom;
        public bool act,low,sprint,brace,pause,back,start,bolt,retry;
        public CrossInput Held()=>new(){move=move,sprint=sprint,brace=brace};
    }

    public sealed partial class CrossingRun
    {
        public enum Beat { Landing, Desk, Plan, Corridor, Rain, Mount, Traverse, Slip, Recover,
            Land, Fracture, Flight, Pull, Bolt, Safe, Capture, Fall, Retry, Complete, Passage }
        public enum Cue { Step, Metal, Splash, Handle, Chime, Latch, Tap, Wind, Crack, Shatter, Slam, Lock, Snarl, Scuff, QuietStep, PackStep }
        public const float Stairs=1.2f, Desk=4.55f, Threshold=11, Copier=13.16f, Stripe=16.25f,
            Pillar=18, Stores=20.35f, Exit=22.66f, Portal=23.65f, BridgeEntry=.92f;
        // The fallen machine is between the hall and the room. Its right end
        // leaves a clear path to the operator side of the upright copier.
        public const float CopyEntry=14.63f, CopyOperator=13.63f, CopySpeaker=14.28f;
        public bool AtExit=>State==Beat.Corridor && Latch>0 && X>=Exit-.39f;
        public bool AtStairs=>Inside && Abs(X-Stairs)<.95f;
        public bool AtDesk=>Abs(X-Desk)<1;
        public bool Watching {get;private set;}
        public bool MonitorOpen=>State==Beat.Plan || Watching;
        public bool Zoomed {get;private set;}
        public float GateOpen=>State==Beat.Passage?SmoothStep(0,1,(Age-.34f)/.52f)*
            (1-SmoothStep(0,1,(Age-1.93f)/.51f)):0;
        bool taught;
        public enum Sheet { None, Route, Guide }
        public Sheet Reading {get;private set;}
        public bool CanRead=>State is not (Beat.Capture or Beat.Fall or Beat.Retry or Beat.Complete);
        public int Page {get;private set;}
        public int Pages=>Max(1,(journal.Count+2)/3);
        readonly System.Collections.Generic.List<string> journal=new(24);
        public string Entry(int row)
        {
            int i=journal.Count-1-3*Page-row;
            return i>=0?journal[i]:"";
        }
        internal void RestoreNotes(CrossingRun prior)
        {
            journal.Clear();
            journal.AddRange(prior.journal);
        }
        void Remember(string text)
        {
            int i=journal.IndexOf(text);
            if(i>=0)journal.RemoveAt(i);
            journal.Add(text);
        }
        public Beat State{get;private set;}
        public int Save{get;private set;}
        public float X{get;private set;}
        public int Side{get;private set;}=1;
        public float Time,Age,Speed,Stride,Crouch;
        public bool Low,Running,LocalRetry;
        public bool Inside=>Save<=Campaign.Console;
        public bool Resting=>State is Beat.Landing or Beat.Desk or Beat.Plan ||
            State==Beat.Rain && !Heavy && Abs(Speed)<.01f && Surface==Floor.Mat && Keeper.Alert<=0;
        public bool Free=>!Watching && Reading==Sheet.None &&
            State is Beat.Landing or Beat.Desk or Beat.Corridor or Beat.Rain or Beat.Traverse or Beat.Flight;
        public bool AtCopier=>State==Beat.Corridor && Abs(X-Copier)<.78f;
        public bool Hidden=>Inside ? Low && (AtCopier || Abs(X-Pillar)<.45f) : BehindPost(X) || InCoverLane && Keeper.depth==1;
        public bool LastChance=>Charges==0 && Latch>0;
        public float HandleAge=99,BarAge=99,CarAge=99;
        public bool CarSeen,ScareSeen;
        public int Charges,Spent,First,Second,Gap=4,Feed=1;
        public float Latch,Delay,Glow,Source;
        public bool Armed=>First!=0 && Second!=0 && Charges>0 && Latch<=0;
        public string Caption;
        float say,steps,scare=-1;
        public System.Action<Cue,float> Play;
        public readonly Watch Near=new(),Far=new(),Keeper=new();
        public Watch Captor;
        public sealed class Watch
        {
            public float x,depth,phase,motion,Alert,interest,last,wait,goal;
            public int face=1,zone;
            public void StepThrough(float target,float dt)
            {
                float before=depth;
                depth=MoveTowards(depth,target,dt);
                motion=MoveTowards(motion,depth==before?0:.7f,dt*5);
                phase=Repeat(phase+Abs(depth-before)*.61f,1);
            }
            public void Walk(float target,float rate,float dt)
            {
                float old=x;
                x=MoveTowards(x,target,rate*dt);
                if(Abs(x-old)>.00001f)face=x>old?1:-1;
                phase=Repeat(phase+Abs(x-old)/1.36f,1);
                motion=MoveTowards(motion,Abs(x-old)>.00001f?1:0,dt*6);
            }
        }
        public CrossingRun(int id,bool ledge=false,bool seen=false,bool passed=false)
        {
            Save=id;CarSeen=seen;ScareSeen=passed || id!=Campaign.Stairs;
            Near.x=12.55f;Near.face=-1;Far.x=20;Far.face=-1;
            Keeper.x=BayCentre;Keeper.depth=1;
            taught=id!=Campaign.Stairs;
            if(id!=Campaign.Stairs)Remember("Stairs blocked. Use the security desk to reach the east wing.");
            Retune();
            switch(id)
            {
                case Campaign.Stairs:X=-1.4f;Go(Beat.Landing);break;
                case Campaign.Console:X=Desk;Go(Beat.Plan);break;
                case Campaign.Bridge:X=ledge?Rail:BridgeEntry;LocalRetry=ledge;Go(Beat.Rain);break;
                case Campaign.Breach:BreakIn();break;
                default:throw new System.ArgumentOutOfRangeException(nameof(id));
            }
        }
        public void Retune()=>Charges=Max(0,Difficulty.Sequences-Spent);
        void Say(string text,float seconds=2.6f){Caption=text;say=seconds;Remember(text);}
        void Fx(Cue cue,float at)=>Play?.Invoke(cue,at);
        void Go(Beat b){State=b;Age=0;Speed=0;Running=false;}
        void Caught(Watch w)
        {
            Captor=w;Delay=Latch=0;Fx(Cue.Snarl,w.x);Go(Beat.Capture);
        }
        public void Tick(float dt,CrossInput cmd)
        {
            if(Reading!=Sheet.None)
            {
                Page=Clamp(Page+cmd.page,0,Pages-1);
                if(cmd.back || cmd.act || cmd.notes || cmd.help)Reading=Sheet.None;
                return;
            }
            if(CanRead && (cmd.notes || cmd.help && MonitorOpen))
            {
                Page=0;Reading=cmd.help?Sheet.Guide:Sheet.Route;return;
            }
            Time+=dt;Age+=dt;say-=dt;
            if(say<=0)Caption=null;
            HandleAge+=dt;CarAge+=dt;BarAge+=dt;Glow=Max(0,Glow-dt);
            if(State==Beat.Retry || State==Beat.Complete)return;
            if(State is Beat.Capture or Beat.Fall)
            {
                if(Age>1.08f)Go(Beat.Retry);
                return;
            }
            if(Free && !InCoverLane && State!=Beat.Traverse && State!=Beat.Flight && cmd.low)Low=!Low;
            Crouch=MoveTowards(Crouch,Low?1:0,dt*4);
            float old=X;
            if(Inside)Booth(dt,cmd);
            else Span(dt,cmd);
            if(State is Beat.Capture or Beat.Fall)return;
            float delta=X-old;
            if(Abs(delta)>1 || !Free)delta=0;
            if(State!=Beat.Safe)Speed=delta/dt;
            if(Abs(delta)>.00001f)
            {
                Side=delta>0?1:-1;
                float distance=Abs(delta);
                Stride=Repeat(Stride+distance/(Running?2.95f:Low?1.02f:1.48f),1);
                steps-=distance;
                if(steps<=0)
                {
                    steps=Running?1.01f:Low?.48f:.69f;
                    var material=Inside?Floor.Mat:Surface;
                    // Audible shoe contacts stay soft even on steel. Surface still drives detection.
                    Fx(Low?Cue.QuietStep:Cue.Step,X);
                    if(State==Beat.Rain)FootNoise(material);
                }
            }
            else Running=false;
        }
        void Move(CrossInput input,float dt,float min,float max)
        {
            Running=input.sprint && !Low;
            X=Clamp(X+Clamp(input.move,-1,1)*dt*(Running?4.1f:Low?.98f:1.78f),min,max);
        }
        void Booth(float dt,CrossInput c)
        {
            if(State==Beat.Passage)
            {
                float previous=X;
                X=Age<.92f?MoveTowards(X,Exit,dt*1.55f):MoveTowards(X,Portal+BridgeEntry,dt*1.84f);
                Stride=Repeat(Stride+Abs(X-previous)/1.48f,1);
                if(previous<Portal-.45f && X>=Portal-.45f || previous<Portal+.38f && X>=Portal+.38f)
                    Fx(Cue.Step,X);
                if(Age>=2.44f)
                {
                    Fx(Cue.Latch,Portal);X-=Portal;Save=Campaign.Bridge;
                    Caption=null;Go(Beat.Rain);
                }
                return;
            }
            if(State==Beat.Landing || !Watching && AtStairs && c.act)
            {
                if(State==Beat.Landing)Move(c,dt,-1.55f,Stairs+.45f);
                if(c.act && AtStairs)
                {
                    BarAge=0;Fx(Cue.Slam,Stairs);
                    Say("Blocked. The evacuation map shows a bridge to the other wing.",4);
                    if(State==Beat.Landing)Go(Beat.Desk);
                    Reading=Sheet.Route;Page=0;
                }
                return;
            }
            if(MonitorOpen)
            {
                if(c.feed>0 && c.feed<=6)Feed=c.feed;
                if(c.zoom)Zoomed=!Zoomed;
                if(c.back)
                {
                    if(Zoomed)Zoomed=false;
                    else if(Watching)Watching=false;
                    else Go(Beat.Desk);
                    return;
                }
            }
            if(State==Beat.Plan)
            {
                if(!CarSeen && (Feed==6 || Age>.8f))
                {
                    CarSeen=true;CarAge=0;Say("That's my car. If I can get downstairs…",3.3f);
                }
                if(!ScareSeen && Feed==5){ScareSeen=true;scare=0;}
                if(c.clear==1)First=0;
                if(c.clear==2)Second=0;
                if(c.zone is >=1 and <=3)
                {
                    if(First==0)First=c.zone;else Second=c.zone;
                    Glow=.52f;Source=Zone(c.zone);Fx(Cue.Tap,X);
                }
                if(c.delay is 2 or 4 or 6)Gap=c.delay;
                if(c.start && Armed)
                {
                    Spent++;Retune();Delay=Gap;Latch=Difficulty.Latch;
                    scare=-1;Go(Beat.Corridor);Watching=true;Zoomed=false;
                    Feed=First==1?1:First==2?2:4;SoundZone(First);
                    Say("Bridge released. Watch the corridor.",1.7f);
                }
            }
            else
            {
                if(!Watching)Move(c,dt,-1.55f,State==Beat.Desk?Threshold-.55f:Exit);
                if(!Watching && AtDesk && c.act)
                {
                    Low=false;Running=false;
                    if(Latch>0)Watching=true;
                    else
                    {
                        if(Charges<=0){Go(Beat.Retry);return;}
                        Save=Campaign.Console;Go(Beat.Plan);Fx(Cue.Tap,X);
                        if(!taught){taught=true;Reading=Sheet.Guide;}
                    }
                }
                if(State==Beat.Corridor)
                {
                    if(Delay>0 && (Delay-=dt)<=0){Delay=0;SoundZone(Second);}
                    if(AtExit && c.act)
                    {
                        Low=false;Side=1;Latch=Delay=0;Go(Beat.Passage);
                        Fx(Cue.Handle,Exit);Caption=null;return;
                    }
                    if(Latch>0 && (Latch-=dt)<=0)
                    {
                        Watching=Zoomed=false;Latch=0;Say(Charges==0?"Power spent. Retry the control room.":"Latch closed. Return to the console.",4);
                        if(Charges==0){Go(Beat.Retry);return;}
                    }
                }
            }
            if(scare>=0)
            {
                if(Near.depth>0)StepIntoBay(Near,false,dt);
                else Near.Walk(Threshold+.22f,1.38f,dt);
                if(Near.x<=Threshold+.23f)
                {
                    if(scare==0){HandleAge=0;Fx(Cue.Handle,Threshold);Say("The lock held.",1.6f);}
                    scare+=dt;
                    if(scare>.92f){scare=-1;Near.face=1;}
                }
            }
            else Guard(Near,false,dt);
            if(State!=Beat.Capture)Guard(Far,true,dt);
        }
        public static float Zone(int n)=>n==1?CopySpeaker:n==2?Stripe:Stores;
        void SoundZone(int n)
        {
            Source=Zone(n);Glow=1;Fx(Cue.Chime,Source);
            if(n!=3)Investigate(Near,n,.28f,15.4f);
            if(n!=1)Investigate(Far,n,.72f,16.5f);
        }
        static void Investigate(Watch w,int zone,float lag,float duration)
        {
            w.goal=zone==1?CopyEntry:Zone(zone);w.zone=zone;w.wait=lag;w.interest=duration;
        }
        void StepIntoBay(Watch w,bool entering,float dt)
        {
            if(w!=Near)
            {
                w.face=entering?1:-1;
                w.StepThrough(entering?1:0,dt);
                return;
            }
            // Round the end before turning toward the machine. Retrace this
            // path if Junction sounds mid-turn, or the guard returns to patrol.
            float old=w.x;
            w.StepThrough(entering?1:0,dt/1.72f);
            w.x=Lerp(CopyEntry,CopyOperator,InverseLerp(.4f,1,w.depth));
            w.phase=Repeat(w.phase+Abs(w.x-old)/1.36f,1);
            w.face=entering && w.depth>.32f && w.depth<.97f?-1:1;
        }
        static bool Between(float a,float b,float p)=>(a-p)*(b-p)<0;
        void Guard(Watch w,bool far,float dt)
        {
            float d=Abs(w.x-X);
            bool lane=State==Beat.Corridor && X>Threshold-.3f && w.depth<.33f;
            bool clear=lane && !Hidden && !Between(w.x,X,Pillar) && !Between(w.x,X,Copier);
            bool seen=clear && d<3.85f*Difficulty.Sight && (d<.67f || (X-w.x)*w.face>0);
            bool heard=lane && Running && d<3.25f;
            if(seen || heard){w.Alert=Min(1,w.Alert+dt*2.6f);w.last=X;}
            else w.Alert=Max(0,w.Alert-dt*.56f);
            // Cover separates the room from Ayaan, never two bodies in the same aisle.
            if((clear || lane && AtCopier) && d<.43f){Caught(w);return;}
            if(w.Alert>.42f)
            {
                if(w.depth>0)StepIntoBay(w,false,dt);
                else w.Walk(Max(Threshold+.1f,w.last),2.45f,dt);
                return;
            }
            if(w.interest>0)
            {
                w.interest-=dt;
                if(w.wait>0){w.wait-=dt;return;}
                if(w.zone!=2 && (w.depth>0 || Abs(w.x-w.goal)<.02f))
                    StepIntoBay(w,true,dt);
                else if(w.depth>0)StepIntoBay(w,false,dt);
                else w.Walk(w.goal,far?1.4f:1.65f,dt);
            }
            else if(w.depth>0)StepIntoBay(w,false,dt);
            else
            {
                float target=far?w.face<0?19.5f:21.26f:w.face<0?11.68f:14.36f;
                w.Walk(target,.68f*Difficulty.Patrol,dt);
                if(Abs(w.x-target)<.01f)w.face*=-1;
            }
        }
    }
}
