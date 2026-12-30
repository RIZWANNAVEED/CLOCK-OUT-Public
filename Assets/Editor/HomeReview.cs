using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEditor.Media;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Beat=ClockOut.HomeRun.Beat;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class HomeReview
    {
        public static string Status;
        static void Check(bool ok,string note)
        {
            if(!ok)throw new Exception(Status="FAIL "+note);
        }
        [UnityEditor.MenuItem("CLOCK OUT/Check The Run Home")]
        public static void Run()
        {
            var r=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !r.ManualAdvance)r.StartCoroutine(Review(r));
        }
        [UnityEditor.MenuItem("CLOCK OUT/Record running preview")]
        public static void Record()
        {
            var host=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && host && !host.ManualAdvance)host.StartCoroutine(Preview(host));
        }
        static IEnumerator Preview(Overtime host)
        {
            const int fps=30;
            var wait=new WaitForEndOfFrame();
            bool bg=Application.runInBackground;
            float volume=AudioListener.volume;
            AudioListener.volume=0;
            try
            {
                Application.runInBackground=true;
                host.ManualAdvance=true;
                host.ReviewHome(16);
                Directory.CreateDirectory("Builds");
                Directory.CreateDirectory("Library/ArtReview");
                string file="Builds/RunHome-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mp4";
                Status="Recording "+file;
                var video=new VideoTrackAttributes{width=(uint)Screen.width,height=(uint)Screen.height,
                    frameRate=new MediaRational(fps),includeAlpha=false,bitRateMode=UnityEditor.VideoBitrateMode.High};
                using var encoder=new MediaEncoder(file,video);
                // Render contiguous excerpts of actual input. Simulate the middle
                // of the course between them without seeking or changing checkpoints.
                var run=host.Home;
                for(int i=0;i<130 && run.State!=Beat.Wreck;i++)host.RunStep(.1f,default);
                Check(run.State==Beat.Wreck,"preview start");
                int motion=0;
                for(int i=0;i<fps*58 && run.State!=Beat.Outside;i++)
                {
                    if(run.State==Beat.Run && run.Metres>34 && run.Metres<582)
                    {
                        while(run.Metres<582)
                        {
                            host.RunStep(.1f,Route(run));
                            Check(run.State==Beat.Run && run.Stumble==0,"preview route");
                        }
                    }
                    var cmd=run.State switch
                    {
                        Beat.Phone=>new RunInput{action=run.Age>.95f},
                        Beat.Door=>new RunInput{action=run.TapAge>.37f},
                        Beat.Run=>Route(run),
                        Beat.Climb=>new RunInput{climb=run.TapAge>.38f},
                        Beat.Walk=>new RunInput{right=true},
                        _=>default
                    };
                    host.RunStep(1f/fps,cmd);
                    if(i%30==0)Status="Recording "+run.State+" "+i;
                    yield return wait;
                    var frame=ScreenCapture.CaptureScreenshotAsTexture();
                    try
                    {
                        Check(encoder.AddFrame(frame),"encode run");
                        if(run.State==Beat.Run && run.Metres>=6 && motion<26 && run.Metres<16)
                        {
                            File.WriteAllBytes("Library/ArtReview/HomeStride"+motion+".png",frame.EncodeToPNG());
                            motion++;
                        }
                    }
                    finally{UnityEngine.Object.Destroy(frame);}
                }
                Check(run.State==Beat.Outside && motion==26,"preview arrival");
                Status="Saved "+file;
            }
            finally
            {
                host.ManualAdvance=false;
                Application.runInBackground=bg;
                AudioListener.volume=volume;
                host.BeginReview();
            }
        }
        static IEnumerator Shot(string shot)
        {
            Status=shot;
            Directory.CreateDirectory("Library/ArtReview");
            yield return new WaitForEndOfFrame();yield return new WaitForEndOfFrame();
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes("Library/ArtReview/Home"+shot+".png",frame.EncodeToPNG());
            UnityEngine.Object.Destroy(frame);
        }
        static RunInput Route(HomeRun r,bool miss=false)
        {
            var cmd=new RunInput();
            if(r.HasNext && !miss && r.Gap<r.Warning-4 && r.Next.Occupies(r.Lane) &&
                (r.Primed==0 || r.TapAgeInLane>=.23f))
            {
                var exit=r.Next.Exit(r.Lane);
                cmd.left=exit<r.Lane;cmd.right=exit>r.Lane;
            }
            return cmd;
        }
        // Start each row in each lane, including the two-step detours a
        // perfect playthrough might never need. Allow 650 ms recognition and
        // 280 ms between taps, rounded to the next actual input frame.
        internal static void Lanes(float fps)
        {
            float dt=1/fps;
            var input=new RunInput{right=true};
            var test=new HomeRun(17);
            test.Tick(dt,input);
            Check(test.Primed==1 && test.Lane==0,"one tap leans");
            test.Tick(dt,new RunInput{left=true});
            Check(test.Primed==-1 && test.Lane==0,"opposite re-arms");
            for(float t=0;t<HomeRun.TapWindow+dt;t+=dt)test.Tick(dt,default);
            Check(test.Primed==0 && test.Lane==0,"timeout");
            test.Tick(dt,input);test.Tick(dt,default);test.Tick(dt,input);
            Check(test.Lane==1 && test.Primed==0,"two distinct taps");
            test.Tick(dt,new RunInput{left=true,swipe=true});
            Check(test.Lane==0 && test.Primed==0,"one swipe per lane");

            float before=0;
            for(int i=0;;i++)
            {
                var run=new HomeRun(17){Index=i};
                if(!run.HasNext)break;
                Check(run.Next.at<HomeRun.TurnAt,"driveway clear");
                foreach(int lane in new[]{-1,0,1})
                {
                    run=new HomeRun(17){Index=i,Metres=before,Lane=lane,Depth=lane};
                    float tap=999;
                    int count=0;
                    int exit=run.Next.Exit(lane);
                    for(int f=0;f<fps*10 && run.Index==i;f++)
                    {
                        RunInput hit=default;
                        if(run.Gap<run.Warning && run.Metres>=8 && tap==999)tap=run.Clock+.65f;
                        if(run.Lane!=exit && run.Clock>=tap)
                        {
                            hit.left=exit<run.Lane;hit.right=!hit.left;
                            tap=run.Clock+.28f;count++;
                        }
                        run.Tick(dt,hit);
                    }
                    Check(run.Index==i+1 && run.Passed && run.State==Beat.Run && count==2*Mathf.Abs(exit-lane),
                        $"lane {lane} row {i} {fps}Hz {Difficulty.Mode} taps {count}, depth {run.Depth}");
                }
                before=run.Last.at;
            }
        }

        static void Rules()
        {
            foreach(float fps in new[]{24,30,60,90,120})
            {
                Lanes(fps);
                var run=new HomeRun(17);
                float mid=0,last=100;bool regen=false;
                for(int j=0;j<fps*150 && run.Save==17;j++)
                {
                    float before=run.Stride;
                    run.Tick(1/fps,Route(run));
                    Check((run.Stride-before)*fps<2.1f,"stride burst on dodge");
                    Check(run.State!=Beat.Grab && run.State!=Beat.Capture && run.Stumble==0,"route at "+fps+" / "+run.Index);
                    if(run.Metres>300 && mid==0)mid=run.Speed;
                    regen|=run.Energy>last;last=run.Energy;
                    Check(run.State!=Beat.Memory && run.State!=Beat.Wake,"no interruption");
                }
                Check(mid>5.3f && run.Speed>mid+.5f,"speed ramp");
                Check(regen && last>0 && last<40 && run.Memory==3 && run.Save==18,"balance "+last+" at "+fps);
            }
        }
        static IEnumerator Review(Overtime host)
        {
            bool bg=Application.runInBackground;
            var settings=InputSystem.settings;
            var mode=settings.editorInputBehaviorInPlayMode;
            var focus=settings.backgroundBehavior;
            float old=AudioListener.volume;
            var screen=InputSystem.AddDevice<Touchscreen>("Chase");
            var keyboard=InputSystem.AddDevice<Keyboard>("Run keys");
            var wait=new WaitForEndOfFrame();
            void Touch(int key,Phase phase)=>InputSystem.QueueStateEvent(screen,
                new TouchState{touchId=1,position=host.HomePoint(key),phase=phase});
            void Wait(int n){for(int i=0;i<n;i++)host.RunStep(.1f,default);}
            try
            {
                Application.runInBackground=true;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                AudioListener.volume=0;host.ManualAdvance=true;host.ReviewHome(17);
                var runner=GameObject.Find("Ayaan • road sprint");
                Check(runner && runner.TryGetComponent<SkinnedMeshRenderer>(out var skin)
                    && skin.bones.Length==15 && skin.sharedMesh.vertexCount>1000
                    && skin.sharedMaterial.shader.isSupported,"3D chase rig");
                Status="Rules";Rules();
                // Miss three separate solid rows. Regaining distance must not clear a strike.
                for(int hit=1;hit<=3;hit++)
                {
                    var test=host.Home;
                    test.Lane=test.Next.lane;test.Depth=test.Lane;
                    test.Metres=test.Next.at-.1f;
                    host.RunStep(.05f,default);
                    Check(test.ObstacleHits==hit && test.State==(hit==3?Beat.Capture:Beat.Run),"solid "+hit);
                    if(hit<3)
                    {
                        Wait(12);
                        Check(test.ObstacleHits==hit,"no duplicate strike");
                        if(hit==2)
                        {
                            foreach(int side in new[]{-1,1})
                            {
                                var actor=GameObject.Find("Infected • pursuit "+side);
                                Check(actor && actor.GetComponent<SkinnedMeshRenderer>().sharedMaterial
                                    .GetTexture("_Face").name==(side<0?"Service":"Executive"),"infected cast "+side);
                            }
                            yield return Shot("Pursuit");
                            Wait(2);yield return Shot("PursuitStride");
                        }
                    }
                }
                Wait(29);Check(host.Home.State==Beat.Retry,"third impact caught");
                host.RunStep(.1f,new RunInput{action=true});
                Check(host.Home.State==Beat.Run && host.Home.ObstacleHits==0,"clear strikes on retry");
                // Exercise the fallback without leaving its override active.
                try
                {
                    host.ReviewHome(18);
                    Overtime.ReviewFlatRunner=true;
                    host.ReviewHome(17);Wait(17);
                    Check(GameObject.Find("Ayaan • rear stride"),"sprite fallback");
                    yield return Shot("Fallback");
                    host.Home.Lead=2;Wait(3);
                    Check(GameObject.Find("Infected • rear pursuit -1"),"sprite pursuit");
                    yield return Shot("FallbackPursuit");
                }
                finally
                {
                    Overtime.ReviewFlatRunner=false;
                }
                host.ReviewHome(18);host.ReviewHome(17);
                // Editor menu commands may begin after input was already polled for this frame.
                yield return wait;
                for(int i=0;i<2;i++)
                {
                    Touch(i,Phase.Began);yield return wait;
                    var cmd=host.ReadHome();
                    Check(i==0?cmd.left:cmd.right,"touch "+i);
                    yield return wait;cmd=host.ReadHome();
                    Check(!cmd.left && !cmd.right && !cmd.climb,"touch hold");
                    Touch(i,Phase.Ended);yield return wait;
                }
                foreach(int side in new[]{-1,1})
                {
                    void Swipe(Phase phase,float amount)=>InputSystem.QueueStateEvent(screen,
                        new TouchState{touchId=2,position=Screen.safeArea.center+Vector2.right*(side*amount*Screen.safeArea.width),phase=phase});
                    Swipe(Phase.Began,0);yield return wait;host.ReadHome();
                    Swipe(Phase.Moved,.11f);yield return wait;var cmd=host.ReadHome();
                    Check(cmd.swipe && (side<0?cmd.left:cmd.right),"horizontal swipe");
                    Swipe(Phase.Moved,.20f);yield return wait;cmd=host.ReadHome();
                    Check(!cmd.left && !cmd.right,"one lane per swipe");
                    Swipe(Phase.Ended,.2f);yield return wait;host.ReadHome();
                }
                foreach(var key in new[]{Key.LeftArrow,Key.RightArrow,Key.UpArrow,Key.DownArrow,Key.Space})
                {
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));yield return wait;
                    var cmd=host.ReadHome();
                    Check(key==Key.LeftArrow?cmd.left:key==Key.RightArrow?cmd.right:key==Key.Space?cmd.action:!cmd.climb && !cmd.action && !cmd.left && !cmd.right,"key "+key);
                }
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return wait;
                host.RunStep(.1f,new RunInput{pause=true});Wait(5);
                Check(host.Menu.Visible && host.Home.Clock==0,"pause");host.Menu.ReviewResumeForAccess();
                for(int tap=0;tap<2;tap++)
                {
                    Touch(1,Phase.Began);yield return wait;host.RunStep(.05f,host.ReadHome());
                    yield return wait;host.RunStep(.1f,host.ReadHome());
                    Check(host.Home.Lane==tap,"virtual double tap "+tap);
                    Touch(1,Phase.Ended);yield return wait;host.RunStep(.05f,host.ReadHome());
                }
                for(int tap=0;tap<2;tap++)
                {
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.LeftArrow));yield return wait;
                    host.RunStep(.05f,host.ReadHome());yield return wait;host.RunStep(.1f,host.ReadHome());
                    Check(host.Home.Lane==1-tap,"keyboard double tap "+tap);
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return wait;host.RunStep(.05f,host.ReadHome());
                }
                host.ReviewHome(17);
                for(int i=0;i<380 && host.Home.State!=Beat.Grab;i++)host.RunStep(.1f,Route(host.Home,host.Home.Index==3));
                Check(host.Home.State==Beat.Grab,"interception");
                Touch(4,Phase.Began);yield return wait;host.RunStep(.1f,host.ReadHome());
                yield return wait;host.RunStep(.2f,host.ReadHome());
                Check(host.Home.Count==1,"no held space repeats");Touch(4,Phase.Ended);yield return wait;
                Wait(49);Check(host.Home.State==Beat.Capture,"bite starts");yield return Shot("Capture");
                Wait(24);Check(host.Home.State==Beat.Retry,"failed grab");
                host.RunStep(.1f,new RunInput{action=true});
                Check(host.Home.Save==17 && host.Home.Energy==100 && host.Home.Metres==0,"running restore");
                host.ReviewHome(18);Wait(58);
                Check(!GameObject.Find("Ayaan • road sprint"),"release chase rig at gate");
                Touch(4,Phase.Began);yield return wait;host.RunStep(.1f,host.ReadHome());
                yield return wait;host.RunStep(.2f,host.ReadHome());
                Check(host.Home.Count==1,"climb edge");Touch(4,Phase.Ended);yield return wait;
                Wait(91);yield return Shot("WallCatch");
                Wait(29);Check(host.Home.State==Beat.Retry,"failed climb");
                host.RunStep(.1f,new RunInput{action=true});
                Check(host.Home.State==Beat.Gate && host.Home.Count==0,"gate retry");
                host.ReviewHome();Wait(155);
                Touch(4,Phase.Began);yield return wait;host.RunStep(.1f,host.ReadHome());
                Check(host.Home.State==Beat.Lure,"phone tap");Touch(4,Phase.Ended);yield return wait;
                host.ReviewHome(18);Wait(56);
                for(int i=0;i<10;i++){host.RunStep(.1f,new RunInput{climb=true});Wait(2);}
                Wait(68);Check(host.Home.State==Beat.Walk,"neighbourhood");
                Touch(1,Phase.Began);yield return wait;
                for(int i=0;i<6;i++){
                    var walk=host.ReadHome();Check(walk.right,"held walk");
                    host.RunStep(.1f,walk);yield return wait;
                }
                Touch(1,Phase.Ended);yield return wait;
                Check(!host.ReadHome().right && host.Home.WalkX>.4f,"release walk");
                host.ReviewHome();
                yield return Play(host,true);
                Status="PASS wreck to house, sprint, all approach lanes at 24/30/60/90/120 Hz, double taps, swipes, touch, arrows, pause, bites, wall and retries";
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(screen);
                settings.backgroundBehavior=focus;settings.editorInputBehaviorInPlayMode=mode;
                Application.runInBackground=bg;AudioListener.volume=old;
                host.ManualAdvance=false;
            }
        }
        public static IEnumerator Play(Overtime host,bool record)
        {
            var r=host.Home;
            Check(r!=null && r.Save==16,"crash handoff");
            void Step(RunInput cmd=default)=>host.RunStep(.1f,cmd);
            void Wait(int n){for(int i=0;i<n;i++)Step();}
            int seen=0;bool awake=false;
            for(int i=0;i<165 && r.State!=Beat.Phone;i++)
            {
                Step();
                if(i==10 && record)yield return Shot("Unconscious");
                if(r.State==Beat.Memory && r.Age>.85f && seen<r.Memory){
                    Check(!awake && r.Memory==seen+1 && r.Metres==0,"dream order");
                    seen++;
                    if(record)yield return Shot("Dream"+seen);
                }
                if(r.State==Beat.Wake && r.Age>.3f && !awake)
                {
                    Check(seen==3,"shock after memories");awake=true;
                    if(record)yield return Shot("Shock");
                }
                if(record && r.State==Beat.Wreck && r.Age>1.21f && r.Age<1.31f)yield return Shot("Wreck");
            }
            Check(awake && seen==3,"unconscious then wake");
            Check(r.State==Beat.Phone,"phone");if(record)yield return Shot("Phone");
            Step(new RunInput{action=true});Wait(6);if(record)yield return Shot("Toss");Wait(15);if(record)
            {
                yield return Shot("Alarm");
                foreach(string identity in new[]{"Executive","Service"})
                {
                    bool found=false;
                    foreach(var actor in UnityEngine.Object.FindObjectsByType<CharacterMotion>(FindObjectsSortMode.None))
                    {
                        if(actor.name!="Pursuer")continue;
                        bool head=false,body=false;
                        foreach(var part in actor.GetComponentsInChildren<SpriteRenderer>())
                        {
                            if(!part.enabled || !part.sprite || part.sprite.texture.name!=identity)continue;
                            head|=part.name=="Head";
                            body|=part.name=="Spine";
                        }
                        found|=head && body;
                    }
                    Check(found,"missing wreck head or body "+identity);
                }
            }
            Wait(15);
            Check(r.State==Beat.Door,"lure");
            for(int i=0;i<Difficulty.Wreck;i++){Step(new RunInput{action=true});Wait(3);}
            Check(r.State==Beat.Exit,"force");Wait(5);if(record)yield return Shot("Door");
            Wait(17);Check(r.Save==17,"street");
            bool grab=false;
            int last=-1;
            for(int i=0;i<1560 && r.Save!=18;i++)
            {
                if(r.State==Beat.Grab)
                {
                    if(!grab && record){Wait(5);yield return Shot("Grab");}
                    grab=true;
                    Step(new RunInput{action=r.TapAge>.33f});
                }
                else Step(Route(r,!grab && r.Index==3));
                Check(r.Stumble==0 && r.State!=Beat.Capture,"route "+r.Index+" "+r.State);
                if(!record)continue;
                Check(r.State!=Beat.Memory && r.State!=Beat.Wake,"no mid-run cinematics");
                if(i==11)yield return Shot("Lesson");
                if(i==18)yield return Shot("Behind");
                if(i==22)yield return Shot("Tap");
                if(i==28)yield return Shot("Bank");
                if(r.Metres>609 && r.Metres<609.7f)yield return Shot("Approach");
                if(r.Metres>614 && r.Metres<614.7f)yield return Shot("Turn");
                if(r.Metres>618 && r.Metres<618.7f)yield return Shot("Driveway");
                if(r.Index!=last && r.Gap<10.8f && r.State==Beat.Run)
                {
                    last=r.Index;
                    string shot=last switch{0=>"Dodge",1=>"Concrete",2=>"Truck",3=>"Infected",6=>"Pair",9=>"Overpass",13=>"Junction",20=>"Canal",28=>"Fatigue",_=>null};
                    if(shot!=null)yield return Shot(shot);
                }
            }
            Check(grab && r.Memory==3 && r.State==Beat.Gate,"gate after grab "+r.State);
            Wait(26);if(record)yield return Shot("Gate");
            Wait(30);Check(r.State==Beat.Climb,"climb ready");if(record)yield return Shot("Brace");
            for(int i=0;i<HomeRun.ClimbTaps;i++){
                Step(new RunInput{climb=true});Wait(Difficulty.Minimal?3:5);
                if(i==HomeRun.ClimbTaps/2 && record)yield return Shot("Climb");
            }
            Check(r.State==Beat.Vault,"vault");Wait(5);if(record)yield return Shot("Vault");
            Wait(4);if(record)yield return Shot("Crest");Wait(26);if(record)yield return Shot("Landing");
            Wait(39);Check(r.State==Beat.Walk && r.WalkX==0,"no auto walk");
            for(int i=0;i<25;i++)Step(new RunInput{right=true});
            Check(r.Velocity>3 && r.WalkX>7,"run through neighbourhood");
            float old=r.WalkX;
            for(int i=0;i<17;i++)Step(new RunInput{left=true});
            Check(r.WalkX<old,"walk back");
            if(record)yield return Shot("Lane");
            for(int i=0;i<230 && r.State==Beat.Walk;i++)
            {
                float from=r.WalkX;
                Step(new RunInput{right=true});
                if(record && from<13 && r.WalkX>=13)yield return Shot("StreetJoin");
            }
            Check(r.State==Beat.Outside && r.WalkX==HomeRun.WalkLength,"threshold");
            Wait(20);if(record)yield return Shot("House");
            Wait(40);Check(r.State==Beat.Complete,"completed");if(record)yield return Shot("Complete");
        }
    }
}
