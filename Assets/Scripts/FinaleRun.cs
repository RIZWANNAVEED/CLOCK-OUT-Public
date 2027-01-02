using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public struct HouseInput
    {
        public bool left,right,up,act,held,pause,back,skipLetter;
        public int choice,page;
        public HouseInput Held()=>new(){left=left,right=right,held=held};
    }

    // The downstairs wings meet only through the lounge. Each room has a path
    // starting at its threshold. Door and stair transitions preserve world X.
    public sealed partial class FinaleRun
    {
        public enum Beat { Arrival, Outside, Enter, Hall, Drawer, KeyTaken, TryLatch, Unlock, Room, Search, Return,
            Climb, Pickup, Letter, Grief, Knock, Blocked, Push, Give, Reunion, Reveal, Reach, Collapse, Memory, Stand, Embrace,
            Photo, Black, Promise, Studio, Credits, Complete }
        public enum Site { Living, Kitchen, Drawing, Bath, Guest, Children, Study, Master }
        public static readonly float[] Centres={0,-8,-16,8,16,32,40,48};
        public static readonly string[] Rooms={"TV LOUNGE","KITCHEN","DRAWING ROOM","BATHROOM","GUEST BEDROOM","CHILDREN'S ROOM","STUDY","MASTER BEDROOM"};
        static readonly string[] Replies={"What happened here?","They were here...","We were supposed to leave tomorrow.","[Only the dripping tap]","Nothing...","Where are you, sweetheart?","[The room is empty]"};
        static readonly string[] Visits={"PHOTO","INSPECT","LUGGAGE","INSPECT","INSPECT","TOY","INSPECT","DOOR"};
        public const float Stair=20,Landing=27,Height=4.15f;
        public const float NoteX=46.69f, Grip=46.98f;
        public const int Steps=22, FinalPress=6;
        public int Attempts {get;private set;}
        public bool Read {get;private set;}
        public float Stroke {get;private set;}
        public float Duration=>Attempts switch {1=>.76f,2=>.93f,3=>.84f,4=>.97f,5=>1.04f,_=>1.2f};
        public bool Ready=>State==Beat.Push && !Accented;
        // Both faces of each door have the same world X. Cut only at the open leaf.
        public const float LoungeDoor=5.15f;
        // Left portions of the source plates containing baked, non-interactive doors.
        public static float DoorCrop(Site room)=>room switch
        {
            Site.Kitchen=>2.32f, Site.Drawing=>1.16f, Site.Bath=>1.24f, Site.Guest=>1.02f, _=>0
        };
        public static float RoomOffset(Site room)=>LoungeDoor-DoorCrop(room);
        public float DoorX {get;private set;}
        public bool Crossing=>State is Beat.Unlock or Beat.Return;
        public bool Inside=>State<=Beat.Enter || State is Beat.Room or Beat.Search or Beat.Drawer or Beat.KeyTaken ||
            State==Beat.Unlock && DoorTime>=.99f || State==Beat.Return && DoorTime<.99f;
        public float Passage=>Inside?1:0;
        public float Aperture=>Crossing?S((DoorTime-.53f)/.36f)*(1-S((DoorTime-1.18f)/.32f)):0;
        public float InteriorX=>Room==Site.Living?0:Centre+RoomOffset(Room);
        public float LeftLimit=>Room==Site.Living?-LoungeDoor+.76f:Centre+.76f;
        public float RightLimit=>Room==Site.Living?LoungeDoor-.76f:InteriorX+(Room is Site.Drawing or Site.Study?1.48f:2.1f);
        public bool AtExit=>X<=LeftLimit+.6f || Room==Site.Living && X>=RightLimit-.6f;
        // Cut on the stride across the sill.
        public const float PorchContact=1.48f, ThresholdCut=2.34f;
        public float Entry=>State==Beat.Enter?S(Age/ThresholdCut):State<Beat.Enter?0:1;
        public float PorchSwing=>State==Beat.Enter?S((Age-PorchContact)/.66f):0;
        public float Opening=>State==Beat.Give?S(Age/1.27f):State>Beat.Give?1:0;
        public float StairIndex=>Steps*InverseLerp(Stair,Landing,X);
        int directionThrough;
        float approach;
        public float DoorTime=>Age-approach;

        public Beat State{get;private set;}
        public Site Room{get;private set;}
        public float Age,Time,X,Y,Speed,Stride;
        public int Facing=1,Mask,Unlocked,Save;
        public bool Upstairs,Keys,Learned;
        public float Centre=>Centres[(int)Room];
        public bool GroundDone=>(Mask&31)==31;
        public bool UpperDone=>(Mask&96)==96;
        public bool All=>GroundDone && UpperDone;
        public int Count{get{int sum=0;for(int i=Upstairs?5:0;i<(Upstairs?7:5);i++)sum+=(Mask>>i)&1;return sum;}}
        public bool AtDrawer=>Inside && Room==Site.Living && Abs(X-1.42f)<.9f && !Keys;
        public bool AtPhoto=>Inside && Room==Site.Living && Abs(X+1.35f)<1;
        public bool LeftWing=>!Upstairs && X<0;
        public bool AtStairs=>!Upstairs && X>=Stair-1.1f;
        public int Door
        {
            get
            {
                if(!Upstairs && Abs(Abs(X)-LoungeDoor)<1.15f)return 0;
                for(int i=1;i<Centres.Length;i++)
                    if(Upstairs==(i>=5) && Abs(X-Centres[i])<1.2f)return i;
                return -1;
            }
        }
        public bool AtItem=>Room==Site.Living?AtPhoto:
            Room==Site.Kitchen?Abs(X-InteriorX+.33f)<1.04f:X>=InteriorX+.21f && X<=InteriorX+2.32f;

        public bool Visited(int i)=>(Mask&(1<<i))!=0;
        public string Objective=>State is Beat.Blocked or Beat.Push or Beat.Give?"OPEN THE BEDROOM DOOR":
            Upstairs?(UpperDone?"CHECK THE MASTER BEDROOM":"SEARCH UPSTAIRS"):GroundDone?"SEARCH UPSTAIRS":
            Learned && !Keys?"FIND THE HOUSE KEYS":"FIND YOUR FAMILY";
        public string Action=>State switch
        {
            Beat.Outside=>"ENTER",
            Beat.Drawer=>Age>1.06f?"TAKE KEYS":null,
            Beat.Hall when AtStairs=>GroundDone?"UP":"CHECK",
            Beat.Room when AtDrawer=>"INSPECT",
            Beat.Hall when Door==0=>"TV LOUNGE",
            Beat.Hall when Upstairs && X>NoteX-1.32f && UpperDone=>"READ LETTER",
            Beat.Hall when Door>=1=>(Unlocked&(1<<Door))!=0?"ENTER":"OPEN",
            Beat.Room when AtItem=>Visits[(int)Room],
            Beat.Room when AtExit=>"EXIT ROOM",
            Beat.Letter=>CanContinue?"CONTINUE":"NEXT",
            Beat.Push=>"OPEN",
            _=>null
        };
        bool suggestedUpstairs;
        string remark,second;
        float until;
        public string Line=>State switch
        {
            Beat.Arrival=>Age<2.6f?"I made it...":Age<5.32f?"Why is the door open?":"Something's wrong.",
            Beat.Enter=>Age<2.58f?"I'm home!":"Can anyone hear me?",
            Beat.Search when Room==Site.Children && Age<2.55f=>null,
            Beat.Search=>Replies[(int)Room],
            Beat.Knock=>Age<2.46f?"[Movement behind the bedroom door]":Age<4.8f?"Are you in there?":"It's me!",
            Beat.Blocked=>Age<1.55f?"[The key turns. Something blocks the door.]":Age<4.82f?"No... You can still hear me, can't you?":"Open the door... Please!",
            Beat.Push when Attempts==0=>"[The door won't move]",
            Beat.Give=>"[The door gives way]",
            Beat.Reunion=>Age<2.65f?"Thank God...":"I found you!",
            Beat.Reveal=>Age<2.36f?"No...":"No, no, no...",
            Beat.Embrace when Age>3.5f && Age<6.2f=>"[Ayaan gasps as they bite him.]",
            Beat.Grief when Age>=11 && Age<23=>Age<15?"I came home...":Age<19?"I promised I'd be here.":"I'm sorry.",
            Beat.Memory=>Age>=5.7f && Age<7.6f?"Yeah, I'll talk to him right now.":null,
            Beat.Stand=>Age<3.14f?"It's me.":"I love you.",
            _=>Time<until?remark:null
        };
        public FinaleRun(int save)
        {
            Save=save;
            if(save==Campaign.House)X=-1.24f;
            if(save==Campaign.Finished){Begin(Beat.Complete);return;}
            if(save==Campaign.Upper)
            {
                Upstairs=Keys=Learned=true;Mask=Unlocked=31;X=Landing;Y=Height;Begin(Beat.Hall);
            }
        }
        void Say(string a,string b=null){remark=a;second=b;until=Time+2.9f;}
        void Begin(Beat state){State=state;Age=0;Speed=0;remark=second=null;until=0;start=X;}
        float start;
        static float S(float t)=>SmoothStep(0,1,t);
        void Move(float dt,HouseInput k,float min,float max)
        {
            int direction=(k.right?1:0)-(k.left?1:0);
            float pace=State==Beat.Room?1.48f:Upstairs && X>44?1.69f:2.35f;
            if(State==Beat.Hall)
            {
                float distance=Upstairs?Abs(X-NoteX):Abs(Abs(X)-LoungeDoor);
                if(Door>0)distance=Min(distance,Abs(X-Centres[Door]+1));
                pace=Lerp(1.36f,pace,S(distance/1.26f));
            }
            Speed=MoveTowards(Speed,direction*pace,dt*13);
            float before=X;
            X=Clamp(X+Speed*dt,min,max);
            if(before==X)Speed=0;
            // Brake on the current support leg before turning into the new stride.
            if(Speed!=0)Facing=Speed>0?1:-1;
            else if(direction!=0)Facing=direction;
            Stride=Repeat(Stride+Abs(X-before)/1.48f,1);
        }
        void Travel(float target,float phase,float dt)
        {
            float old=X;X=Lerp(start,target,S(phase));
            Speed=(X-old)/dt;Stride+=Abs(old-X)/1.48f;
        }
        void InspectDoor(int id)
        {
            Room=(Site)id;
            if(id!=0 && !Keys)
            {
                Learned=true;Facing=X>Centre-1.02f?-1:1;
                Begin(Beat.TryLatch);return;
            }
            if(id==7 && !UpperDone){Say("I should check the other rooms first.");return;}
            DoorX=id==0?Sign(X)*LoungeDoor:Centre;
            directionThrough=id==0 && X>0?-1:1;
            Facing=X>(id==7?NoteX-.58f:DoorX-directionThrough*.9f)?-1:1;
            approach=Max(0,Abs(X-DoorX+directionThrough*.9f)*.54f-.38f);
            Begin(id==7?Beat.Pickup:Beat.Unlock);
        }
        void Hall(float dt,HouseInput k)
        {
            // The lounge doorway is the end of each hall. Only the crossing
            // animation may travel beyond it, never directional input.
            if(Upstairs)Move(dt,k,Landing,NoteX-.54f);
            else if(LeftWing)Move(dt,k,-17.6f,-LoungeDoor);
            else Move(dt,k,LoungeDoor,Stair);
            if(AtStairs && (k.up || k.act))
            {
                if(GroundDone){Facing=1;Begin(Beat.Climb);}
                else Say("I need to check every room down here.");
                return;
            }
            if(!k.act)return;
            if(Upstairs && X>NoteX-1.32f)InspectDoor(7);
            else if(Door>=0)InspectDoor(Door);
        }
        // Inputs are edges. Each performance must finish before accepting another.
        public void Tick(float dt,HouseInput k)
        {
            if(Scored){ScoreAt(SongTime+dt,k.act);return;}
            Age+=dt;Time+=dt;
            if(Time>=until && second!=null)Say(second);
            switch(State)
            {
                case Beat.Arrival:if(Age>=8)Begin(Beat.Outside);break;
                case Beat.Outside:if(k.act)Begin(Beat.Enter);break;
                case Beat.Enter:
                    float old=X;
                    X=Lerp(start,-.405f,S(Age/1.38f))+.665f*S((Age-1.95f)/1.08f);
                    Speed=(X-old)/dt;
                    Stride+=Abs(X-old)/1.48f;

                    if(Age>=5.53f)Begin(Beat.Room);break;
                case Beat.Hall:Hall(dt,k);break;
                case Beat.Drawer:
                    if(k.back)Begin(Beat.Room);
                    else if(k.act && Action!=null){Keys=true;Begin(Beat.KeyTaken);Say("[House keys collected]");}break;
                case Beat.KeyTaken:if(Age>1.36f)Begin(Beat.Room);break;
                case Beat.TryLatch:
                    if(Age>.55f)Facing=1;
                    Travel(Centre-1.02f,Age/.72f,dt);
                    if(Age>1.49f)
                    {
                        Begin(Beat.Hall);
                        Say("Locked...","There should be a spare set of keys somewhere.");
                    }
                    break;
                case Beat.Unlock:
                case Beat.Return:
                    float grip=DoorX-directionThrough*.9f;
                    if(DoorTime<.38f)Travel(grip,Age/(.38f+approach),dt);
                    else
                    {
                        Facing=directionThrough;
                        start=grip;
                        Travel(DoorX+directionThrough*.76f,(DoorTime-.62f)/.7f,dt);
                    }
                    if(DoorTime>=1.5f)
                    {
                        bool entering=State==Beat.Unlock;
                        if(entering)Unlocked|=1<<(int)Room;
                        Begin(entering?Beat.Room:Beat.Hall);
                        if(!entering && !Upstairs && GroundDone && !suggestedUpstairs)
                        {
                            suggestedUpstairs=true;
                            Say("They're not down here.","Maybe they're upstairs.");
                        }
                    }
                    break;
                case Beat.Room:
                    Move(dt,k,LeftLimit,RightLimit);
                    if(k.act && AtDrawer){Facing=X>1.42f?-1:1;Begin(Beat.Drawer);return;}
                    if(k.act && AtItem)
                    {
                        Facing=X>InteriorX+(Room==Site.Living?-1.35f:Room==Site.Kitchen?-.33f:Room==Site.Children?.77f:1.29f)?-1:1;
                        Mask|=1<<(int)Room;Begin(Beat.Search);
                    }
                    else if(k.act && AtExit)
                    {
                        DoorX=Room==Site.Living?Sign(X)*LoungeDoor:Centre;
                        directionThrough=Room==Site.Living && X>0?1:-1;
                        approach=0;
                        Begin(Beat.Return);
                    }
                    break;
                case Beat.Search:
                    if(Age>(Room==Site.Children?5.46f:2.86f))Begin(Beat.Room);
                    break;
                case Beat.Climb:
                    if(Age<.84f)Travel(Stair,Age/.84f,dt);
                    else
                    {
                        float u=Clamp01((Age-.84f)/6.6f);
                        X=Lerp(Stair,Landing,u);Y=Height*u;
                        Speed=u<1?(Landing-Stair)/6.6f:0;
                        Stride=StairIndex*.5f;
                    }
                    if(Age>=7.45f){Upstairs=true;Save=Campaign.Upper;Begin(Beat.Hall);}break;
                case Beat.Pickup:
                    Travel(NoteX-.58f,Age/1.06f,dt);
                    if(Age>.95f)Facing=1;
                    if(Age>4.08f)Begin(Beat.Letter);break;
                case Beat.Letter:
                    if(k.skipLetter || k.act && CanContinue){Read=true;Begin(Beat.Grief);}
                    else if(k.page!=0 || k.back)Page=Clamp(Page+(k.back?-1:k.page),0,LastPage);
                    else if(k.act && Page<LastPage)Page++;
                    break;
                case Beat.Credits:if(Age>=11.4f)Begin(Beat.Complete);break;
            }
        }
    }
}
