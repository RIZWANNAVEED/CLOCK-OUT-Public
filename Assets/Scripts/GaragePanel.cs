using Tuning = ClockOut.Difficulty;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using G=ClockOut.OfficeEncounter.Garage;
using Beat=ClockOut.OfficeEncounter.GarageBeat;

namespace ClockOut
{
    sealed partial class AccessDisplay
    {
        const float Pitch=106;
        public static readonly Vector2 Track=new(92,117);
        static readonly Rect QuitLock=new(688,113,200,77),UndoLock=new(688,436,200,80),ResetLock=new(688,535,200,80);
        static readonly Rect PauseGarage=new(1264,28,148,64);
        static readonly string[] devices={"HEADLIGHTS","AIR CONDITIONING","RADIO","CABIN LIGHT"};
        static readonly string[] bays={"B-01","B-02","B-03","B-04","B-05","B-06","B-07","B-08","B-09","B-10","B-11","B-12","B-13","B-14","B-15"};
        static Rect SwitchRect(int i)=>i==4?new Rect(88,594,541,91):new Rect(88,221+i*86,541,78);
        readonly Vector2[] position=new Vector2[ParkingLock.Count];
        ParkingLock lastBoard;
        int dragBlock=-1,pointerId=-1;
        Vector2 origin;
        float drag;
        static Vector2 BlockAt(int index)=>Track+new Vector2(index%5,index/5)*Pitch;
        static Vector2 Project(Vector2 point)
        {
            var a=Screen.safeArea;
            var v=(point-a.center)/Min(a.width/1440,a.height/800);
            return new Vector2(720+v.x,400-v.y);
        }
        public void ReadParking(G p)
        {
            var keys=Keyboard.current;
            if(keys!=null)
            {
                if(keys.qKey.wasPressedThisFrame){p.ClosePanel();dragBlock=pointerId=-1;return;}
                if(p.Inspecting)
                {
                    for(int i=0;i<6;i++)if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)
                    {p.ExamineItem(i);return;}
                }
                if(p.PickingLock)
                {
                    if(keys.leftArrowKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame)p.Guide(-1,0);
                    else if(keys.rightArrowKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame)p.Guide(1,0);
                    else if(keys.upArrowKey.wasPressedThisFrame || keys.wKey.wasPressedThisFrame)p.Guide(0,-1);
                    else if(keys.downArrowKey.wasPressedThisFrame || keys.sKey.wasPressedThisFrame)p.Guide(0,1);
                }
                if(p.Aiming)
                {
                    if(keys.leftArrowKey.wasPressedThisFrame || keys.aKey.wasPressedThisFrame){p.Throw(-1);return;}
                    if(keys.rightArrowKey.wasPressedThisFrame || keys.dKey.wasPressedThisFrame){p.Throw(1);return;}
                }
                if(p.PowerVisible)
                {
                    for(int i=0;i<4;i++)if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)
                    {
                        if(p.Routing)p.Route(i);else p.Power(i);
                        return;
                    }
                    if(keys.enterKey.wasPressedThisFrame)p.Power(4);
                }
                if(p.LockVisible && dragBlock<0)
                {
                    if(keys.zKey.wasPressedThisFrame)p.Bolt.Undo();
                    if(keys.rKey.wasPressedThisFrame)p.Bolt.Reset();
                }
            }
            var screen=Touchscreen.current;
            if(screen!=null)
            {
                foreach(var t in screen.touches)
                {
                    if(!t.press.wasPressedThisFrame && !t.press.isPressed && !t.press.wasReleasedThisFrame)continue;
                    int id=t.touchId.ReadValue();
                    if(pointerId>=0 && pointerId!=id)continue;
                    PointerGarage(p,Project(t.position.ReadValue()),id,t.press.wasPressedThisFrame,t.press.wasReleasedThisFrame);
                    return;
                }
            }
            var m=Mouse.current;
            if(m!=null && (m.leftButton.isPressed || m.leftButton.wasReleasedThisFrame))
                PointerGarage(p,Project(m.position.ReadValue()),0,m.leftButton.wasPressedThisFrame,m.leftButton.wasReleasedThisFrame);
            else pointerId=dragBlock=-1;
        }
        void PointerGarage(G p,Vector2 pt,int id,bool down,bool up)
        {
            if(down)
            {
                pointerId=id;dragBlock=-1;
                if(PauseGarage.Contains(pt)){p.Pause=true;pointerId=-1;return;}
                if(p.Inspecting)
                {
                    pointerId=-1;
                    if(SearchClose.Contains(pt))p.ClosePanel();
                    else if(SearchPhoto.Contains(pt))
                    {
                        var spots=p.Inspection==G.SearchSite.Bag?bagSpots:belongings;
                        Vector2 local=(pt-SearchPhoto.position)/SearchPhoto.width*1536;
                        for(int i=0;i<spots.Length;i++)
                            if(spots[i].Contains(local)){p.ExamineItem(i);break;}
                    }
                    return;
                }
                if(p.PickingLock)
                {
                    if(WireExit.Contains(pt))p.ClosePanel();
                    else if(WireUp.Contains(pt))p.Guide(0,-1);
                    else if(WireDown.Contains(pt))p.Guide(0,1);
                    else if(WireLeft.Contains(pt))p.Guide(-1,0);
                    else if(WireRight.Contains(pt))p.Guide(1,0);
                    else
                    {
                        int x=RoundToInt((pt.x-293)/83),y=RoundToInt((pt.y-243)/83);
                        if(x>=0 && x<7 && y>=0 && y<5)p.Guide(x-p.Tip%7,y-p.Tip/7);
                    }
                    pointerId=-1;return;
                }
                if(p.Aiming)
                {
                    if(Stow.Contains(pt)){p.ClosePanel();pointerId=-1;return;}
                    else if(ThrowLeft.Contains(pt))p.Throw(-1);
                    else if(ThrowRight.Contains(pt))p.Throw(1);
                }
                else if(p.Routing)
                {
                    if(BackToPower.Contains(pt))p.ClosePanel();
                    else if(ConfirmLink.Contains(pt))p.Power(4);
                    else for(int i=0;i<p.Gates;i++)if(CircuitButton(p,i).Contains(pt))p.Route(i);
                }
                else if(p.PowerVisible)
                {
                    for(int i=0;i<5;i++)if(SwitchRect(i).Contains(pt)){p.Power(i);break;}
                }
                else if(p.LockVisible)
                {
                    if(QuitLock.Contains(pt)){p.ClosePanel();pointerId=-1;return;}
                    else if(UndoLock.Contains(pt))p.Bolt.Undo();
                    else if(ResetLock.Contains(pt))p.Bolt.Reset();
                    else
                    {
                        Vector2 d=(pt-Track)/Pitch;
                        if(d.x>=0 && d.x<5 && d.y>=0 && d.y<5)
                        {
                            dragBlock=p.Bolt.At((int)d.x+5*(int)d.y);origin=pt;drag=0;
                        }
                    }
                }
            }
            if(id!=pointerId)return;
            if(dragBlock>=0 && p.LockVisible)
            {
                var delta=(pt-origin)/Pitch;
                float v=ParkingLock.Vertical(dragBlock)?delta.y:delta.x;
                int extent=p.Bolt.Limit(dragBlock,v<0?-5:5);
                drag=Sign(v)*Min(Abs(v),Abs(extent));
                if(up && p.Bolt.Slide(dragBlock,RoundToInt(drag)))p.Cue=G.Sound.Step;
            }
            if(up)pointerId=dragBlock=-1;
        }
        void PlateText(Rect r,string text,int size,Color color)
        {
            Fill(r,new Color(.015f,.035f,.046f,.94f),6);
            TextAt(r,text,size,color);
        }
        static Rect CanvasBounds(float scale)
        {
            Vector2 c=Screen.safeArea.center;
            return new Rect(720-c.x/scale,400-(Screen.height-c.y)/scale,Screen.width/scale,Screen.height/scale);
        }
        static Rect FullPhoto(Rect bounds,Texture2D texture,float zoom=1)
        {
            float k=Max(bounds.width/texture.width,bounds.height/texture.height)*zoom;
            return new Rect(bounds.center-new Vector2(texture.width,texture.height)*(.5f*k),new Vector2(texture.width,texture.height)*k);
        }
        static Rect CircuitButton(G p,int i)
        {
            float span=776f/p.Gates;
            return new Rect(332+i*span,218,span-8,270);
        }
        static readonly Rect ConfirmLink=new(774,558,366,82),BackToPower=new(294,558,295,82);
        static readonly Rect ThrowLeft=new(265,245,304,82),ThrowRight=new(871,245,304,82),Stow=new(620,245,200,82);
        static readonly string[] channels={"A","B","C"};
        static readonly string[] gateKeys={"1","2","3","4"};
        // Pixel coordinates on the 1536 x 1024 inspection stills. Keep the touch
        // conversion tied to the photo, independent of the display safe area.
        static readonly Rect SearchPhoto=new(258,92,924,616),SearchClose=new(990,19,192,63);
        static readonly Rect[] bagSpots={
            new(182,134,298,298),new(486,53,487,448),new(1006,111,372,377),
            new(158,492,316,368),new(486,501,440,405),new(930,490,456,412)
        };
        static readonly Rect[] belongings={
            new(185,13,337,441),new(545,91,318,328),new(919,53,365,358),
            new(77,480,417,363),new(498,424,388,555),new(890,417,548,543)
        };
        Texture2D bagPhoto,guardPhoto;
        void LootGui(G p,Rect bounds)
        {
            bool bag=p.Inspection==G.SearchSite.Bag;
            if(bag && !bagPhoto)bagPhoto=ParkingTexture("BagSearch");
            if(!bag && !guardPhoto)guardPhoto=ParkingTexture("GuardSearch");
            Fill(bounds,new Color(.006f,.013f,.018f,.86f));
            Fill(new Rect(253,87,934,626),steel,6);
            GUI.DrawTexture(SearchPhoto,bag?bagPhoto:guardPhoto);
            Fill(new Rect(258,24,6,54),amber);
            TextAt(new Rect(278,19,692,63),bag?"PARKING   /   OPEN BAG":"PARKING   /   SCATTERED BELONGINGS",27,paper);
            PlateText(SearchClose,"CLOSE   /   Q",23,amber);
            PlateText(new Rect(258,722,924,63),p.Examined<0?
                (Application.isMobilePlatform?"Tap an item to inspect it.":"Select an item   /   1–3 top row   •   4–6 bottom row"):
                p.Observation,25,p.Examined<0?paper:amber);
        }
        static readonly Rect WireExit=new(982,566,236,70),WireUp=new(1044,220,112,92),
            WireDown=new(1044,418,112,92),WireLeft=new(922,319,112,92),WireRight=new(1166,319,112,92);
        static Vector2 Pin(int cell)=>new(293+83*(cell%7),243+83*(cell/7));
        void WireGui(G p)
        {
            Fill(new Rect(116,58,1208,610),new Color(.013f,.029f,.036f,.985f),17);
            Fill(new Rect(157,94,6,55),amber);
            TextAt(new Rect(179,86,1082,48),"B-12    /    DRIVER'S DOOR",32,paper);
            TextAt(new Rect(169,133,1102,46),"Guide the wire through all three brass catches, then reach OUT.",25,paper);
            Fill(new Rect(219,181,648,457),new Color(.46f,.42f,.31f),22);
            Fill(new Rect(222,184,642,451),new Color(.15f,.17f,.18f),19);
            for(int i=0;i<4;i++)
            {
                int x=i%2==0?245:839,y=i<2?207:612;
                Fill(new Rect(x-10,y-10,20,20),ink,10);
                Fill(new Rect(x-8,y-8,16,16),new Color(.39f,.43f,.42f),8);
                Fill(new Rect(x-6,y-2,12,4),ink,2);
            }
            // Brass keyway and the cutaway share the same entry centreline.
            Fill(new Rect(165,369,80,80),amber,40);
            Fill(new Rect(172,376,66,66),steel,33);
            Fill(new Rect(188,384,34,34),ink,17);
            Fill(new Rect(196,403,18,29),ink,3);
            for(int i=0;i<35;i++)
            {
                if(!G.Slot(i))continue;
                var a=Pin(i);
                Fill(new Rect(a.x-32,a.y-32,64,64),ink,12);
                if(i%7<6 && G.Slot(i+1))Fill(new Rect(a.x+29,a.y-13,25,26),ink);
                if(G.Slot(i+7))Fill(new Rect(a.x-13,a.y+29,26,25),ink);
            }
            var last=Pin(14)-new Vector2(146,0);
            Vector2 tip=Vector2.Lerp(Pin(p.PreviousTip),Pin(p.Tip),p.TipProgress);
            for(int i=0;i<p.WireLength;i++)
            {
                var a=Pin(p.WireCell(i));
                if(i==p.WireLength-1 && i>0 && p.PreviousTip==p.WireCell(i-1))a=tip;
                Fill(new Rect(Min(last.x,a.x)-5,Min(last.y,a.y)-5,Abs(last.x-a.x)+10,Abs(last.y-a.y)+10),steel,5);
                Fill(new Rect(Min(last.x,a.x)-3,Min(last.y,a.y)-3,Abs(last.x-a.x)+6,Abs(last.y-a.y)+6),paper,3);
                last=a;
            }
            for(int i=0;i<35;i++)
            {
                int bit=G.CatchAt(i);
                if(bit==0)continue;
                var a=Pin(i);
                Fill(new Rect(a.x-22,a.y-22,44,44),(p.Catches&bit)!=0?mint:amber,22);
                Fill(new Rect(a.x-9,a.y-9,18,18),ink,9);
            }
            TextAt(new Rect(753,381,76,56),"OUT",22,p.Catches==7?mint:paper);
            if(last!=tip)Fill(new Rect(Min(last.x,tip.x)-3,Min(last.y,tip.y)-3,Abs(last.x-tip.x)+6,Abs(last.y-tip.y)+6),paper,3);
            last=tip;
            Fill(new Rect(last.x-13,last.y-13,26,26),paper,13);
            Fill(new Rect(last.x-7,last.y-7,14,14),amber,7);
            void Pad(Rect b,string label){Fill(b,steel,9);TextAt(b,label,26,paper);}
            Pad(WireLeft,"LEFT");Pad(WireRight,"RIGHT");Pad(WireUp,"UP");Pad(WireDown,"DOWN");
            TextAt(new Rect(901,519,397,42),p.Tip==20?"Find the remaining catches":"Arrows  /  WASD",22,amber);
            Pad(WireExit,"BACK   /   Q");
        }
        void CircuitGui(G p)
        {
            Color Signal(int i)=>i==0?amber:i==1?mint:new Color(.65f,.79f,1);
            void Segment(Vector2 a,Vector2 b,float thickness,Color tint)
            {
                var matrix=GUI.matrix;
                Vector2 d=b-a;
                // Compose in the same safe-area coordinate system as the terminals.
                GUI.matrix=matrix*Matrix4x4.TRS(a,Quaternion.Euler(0,0,Atan2(d.y,d.x)*Rad2Deg),Vector3.one);
                Fill(new Rect(-.5f,-thickness*.5f,d.magnitude+1,thickness),tint);
                GUI.matrix=matrix;
            }
            Fill(new Rect(166,58,1108,610),new Color(.011f,.029f,.039f,.975f),15);
            TextAt(new Rect(194,78,1052,52),"B-12     /     STARTER     •     IGNITION LINK",31,paper);
            TextAt(new Rect(185,133,1070,54),"Route A, B and C to their matching sockets. Tap a block to cycle its wires.",24,paper);
            for(int i=0;i<p.Gates;i++)
            {
                Rect b=CircuitButton(p,i);
                Fill(b,new Color(.066f,.121f,.156f),8);
                TextAt(new Rect(b.x,190,b.width,28),gateKeys[i],21,paper);
                for(int row=0;row<3;row++)
                {
                    float y=260+row*93,exit=260+93*G.Cross(p.Selector(i),row);
                    var a=new Vector2(b.x-4,y);var z=new Vector2(b.xMax+4,exit);
                    var l=a+Vector2.right*b.width*.22f;
                    var r=z-Vector2.right*b.width*.22f;
                    Color colour=Signal(p.Channel(i,row));
                    Segment(a,l,7,colour);Segment(l,r,15,ink);Segment(l,r,7,colour);Segment(r,z,7,colour);
                }
            }
            for(int row=0;row<3;row++)
            {
                int goal=p.Signature(row);
                float y=260+93*row;
                PlateText(new Rect(232,y-30,84,60),channels[row],30,Signal(row));
                var socket=new Rect(1114,y-30,84,60);
                PlateText(socket,channels[goal],30,Signal(goal));
                if(p.Channel(p.Gates,row)==goal)Fill(new Rect(1205,y-17,7,34),mint);
            }
            TextAt(new Rect(180,492,1080,59),p.Aligned?"SIGNATURE MATCHED":p.Failed>0?"SIGNAL MISMATCH":
                Tuning.Guided?"Match A and B. A straight block leaves all three lines unchanged.":
                Tuning.Minimal?"IGNITION SIGNAL REQUIRED":"Each block can pass through, swap the upper pair or swap the lower pair.",22,
                p.Aligned?mint:p.Failed>0?red:paper);
            PlateText(BackToPower,"Q    BATTERY",24,paper);
            Fill(ConfirmLink,p.Aligned?new Color(.05f,.29f,.24f):steel,7);
            TextAt(ConfirmLink,"START ENGINE   /   ENTER",24,paper);
        }
        void PowerGui(G p,Rect bounds)
        {
            if(!dashboard)dashboard=ParkingTexture("Ignition");
            bool live=p.State==Beat.Started || p.State==Beat.Besieged;
            float jolt=live?1.25f:p.Failed>0 || p.Age<1.3f?2.1f:0;
            var photo=FullPhoto(bounds,dashboard,1.012f);
            photo.y+=Sin(p.Time*41)*jolt;
            GUI.DrawTexture(photo,dashboard);
            if(!live)
            {
                float dim=(p.Accessories&8)==0?.19f:0;
                if(p.Failed>0)dim+=.1f+.07f*Sin(p.Time*31);
                if(dim>0)Fill(bounds,new Color(.01f,.02f,.025f,dim));
            }
            if(p.Routing){CircuitGui(p);return;}
            if(live)
            {
                PlateText(new Rect(532,370,312,84),"ENGINE   /   ON",30,mint);
                return;
            }
            if(!p.PowerVisible)
            {
                if(!p.Final)PlateText(new Rect(543,359,357,100),"LOW BATTERY",33,red);
                return;
            }
            if(!p.Final)
            {
                Fill(new Rect(62,44,594,664),new Color(.014f,.031f,.039f,.96f),17);
                TextAt(new Rect(91,60,544,41),"BATTERY   /   SIMULATED UNITS",23,paper);
                TextAt(new Rect(90,99,536,47),p.Available+" / 100   AVAILABLE",32,p.Available>=G.Ignition?mint:amber);
                Fill(new Rect(100,153,516,12),steel);
                Fill(new Rect(100,153,516*p.Available/100f,12),p.Available>=G.Ignition?mint:amber);
                Fill(new Rect(100+Mathf.Floor(5.15f*G.Ignition),148,4,22),paper);
                TextAt(new Rect(89,171,538,41),"IGNITION REQUIRES "+G.Ignition+"     /     LOAD "+(100-p.Available),21,paper);
                for(int i=0;i<4;i++)
                {
                    Rect r=SwitchRect(i);bool on=(p.Accessories&(1<<i))!=0;
                    Fill(r,new Color(.095f,.139f,.157f),7);
                    TextAt(new Rect(r.x,r.y,311,r.height),devices[i],24,paper);
                    TextAt(new Rect(r.x+310,r.y,99,r.height),G.Watts[i].ToString(),27,paper);
                    Rect track=new Rect(r.xMax-117,r.y+16,98,46);
                    Fill(track,on?amber:Color.gray,23);
                    Fill(new Rect(track.x+(on?58:5),track.y+5,36,36),ink,18);
                    TextAt(new Rect(track.x+(on?3:37),track.y,58,46),on?"ON":"OFF",19,ink);
                }
            }
            else PlateText(new Rect(88,511,541,72),"DOORS LOCKED    /    IGNITION READY",22,mint);
            Fill(SwitchRect(4),p.Failed>0?new Color(.35f,.066f,.033f):new Color(.048f,.235f,.23f),8);
            TextAt(SwitchRect(4),p.Failed>0?"START FAILED   /   "+p.Available+" LEFT":p.Final?"START ENGINE + LIGHTS":"IGNITION LINK",30,Color.white);
        }
        void LockGui(G p)
        {
            var b=p.Bolt;
            bool init=b!=lastBoard;
            lastBoard=b;
            var frame=new Rect(38,20,882,654);
            GUI.DrawTextureWithTexCoords(frame,metal,new Rect(0,0,.5f,1));
            Fill(frame,new Color(.008f,.018f,.027f,.35f),8);
            TextAt(new Rect(68,38,576,59),b.Released?"LOCK RELEASED":"GATE LOCK JAMMED",35,b.Released?mint:amber);
            Fill(new Rect(708,53,23,23),b.Released?mint:red,12);
            TextAt(new Rect(738,36,161,56),b.Released?"OPEN":"LOCKED",24,paper);
            Fill(new Rect(Track.x-8,Track.y-8,546,546),new Color(.006f,.012f,.015f,.92f),6);
            for(int i=0;i<25;i++)
            {
                Vector2 pos=BlockAt(i);
                var tile=new Rect(pos+Vector2.one*3,Vector2.one*(Pitch-6));
                Fill(tile,new Color(.107f,.133f,.142f),6);
                Fill(new Rect(pos.x+8,pos.y+49,90,7),ink,3);
                if(i==0 || i==24)
                {
                    Fill(tile,ink,8);
                    Fill(new Rect(pos.x+21,pos.y+21,64,64),steel,32);
                    Fill(new Rect(pos.x+34,pos.y+34,38,38),ink,19);
                    Fill(new Rect(pos.x+40,pos.y+40,26,26),Color.gray,13);
                }
            }
            Fill(new Rect(620,338,48,88),b.Released?mint:amber,4);
            TextAt(new Rect(620,338,48,88),"▶",28,ink);
            for(int i=0;i<ParkingLock.Count;i++)
            {
                bool vertical=ParkingLock.Vertical(i);
                var axis=vertical?Vector2.up:Vector2.right;
                var goal=BlockAt(b.Cell(i));
                if(i==dragBlock)goal+=axis*drag*Pitch;
                position[i]=init || dragBlock==i?goal:Vector2.Lerp(position[i],goal,1-Exp(-24*UnityEngine.Time.unscaledDeltaTime));
                Rect r=new Rect(position[i]+Vector2.one*5,Vector2.one*(Pitch-10)+axis*Pitch);
                Fill(new Rect(r.x-3,r.y-3,r.width+6,r.height+7),Color.black,9);
                GUI.DrawTextureWithTexCoords(r,metal,new Rect(.501f,0,.498f,1));
                Fill(r,i==0?new Color(.9f,.41f,.046f,.72f):new Color(.04f,.11f,.13f,.32f),6);
                if(i==0)
                {
                    Fill(new Rect(r.x+23,r.y+27,r.width-46,42),ink,5);
                    TextAt(r,"BOLT   >",26,amber);
                }
                else for(int n=-2;n<=2;n++)
                    Fill(vertical?new Rect(r.center.x-27,r.center.y+9*n,54,4):new Rect(r.center.x+9*n,r.center.y-27,4,54),ink,2);
            }
            PlateText(QuitLock,"CLOSE",25,paper);
            TextAt(new Rect(679,205,224,200),Tuning.Guided?"Slide the bolt right.\nClear both vertical tracks first.":Tuning.Minimal?"MANUAL RELEASE\n\nBOLT   →":"MANUAL RELEASE\n\nSlide the bolt to the right.\nDrag along each track.",23,paper);
            PlateText(UndoLock,"UNDO",25,paper);
            PlateText(ResetLock,"RESET",25,paper);
        }

        void ParkingGui(OfficeEncounter game,float scale)
        {
            G p=game.Parking;
            Rect bounds=CanvasBounds(scale);
            bool dash=p.State==Beat.Dashboard || p.State==Beat.Started && p.Age<2.25f || p.State==Beat.Besieged && p.Age<1.1f;
            if(p.Inspecting)LootGui(p,bounds);
            if(p.PickingLock)WireGui(p);
            if(dash)PowerGui(p,bounds);
            if(p.LockVisible || p.State==Beat.Opening && p.Age<.52f)LockGui(p);
            if(p.State==Beat.Street)
            {
                if(!city)city=ParkingTexture("Road");
                GUI.DrawTexture(FullPhoto(bounds,city,1+.054f*SmoothStep(0,1,p.Age/6)),city);
                Fill(bounds,new Color(0,0,0,Max(1-p.Age*2,Clamp01(p.Age-5))));
            }
            if(p.State==Beat.Next)
            {
                Fill(bounds,Color.black);
                TextAt(new Rect(320,309,800,52),"L E V E L    0 9",25,amber);
                TextAt(new Rect(229,374,982,98),"THE ROAD HOME",70,paper);
                return;
            }
            if(p.State==Beat.Arrival)
            {
                Fill(bounds,new Color(0,0,0,Clamp01(1-p.Age*1.65f)));
                PlateText(new Rect(462,170,516,120),"LEVEL "+Campaign.Number(11)+"\nTHE LAST EXIT",38,paper);
            }
            if(p.Free || p.State==Beat.Arrival)
            {
                var cam=Camera.main;
                int centre=RoundToInt((game.Player-3)/6);
                for(int i=Max(0,centre-2);i<=Min(14,centre+2);i++)
                {
                    var pt=Project(cam.WorldToScreenPoint(new Vector3(G.Bay(i),.59f,0)));
                    if(pt.x<25 || pt.x>1415)continue;
                    var r=new Rect(pt.x-61,pt.y-25,122,50);
                    Fill(r,ink,4);
                    Fill(new Rect(r.x,r.y,6,50),amber);
                    TextAt(r,bays[i],27,paper);
                }
                if(p.Action=="PICK UP")PlateText(new Rect(435,104,570,56),"PICK UP   /   METAL WHEEL TRIM",23,paper);
                else if(p.Time>4 && p.Time<10)PlateText(new Rect(410,104,620,53),"Tap DOWN for cover. Watch the gaps.",23,paper);
            }
            if(p.Aiming)
            {
                PlateText(new Rect(458,163,524,60),"THROW THE TRIM    /    A or D",24,paper);
                PlateText(ThrowLeft,"<   THROW LEFT",24,p.CanThrow(-1)?amber:Color.gray);
                PlateText(ThrowRight,"THROW RIGHT   >",24,p.CanThrow(1)?amber:Color.gray);
                PlateText(Stow,"Q   KEEP",22,paper);
                for(int dir=-1;dir<=1;dir+=2)
                    if(p.CanThrow(dir))
                    {
                        var dest=Project(Camera.main.WorldToScreenPoint(new Vector3(p.AimPoint(dir),-3.18f,0)));
                        Fill(new Rect(dest.x-38,dest.y,76,7),amber,3);
                    }
            }
            if(p.Ring>0)
            {
                var hit=Project(Camera.main.WorldToScreenPoint(new Vector3(p.Landing,-3.21f,0)));
                float width=100*(1.5f-p.Ring);
                Fill(new Rect(hit.x-width*.5f,hit.y,width,5),new Color(1,.7f,.38f,p.Ring*.55f),2);
            }
            if(p.State==Beat.Booth && p.Age<.82f && p.HasPass)
            {
                var reader=Project(Camera.main.WorldToScreenPoint(new Vector3(G.Booth+1.13f,-.77f,0)));
                float offset=SmoothStep(-44,40,p.Age/.72f);
                Fill(new Rect(reader.x-34,reader.y+offset,68,39),paper,5);
                Fill(new Rect(reader.x-34,reader.y+offset+6,68,9),ink);
                Fill(new Rect(reader.x+6,reader.y+offset+20,19,12),steel);
                PlateText(new Rect(504,107,432,59),p.Age<.35f?"READING SECURITY ID":"ACCESS GRANTED",24,p.Age<.35f?paper:mint);
            }
            if(p.AtWindow && !p.Reduce)Fill(bounds,new Color(.58f,.19f,.056f,.09f*p.Impact));
            if(p.State==Beat.Started && p.Age>8.3f)
                PlateText(new Rect(487,184,466,56),"[Engine switches off]",26,paper);
            if(p.State==Beat.Drive)
                Fill(bounds,new Color(0,0,0,Clamp01((p.Age-4.92f)*1.67f)));
            if(p.State==Beat.EnterCar || p.State==Beat.LeaveCar)
                Fill(bounds,new Color(0,0,0,p.State==Beat.EnterCar?Clamp01((p.Age-1.65f)*3.5f):Clamp01(1-p.Age*3.6f)));
            if(p.Caption.Length>0 && p.Opacity>.04f)
            {
                var sub=p.Free?new Rect(346,635,724,81):new Rect(268,708,904,79);
                var c=GUI.color;GUI.color=new Color(1,1,1,p.Opacity);
                PlateText(sub,p.Caption,26,Color.white);
                GUI.color=c;
            }
            if(!p.Free)PlateText(PauseGarage,"PAUSE",22,paper);
        }
    }
}
