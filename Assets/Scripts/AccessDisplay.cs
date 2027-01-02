using Tuning = ClockOut.Difficulty;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
using View=ClockOut.OfficeEncounter.View;

namespace ClockOut
{
    // Place the circuit opposite the doorway to keep the final approach visible.
    sealed partial class AccessDisplay
    {
        readonly Texture2D atlas=Resources.Load<Texture2D>("AccessKit");
        readonly AudioSource fx,heart;
        readonly AudioClip click=Resources.Load<AudioClip>("Relay");
        readonly SpriteRenderer box,led,cover;
        readonly Sprite[] art=new Sprite[12];
        float swing;
        readonly SpriteRenderer[] marks=new SpriteRenderer[4];
        readonly Color steel=new(.19f,.235f,.25f), ink=new(.038f,.061f,.078f),
            paper=new(.91f,.89f,.8f),amber=new(1,.74f,.31f),mint=new(.28f,1,.58f),red=new(1,.29f,.21f);
        readonly Color[] colors={new(.12f,.93f,.52f),new(.18f,.61f,1),new(1,.22f,.18f),new(1,.79f,.10f)};
        readonly string[] names={"NIGHT SUPERVISOR","HAMZA   /   OPERATIONS","BILAL   /   ACCOUNTS","SARA   /   RECORDS"};
        readonly string[] clues={"","Hamza at operations","Bilal at accounts","Sara in records"};
        static string SlipTitle => Tuning.Guided?"TONIGHT'S DOOR CODE":Tuning.Minimal?"NIGHT SHIFT   /   CURRENT":"ELECTRICAL ROOM ACCESS";
        static string SlipDigits(int code) => Tuning.Minimal?$"B  {code%100:00}    /    A  {code/100:00}":code.ToString();
        readonly string[] verbs={"Open duty register","Lift keyboard","Move coffee mug","Open folder"};
        GUIStyle label;
        float nextGrowl,slide;
        int misses,prop=-1;
        bool success;
        Vector2 last;
        float segmentAt;
        int segmentWire=-1;
        bool firstBoardDone;
        public AccessDisplay(GameObject parent)
        {
            fx=parent.AddComponent<AudioSource>();
            heart=parent.AddComponent<AudioSource>();
            heart.clip=Resources.Load<AudioClip>("Pulse");
            heart.loop=true;
            SpriteRenderer Part(string name,int order)
            {
                var r=new GameObject(name,typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                r.transform.SetParent(parent.transform,false);
                r.sortingOrder=order;
                return r;
            }
            for(int i=0;i<9;i++)
            {
                var uv=UV(i);
                art[i]=Sprite.Create(atlas,new Rect(uv.x*atlas.width,uv.y*atlas.height,uv.width*atlas.width,uv.height*atlas.height),Vector2.one*.5f,atlas.width/3f,0,SpriteMeshType.FullRect);
            }
            art[9]=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,2,2),Vector2.one*.5f,40);
            BuildGate(Part);
            box=Part("Security interlock",1);
            // Reuse the steel face and handle from the existing hinged cabinet.
            // Keep the right half fixed as the lid turns about the left jamb.
            Sprite Crop(float x,float y,float w,float h,float pivot)
            {
                float u=atlas.width/1254f,v=atlas.height/1254f;
                return Sprite.Create(atlas,new Rect((836+x)*u,y*v,w*u,h*v),
                    new Vector2(pivot,.5f),418*u,0,SpriteMeshType.FullRect);
            }
            art[10]=Crop(137,0,281,418,72f/281);
            art[11]=Crop(30,57,100,311,1);
            cover=Part("Interlock lid",2);
            cover.sprite=art[11];
            cover.transform.SetParent(box.transform,false);
            cover.transform.localPosition=new Vector3(-.157f,.005f,0);
            led=Part("Lock state",2);
            led.sprite=art[9];
            for(int i=0;i<4;i++)
            {
                var m=marks[i]=Part(names[i],3);
                m.sprite=art[i];
                m.transform.position=new Vector3(OfficeEncounter.Station(i)+.79f,-1.89f,0);
                m.transform.localScale=Vector3.one*(i==1?.54f:.29f);
                m.color=new Color(.62f,.76f,.84f);
            }
        }
        public void Dispose(){ReleaseGarage();ReleaseLift();if(cutout)Object.Destroy(cutout);if(grounding)Object.Destroy(grounding);foreach(var sprite in objects)if(sprite)Object.Destroy(sprite);foreach(var sprite in tools)Object.Destroy(sprite);foreach(var sprite in art)Object.Destroy(sprite);}
        public void Reset(OfficeEncounter g)
        {
            ResetGate(g);
            box.enabled=led.enabled=g.Locked && !g.Power && !g.Lobby;
            box.sprite=art[g.Engineering?10:5];
            swing=0;
            cover.enabled=g.Engineering;
            cover.transform.localScale=new Vector3(-2.47f,1.08f,1);
            led.sortingOrder=g.Engineering?3:2;
            box.transform.localScale=Vector3.one*(g.Engineering?.76f:.5f);
            box.transform.position=new Vector3(g.ExitX-1.39f,-1.18f,0);
            led.transform.position=box.transform.position+new Vector3(.08f,g.Engineering?.24f:.21f,0);
            led.color=red;
            firstBoardDone=false;
            success=false;
            nextGrowl=misses=0;
            heart.Stop();fx.Stop();
        }
        public void Pause(bool held)
        {
            if(bell){if(held)bell.Pause();else bell.UnPause();}
            if(motor && motor.gameObject.activeInHierarchy){if(held)motor.Pause();else motor.UnPause();}
            if(held){heart.Pause();fx.Pause();}
            else {heart.UnPause();fx.UnPause();}
        }
        static Rect UV(int i)=>new(i%3/3f,(2-i/3)/3f,1f/3,1f/3);
        public void Update(OfficeEncounter g,float dt,float gain)
        {
            fx.volume=gain;
            if(g.BoxOpen && swing<1)
            {
                if(swing==0 && dt>0)fx.PlayOneShot(latch,.22f);
                swing=Min(1,swing+dt/.32f);
                cover.transform.localScale=new Vector3(-2.47f*Cos(swing*2.08f),1.08f,1);
                if(swing>=1){box.sprite=art[8];cover.enabled=false;}
            }
            if(g.BoardNumber==2 && !firstBoardDone)
            {
                firstBoardDone=true;
                segmentWire=-1;
                fx.PlayOneShot(click,.65f);
            }
            if(g.Power)AnimateGate(g);
            if(g.Lobby)LobbyFrame(g);
            if(g.InLiftArea)LiftAudio(g);
            if(g.UnlockedAge>0 && !success){success=true;led.color=mint;fx.PlayOneShot((g.Power || g.Lobby)?latch:click,g.Lobby?.46f:1);}
            if(misses!=g.Failures)
            {
                misses=g.Failures;
                fx.PlayOneShot(Resources.Load<AudioClip>("Workday/Disconnect"),misses%3==0?1:.54f);
            }
            // Lobby patrols have their own contact sounds, including during drawer and dial input.
            bool danger=!g.Lobby && !g.InLiftArea && g.Outcome==OfficeEncounter.Result.Playing && (g.Timed || g.Panel!=View.Closed && g.Locked);
            float near=g.Timed?1-g.TimeLeft/g.Limit:1-Clamp01(Abs(g.Player-g.Nearest.X)/8);
            if(!danger || near<.4f){if(heart.isPlaying)heart.Stop();}
            else
            {
                heart.volume=gain*near;
                heart.pitch=.85f+.5f*near;
                if(!heart.isPlaying)heart.Play();
            }
            // Real patrol contacts continue while inspecting. Avoid a second recorded patrol.
            if(danger && near>.42f && g.Elapsed>=nextGrowl)
            {
                nextGrowl=g.Elapsed+4;
                fx.PlayOneShot(Resources.Load<AudioClip>("Workday/Growl"),near*.69f);
                if(near>.7f)fx.PlayOneShot(Resources.Load<AudioClip>("Workday/Breath"),.6f);
            }
            if(g.Panel==View.Closed){prop=-1;slide=0;}
            if(g.Locked && (g.NearBox || g.AtDoor))
                led.transform.localScale=Vector3.one*(1.7f+.45f*Sin(g.Elapsed*4));
            else led.transform.localScale=Vector3.one;
            if(g.Panel!=View.Closed)slide=MoveTowards(slide,prop<0?0:1,dt*4);
        }

