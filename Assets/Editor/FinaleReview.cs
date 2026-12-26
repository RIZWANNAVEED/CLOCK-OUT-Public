using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor.Media;
using System.Collections.Generic;
using UnityEngine.InputSystem.LowLevel;
using Beat=ClockOut.FinaleRun.Beat;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class FinaleReview
    {
        public static string Status;
        static void Check(bool ok,string note)
        {
            if(!ok)throw new Exception(Status="FAIL "+note);
        }
        [UnityEditor.MenuItem("CLOCK OUT/Check The Broken Promise")]
        public static void Run()
        {
            var r=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !r.ManualAdvance){Status="Preparing";r.StartCoroutine(Review(r));}
        }
        [UnityEditor.MenuItem("CLOCK OUT/Record The Broken Promise")]
        public static void Record()
        {
            var host=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !host.ManualAdvance){Status="Preparing";host.StartCoroutine(Film(host));}
        }
        [UnityEditor.MenuItem("CLOCK OUT/Record Sang Banay Jahan")]
        public static void ScoreReview()
        {
            var host=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !host.ManualAdvance){Status="Preparing";host.StartCoroutine(Live(host));}
        }

        // Record the live sample clock. The MP4 carries the clean song, without the effects bus.
        static IEnumerator Live(Overtime host)
        {
            bool background=Application.runInBackground;
            try
            {
                Application.runInBackground=true;
                host.ManualAdvance=true;host.ReviewFinale();
                var keys=new List<HouseInput>();
                var route=Play(host,false,null,keys);
                while(route.MoveNext()){}
                host.ReviewFinale();
                var r=host.Finale;
                foreach(var key in keys)
                {
                    if(r.CanContinue)break;
                    host.HouseStep(.08f,key);
                }
                Check(r.CanContinue && !host.ReviewSource.isPlaying,"silent before consent");
                var wait=new WaitForEndOfFrame();
                yield return wait;
                var clip=host.ReviewSource.clip;
                Check(clip.channels==2 && clip.frequency==44100,"master format");
                string file="Library/ArtReview/SangBanayJahan.mp4";
                Directory.CreateDirectory("Library/ArtReview");
                const int fps=15,block=44100/fps;
                var video=new VideoTrackAttributes{width=(uint)Screen.width,height=(uint)Screen.height,
                    frameRate=new MediaRational(fps),includeAlpha=false,bitRateMode=UnityEditor.VideoBitrateMode.High};
                var track=new AudioTrackAttributes{sampleRate=new MediaRational(44100),channelCount=2,language="urd"};
                using var encoder=new MediaEncoder(file,video,track);
                var samples=new float[block*2];
                int frame=0;
                bool paused=false;
                host.ReviewSong=true;
                host.HouseStep(.01f,new HouseInput{act=true});
                Check(host.ReviewSource.isPlaying,"song start");
                float start=Time.realtimeSinceStartup;
                while(r.Scored && Time.realtimeSinceStartup-start<182)
                {
                    host.HouseStep(Time.unscaledDeltaTime,default);
                    if(!paused && r.SongTime>7)
                    {
                        paused=true;
                        host.HouseStep(.01f,new HouseInput{pause=true});
                        float old=r.SongTime;
                        yield return new WaitForSecondsRealtime(.8f);
                        Check(r.SongTime==old && !host.ReviewSource.isPlaying,"score pause");
                        host.Menu.ReviewResumeForAccess();
                        Check(host.ReviewSource.isPlaying && Mathf.Abs(host.ReviewSource.time-old)<.25f,"score resume");
                    }
                    yield return wait;
                    if(frame>r.SongTime*fps)continue;
                    Status="Live "+r.State+" "+r.SongTime;
                    var image=ScreenCapture.CaptureScreenshotAsTexture();
                    try
                    {
                        while(frame<=r.SongTime*fps && frame*block<clip.samples)
                        {
                            Check(encoder.AddFrame(image),"frame");
                            Check(clip.GetData(samples,frame*block),"decode");
                            int count=Math.Min(block,clip.samples-frame*block)*2;
                            if(count<samples.Length)Array.Clear(samples,count,samples.Length-count);
                            using var data=new Unity.Collections.NativeArray<float>(samples,Unity.Collections.Allocator.Temp);
                            Check(encoder.AddSamples(data),"audio");
                            frame++;
                        }
                    }
                    finally{UnityEngine.Object.Destroy(image);}
                }
                Check(r.State==Beat.Credits && !host.ReviewSource.isPlaying && frame*block>=clip.samples,"natural end");
                while(r.State==Beat.Credits){host.HouseStep(Time.unscaledDeltaTime,default);yield return wait;}
                Check(r.State==Beat.Complete,"completion");
                Status="PASS "+file+" frames "+frame+" duration "+r.SongTime;
            }
            finally{host.ReviewSong=false;host.ManualAdvance=false;Application.runInBackground=background;}
        }
        static IEnumerator Film(Overtime host)
        {
            bool background=Application.runInBackground;
            try
            {
                Application.runInBackground=true;host.ManualAdvance=true;host.ReviewFinale();
                var keys=new List<HouseInput>();
                var route=Play(host,false,null,keys);
                while(route.MoveNext()){}
                host.ReviewFinale();
                var wait=new WaitForEndOfFrame();
                yield return wait;
                string file="Library/ArtReview/HouseMotion.mp4";
                var video=new VideoTrackAttributes{width=(uint)Screen.width,height=(uint)Screen.height,
                    frameRate=new MediaRational(25),includeAlpha=false,bitRateMode=UnityEditor.VideoBitrateMode.High};
                using var encoder=new MediaEncoder(file,video);
                int frame=0;
                foreach(var key in keys)
                {
                    var r=host.Finale;
                    // Keep the entire house route. Trim only the review's 25-second idle reading test.
                    bool record=r.State!=Beat.Letter || r.Age<5;
                    Status="Recording "+r.State+" "+frame;
                    for(int i=0;i<2;i++)
                    {
                        host.HouseStep(.04f,i==0?key:key.Held());
                        if(!record)continue;
                        yield return wait;
                        var image=ScreenCapture.CaptureScreenshotAsTexture();
                        try{Check(encoder.AddFrame(image),"film");frame++;}
                        finally{UnityEngine.Object.Destroy(image);}
                    }
                }
                Check(host.Finale.State==Beat.Complete,"film complete");
                Status="PASS "+file+" frames "+frame;
            }
            finally{host.ManualAdvance=false;Application.runInBackground=background;}
        }
        static IEnumerator Shot(string shot)
        {
            Status=shot;
            Directory.CreateDirectory("Library/ArtReview");
            yield return new WaitForEndOfFrame();yield return new WaitForEndOfFrame();
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes("Library/ArtReview/Finale"+shot+".png",frame.EncodeToPNG());
            UnityEngine.Object.Destroy(frame);
        }
        static IEnumerator Review(Overtime host)
        {
            bool bg=Application.runInBackground;
            var settings=InputSystem.settings;
            var mode=settings.editorInputBehaviorInPlayMode;
            var focus=settings.backgroundBehavior;
            float old=AudioListener.volume;
            var screen=InputSystem.AddDevice<Touchscreen>("Companion");
            var keyboard=InputSystem.AddDevice<Keyboard>("Finale keys");
            var wait=new WaitForEndOfFrame();
            void Touch(int key,Phase phase)=>InputSystem.QueueStateEvent(screen,
                new TouchState{touchId=1,position=host.HousePoint(key),phase=phase});
            void Wait(int n){for(int i=0;i<n;i++)host.HouseStep(.1f,default);}
            try
            {
                Application.runInBackground=true;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                AudioListener.volume=0;host.ManualAdvance=true;host.ReviewFinale();
                var r=host.Finale;
                int previous=0;
                foreach(int slot in Campaign.Slots)
                {
                    int current=Campaign.Level(slot);
                    Check(current==previous || current==previous+1,"ordered chapter "+slot);
                    previous=current;
                }
                Check(previous==10,"ten chapters");
                foreach(float ratio in new[]{4f/3,16f/9,18f/9,19.5f/9,20f/9,21f/9})
                {
                    var safe=new Rect(48,24,900*ratio-96,852);
                    float scale=Mathf.Min(safe.width/1440,safe.height/800);
                    Check(safe.Contains(safe.center+new Vector2(687,-372)*scale) &&
                        safe.Contains(safe.center+new Vector2(-696,377)*scale),"safe margins "+ratio);
                    Check(32*scale>=24,"paper size "+ratio);
                }
                var legacy=JsonUtility.FromJson<ShiftProfile>("{\"current\":21,\"furthest\":18,\"rescueReached\":3}");
                Check(legacy.Available(21) && !legacy.Available(23) && Campaign.Level(legacy.current)==4,"v20 slot mapping");
                yield return wait;
                Wait(84);Check(r.State==Beat.Outside,"manual entrance");
                Touch(2,Phase.Began);yield return wait;Check(host.ReadHouse().act,"enter touch");
                yield return wait;Check(!host.ReadHouse().act && host.ReadHouse().held,"touch hold");
                Touch(2,Phase.Ended);yield return wait;
                Touch(1,Phase.Began);yield return wait;Check(host.ReadHouse().right,"right touch");
                Touch(1,Phase.Ended);yield return wait;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Space,Key.UpArrow));
                yield return wait;Check(host.ReadHouse().act && host.ReadHouse().held && host.ReadHouse().up,"keyboard");
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return wait;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));yield return wait;
                Check(host.ReadHouse().act,"E edge");yield return wait;Check(!host.ReadHouse().act,"held E");
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return wait;
                host.HouseStep(.1f,new HouseInput{pause=true});float frozen=r.Time;
                Wait(12);Check(r.Time==frozen,"pause");host.Menu.ReviewResumeForAccess();
                host.ReviewFinale();
                var routeKeys=new List<HouseInput>();
                yield return Play(host,true,screen,routeKeys);
                CheckClocks(routeKeys);
                Wait(6);host.HouseStep(.1f,new HouseInput{choice=2});
                Check(host.Finale.State==Beat.Arrival && !host.Finale.Keys,"replay");
                host.ReviewFinale(24);
                Check(host.Finale.Upstairs && host.Finale.Keys && host.Finale.GroundDone,"upstairs checkpoint");
            Check(!host.Finale.Read && host.Finale.Opening==0 && host.Finale.Attempts==0,"closed restore");
                host.ReviewFinale(25);Wait(5);host.HouseStep(.05f,new HouseInput{choice=3});
                Check(host.Finale==null && host.Menu.ScreenPage==ShiftMenu.Page.Load,"level selection");
                host.BeginReview();host.ReviewFinale(25);Wait(5);host.HouseStep(.05f,new HouseInput{choice=4});
                Check(host.Menu.ScreenPage==ShiftMenu.Page.DifficultySelect,"restart");
                host.BeginReview();
                Status="PASS muted house, rooms, steps, letter first, grief, song cues and six accents, credits, replay, selection, restart and touch";
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(screen);
                settings.backgroundBehavior=focus;settings.editorInputBehaviorInPlayMode=mode;
                Application.runInBackground=bg;AudioListener.volume=old;
                host.ManualAdvance=false;
            }
        }
        static void CheckClocks(List<HouseInput> keys)
        {
            foreach(int hz in new[]{24,30,60,120})
            {
                var run=new FinaleRun(Campaign.House);
                foreach(var key in keys)
                {
                    var input=key;
                    for(float left=.08f;left>.000001f;)
                    {
                        float dt=Mathf.Min(left,1f/60);
                        run.Tick(dt,input);input=input.Held();left-=dt;
                        if(run.Read)break;
                    }
                    if(run.Read)break;
                }
                Check(run.Scored,"score starts at "+hz);
                for(int frame=0;frame<=157*hz;frame++)
                {
                    float sec=frame/(float)hz;
                    run.ScoreAt(sec,hz>=60);
                    if(sec<51.05f)Check(run.Opening==0,"door gate");
                    else if(sec>52.4f)Check(run.Opening==1,"opening");
                    if(sec>88.56f && sec<92.69f)Check(run.State==Beat.Collapse,"chorus");
                    Check(run.Scored,"early credits");
                }
                run.ScoreAt(FinaleRun.TrackLength,false,true);
                Check(run.State==Beat.Credits,"credits");
            }
        }
        public static void Traverse(Overtime host)
        {
            var e=Play(host,false);while(e.MoveNext()){}
        }
        static IEnumerator Play(Overtime host,bool record,Touchscreen screen=null,List<HouseInput> tape=null)
        {
            var r=host.Finale;
            void Step(HouseInput k=default)
            {
                tape?.Add(k);
                float x=r.X,y=r.Y;
                host.HouseStep(.08f,k);
                Check(Mathf.Abs(r.X-x)<.35f && Mathf.Abs(r.Y-y)<.16f,"displacement "+r.State);
                if(!r.Read || r.Attempts<6)Check(r.Opening==0 && r.State<Beat.Give,"premature room");
            }
            void Wait(int frames){for(int i=0;i<frames;i++)Step();}
            void Reach(Beat target)
            {
                for(int i=0;i<460 && r.State!=target;i++)Step();
                Check(r.State==target,"expected "+target+" got "+r.State+" x "+r.X+" mask "+r.Mask);
            }
            void Walk(float x)
            {
                for(int i=0;i<260 && Mathf.Abs(r.X-x)>.2f;i++)
                    Step(new HouseInput{left=x<r.X,right=x>r.X});
                Wait(5);Check(Mathf.Abs(x-r.X)<.41f,"walk "+x+" from "+r.X+" at "+r.State);
            }
            var press=new HouseInput{act=true};
            var push=new HouseInput{held=true};
            IEnumerator Touch(int i,bool down)
            {
                InputSystem.QueueStateEvent(screen,new TouchState{touchId=2,position=host.HousePoint(i),phase=down?Phase.Began:Phase.Ended});
                yield return new WaitForEndOfFrame();
                Step(host.ReadHouse());
            }
            Check(r!=null && r.Save==23,"handoff");
            Wait(21);if(record)yield return Shot("Arrival");
            Reach(Beat.Outside);Step(press);Wait(11);if(record)yield return Shot("FrontDoor");
            Wait(8);if(record)yield return Shot("Entrance");
            Reach(Beat.Hall);Wait(5);
            if(record)yield return Shot("Living");
            Walk(-1.32f);Step(press);Wait(11);if(record)yield return Shot("Photo");
            Reach(Beat.Hall);
            Walk(-10.91f);if(record)yield return Shot("Depth");
            Walk(-8.75f);Step(press);Wait(11);if(record)yield return Shot("Latch");Wait(30);
            Check(r.Learned && !r.Keys && r.State==Beat.Hall,"locked");
            if(record)yield return Shot("Locked");
            Walk(1.42f);Step(press);Wait(9);Step(press);Check(!r.Keys,"wait for drawer");Wait(8);if(record)yield return Shot("Drawer");
            if(record){yield return Touch(9,true);yield return Touch(9,false);}else Step(press);
            Reach(Beat.Hall);Check(r.Keys,"manual keys");
            for(int i=1;i<=6;i++)
            {
                if(i==5)
                {
                    if(record){Walk(17.6f);yield return Shot("StairJoin");}
                    Walk(20);Step(new HouseInput{up=true});Wait(49);
                    if(record)yield return Shot("Stairs");
                    Reach(Beat.Hall);if(record)yield return Shot("Landing");Check(r.Save==24 && r.Upstairs,"climb");
                    Walk(35);if(record)yield return Shot("Upper");
                    Walk(46.24f);Step(press);Check(r.State==Beat.Hall,"master gate");
                }
                if(record && i==3){Walk(3.4f);yield return Shot("LivingJoin");}
                if(record && i==4){Walk(11.7f);yield return Shot("Gallery");}
                float x=FinaleRun.Centres[i];
                Walk(x-.77f);Step(press);Wait(18);if(record && i==1)yield return Shot("Threshold");
                Reach(Beat.Room);Walk(x+1.21f);
                if(record)yield return Shot(r.Room.ToString());
                Step(press);Wait(13);
                if(i==5 && record)yield return Shot("Bear");
                Reach(Beat.Room);Check(r.Visited(i),"inspection "+i);
                Walk(x-.66f);Step(press);Reach(Beat.Hall);
            }
            Check(r.All,"all rooms");Walk(45.8f);
            Walk(46.16f);Check(r.Action=="READ LETTER","physical note");
            if(record)yield return Shot("Note");
            Step(press);Reach(Beat.Pickup);Wait(29);if(record)yield return Shot("Pickup");
            Wait(16);if(record)yield return Shot("Lift");
            Reach(Beat.Letter);Wait(10);
            for(int page=0;page<=FinaleRun.LastPage;page++)
            {
                Check(r.Page==page,"page "+page);
                if(record)yield return Shot(page==0?"Letter":"Letter"+(page+1));
                if(record){yield return Touch(2,true);yield return Touch(2,false);}else Step(press);
            }
            if(record)
            {
                float read=r.Age;Step(new HouseInput{pause=true});Wait(18);
                Check(r.Age==read,"paused letter");host.Menu.ReviewResumeForAccess();
            }
            while(r.Age<20.38f)Step(press);
            Check(!r.Read && !r.CanContinue && !host.ReviewSource.isPlaying,"early dismissal");
            Wait(150);Check(r.CanContinue && !r.Read,"unlimited reading");
            if(record){yield return Shot("Continue");yield return Touch(2,true);yield return Touch(2,false);}else Step(press);
            Reach(Beat.Grief);Wait(22);if(record)yield return Shot("Disbelief");
            Wait(62);if(record)yield return Shot("Realization");
            Wait(111);if(record)yield return Shot("Grief");
            if(record)
            {
                float t=r.Time;Step(new HouseInput{pause=true});Wait(12);
                Check(t==r.Time,"grief paused");host.Menu.ReviewResumeForAccess();
            }
            Wait(53);if(record)yield return Shot("Falling");
            Reach(Beat.Knock);Wait(18);if(record)yield return Shot("Handle");
            Reach(Beat.Blocked);Wait(43);if(record)yield return Shot("Blocked");
            Reach(Beat.Push);
            for(int n=1;n<=6;n++)
            {
                Check(r.Attempts==n && r.Ready,"attempt "+n);
                if(record)
                {
                    yield return Touch(2,true);yield return Touch(2,false);
                    Check(r.Accented,"touch accent");
                    Step(press);Step(press);Step(press);
                    if(n==5)yield return Shot("Force");
                }
                while(r.State==Beat.Push && r.Attempts==n)Step(push);
            }
            Check(Mathf.Abs(r.SongTime-51.05f)<.09f,"first chorus");
            Reach(Beat.Give);Wait(13);if(record)yield return Shot("Opening");
            Reach(Beat.Reunion);Wait(26);if(record)yield return Shot("Found");
            Reach(Beat.Reveal);Wait(24);if(record)yield return Shot("Reveal");

            Reach(Beat.Reach);Wait(21);if(record)yield return Shot("Eyes");
            Wait(93);if(record)yield return Shot("Reach");
            Wait(112);if(record)yield return Shot("Withdrawal");
            Reach(Beat.Collapse);Wait(32);if(record)yield return Shot("Knees");
            Reach(Beat.Memory);Wait(34);if(record)yield return Shot("Memory");
            Reach(Beat.Stand);Wait(58);if(record)yield return Shot("Stand");
            Reach(Beat.Embrace);Wait(41);if(record)yield return Shot("Embrace");Wait(27);if(record)yield return Shot("Shadow");Wait(77);if(record)yield return Shot("Callback");
            Reach(Beat.Photo);Wait(56);if(record)yield return Shot("Bedside");
            Reach(Beat.Black);Reach(Beat.Promise);Wait(55);if(record)yield return Shot("Promise");Wait(55);if(record)yield return Shot("Goodbye");
            Reach(Beat.Studio);Wait(33);if(record)yield return Shot("Studio");
            Reach(Beat.Credits);Wait(56);if(record)yield return Shot("Credits");
            Reach(Beat.Complete);Wait(15);if(record)yield return Shot("Complete");
        }
    }
}
