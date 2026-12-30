using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using System.IO;
using static ClockOut.OfficeEncounter;
using Phase=UnityEngine.InputSystem.TouchPhase;
namespace ClockOut.Editor
{
    public static class LobbyReview
    {
        public static string Status;
        [UnityEditor.MenuItem("CLOCK OUT/Check lobby escape")]
        public static void Run()
        {
            var r=Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !r.ManualAdvance)r.StartCoroutine(Route(r,true));
        }
        public static void Traverse(Overtime r)
        {
            var test=Route(r,false);
            while(test.MoveNext()){}
        }
        static IEnumerator Route(Overtime r,bool record)
        {
            var wait=new WaitForEndOfFrame();
            var settings=InputSystem.settings;
            bool background=Application.runInBackground;
            float volume=AudioListener.volume;if(record)AudioListener.volume=0;
            var old=settings.editorInputBehaviorInPlayMode;
            var bg=settings.backgroundBehavior;
            var touch=record?InputSystem.AddDevice<Touchscreen>("Lobby test"):null;
            Keyboard detourKeys=null;
            if(record)
            {
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                Application.runInBackground=true;
                r.ManualAdvance=true;r.ReviewFrom(Area.Lobby);
                Directory.CreateDirectory("Library/ArtReview");
            }
            var g=r.Game;
            void Check(bool ok,string text)
            {
                if(!ok)throw new System.Exception(Status="FAIL "+text+" "+g.Player+" "+g.Outcome+" "+g.Panel+" "+g.Nearest.X);
            }
            void Step(int dir=0,bool use=false,bool up=false)=>r.Advance(1f/60,new OfficeHud.Commands{Move=dir,Use=use,Up=up,
                Down=g.Lobby && !g.Gripping && (!g.Broken || Difficulty.Minimal && g.HasKey && g.Delay==0 && !g.AlarmUsed)});
            void Wait(int n){for(int j=0;j<n;j++)Step();}
            void Walk(float x)
            {
                for(int i=0;i<1600 && Mathf.Abs(x-g.Player)>.05f && g.Outcome==Result.Playing;i++)Step(x>g.Player?1:-1);
                Check(Mathf.Abs(x-g.Player)<.07f && g.Outcome==Result.Playing,"walking to "+x);
            }
            IEnumerator Shot(string name)
            {
                Status=name;
                yield return wait;yield return wait;
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes("Library/ArtReview/Lobby"+name+".png",frame.EncodeToPNG());
                Object.Destroy(frame);
            }
            int id=0;
            IEnumerator Tap(Vector2 point,bool hud=false)
            {
                id++;
                for(int i=0;i<2;i++)
                {
                    InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=point,phase=i==0?Phase.Began:Phase.Ended});
                    yield return wait;
                    if(hud)r.Advance(1f/60,r.ReadLobbyInput());
                    else if(g.Floor!=null){r.ReadDetour();Step();}else {r.ReadPanel();Step();}
                    if(hud && i==0 && id==2)
                    {
                        for(int n=0;n<34;n++){yield return wait;r.Advance(1f/60,r.ReadLobbyInput());}
                        Check(g.Pushes==0 && g.Gripping,"hold repeated");
                    }
                }
            }
            try
            {
                Check(g.Lobby && g.Patrols.Length==5 && !g.Broken,"entry");
                RelayReview.Verify();
                var hero=GameObject.Find("Ayaan").GetComponent<CharacterMotion>();
                void CheckReach(Vector2 target,string action)
                {
                    Vector2 hand=hero.PhonePosition;
                    hand.x*=Mathf.Sign(hero.FacingAngle);
                    float error=Vector2.Distance((Vector2)hero.transform.position+hand,target);
                    Check(error<.11f,action+" hand error "+error);
                }
                if(record)
                {
                    Step();yield return wait;
                    id=20;
                    var down=(RectTransform)GameObject.Find("Overtime HUD/Safe area/CALL").transform;
                    var point=down.TransformPoint(down.rect.center);
                    yield return Tap(point,true);
                    for(int t=0;t<40;t++)r.Advance(1f/60,new OfficeHud.Commands{Move=1});
                    Check(g.LowMode && g.Crouch==1,"tap crouch");
                    yield return Tap(point,true);
                    for(int t=0;t<20;t++)r.Advance(1f/60,new OfficeHud.Commands());
                    Check(!g.LowMode && g.Crouch==0,"tap stand");
                    id=0;r.ReviewFrom(Area.Lobby);g=r.Game;
                    var actor=GameObject.Find("Ayaan").GetComponent<UnityEngine.Rendering.SortingGroup>();
                    var sofa=GameObject.Find("Waiting area").GetComponent<SpriteRenderer>();
                    void FrontLane(bool low,int dir)
                    {
                        r.Advance(1f/60,new OfficeHud.Commands{Move=dir,Down=low});
                        Check(actor.enabled && actor.sortingOrder>sofa.sortingOrder && actor.transform.localScale==Vector3.one,"sofa layer");
                    }
                    for(int i=0;i<166;i++)FrontLane(false,1);
                    Check(BehindSofa(g.Player) && !g.Screened,"standing exposure");
                    yield return Shot("SofaStanding");
                    float floor=actor.transform.position.y;
                    for(int i=0;i<22;i++)FrontLane(true,1);
                    Check(g.Screened && Mathf.Abs(actor.transform.position.y-floor)<.001f,"crouch in front of sofa");
                    yield return Shot("SofaLow");
                    for(int i=0;i<22;i++)FrontLane(false,-1);
                    Check(!g.Screened && BehindSofa(g.Player),"release in front of sofa");
                    yield return Shot("SofaRelease");
                    r.ReviewFrom(Area.Lobby);g=r.Game;
                }
                Walk(4.22f);
                Check(g.Screened && !g.Chase && g.Occluded(g.Nearest.X),"moving cover");
                if(record)
                {
                    yield return Shot("Crouch");
                    bool detected=false;
                    for(int i=0;i<150;i++)
                    {
                        r.Advance(1f/60,new OfficeHud.Commands());
                        detected |= g.Chase || g.Nearest.State==Guard.Search;
                    }
                    Check(detected && !g.Screened && g.Outcome==Result.Playing &&
                        !g.CanReachAcrossLobby(g.Nearest.X) && Mathf.Abs(g.Player-g.Nearest.X)<.05f,"visible but protected");
                    yield return Shot("SofaOverlap");
                    Wait(30);
                    Check(g.Screened && g.Outcome==Result.Playing && !g.CanReachAcrossLobby(g.Nearest.X),"lower under observation");
                    yield return Shot("SofaShelter");
                    r.ReviewFrom(Area.Lobby);g=r.Game;
                    Walk(4.22f);
                    Walk((Sofas[1]+Sofas[2])*.5f);
                    Check(!g.Screened && g.CanReachAcrossLobby(g.Player),"visible gap between cushions");
                    yield return Shot("Gap");
                }
                // Hard's patrol reaches the last sofa earlier. Let it clear both gaps.
                if(Difficulty.Minimal){Walk(9.65f);Wait(70);}
                Walk(g.ExitX);Step(use:true);
                Wait(155);if(record)yield return Shot("Damage");
                Check(g.Panel==View.Scanner && g.Locked,"scanner");
                if(record){yield return Shot("Scanner");yield return Tap(r.PanelPoint(new Vector2(660,55)));}else g.Close();
                if(Difficulty.Minimal)Wait(20);
                Walk(Cart+.94f);
                var up=(RectTransform)GameObject.Find("Overtime HUD/Safe area/INSPECT").transform;
                if(record){yield return Shot("Trolley");yield return Tap(up.TransformPoint(up.rect.center),true);}else Step(up:true);
                Wait(36);
                Check(g.Depth==1 && g.Pushes==0,"grab");
                var cart=GameObject.Find("Trays").GetComponent<SpriteRenderer>();
                Check(cart.sortingOrder>GameObject.Find("Waiting area").GetComponent<SpriteRenderer>().sortingOrder,"cart lane");
                for(int i=0;i<g.RequiredPushes;i++)
                {
                    if(record)yield return Tap(up.TransformPoint(up.rect.center),true);else Step(up:true);
                    Step(up:true);
                    Check(g.Pushes==i+1,"push "+i);
                    Wait(5);
                    Check(Mathf.Abs(hero.transform.position.y+3.335f)<.002f,"grounded push");
                    CheckReach((Vector2)cart.transform.position+new Vector2(.715f,.628f),"trolley");
                    if(record && i==8)yield return Shot("Push");
                    Wait(16);
                }
                Wait(16);
                Check(g.Broken,"glass");
                foreach(var p in g.Patrols)Check(p.State==Guard.Investigate,"hearing");
                if(record)yield return Shot("Glass");
                Wait(30);Walk(-2.62f);Step(use:true);Wait(34);
                if(record){Wait(115);yield return Shot("Passing");}
                for(int i=0;i<800 && g.Patrols[4].X>-3.90f;i++)Step();
                Check(g.Hidden && g.ClearDesk && !g.Chase,"first cover");
                if(record)
                {
                    Wait(330);
                    Check(g.Hidden && g.ClearDesk && !g.Chase && g.Lead.State==Guard.Patrol,"incident settles without blocking reception");
                }
                Step(use:true);Wait(34);Walk(Reception);Step(use:true);
                var tray=GameObject.Find("Reception keys").GetComponent<SpriteRenderer>();
                Check(g.Panel==View.Reception && !tray.enabled,"desk before discovery");
                if(record)yield return Tap(r.PanelPoint(new Vector2(333,340)));else g.Examine();
                Wait(26);
                Check(g.DrawerKey && !g.HasKey,"drawer");
                if(record){yield return Shot("Key");yield return Tap(r.PanelPoint(new Vector2(365,339)));}else g.TakeKey();
                Wait(26);
                Check(g.KeyStaged && tray.enabled && !g.HasKey && g.Panel==View.Closed && g.ByDrawer,"discovery before pickup");
                g.TakeKey();
                Check(!g.HasKey,"drawer input cannot also collect");
                if(record)
                {
                    yield return Shot("Counter");
                    var take=(RectTransform)GameObject.Find("Overtime HUD/Safe area/USE").transform;
                    yield return Tap(take.TransformPoint(take.rect.center),true);
                }
                else Step(use:true);
                Wait(26);
                Check(!g.KeyStaged && g.HasKey && g.Luring,"spill");
                Check(g.Subtitle.Contains("alarm") && g.Opacity>.8f,"alarm plan before panel");
                if(record)yield return Shot("Spill");
                Walk(4.1f);Step(use:true);Wait(35);
                for(int i=0;i<570 && g.Lead.X<5.45f;i++)Step();
                Check(g.Hidden && !g.Chase,"second cover");
                if(Difficulty.Minimal)Wait(55);
                Step(use:true);Wait(34);Walk(Bell);Step(use:true);
                Check(g.Panel==View.Alarm,"alarm");
                g.Wind();Check(g.Penalty>0,"miss");
                for(int i=0;i<3;i++)
                {
                    for(int j=0;j<300 && (!g.InZone || g.Penalty>0);j++)Step();
                    if(record && i==1)yield return Shot("Dial");
                    if(record)yield return Tap(r.PanelPoint(new Vector2(355,646)));else g.Wind();
                    if(i==0){g.Wind();Check(g.Winds==1,"preserve");g.Close();Step(use:true);}
                }
                Check(g.Delay>3.9f && g.Panel==View.Closed,"delay");
                Walk(4.1f);Step(use:true);Wait(34);
                Check(g.Hidden && g.Ring==0,"grace");
                for(int j=0;j<260 && g.Ring<=0;j++)Step();
                Check(g.Ring>17.9f && g.Luring,"bell");
                if(record)foreach(var patrol in g.Patrols)
                    Check(patrol.State==Guard.Investigate && patrol.GrabWindup==0,"bell redirects every Walker without contact through cover");
                if(record)yield return Shot("Ringing");
                for(int j=0;j<480 && g.Patrols[4].X>2.75f;j++)Step();
                Step(use:true);Wait(34);
                Walk(9.65f);
                if(record)yield return Shot("SofaWalk");
                Walk(g.ExitX);Step(use:true);Wait(83);
                Check(g.Panel==View.Gate && g.Locked,"override");
                if(record)yield return Shot("Override");
                Wait(145);
                Check(!g.Locked && !g.Departing && g.Ring>0,"open");
                if(record)yield return Shot("Escape");
                for(int i=0;i<45 && !g.Departing;i++)Step(1);
                Check(g.Outcome==Result.Crossing,"lobby crossing");
                Wait(21);
                if(record)yield return Shot("Entrance21");
                Wait(23);
                if(record)yield return Shot("Entrance44");
                Wait(23);
                var landing=GameObject.Find("Beyond the entrance").GetComponent<SpriteRenderer>();
                Check(landing.enabled && landing.bounds.Contains(new Vector3(hero.transform.position.x,hero.transform.position.y,0)) &&
                    hero.transform.position.y<landing.bounds.min.y+.72f,"feet over landing floor");
                if(record)yield return Shot("Entrance67");
                Wait(63);g=r.Game;
                Check(g.InLiftArea && g.Phase==LiftPhase.Landing,"landing");
                Wait(65);
                if(record){yield return Shot("Stairs");Wait(297);}
                Walk(-2.28f);Step(use:true);Wait(38);
                Check(g.Phase==LiftPhase.Fault,"fault");
                if(record){yield return Shot("Fault");Wait(365);}
                Walk(-3.58f);Step(use:true);
                Check(g.Panel==View.Relays,"panel");
                int initial=g.Relays.Initial;
                if(record)
                {
                    yield return Shot("Relays");
                    Check(!g.Relays.Hint,"hint hidden");
                    yield return Tap(r.PanelPoint(new Vector2(344,658)));
                    Check(g.Relays.Hint && g.Relays.Bits==initial,"optional hint");
                    yield return Shot("Hint");
                    yield return Tap(r.PanelPoint(new Vector2(366,342)));
                    int part=g.Relays.Bits;
                    Check(part==RelayBoard.Toggle(initial,4),"five neighbors");
                    yield return Tap(r.PanelPoint(new Vector2(652,58)));
                    Step(use:true);Check(g.Relays.Bits==part,"resume board");
                    yield return Tap(r.PanelPoint(new Vector2(560,658)));
                    Check(g.Relays.Bits==initial,"reset");
                }
                int answer=RelayReview.Solve(g.Relays);
                for(int j=0;j<9;j++)if((answer&(1<<j))!=0)
                {
                    if(record)yield return Tap(r.PanelPoint(new Vector2(162+201*(j%3),178+166*(j/3))));
                    else g.Relays.Press(j);
                    Step();
                }
                Check(g.Relays.Solved && g.Phase==LiftPhase.Ready,"solved");
                if(record)yield return Shot("Restored");
                Wait(62);Walk(-2.28f);
                if(record)
                {
                    Step(use:true);Wait(359);Walk(-.37f);
                    for(int i=0;i<Difficulty.Basement;i++){r.Advance(1/60f,new OfficeHud.Commands{Basement=true});Wait(15);}
                    Wait(360);Check(g.Outcome==Result.Caught,"failed struggle");
                    Wait(180);r.Advance(1/60f,new OfficeHud.Commands{Retry=true});g=r.Game;
                    Check(g.Relays.Solved && g.Phase==LiftPhase.Ready && g.Hits==0 && g.Doors==0,"retry lift");
                }
                Step(use:true);Wait(356);
                Check(g.Phase==LiftPhase.Enter && g.Doors>.98f,"lift arrived");
                Check(g.Lead.X>3,"approach delay");
                if(record)yield return Shot("Arrival");
                Walk(-1.1f);
                if(record)yield return Shot("Threshold");
                Walk(-.37f);
                Check(g.Inside,"enter lift");
                var bank=GameObject.Find("Basement key").transform;
                Vector2 bankTouch=Camera.main.WorldToScreenPoint(bank.position);
                var use=(RectTransform)GameObject.Find("Overtime HUD/Safe area/USE").transform;
                for(int j=0;j<Difficulty.Basement;j++)
                {
                    if(record)yield return Tap(j==1?bankTouch:(Vector2)use.TransformPoint(use.rect.center),true);
                    else r.Advance(1/60f,new OfficeHud.Commands{Basement=true});
                    Wait(5);
                    Check(g.Buttons==j+1 && g.Look==-1,"facing the basement control");
                    CheckReach(bank.position,"basement");
                    if(record && j==1)yield return Shot("BasementButton");
                    Wait(10);
                }
                for(int i=0;i<210 && g.Phase!=LiftPhase.Defend;i++)Step();
                Check(g.Phase==LiftPhase.Defend,"defense");
                for(int j=0;j<Difficulty.Defence;j++)
                {
                    if(record)yield return Tap(use.TransformPoint(use.rect.center),true);
                    else r.Advance(1/60f,new OfficeHud.Commands{Push=true});
                    r.Advance(1/60f,new OfficeHud.Commands{Push=true});
                    Check(g.Hits==j+1,"debounce "+j);
                    if(j==0)Check(g.Lead.Stumble==0 && g.Patrols[1].Stumble==0,"no recoil before contact");
                    Wait(8);
                    CheckReach(new Vector2(g.Lead.X-.33f,hero.transform.position.y+1.49f),"push");
                    if(record && j<4)yield return Shot("Defense"+j);
                    Wait(3);
                    Check(g.Lead.Stumble>.65f && g.Patrols[1].Stumble<.01f,"front contact first");
                    if(record && j==1)yield return Shot("Recoil");
                    Wait(7);
                    if(record && j==1)yield return Shot("Reaction");
                    Check(g.Patrols[4].Stumble==0,"no remote recoil");
                    Wait(12);
                }
                Wait(210);
                Check(g.Phase==LiftPhase.Descend && g.Doors==0,"closed");
                Wait(108);
                Check(g.Look==-1 && g.Crouch==0,"resting toward doors");
                if(record)yield return Shot("Rest");
                Wait(243);
                if(record)yield return Shot("Descent");
                Check(!g.Returned && g.Phase==LiftPhase.Descend,"malfunction");
                Wait(620);
                Check(g.Floor!=null && g.Floor.Save==8,"detour arrival");
                var f=g.Floor;
                if(record)
                {
                    yield return Shot("Floor02");
                    int seats=0;
                    foreach(var item in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None))
                    {
                        if(item.name!="Cover" || item.transform.parent.name!="02 • Administration")continue;
                        seats++;
                        Check(Mathf.Abs(item.bounds.center.y-item.bounds.size.y*107/418+3.225f)<.01f &&
                            Mathf.Abs(item.bounds.size.y-item.bounds.size.x)<.01f,"sofa feet");
                    }
                    Check(seats==DetourFloor.Seats.Length,"all covers");
                }
                Walk(8);
                if(record)
                {
                    var desk=GameObject.Find("Security").GetComponent<SpriteRenderer>();
                    float top=desk.bounds.min.y+desk.bounds.size.y*.385f;
                    Check(top-hero.transform.position.y is >1f and <1.36f,"security desk height");
                    yield return Shot("Desk");
                }
                Step(use:true);
                Check(f.Feed==0,"live cameras");
                if(record)yield return Shot("CCTV");
                Vector2 Point(float x,float y)
                {
                    var a=Screen.safeArea;
                    return a.center+new Vector2(x-720,400-y)*Mathf.Min(a.width/1440,a.height/800);
                }
                f.Command(7);Wait(120);
                if(record){yield return Tap(Point(525,99));yield return Tap(Point(220,718));}
                else {f.Command(1);f.Command(5);}
                Wait(75);
                if(record)yield return Tap(Point(555,720));else f.Command(6);
                Check(f.Speaker>0,"PA input");
                Wait(36);f.Command(5);Wait(80);
                Check(!f.Trapped,"early closure");
                f.Command(5);Wait(75);
                for(int i=0;i<1500 && f.Count<4;i++){if(f.Speaker==0)f.Command(6);Step();}
                Wait(75);
                if(record)yield return Shot("Storage");
                f.Command(5);Wait(100);
                Check(f.Save==9 && f.Trapped,"storage sealed");
                f.Command(2);Step();Check(f.Feed==2,"lift feed");f.Command(3);Step();Check(f.Feed==3,"terminal feed");f.Command(4);
                if(record)
                {
                    var test=new OfficeEncounter(Area.Lift,true);
                    test.BeginFloor(9);
                    Check(test.Floor.Trapped && test.Floor.B==1 && test.Floor.Speaker==0,"restore shutters");
                    var quiet=new OfficeEncounter(Area.Lift,true);
                    quiet.BeginFloor(9);
                    for(int i=0;i<650;i++)
                    {
                        quiet.Tick(1f/60,1,false,false,false,true);
                        Check(quiet.Floor.Agitation==0 && quiet.Floor.Impact==0,"quiet storage crossing");
                    }
                    bool hit=false;
                    for(int i=0;i<180;i++)
                    {
                        test.Tick(1f/60,1,true,false,false);
                        hit|=test.Floor.Impact>.55f;
                        Check(test.Floor.Trapped && test.Outcome==Result.Playing,"storage containment");
                    }
                    Check(hit,"noise provokes storage strikes");
                    for(int i=0;i<360;i++)test.Tick(1f/60,0,false,false,false);
                    Check(test.Floor.Agitation==0 && test.Floor.Impact==0,"storage settles");
                    for(int i=0;i<660 && test.Player<47;i++)test.Tick(1f/60,1,true,false,false);
                    Check(test.Floor.Noise>.8f && test.Floor.Alert>0 && test.Outcome==Result.Playing,"noise investigation");
                }
                Walk(15);
                if(record)
                {
                    yield return Shot("Trapped");
                    bool struck=false;
                    int hits=0;
                    for(int i=0;i<110;i++)
                    {
                        Step();
                        for(int j=0;j<4;j++)
                        {
                            var actor=g.Patrols[j];
                            if(actor.Pound>.78f)hits|=1<<j;
                            Check(actor.X>11 && actor.X<18,"contained behind grille");
                        }
                        if(!struck && f.Pounding && f.Impact>.93f)
                        {
                            yield return Shot("Pounding");
                            struck=true;
                        }
                    }
                    Check(struck && hits==15,"all four strike the shutter");
                }
                Walk(38);
                if(record)yield return Shot("Service");
                Walk(44);
                for(int i=0;i<100;i++)r.Advance(1f/60,new OfficeHud.Commands{Move=1,Down=true});
                Check(f.Noise<.2f && f.Alert==0,"quiet");
                if(record)
                {
                    yield return Shot("Noise");
                    var shards=GameObject.Find("Broken safety glass").GetComponent<MeshFilter>();
                    var glass=shards.sharedMesh;
                    var bounds=shards.GetComponent<Renderer>().bounds;
                    Check(bounds.min.x>=DetourFloor.GlassStart && bounds.max.x<=DetourFloor.GlassEnd &&
                          bounds.max.y< -2.96f && bounds.min.y> -3.68f,"grounded glass field");
                    for(int j=0;j<32;j++)r.Advance(1f/60,new OfficeHud.Commands{Move=-1,Down=true});
                    Check(shards.sharedMesh==glass && shards.GetComponent<Renderer>().bounds==bounds &&
                        f.OnGlass && f.Noise<.2f && f.Alert==0,"quiet reverse on fixed shards");
                    yield return Shot("Reverse");
                }
                for(int i=0;i<560 && g.Player<54.96f;i++)
                {
                    var sentinel=g.Patrols[4];
                    float start=sentinel.X;
                    r.Advance(1f/60,new OfficeHud.Commands{Move=1,Down=true});
                    if(Mathf.Abs(sentinel.X-start)>.00001f)
                        Check((sentinel.X-start)*sentinel.Facing>0,"reset patrol faces movement");
                }
                if(record)yield return Shot("ResetGuard");
                Step(use:true);Check(f.Terminal && f.Save==10,"terminal");
                Check(!f.Levelled,"service reset needs calibration");
                var fixture=new OfficeEncounter(Area.Lift,true);
                fixture.BeginFloor(10);
                var panel=fixture.Floor;
                var visited=new System.Collections.Generic.HashSet<(int,int)>();
                void Explore()
                {
                    var original=(panel.LeftLevel,panel.RightLevel);
                    if(!visited.Add(original))return;
                    for(int key=10;key<=13;key++)
                    {
                        panel.Command(key);
                        if((panel.LeftLevel,panel.RightLevel)==original)continue;
                        Check(Mathf.Abs(panel.LeftLevel)<=DetourFloor.RailLimit &&
                            Mathf.Abs(panel.RightLevel)<=DetourFloor.RailLimit,"calibration stop");
                        Explore();
                        panel.Command(key^1);
                        Check((panel.LeftLevel,panel.RightLevel)==original,"adjustment reverses");
                    }
                }
                Explore();
                int ticks=2*DetourFloor.RailLimit+1;
                Check(visited.Contains((0,0)) && visited.Count==(ticks*ticks+1)/2,"all calibration states recoverable");
                var leftStart=f.LeftLevel;
                var rightStart=f.RightLevel;
                if(record)yield return Shot("Terminal");
                f.Command(8);Wait(390);
                Check(f.Terminal && !f.Restored && f.Progress==0 && g.Outcome==Result.Playing,"cannot confirm out of level");
                int Adjustment()
                {
                    // Correct the larger common/differential error first.
                    int drive=f.LeftLevel+f.RightLevel,trim=f.LeftLevel-f.RightLevel;
                    return Mathf.Abs(drive)>Mathf.Abs(trim)?drive>0?10:11:trim>0?12:13;
                }
                int first=Adjustment();
                if(record)yield return Tap(Point(403+211*(first-10),385));else f.Command(first);
                int l=f.LeftLevel,h=f.RightLevel;
                Check(Mathf.Abs(l-leftStart)==1 && Mathf.Abs(h-rightStart)==1,"one calibration tick");
                f.Command(4);Step(use:true);
                Check(f.Terminal && l==f.LeftLevel && h==f.RightLevel,"panel close preserves adjustment");
                for(int j=0;j<6 && !f.Levelled;j++)
                {
                    int move=Adjustment();
                    if(record)yield return Tap(Point(403+211*(move-10),385));else f.Command(move);
                }
                Check(f.Levelled && !f.Restored && f.Progress==0,"level both sensors before restart");
                if(record)
                {
                    yield return Shot("Levelled");
                    yield return Tap(Point(700,476));Wait(86);
                    Check(f.Progress>0,"touch restart starts");
                    f.Command(4);f.Command(10);
                    Check(f.Terminal && f.Levelled,"restart interlocked");
                    yield return Shot("Restart");
                    Wait(127);Check(f.Restored,"touch restart");
                    yield return Shot("ResetLive");
                    Wait(230);Check(g.Outcome==Result.Caught,"idle chase capture");
                    Wait(175);r.Advance(1f/60,new OfficeHud.Commands{Retry=true});g=r.Game;f=g.Floor;
                    Check(f!=null && f.Save==10 && f.Terminal && f.Trapped && !f.Restored,"terminal retry");
                }
                if(record)Check(leftStart==f.LeftLevel && rightStart==f.RightLevel,"retry restores calibration");
                if(record)
                {
                    detourKeys=InputSystem.AddDevice<Keyboard>("Detour keys");
                    IEnumerator Press(Key key)
                    {
                        InputSystem.QueueStateEvent(detourKeys,new KeyboardState(key));
                        for(int j=0;j<4;j++){yield return wait;r.ReadDetour();Step();}
                        InputSystem.QueueStateEvent(detourKeys,new KeyboardState());
                        yield return wait;r.ReadDetour();Step();
                    }
                    yield return Press(Key.Enter);
                    Check(!f.Restored && f.Progress==0,"keyboard interlock");
                    yield return Press(Key.A);
                    Check(f.LeftLevel==leftStart-1 && f.RightLevel==rightStart-1,"held key is one step");
                    yield return Press(Key.D);
                    yield return Press(Key.S);
                    yield return Press(Key.W);
                    Check(f.LeftLevel==leftStart && f.RightLevel==rightStart,"keyboard reversals");
                    for(int j=0;j<6 && !f.Levelled;j++)
                        yield return Press(Adjustment() switch{10=>Key.LeftArrow,11=>Key.RightArrow,12=>Key.DownArrow,_=>Key.UpArrow});
                    yield return Press(Key.Enter);
                    InputSystem.RemoveDevice(detourKeys);detourKeys=null;
                }
                else f.Command(8);
                Wait(Mathf.CeilToInt(210*Difficulty.Interaction)+3);Check(f.Restored,"restart");
                for(int i=0;i<990 && g.Player>.4f;i++)
                {
                    r.Advance(1f/60,new OfficeHud.Commands{Move=-1,Run=true});
                    if(record && i<=90 && i%15==0)yield return Shot("GuardChase"+i);
                    if(record && i==290)yield return Shot("DetourChase");
                }
                Check(f.ChaseTime>15 && f.ChaseTime<20 && g.Player<1,"chase");
                Step(use:true);Check(f.Boarded,"board");
                if(record)yield return Tap(Point(730,462));else f.Command(9);
                Wait(65);
                if(record)yield return Shot("Closing02");
                Wait(92);
                Check(f.Closed==1 && f.CabinDepth==1 && g.Player==0,"fully boarded");
                if(record)
                {
                    var doorL=GameObject.Find("Lift L").GetComponent<SpriteRenderer>();
                    var doorR=GameObject.Find("Lift R").GetComponent<SpriteRenderer>();
                    var a=doorL.bounds;var b=doorR.bounds;
                    int layer=hero.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder;
                    Check(a.max.x>=b.min.x && Mathf.Max(a.min.y,b.min.y)<hero.transform.position.y-.12f &&
                        Mathf.Min(a.max.y,b.max.y)>hero.transform.position.y+2.1f &&
                        Mathf.Min(doorL.sortingOrder,doorR.sortingOrder)>layer,"closed leaves cover feet and head");
                    yield return Shot("Sealed");
                }
                Wait(283);
                Check(g.Returned && g.Look==-1 && g.Crouch==0,"resting on return");
                if(record)yield return Shot("ReturnRest");
                Wait(465);
                if(record)yield return Shot("Basement");
                Wait(130);Check(g.Parking?.Save==11,"basement");
                var garageTest=GarageReview.Play(r,record);
                while(garageTest.MoveNext())yield return garageTest.Current;
                g=r.Game;
                var drive=RoadReview.Play(r,record);
                while(drive.MoveNext())yield return drive.Current;
                var walk=HomeReview.Play(r,record);
                while(walk.MoveNext())yield return walk.Current;
                Check(r.Home.State==HomeRun.Beat.Complete,"arrival outdoors");
                if(record)
                {
                    r.ReviewFrom(Area.Lobby);g=r.Game;
                    Walk(g.ExitX);Step(use:true);Wait(155);g.Close();Walk(Cart+.94f);Step(up:true);Wait(35);
                    for(int j=0;j<g.RequiredPushes;j++){Step(up:true);Wait(22);}
                    Wait(65);
                    bool reaching=false;
                    for(int j=0;j<600 && g.Outcome==Result.Playing;j++)
                    {
                        Step(1);
                        if(!reaching && g.Nearest.GrabWindup>.5f && g.Outcome==Result.Playing)
                        {
                            Check(g.CanReachAcrossLobby(g.Nearest.X),"clear path on approach");
                            reaching=true;
                            yield return Shot("Windup");
                        }
                    }
                    Check(reaching,"warn before capture");
                    Check(g.Outcome==Result.Caught && !BehindSofa(g.Player) && g.CanReachAcrossLobby(g.Captor.X),"exposed capture");
                    Check(Mathf.Abs(g.Captor.X-g.Player)>.48f,"separate bodies during an aisle catch");
                    yield return Shot("Contact");
                    var root=GameObject.Find("Ayaan").transform;
                    for(int t=0;t<180;t++)
                    {
                        Step();
                        Check(Mathf.Abs(root.position.y+3.335f)<.001f,"capture ground");
                    }
                    r.Advance(1f/60,new OfficeHud.Commands{Retry=true});g=r.Game;
                    Check(g.Lobby && g.Locked && !g.ScannerOffline && !g.Broken && !g.KeyStaged && !g.HasKey && !g.AlarmUsed &&
                        g.Delay==0 && g.Ring==0 && g.Pushes==0 && g.CartX==Cart && g.Winds==0,"checkpoint reset");
                    var baseline=new OfficeEncounter(Area.Lobby);
                    for(int i=0;i<5;i++)Check(g.Patrols[i].X==baseline.Patrols[i].X,"patrol reset");
                }
                Status="PASS Lobby, lift, Detour, garage, Road Home, Run Home and checkpoint recovery";
            }
            finally
            {
                if(record)
                {
                    AudioListener.volume=volume;
                    if(detourKeys!=null)InputSystem.RemoveDevice(detourKeys);
                    InputSystem.RemoveDevice(touch);
                    settings.editorInputBehaviorInPlayMode=old;
                    settings.backgroundBehavior=bg;
                    r.ManualAdvance=false;
                    Application.runInBackground=background;
                }
            }
        }
    }
}