        static Rect Sheet(bool circuit)
        {
            Rect a=Screen.safeArea;
            float s=Min(a.height/800,a.width/940);
            return new Rect(circuit?a.xMin:a.xMax-756*s,Screen.height-a.center.y-400*s,756*s,800*s);
        }
        public static Vector2 ScreenPoint(Vector2 local,bool wire)
        {
            var a=Sheet(wire);
            var p=a.position+local*(a.height/800);
            return new Vector2(p.x,Screen.height-p.y);
        }
        void TryBox(OfficeEncounter g)
        {
            g.TryOpenBox();
            if(g.LockboxOpen)fx.PlayOneShot(latch,.55f);
        }
        public bool Read(OfficeEncounter g)
        {
            if(Keyboard.current?.escapeKey.wasPressedThisFrame==true)return true;
            var keys=Keyboard.current;
            if(g.Power && g.Panel==View.Desk && keys!=null && (keys.eKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame))
            {
                if(g.KeyVisible || g.BoxKeyVisible){g.TakeKey();fx.PlayOneShot(click);}
                else if(g.BoxVisible && !g.LockboxOpen)TryBox(g);
                else if(g.Lift==0)g.Examine();
                return false;
            }
            if(g.Panel==View.Reception && keys!=null && (keys.eKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame))
            {
                if(g.DrawerKey)g.TakeKey();
                else if(g.Lift==0)g.Examine();
                return false;
            }
            var t=Touchscreen.current?.primaryTouch;
            var m=Mouse.current;
            bool touch=t!=null && (t.press.isPressed||t.press.wasReleasedThisFrame||t.press.wasPressedThisFrame);
            if(!touch && m==null)return false;
            var button=touch?t.press:m.leftButton;
            var p=touch?t.position.ReadValue():m.position.ReadValue();
            Rect a=Sheet(OnLeft(g));
            p=(new Vector2(p.x,Screen.height-p.y)-a.position)*(800/a.height);
            bool down=button.wasPressedThisFrame;
            if(p.x<0 || p.x>756 || p.y<0 || p.y>800){if(g.Panel!=View.Circuit)return false;}
            if(down && p.y>=0 && p.y<100 && p.x>=470 && p.x<605)return true;
            if(down && p.y>=0 && p.y<100 && p.x>=605 && p.x<=756){g.Close();return false;}
            if(g.Panel==View.Circuit)
            {
                if(down){last=p;g.Circuit.Start(g.Circuit.Cell(p));}
                if((button.isPressed||button.wasReleasedThisFrame) && g.Circuit.Active>=0)
                {
                    int n=Clamp(CeilToInt(Vector2.Distance(last,p)/22),1,48);
                    for(int i=1;i<=n;i++)
                    {
                        int active=g.Circuit.Active;
                        if(!g.Circuit.Extend(g.Circuit.Cell(Vector2.Lerp(last,p,(float)i/n))))continue;
                        segmentAt=g.Elapsed;
                        segmentWire=active;
                    }
                }
                if(!button.isPressed)g.Circuit.Release();
                last=p;
            }
            if(down && g.Panel==View.Relays)
            {
                if(RelayRect(10).Contains(p))g.Relays.Hint=!g.Relays.Hint;
                for(int i=0;i<10;i++)
                {
                    if(!RelayRect(i).Contains(p))continue;
                    g.Relays.Press(i);
                    // LiftAudio plays the same relay click when the circuit becomes Ready.
                    if(!g.Relays.Solved)fx.PlayOneShot(click);
                    break;
                }
            }
            if(down && g.Panel==View.Alarm && PressZone.Contains(p))g.Wind();
            if(down && g.Panel==View.Reception && p.y>130 && p.y<670 && p.x>50 && p.x<700)
            {
                if(g.DrawerKey && DrawerHit.Contains(p))g.TakeKey();else g.Examine();
                return false;
            }
            if(down && g.Panel==View.Pad)
                for(int j=0;j<12;j++)if(KeyRect(j).Contains(p))g.Key(j==9?10:j==10?0:j==11?11:j+1);
            if(down && (g.Panel==View.Desk || g.Panel==View.Furniture) && p.y>110 && p.y<722)
            {
                if(g.BoxVisible && !g.LockboxOpen && BoxHit.Contains(p)){TryBox(g);return false;}
                if((g.BoxKeyVisible || g.KeyVisible) && KeyHit.Contains(p)){g.TakeKey();fx.PlayOneShot(click);return false;}
                if(g.Power || g.Panel==View.Furniture){if(p.x>=495)prop=prop>=0?-1:p.y<412?0:1;else g.Examine();return false;}
            }
            if(down && g.Panel==View.Desk && p.y>110 && p.y<722)
            {
                if(p.x<495){g.Examine();fx.PlayOneShot(click,.26f);}
                else prop=prop>=0?-1:p.y<412?0:1;
            }
            return false;
        }
        static Rect KeyRect(int j)=>new(108+j%3*179,288+j/3*103,168,94);
        void Fill(Rect r,Color c,float radius=0)=>GUI.DrawTexture(r,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,c,0,radius);
        void TextAt(Rect r,string s,int size,Color c)
        {
            label.fontSize=size;
            label.normal.textColor=c;
            GUI.Label(r,s,label);
        }
        void Photo(Rect r,int index)
        {
            GUI.DrawTextureWithTexCoords(r,atlas,UV(index));
        }
        public void Draw(OfficeEncounter g)
        {
            if((g.HasKey || g.HasBoxKey) && g.Panel==View.Closed && g.Outcome==OfficeEncounter.Result.Playing)Inventory(g.HasBoxKey);
            if(g.Panel==View.Closed || g.Outcome!=OfficeEncounter.Result.Playing)return;
            label??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,wordWrap=true};
            var old=GUI.matrix;
            var area=Sheet(OnLeft(g));
            GUI.matrix=Matrix4x4.TRS(area.position,Quaternion.identity,Vector3.one*(area.height/800));
            Fill(new Rect(15,14,726,772),steel,16);
            Fill(new Rect(19,18,718,764),ink,14);
            for(int j=0;j<8;j++)Fill(new Rect(26,24+j*94,704,94),Color.Lerp(steel,ink,.55f+j*.06f));
            Fill(new Rect(30,30,696,68),steel,7);
            bool wire=g.Panel==View.Circuit,desk=g.Panel==View.Desk;
            TextAt(new Rect(44,31,415,65),g.InLiftArea?"ELEVATOR CALL CIRCUIT":g.Lobby?g.Panel==View.Alarm?"MECHANICAL ALARM":g.Panel==View.Reception?"RECEPTION":"MAIN ENTRANCE":wire?g.DoublePanel?g.BoardNumber==1?"E–12    /    BOARD 1 OF 2":"E–12    /    BOARD 2 OF 2":"E–12    /    POWER ROUTING":g.Panel==View.Furniture?"OFFICE STORAGE":g.Power?desk?stations[g.DeskIndex]:"SERVICE GATE":desk?names[g.DeskIndex]:"B–02    /    ACCESS CONTROL",23,paper);
            TextAt(new Rect(470,30,135,68),"PAUSE",22,paper);
            Fill(new Rect(607,32,115,64),ink,6);
            TextAt(new Rect(607,30,115,68),g.Panel==View.Gate && g.HasKey?"CANCEL":"CLOSE",23,amber);
            if(g.InLiftArea)RelayPanel(g);
            else if(wire)Board(g);
            else if(g.Panel==View.Gate)LockView(g);
            else if(g.Lobby)LobbyPanel(g);
            else if(g.Power || g.Panel==View.Furniture)SearchView(g);
            else if(desk)Inspect(g);
            else Pad(g);
            float proximity=Abs(g.Player-g.Nearest.X);
            bool danger=wire?g.TimeLeft<10:proximity<4 || g.Chase;
            string notice=wire?"WALKER    /    "+CeilToInt(g.TimeLeft)+" s    /    "+(g.TimeLeft<5?"IMMINENT":danger?"CLOSE":"APPROACHING"):
                g.Chase?"SPOTTED   /   CLOSE AND RUN":danger?"FOOTSTEPS NEARBY":"PATROL   /   "+proximity.ToString("0.0")+" m";
            if(g.InLiftArea)notice=g.Relays.Solved?"CALL CIRCUIT RESTORED":g.Relays.Hint?g.Relays.Guidance:"Turn all nine relays green.";
            else if(!g.Locked && !desk)notice="POWER ON    /    UNLOCKED";
            TextAt(new Rect(28,719,700,57),notice,27,!g.Locked&&!desk?mint:danger?red:amber);
            GUI.matrix=old;
        }
        static readonly string[] circuitLabels={"A","B","C","D"};
        void Board(OfficeEncounter g)
        {
            var c=g.Circuit;
            for(int j=0;j<5;j++)
            {
                for(int k=0;k<2;k++)
                {
                    float x=k==0?36:674;
                    Fill(new Rect(x,168+j*114,40,46),steel,7);
                    Fill(new Rect(x+7,178+j*114,26,26),Color.black,13);
                    Fill(new Rect(x+10,189+j*114,20,4),paper);
                }
            }
            TextAt(new Rect(32,98,684,39),Tuning.Guided?"CONNECT EACH ROW STRAIGHT ACROSS":g.DoublePanel?g.BoardNumber==1?"CONNECT THREE PAIRS    /    NO CROSSINGS":"BOARD 1 ONLINE    /    CONNECT FOUR PAIRS":"DRAG BETWEEN MATCHING CONTACTS    /    NO CROSSINGS",19,paper);
            Vector2 Center(int i)=>c.Center(i);
            float cell=c.Pitch-4;
            void Dot(Vector2 p,float r,Color col)=>Fill(new Rect(p.x-r,p.y-r,r*2,r*2),col,r);
            for(int i=0;i<c.Width*c.Width;i++)
            {
                var p=Center(i);
                float left=p.x-cell/2,top=p.y-cell/2;
                Fill(new Rect(left,top,cell,cell),steel,6);
                Fill(new Rect(left+2,top+2,cell-4,cell-5),new Color(.092f,.135f,.14f),6);
                Fill(new Rect(left+3,top+3,cell-6,3),steel);
                Fill(new Rect(left+3,top+cell-5,cell-6,3),Color.black);
                Dot(p,14,steel);Dot(p,10,Color.black);
                if(!g.Locked && g.UnlockedAge<.27f && i%4==0)
                {
                    float f=g.UnlockedAge*4;
                    Fill(new Rect(p.x+12+f*28,p.y-36*f,5,9),amber);
                    Fill(new Rect(p.x-23-f*14,p.y-20*f,4,6),paper);
                }
                if(i==c.Damage)
                {
                    Photo(new Rect(left+6,top+6,cell-12,cell-12),8);
                    TextAt(new Rect(p.x-45,p.y-45,90,90),"×",70,amber);
                }
            }
            for(int j=0;j<c.Wires.Length;j++)
            {
                var path=c.Wires[j];
                for(int i=1;i<path.Count;i++)
                {
                    var a=Center(path[i-1]);var b=Center(path[i]);
                    if(segmentWire==j && i==path.Count-1)b=Vector2.Lerp(a,b,(g.Elapsed-segmentAt)/.06f);
                    void Line(float width,Color col)=>Fill(new Rect(Min(a.x,b.x)-width/2,Min(a.y,b.y)-width/2,Abs(b.x-a.x)+width,Abs(b.y-a.y)+width),col,width/2);
                    if(c.Complete(j))Line(38,colors[j]*new Color(1,1,1,.18f));
                    Line(27,Color.black);Line(20,colors[j]*new Color(.65f,.65f,.65f,1));Line(13,colors[j]);Line(3,Color.Lerp(colors[j],paper,.39f));
                }
                for(int i=j*2;i<=j*2+1;i++)
                {
                    var p=Center(c.Ends[i]);
                    Dot(p,39,Color.black);Dot(p,35,paper);Dot(p,31,colors[j]);Dot(p,20,ink);
                    if(g.DoublePanel)TextAt(new Rect(p.x-18,p.y-19,36,38),circuitLabels[j],22,paper);
                    else Dot(p,12,c.Complete(j)?mint:colors[j]);
                    if(c.Complete(j))Dot(p+new Vector2(35,-35),8,mint);
                }
            }
        }
        void Pad(OfficeEncounter g)
        {
            Color lamp=!g.Locked?mint:g.Denied>0?red:amber;
            Fill(new Rect(108,125,525,142),Color.black,7);
            Fill(new Rect(130,147,21,21),g.Locked?red:mint,11);
            TextAt(new Rect(110,125,520,80),g.Digits.PadRight(4,'_'),55,lamp);
            TextAt(new Rect(110,199,520,59),!g.Locked?"GRANTED":g.Denied>0?g.Failures%3==0?"ALARM TRIGGERED":"ACCESS DENIED":Tuning.Guided && g.File.found && g.Failures>=2?"TONIGHT   /   "+g.File.access:Tuning.Minimal?"SHIFT CODE   /   A THEN B":"ENTER FOUR DIGITS",24,lamp);
            for(int i=0;i<12;i++)
            {
                var r=KeyRect(i);
                Fill(r,steel,9);Fill(new Rect(r.x+5,r.y+3,r.width-10,3),Color.gray);
                TextAt(r,i==9?"CLEAR":i==10?"0":i==11?"ENTER":(i+1).ToString(),i==9||i==11?26:40,i==11?mint:paper);
            }
        }
        void Inspect(OfficeEncounter g)
        {
            int i=g.DeskIndex;
            float u=SmoothStep(0,1,g.Lift);
            Fill(new Rect(32,115,692,596),new Color(.21f,.165f,.13f),6);
            for(int k=0;k<14;k++)Fill(new Rect(40,122+k*36,670,2),new Color(.04f,.025f,.01f,.23f));
            if(i==1)
            {
                Fill(new Rect(73,131,382,126),Color.black,8);
                Fill(new Rect(81,138,366,111),new Color(.024f,.105f,.13f));
                for(int n=0;n<7;n++)Fill(new Rect(108+n%3*21,154+12*n,70+21*(n%5),4),new Color(.34f,.58f,.64f));
            }
            if(i==2 || i==3)Photo(new Rect(89,122,334,309),6);
            var slip=new Rect(82,324,374,151);
            var note=new Color(.94f,.84f,.63f);
            Fill(slip,note,2);
            if(u>.45f && i!=0 && i!=3)
            {
                var black=new Color(.08f,.12f,.2f);
                if(i==g.File.slip)
                {
                    TextAt(new Rect(82,335,374,36),SlipTitle,21,black);
                    label.fontStyle=FontStyle.BoldAndItalic;
                    TextAt(new Rect(82,366,374,94),SlipDigits(g.File.access),Tuning.Minimal?35:62,black);
                    label.fontStyle=FontStyle.Bold;
                }
                else TextAt(slip,Tuning.Minimal?"EXPIRED   /   DAY SHIFT\n"+(1000+(g.File.access-1000+31*i)%9000):i==1?"IT inventory\nReplacement pending":i==2?"Invoice received\nAccounts payable":"Closed files\nArchive B",26,black);
            }
            int other=i==0?4:i==1?7:i==2?5:7;
            Photo(new Rect(503-47*(prop==0?slide:0),140,199,211),other);
            Photo(new Rect(490-46*(prop==1?slide:0),420,218,209),i>=2?0:6);
            var obj=new Rect(49,190,440,420);
            if(i==1)obj=new Rect(42,187-174*u,464,442);
            if(i==2)obj=new Rect(92+348*u,218-80*u,371-94*u,367-94*u);
            if(i==0||i==3)
            {
                Fill(new Rect(57,211,415,359),new Color(.58f,.44f,.28f),5);
                Fill(new Rect(66,218,396,344),note);
                for(int row=0;row<11;row++)Fill(new Rect(75,241+row*29,378,1),new Color(.32f,.19f,.1f,.24f));
                if(u>.45f)
                {
                    TextAt(new Rect(85,244,352,49),i==0?"NIGHT DUTY   /   12F":"RECORDS   /   12F",21,ink);
                    if(i==0)TextAt(slip,"Tonight’s access slip is with "+clues[g.File.slip]+".",26,ink);
                    else if(g.File.slip==3)
                    {
                        TextAt(new Rect(82,322,374,55),SlipTitle,21,ink);
                        label.fontStyle=FontStyle.BoldAndItalic;
                        TextAt(new Rect(82,374,374,86),SlipDigits(g.File.access),Tuning.Minimal?35:62,ink);
                        label.fontStyle=FontStyle.Bold;
                    }
                    else TextAt(slip,Tuning.Minimal?"EXPIRED   /   DAY SHIFT\n"+(g.File.access==5027?6120:5027):"Closed files   /   Archive B",27,ink);
                }
                obj.width=440-435*u;
            }
            Photo(obj,i);
            TextAt(new Rect(34,641,680,62),u>.5f && i==0?"Check the named desk for the four-digit code.":u>.5f?"Tap again to put it back":verbs[i],25,paper);
        }
    }
}
