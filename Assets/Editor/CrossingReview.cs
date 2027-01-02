using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Phase=UnityEngine.InputSystem.TouchPhase;
using static UnityEngine.Mathf;
using B=ClockOut.CrossingRun.Beat;
using R=ClockOut.CrossingRun;
namespace ClockOut.Editor
{
    public static class CrossingReview
    {
        public static string Status;
        const string Folder="Builds/NoWayPolish/";
        static void Check(bool ok,string msg)
        {
            if(ok)return;
            Status="FAIL "+msg;throw new InvalidOperationException(Status);
        }
        public static CrossInput Pilot(R r,bool slip=false)
        {
            if(r.Reading!=R.Sheet.None)return new(){act=true};
            if(r.Watching)return new(){back=r.Age>4.9f,feed=r.Age>3?4:1};
            var c=new CrossInput{move=1};
            switch(r.State)
            {
                case B.Landing:c.act=r.X>.62f;break;
                case B.Desk:c.act=r.X>=4.05f;break;
                case B.Plan:
                    c.move=0;
                    if(r.First==0)c.zone=1;
                    else if(r.Second==0)c.zone=3;
                    else c.start=true;
                    break;
                case B.Corridor:c.act=r.AtExit;break;
                case B.Rain:
                    if(r.X>3 && !r.Low)c.low=true;
                    if(r.X>18.2f && r.X<18.6f && (!r.Heavy || r.RainLeft<3.42f))c.move=0;
                    c.act=r.CanTakeCover || r.X>31.82f;break;
                case B.Traverse:c.brace=r.GustSoon && (!slip || r.Slipped);break;
                case B.Slip:c.act=r.Age>.35f;break;
                case B.Flight:c.sprint=true;c.act=r.InReach || r.Ready;break;
                case B.Bolt:c.act=r.Age>.18f;break;
            }
            return c;
        }
        public static void Traverse(Overtime room)
        {
            for(int i=0;i<5000 && room.Crossing!=null;i++)room.CrossStep(1f/30,Pilot(room.Crossing,true));
            Check(room.Crossing==null && room.Rescue?.Save==19,"handoff "+room.Crossing?.State+" "+room.Crossing?.X);
        }
        [MenuItem("CLOCK OUT/Check No Way Down")]
        public static void Run()
        {
            var room=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            Check(Application.isPlaying && room,"Enter Play Mode");
            Status="Starting";
            room.StartCoroutine(TouchRoute(room));
        }
        static IEnumerator TouchRoute(Overtime room)
        {
            var settings=InputSystem.settings;
            var focus=settings.backgroundBehavior;var policy=settings.editorInputBehaviorInPlayMode;
            var bg=Application.runInBackground;
            var debug=UnityEngine.Rendering.DebugManager.instance;
            bool wasDebug=debug.enableRuntimeUI;
            debug.enableRuntimeUI=false;
            var touch=InputSystem.AddDevice<Touchscreen>("Crossing screen");
            var wait=new WaitForEndOfFrame();
            float volume=AudioListener.volume;
            int[] slot={-1,-1,-1};int[] ids=new int[3];int serial=0;
            void Hold(int i,int key)
            {
                if(slot[i]==key)return;
                void Touch(int button,Phase phase)
                {
                    var p=room.CrossPoint(button);
                    Check(Screen.safeArea.Contains(p),"unsafe "+button);
                    InputSystem.QueueStateEvent(touch,new TouchState{position=p,touchId=ids[i],phase=phase});
                }
                if(slot[i]>=0)Touch(slot[i],Phase.Ended);
                if(key>=0){ids[i]=++serial;Touch(key,Phase.Began);}
                slot[i]=key;
            }
            void Shot(string name)
            {
                var image=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Folder+name+".jpg",image.EncodeToJPG(88));UnityEngine.Object.Destroy(image);
            }
            try
            {
                Logic();Status="Touch routes running";
                Application.runInBackground=true;AudioListener.volume=0;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                foreach(var mode in new[]{GameDifficulty.Medium,GameDifficulty.Easy,GameDifficulty.Hard})
                {
                    room.ManualAdvance=true;
                    room.ConfigureCrossReview(mode,mode==GameDifficulty.Hard);
                    if(mode==GameDifficulty.Medium)
                    {
                        room.LoadCheckpoint(Campaign.Console);
                        var copy=room.Crossing;
                        room.CrossStep(.03f,new(){zone=1});
                        room.CrossStep(.03f,new(){zone=3});
                        room.CrossStep(.03f,new(){start=true});
                        room.CrossStep(.03f,new(){zoom=true});
                        for(int j=0;j<50;j++)
                        {
                            room.CrossStep(.1f,default);
                            if(j%5==4){yield return wait;Shot("CopyFeed-"+j);}
                        }
                        Check(copy.Zoomed && copy.Feed==1 && copy.Near.depth==1,"copy room feed");
                        room.CrossStep(.03f,new(){back=true});
                        room.CrossStep(.03f,new(){back=true});
                        for(int j=0;j<125 && copy.X<15.1f;j++)
                        {
                            room.CrossStep(.08f,new(){move=1,low=!copy.Low && copy.X>11.4f});
                            if(copy.X>11 && j%4==0){yield return wait;Shot("CopyHall-"+j);}
                            if(copy.AtCopier)Check(copy.Hidden && copy.Near.depth==1,"copier separates guard");
                        }
                        Check(copy.X>=15.1f && copy.State==B.Corridor,"crouched passage");
                        for(int slotId=27;slotId<=29;slotId++)
                        {
                            room.LoadCheckpoint(slotId);yield return wait;
                            for(int i=0;i<4;i++)room.CrossStep(.03f,new(){retry=true});
                            var loaded=room.Crossing;
                            Check(loaded.Save==slotId && loaded.Impacts==0 && loaded.Latch==0 &&
                                loaded.Delay==0 && loaded.Age==0 && loaded.Charges==Difficulty.Sequences,"repeat "+slotId);
                        }
                        room.LoadCheckpoint(29);
                        for(int j=0;j<250 && !room.Crossing.Ready;j++)
                            room.CrossStep(.08f,Pilot(room.Crossing));
                        Check(room.Crossing.Ready,"fire door approach");
                        for(int j=0;j<50 && room.Crossing.Pack<room.Crossing.X-1.65f;j++)
                            room.CrossStep(.04f,default);
                        room.CrossStep(.04f,new(){act=true});
                        for(int j=0;j<9;j++)room.CrossStep(.08f,default);
                        Check(room.Crossing.State==B.Capture,"late pull contact");
                        yield return wait;Shot("LatePull");
                        room.LoadCheckpoint(28);
                        for(int j=0;j<160 && room.Crossing.State!=B.Retry;j++)
                            room.CrossStep(.095f,new(){move=1,sprint=true});
                        Check(room.Crossing.State==B.Retry,"noisy retry");
                        yield return wait;Shot("NoisyRetry");
                        string latest=room.Crossing.Entry(0);
                        room.CrossStep(.03f,new(){retry=true});
                        Check(latest.Length>0 && room.Crossing.Entry(0)==latest,"retained messages after retry");
                        Check(room.Crossing.State==B.Rain && room.Crossing.Save==Campaign.Bridge &&
                            room.Crossing.X==R.BridgeEntry,"noisy restart");
                        for(int j=0;j<1000 && room.Crossing.State!=B.Retry;j++)
                            room.CrossStep(.095f,room.Crossing.State==B.Slip?default:Pilot(room.Crossing,true));
                        Check(room.Crossing.State==B.Retry && room.Crossing.LocalRetry,"fall");
                        yield return wait;Shot("LedgeRetry");
                        room.CrossStep(.03f,new(){retry=true});
                        Check(room.Crossing.X==R.Rail && room.Crossing.State==B.Rain,"checkpoint at rail");
                    }
                    room.LoadCheckpoint(26);
                    foreach(float ratio in new[]{4f/3,16f/9,2,22f/9})
                    {
                        var safe=new Rect(77,15,900*ratio-115,848);
                        for(int key=0;key<=29;key++)
                        {
                            if(key==8 || key==9)Check(!room.CrossBounds(key,safe).Overlaps(room.CrossBounds(5,safe)),"help under pause");
                            var rect=room.CrossBounds(key,safe);
                            Check(safe.Contains(rect.min) && safe.Contains(rect.max),"cutout "+key);
                            for(int j=key+1;j<=29;j++)
                            {
                                if(j>=27 && key<27 || j>=10 && key<8 && key!=5 || j==9 && key==7)continue;
                                Check(!rect.Overlaps(room.CrossBounds(j,safe)),"overlap "+key+" "+j);
                            }
                        }
                    }
                    var r=room.Crossing;
                    yield return wait;
                    room.ReadCrossing();
                    int last=-1,feed=0;float next=0;bool release=false;
                    int planted=0,depthFrames=0;
                    SpriteRenderer preview=null;
                    var actor=GameObject.Find("Ayaan • street/Actor").transform;
                    var nearArm=actor.Find("NearWrist");
                    var farArm=actor.Find("FarWrist");
                    // Recover each palm from the rendered forearm pivot and the
                    // two authored sprite axes. A folded sleeve must fail this check.
                    Vector3 Palm(Transform wrist,float axis)
                    {
                        var offset=Quaternion.Euler(0,0,wrist.localEulerAngles.z+axis)*Vector3.down*.419f;
                        return actor.TransformPoint(wrist.localPosition+offset);
                    }
                    for(int j=0;j<1700 && room.Crossing!=null;j++)
                    {
                        var c=Pilot(r,true);
                        int action=c.low?2:c.act || c.brace?4:-1;
                        if(r.State==B.Bolt && slot[1]==4)action=-1;
                        if(r.State==B.Plan)
                        {
                            if(feed<6){if(r.Age>feed*.56f){action=10+feed;feed++;}}
                            else if(r.Age>5.5f)action=c.start?24:c.zone+17;
                        }
                        bool reading=r.Reading!=R.Sheet.None;
                        if(reading)action=27;
                        else if(r.Watching)action=c.back?25:r.Age>3?13:10;
                        if(release){Hold(0,-1);Hold(1,-1);Hold(2,-1);}
                        else {Hold(0,c.move==1 && r.Free?1:-1);Hold(1,action);Hold(2,c.sprint?3:-1);}
                        release=reading && !release;
                        yield return wait;
                        if(mode==GameDifficulty.Medium && (reading || (int)r.State!=last || r.Time>=next || r.Brace || r.State==B.Safe && r.Age>3.5f))
                        {
                            Shot("Frame-"+j.ToString("D4")+"-"+(reading?r.Reading.ToString():r.State.ToString()));
                            last=(int)r.State;next=r.Time+(r.State is B.Passage or B.Land?.095f:r.State is B.Plan or B.Flight or B.Fracture or B.Corridor?.38f:1.35f);
                        }
                        Status=mode+" "+r.State+" "+r.X+" "+r.Time;
                        if(r.OnRun)
                        {
                            if(!preview)preview=GameObject.Find("Workshop through door").GetComponent<SpriteRenderer>();
                            Check(preview.enabled==(r.ExitOpen>0),"workshop preview before door opening");
                        }
                        if(r.EntryDepth>0)
                        {
                            Check(r.ExitOpen==1 && Abs(r.X-R.ServiceExit)<.001f && actor.position.y>0,
                                "sideways exit or shut leaf");
                            depthFrames++;
                        }
                        if(r.State==B.Traverse && r.BraceWeight==1)
                        {
                            var near=Palm(nearArm,19);
                            var far=Palm(farArm,8);
                            Check(near.x>r.X+.48f && far.x>near.x+.12f &&
                                Abs(near.y-R.RailY)<.04f && Abs(far.y-R.RailY)<.04f,
                                "brace palms "+near+" "+far+" x "+r.X);
                            planted++;
                        }
                        var read=room.ReadCrossing();
                        room.CrossStep(.095f,read);
                        Check(r.State!=B.Retry && (r.State!=B.Corridor || r.Age<17) && (r.State!=B.Landing || r.Time<6) && (r.State!=B.Plan || r.Age<10),"unexpected stop "+Status);
                    }
                    Check(room.Rescue?.Save==19 && r.Slipped && r.Jumped && r.Ducked && r.ScareSeen && r.CarSeen,"route "+Status);
                    Check(planted>3,"held rail during gusts");
                    Check(depthFrames>=6 && room.Rescue.Arriving && r.ExitOpen==1 && r.X==R.ServiceExit &&
                        room.Rescue.Stride==r.Stride && room.Rescue.X<0,"walk through the connecting door");
                    float exitX=room.Rescue.X;
                    for(int i=0;i<46;i++)
                    {
                        yield return wait;
                        if(room.Rescue.ArrivalDepth>0)Check(room.Rescue.X==exitX,"lateral movement inside doorway");
                        if(mode==GameDifficulty.Medium && i%2==0)Shot("Arrival-"+i);
                        room.RescueStep(.095f,default);
                    }
                    Check(!room.Rescue.Arriving && room.Rescue.X==0 && room.Rescue.Sentence==0,"approach before Sana");
                    File.AppendAllText(Folder+"touch.txt",mode+" "+r.Time+"s "+serial+" touches\n");
                    yield return wait;
                }
                Status="PASS three touch routes, left handed, slip recovery and Rescue";
            }
            finally
            {
                room.ManualAdvance=false;InputSystem.RemoveDevice(touch);
                settings.editorInputBehaviorInPlayMode=policy;settings.backgroundBehavior=focus;
                Application.runInBackground=bg;AudioListener.volume=volume;debug.enableRuntimeUI=wasDebug;
            }
        }
        static void Saves()
        {
            // Old-format fixtures are also available on a clean checkout without local captures.
            string[] data=File.Exists(Folder+"legacy.jsonl")?File.ReadAllLines(Folder+"legacy.jsonl"):new[]{
                "{\"current\":4,\"furthest\":4}",
                "{\"current\":19,\"furthest\":4,\"rescueReached\":1}",
                "{\"current\":5,\"furthest\":5}",
                "{\"current\":15,\"furthest\":15,\"roadHalf\":\"snapshot\",\"difficulty\":\"Hard\"}",
                "{\"current\":24,\"furthest\":18,\"houseReached\":2}",
                "{\"current\":25,\"furthest\":18,\"completed\":true}"};
            var replay=ShiftProfile.UpgradeFixture("{\"current\":1,\"furthest\":8,\"rescueReached\":4}");
            Check(replay.current==1 && replay.Available(26) && !replay.Available(27),"legacy replay");
            foreach(var line in data)
            {
                var p=JsonUtility.FromJson<ShiftProfile>(line);
                var q=ShiftProfile.UpgradeFixture(line);
                var again=ShiftProfile.UpgradeFixture(JsonUtility.ToJson(q));
                Check(q.current==p.current && again.current==p.current && q.furthest==p.furthest &&
                    q.roadHalf==p.roadHalf && q.effects==p.effects && q.Mode==p.Mode && q.completed==p.completed &&
                    q.Available(26)==(p.current>4) && !q.Available(27) && q.crossingReached==again.crossingReached,"legacy "+line);
            }
            var fresh=ShiftProfile.UpgradeFixture("{}");
            Check(Campaign.Slots.Length==28 && !fresh.Available(26),"fresh");
            foreach(int id in Campaign.Slots)
            {
                fresh.Reach(id);fresh=ShiftProfile.UpgradeFixture(JsonUtility.ToJson(fresh));
                Check(fresh.current==id && fresh.Available(id),"reload "+id);
                if(Campaign.Crossing(id))Check(fresh.furthest==4 && !fresh.Available(19),"skipped Rescue");
            }
            fresh.CompleteStory();Check(fresh.current==25 && fresh.Available(25),"completion");
            fresh.Reach(1);
            foreach(int id in Campaign.Slots)Check(fresh.Available(id),"replay forgot "+id);
            Check(!fresh.Available(-1) && !fresh.Available(30),"invalid checkpoint");
        }
        [MenuItem("CLOCK OUT/Check No Way Down logic")]
        public static void Logic()
        {
            Directory.CreateDirectory(Folder);
            var original=Difficulty.Mode;
            try{Saves();
            string report="";
            foreach(var mode in new[]{GameDifficulty.Easy,GameDifficulty.Medium,GameDifficulty.Hard})
            foreach(int hz in new[]{24,30,60,120})
            {
                Difficulty.ReviewMode(mode);
                float dt=1f/hz;
                var r=new R(26);
                for(int i=0;i<150*hz && r.State!=B.Complete;i++)
                {
                    r.Tick(dt,Pilot(r,true));
                    Check(r.State!=B.Retry,$"{mode} {hz} retry {r.Save} x{r.X} t{r.Time}");
                }
                Check(r.State==B.Complete && r.Save==29 && r.Jumped && r.Ducked && r.Impacts==3,"route "+r.State);
                report+=$"{mode} {hz} Hz   {r.Time:F2}s\n";
                r=new R(27);
                void Tick(CrossInput input=default)=>r.Tick(dt,input);
                void Wait(float t){for(int i=0;i<CeilToInt(t*hz);i++)Tick();}
                void Plan(int first,int second)
                {
                    Tick(new(){clear=1});Tick(new(){clear=2});Tick(new(){zone=first});Tick(new(){zone=second});Tick(new(){start=true});
                }
                int n=r.Charges;
                for(int j=1;j<n;j++)
                {
                    Plan(2,2);Tick(new(){start=true});Check(r.Charges==n-j,"double charge");
                    Wait(Difficulty.Latch+.1f);Tick(new(){act=true});Check(r.State==B.Plan,"return");
                }
                Plan(1,3);Check(r.LastChance,"final charge");
                Check(r.Watching,"live CCTV");
                Tick(new(){feed=4,zoom=true});Check(r.Zoomed,"zoom");
                float latch=r.Latch,delay=r.Delay;
                Tick(new(){notes=true});Wait(7);
                Check(r.Reading==R.Sheet.Route && r.Latch==latch && r.Delay==delay,"notes preserve broadcast");
                Tick(new(){back=true});
                Check(r.Watching && r.Zoomed && r.Feed==4,"resume camera after notes");
                Tick(new(){back=true});Tick(new(){back=true});Check(!r.MonitorOpen,"left console");
                Tick(new(){act=true});Check(r.Watching && r.Spent==n,"free re-entry");
                Wait(4.9f);Check(r.Delay==0 && r.Far.zone==3,"second broadcast");
                Tick(new(){back=true});
                for(int i=0;i<11*hz && !r.AtExit;i++)Tick(new(){move=1});
                Check(r.AtExit && r.Far.depth>.9f && Abs(r.Far.x-R.Stores)<.025f,"open aisle "+r.X);
                Wait(.25f);Check(r.Save==27 && r.AtExit,"no auto entry");
                Tick(new(){act=true});Wait(.67f);
                Check(r.State==B.Passage && r.GateOpen>.5f,"door opens");
                Wait(2);

                Check(r.State==B.Rain && Abs(r.X-R.BridgeEntry)<.001f,"match bridge Continue position");
                Check(r.Save==28,$"final window {mode} {hz} {r.State} {r.X} {r.Near.x} {r.Far.x}");
                r=new R(27);Plan(1,3);Wait(5);
                Check(r.Near.depth==1 && Abs(r.Near.x-R.CopyOperator)<.01f && r.Near.face==1,"at upright copier");
                Tick(new(){back=true});
                for(int i=0;i<10*hz && r.X<14.9f;i++)
                    Tick(new(){move=1,low=r.X>11 && !r.Low});
                Check(r.State==B.Corridor && r.X>=14.9f && r.Near.depth==1,"pass in front of cover");
                r=new R(27);Plan(3,3);Tick(new(){back=true});
                for(int i=0;i<14*hz && r.State==B.Corridor;i++)
                    Tick(new(){move=1,low=r.X>10 && !r.Low});
                Check(r.Captor==r.Near && r.Near.depth==0,"unlured hallway guard can catch a crouching player");
                r=new R(27);Tick(new(){delay=2});Plan(1,2);
                bool entered=false;
                for(int i=0;i<8*hz;i++)
                {
                    float previous=r.Near.x;
                    Tick();
                    entered|=r.Near.depth>0;
                    Check(Abs(r.Near.x-previous)<dt*2.5f,"no jump during speaker redirect");
                }
                Check(entered && r.Near.depth==0 && Abs(r.Near.x-R.Stripe)<.02f,"return around copier");
                r=new R(28,true);Tick(new(){act=true});Wait(10);
                Check(r.State==B.Retry && r.LocalRetry,"missed grip");
                r=new R(29);Wait(15);Check(r.State==B.Retry && r.Captor!=null,"stopped");
                r=new R(29);
                for(int i=0;i<20*hz && !r.Ready;i++)Tick(Pilot(r));
                Check(r.Ready,"reach open door");
                while(r.Pack<r.X-1.65f && r.Time<20)Tick();
                Tick(new(){act=true});
                Check(r.State==B.Pull,"late pull");
                Wait(.65f);
                Check(r.State==B.Capture && r.Captor!=null && r.DoorSlide<1,"capture at handle");
                r=new R(29);
                for(int i=0;i<20*hz && r.State!=B.Retry;i++)Tick(new(){move=1,sprint=true});
                Check(!r.Jumped && r.State==B.Retry,"missed obstacles");
                r=new R(27);Tick(new(){zone=2});Tick(new(){zone=3});Tick(new(){delay=6,start=true});
                Tick(new(){back=true});
                for(int i=0;i<6*hz && r.State==B.Corridor;i++)Tick(new(){move=1,sprint=true});
                Check(r.Captor==null || r.Delay==0 && r.Latch==0,"pending cue at death");
                r=new R(27);Wait(1);
                Check(r.CarSeen && r.ScareSeen && r.First==0 && r.Spent==0,"skipped feeds");
                r=new R(26);
                for(int i=0;i<3*hz && r.Reading==R.Sheet.None;i++)Tick(Pilot(r));
                Check(r.Reading==R.Sheet.Route,"route map");
                Tick(new(){act=true});Tick(new(){act=true});Check(r.Reading==R.Sheet.Route,"repeat stairs");
                float frozen=r.Time;Wait(6);Check(r.Time==frozen && r.Entry(0).Contains("Blocked"),"retained route notes");
                Check(R.BreachFront-2*.89f>R.Landing,"all pursuers beyond gap");
                r=new R(28,true);Tick(new(){act=true});Wait(1.2f);
                Tick(new(){move=-1});Check(r.State==B.Rain,"return to support");
                r=new R(28);
                for(int i=0;i<14*hz && r.State==B.Rain;i++)Tick(new(){move=1,sprint=true});
                Check(r.Noisy && r.Captor!=null,"sprinting");
                r=new R(28);
                Tick(new(){low=true});
                for(int i=0;i<24*hz;i++)Tick(new(){move=1});
                Check(r.State==B.Rain && r.CanTakeCover && r.X==R.CoverLeft && r.Speed==0,"crouch cannot bypass cabinet");
                Tick(new(){act=true});
                Wait(.4f);
                Check(r.Hidden && r.InCoverLane,"enter near side");
                Tick(new(){move=-1});
                Check(!r.InCoverLane && !r.CanTakeCover,"retreat from cover");
                Tick(new(){move=1});
                Check(r.CanTakeCover,"turn back to cover");
                Tick(new(){act=true});
                Wait(.4f);
                void LightRain(){for(int i=0;i<12*hz && r.RainClock>.1f;i++)Tick();}
                LightRain();
                for(int i=0;i<2*hz && !r.Noisy;i++)Tick(new(){move=1,low=true,sprint=true});
                Check(r.Low && r.Keeper.Alert>0 && r.Keeper.Alert<.7f,"first splash warning");
                for(int i=0;i<.62f*hz;i++)Tick(new(){move=1});
                Check(r.Keeper.Alert<.7f,"time to release after warning");
                Wait(1.6f);
                Check(r.Keeper.Alert==0 && r.Hidden,"freeze after one splash");
                LightRain();
                for(int i=0;i<8*hz && r.State==B.Rain;i++)
                {
                    Tick(new(){move=1});
                    if(r.Keeper.depth>0 && r.Keeper.depth<1)Check(r.Keeper.x==R.CoverRight,"round cabinet");
                }
                Check(r.Captor==r.Keeper && r.Keeper.depth==0 && Abs(r.Keeper.x-r.X)<.46f,"exposed catch");
                // Come back from the far side, including a stop with Notes open in cover.
                r=new R(28);
                for(int i=0;i<40*hz && r.X<24.5f;i++)Tick(Pilot(r));
                Check(!r.Noisy && r.X>=24.5f && !r.CanTakeCover,"quiet crossing and clear exit");
                for(int i=0;i<2*hz;i++)Tick(new(){move=-1});
                Check(r.CanTakeCover && r.X==R.CoverRight,"far end blocks crouching");
                Tick(new(){act=true});
                for(int i=0;i<4*hz && r.X>21.6f;i++)Tick(new(){move=-1});
                Tick(new(){notes=true});
                float rain=r.RainClock;
                Wait(2);
                Check(r.Hidden && r.RainClock==rain,"hold position in notes");
                Tick(new(){act=true});
                for(int i=0;i<12*hz && (!r.Heavy || r.RainLeft<3.5f);i++)Tick();
                for(int i=0;i<4*hz;i++)Tick(new(){move=-1});
                Check(!r.Noisy && !r.InCoverLane && r.X<R.CoverLeft,"quiet return");
            }
            File.WriteAllText(Folder+"logic.txt","PASS "+report);Status="PASS "+report;}
            finally{Difficulty.ReviewMode(original);}
        }
    }
}
