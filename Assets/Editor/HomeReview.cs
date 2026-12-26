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
            try
            {
                Application.runInBackground=true;
                host.ManualAdvance=true;
                host.ReviewHome(17);
                Directory.CreateDirectory("Builds");
                string file="Builds/RunHome-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mp4";
                Status="Recording "+file;
                var video=new VideoTrackAttributes{width=(uint)Screen.width,height=(uint)Screen.height,
                    frameRate=new MediaRational(fps),includeAlpha=false,bitRateMode=UnityEditor.VideoBitrateMode.High};
                using var encoder=new MediaEncoder(file,video);
                for(int i=0;i<fps*7;i++)
                {
                    host.RunStep(1f/fps,new RunInput{right=i==36,left=i==144});
                    yield return wait;
                    var frame=ScreenCapture.CaptureScreenshotAsTexture();
                    try{Check(encoder.AddFrame(frame),"encode run");}
                    finally{UnityEngine.Object.Destroy(frame);}
                }
                Status="Saved "+file;
            }
            finally
            {
                host.ManualAdvance=false;
                Application.runInBackground=bg;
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
            if(r.Gap<8f && !miss && r.HasNext && r.Next.Occupies(r.Lane))
            {
                var exit=r.Next.Exit(r.Lane);
                cmd.left=exit<r.Lane;cmd.right=exit>r.Lane;
            }
            return cmd;
        }
        static void Rules()
        {
            foreach(float fps in new[]{24,30,60,90,120})
            {
                var run=new HomeRun(17);
                float last=100;bool regen=false;
                for(int j=0;j<fps*150 && run.Save==17;j++)
                {
                    float before=run.Stride;
                    run.Tick(1/fps,Route(run));
                    Check((run.Stride-before)*fps<2.1f,"stride burst on dodge");
                    Check(run.State!=Beat.Grab && run.State!=Beat.Capture && run.Stumble==0,"route at "+fps+" / "+run.Index);
                    regen|=run.Energy>last;last=run.Energy;
                    Check(run.State!=Beat.Memory && run.State!=Beat.Wake,"no interruption");
                }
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
                    Check(side<0?cmd.left:cmd.right,"horizontal swipe");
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
                Wait(120);Check(host.Home.State==Beat.Retry,"failed climb");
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
                Status="PASS dream, continuous rear chase, muted full route, 24/30/60/90/120 Hz rules, swipes, touch, arrows, Space, pause, bites and retries";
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
            Step(new RunInput{action=true});Wait(6);if(record)yield return Shot("Toss");Wait(30);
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
                if(i==22)yield return Shot("Behind");
                if(i==29)yield return Shot("Bank");
                if(r.Metres>609 && r.Metres<609.55f)yield return Shot("Approach");
                if(r.Index!=last && r.Gap<10.8f && r.State==Beat.Run)
                {
                    last=r.Index;
                    string shot=last switch{0=>"Dodge",1=>"Concrete",2=>"Truck",3=>"Infected",6=>"Pair",9=>"Overpass",13=>"Junction",20=>"Canal",28=>"Fatigue",_=>null};
                    if(shot!=null)yield return Shot(shot);
                }
            }
            Check(grab && r.Memory==3 && r.State==Beat.Gate,"gate after grab "+r.State);
            Wait(26);if(record)yield return Shot("Gate");
            Wait(30);Check(r.State==Beat.Climb,"climb ready");
            for(int i=0;i<HomeRun.ClimbTaps;i++){
                Step(new RunInput{climb=true});Wait(Difficulty.Minimal?3:5);
                if(i==6 && record)yield return Shot("Climb");
            }
            Check(r.State==Beat.Vault,"vault");Wait(5);if(record)yield return Shot("Vault");
            Wait(30);if(record)yield return Shot("Landing");
            Wait(39);Check(r.State==Beat.Walk && r.WalkX==0,"no auto walk");
            for(int i=0;i<25;i++)Step(new RunInput{right=true});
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
