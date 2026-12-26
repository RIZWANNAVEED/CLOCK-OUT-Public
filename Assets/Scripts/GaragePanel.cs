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
                if(p.PowerVisible)
                {
                    for(int i=0;i<4;i++)if(keys[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)p.Power(i);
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
                if(p.PowerVisible)
                {
                    for(int i=0;i<5;i++)if(SwitchRect(i).Contains(pt)){p.Power(i);break;}
                }
                else if(p.LockVisible)
                {
                    if(QuitLock.Contains(pt))p.ClosePanel();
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
            TextAt(SwitchRect(4),p.Failed>0?"START FAILED   /   "+p.Available+" LEFT":"START ENGINE",30,Color.white);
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
                TextAt(new Rect(320,309,800,52),"L E V E L    0 8",25,amber);
                TextAt(new Rect(229,374,982,98),"THE ROAD HOME",70,paper);
                return;
            }
            if(p.State==Beat.Arrival)
            {
                Fill(bounds,new Color(0,0,0,Clamp01(1-p.Age*1.65f)));
                PlateText(new Rect(462,170,516,120),"LEVEL 07\nTHE LAST EXIT",38,paper);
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
                if(p.Time>4 && p.Time<10)PlateText(new Rect(410,181,620,53),"Tap DOWN for cover. Watch the gaps.",23,paper);
            }
            if(p.AtWindow && !p.Reduce)Fill(bounds,new Color(.58f,.19f,.056f,.09f*p.Impact));
            if(p.State==Beat.Started && p.Age>8.3f)
                PlateText(new Rect(487,184,466,56),"[Engine switches off]",26,paper);
            if(p.State==Beat.Drive)
                Fill(bounds,new Color(0,0,0,Clamp01((p.Age-4.92f)*1.67f)));
            if(p.State==Beat.EnterCar || p.State==Beat.LeaveCar)
                Fill(bounds,new Color(0,0,0,p.State==Beat.EnterCar?Clamp01((p.Age-1.65f)*3.5f):Clamp01(1-p.Age*3.6f)));
            if(p.Caption.Length>0)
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
