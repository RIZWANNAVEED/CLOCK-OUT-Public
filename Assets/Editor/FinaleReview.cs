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
                Check(previous==11 && Campaign.Level(Campaign.Finished)==11 && Campaign.Slots.Length==28,"eleven chapters and credits");
                foreach(float ratio in new[]{4f/3,16f/9,18f/9,19.5f/9,20f/9,21f/9})
                {
                    var safe=new Rect(48,24,900*ratio-96,852);
                    float scale=Mathf.Min(safe.width/1440,safe.height/800);
                    Check(safe.Contains(safe.center+new Vector2(687,-372)*scale) &&
                        safe.Contains(safe.center+new Vector2(-696,377)*scale),"safe margins "+ratio);
                    Check(32*scale>=24,"paper size "+ratio);
                }
                var legacy=ShiftProfile.UpgradeFixture("{\"current\":21,\"furthest\":18,\"rescueReached\":3}");
                Check(legacy.current==21 && legacy.Available(21) && !legacy.Available(23) && legacy.Available(26) && !legacy.Available(27) && Campaign.Level(legacy.current)==5 && Campaign.Title(legacy.current)=="THE RESCUE","v20 slot mapping");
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
                    if(hz==30 && run.CanContinue && key.act)
                    {
                        for(int i=0;i<400;i++)run.Tick(.08f,default);
                        Check(!run.Read && run.CanContinue,"no automatic close");
                    }
                    if(hz==24 && run.State==Beat.Letter)
                    {
                        Check(run.Page==0 && !run.Read,"first page");
                        run.Tick(.01f,new HouseInput{skipLetter=true});
                        Check(run.Scored && run.SongTime==0,"immediate skip");
                        break;
                    }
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
        [UnityEditor.MenuItem("CLOCK OUT/Check house coverage")]
        public static void Coverage()
        {
            var host=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !host.ManualAdvance)host.StartCoroutine(Viewports(host));
        }
        static IEnumerator Viewports(Overtime host)
        {
            float volume=AudioListener.volume;
            bool background=Application.runInBackground;
            try
            {
                host.ManualAdvance=true;AudioListener.volume=0;Application.runInBackground=true;
                int frames=0;
                foreach(var (w,h) in new[]{(1280,720),(1920,1080),(2160,1080),(2340,1080),
                    (2400,1080),(2520,1080),(2640,1080),(2048,1536)})
                {
                    Status="Checking "+w;
                    host.ReviewFinale(23);
                    var camera=GameObject.Find("House camera").GetComponent<Camera>();
                    var root=camera.transform.parent;
                    var hall=root.Find("Connected halls");
                    var stairs=hall.Find("Stairwell").GetComponent<SpriteRenderer>();
                    var target=RenderTexture.GetTemporary(w,h,24);
                    var previous=RenderTexture.active;
                    string folder="Library/HouseWings/"+w+"/";
                    Directory.CreateDirectory(folder);
                    var r=host.Finale;
                    int frame=0;
                    void Inspect(string shot)
                    {
                        if(shot==null)
                        {
                            frames++;frame++;
                            var eye=camera.transform.position;
                            float y=camera.orthographicSize,x=y*camera.aspect;
                            Check(Mathf.Abs(camera.aspect-w/(float)h)<.001f,"aspect");
                            var porch=root.Find("Number 27").GetComponent<SpriteRenderer>();
                            Check(porch.enabled==(r.Entry<1),"porch cut "+r.State);
                            if(r.Entry<1)
                            {
                                var plate=porch.bounds;
                                Check(!hall.gameObject.activeSelf && eye.x-x>=plate.min.x && eye.x+x<=plate.max.x &&
                                    eye.y-y>=plate.min.y && eye.y+y<=plate.max.y,"porch bounds");
                                Check(Mathf.Abs(plate.center.y-1.965f)<.001f,"fixed steps");
                                Check(root.Find("Number 27 door").GetComponent<SpriteRenderer>().enabled==
                                    (r.State==Beat.Enter && r.Age>=FinaleRun.PorchContact),"porch hinge");
                            }
                            else if(!hall.gameObject.activeSelf)
                            {
                                int id=(int)r.Room;
                                string name=FinaleRun.Rooms[id];
                                if(id!=7)Check(!root.Find("Folded letter").GetComponent<SpriteRenderer>().enabled,"letter leak "+name);
                                var room=root.Find(id==7?name:name+" interior/"+name).GetComponent<SpriteRenderer>();
                                var bounds=room.bounds;
                                if(id!=7)
                                    foreach(var child in room.transform.parent.GetComponentsInChildren<SpriteRenderer>())
                                        if(child.name=="Door floor")bounds.Encapsulate(child.bounds);
                                Check(room.gameObject.activeInHierarchy && room.enabled,"room enabled");
                                Check(eye.x-x>=bounds.min.x && eye.x+x<=bounds.max.x &&
                                    eye.y-y>=bounds.min.y && eye.y+y<=bounds.max.y,"room bounds "+r.Room+" "+r.State);
                            }
                            else
                            {
                                // During the scored letter insert the view deliberately returns to the landing.
                                if(r.State==Beat.Embrace && r.Age>5)
                                {
                                    var letter=root.Find("Folded letter").GetComponent<SpriteRenderer>();
                                    Check(r.Upstairs && letter.enabled && !root.Find(FinaleRun.Rooms[7]).GetComponent<SpriteRenderer>().enabled,
                                        "isolated landing insert");
                                    if(r.Age>7)Check(Mathf.Abs(eye.x-letter.bounds.center.x)<x && Mathf.Abs(eye.y-letter.bounds.center.y)<y,
                                        "letter framed");
                                }
                                else Check(r.Passage<1 && r.State<Beat.Reunion,"hall leak "+r.State);
                                var bounds=stairs.bounds;
                                if(r.Entry>=1)
                                {
                                    Check(eye.x-x>=-20 && eye.x+x<=52,"hall ends");
                                    if(!r.Upstairs)Check(r.LeftWing?eye.x+x<0:eye.x-x>0,"opposite wing visible");
                                    if(eye.x-x<bounds.min.x)Check(eye.y+y<3.5f && eye.y-y>-.52f,"lower "+r.State);
                                    if(eye.x+x>bounds.max.x)Check(eye.y-y>FinaleRun.Height-.85f,"upper "+r.State);
                                    if(eye.x-x<bounds.max.x)Check(eye.y+y<=bounds.max.y,"stair top");
                                }
                            }
                            if(w!=1280)return;
                            if(r.State==Beat.Climb || r.State==Beat.Enter || (r.Room==FinaleRun.Site.Guest || r.Room==FinaleRun.Site.Living) &&
                                (r.State==Beat.Unlock || r.State==Beat.Return))shot="Motion"+frame.ToString("D4");
                            else return;
                        }
                        if(w!=1280 && w!=2520 && w!=2048 && shot!="KitchenRight")return;
                        camera.Render();
                        RenderTexture.active=target;
                        var image=new Texture2D(w,h,TextureFormat.RGB24,false);
                        image.ReadPixels(new Rect(0,0,w,h),0,0,false);
                        File.WriteAllBytes(folder+shot+".jpg",image.EncodeToJPG(90));
                        UnityEngine.Object.DestroyImmediate(image);
                        RenderTexture.active=previous;
                    }
                    try
                    {
                        camera.targetTexture=target;camera.aspect=w/(float)h;
                        var route=Play(host,false,inspect:Inspect);
                        while(route.MoveNext())yield return route.Current;
                    }
                    finally
                    {
                        camera.targetTexture=null;camera.ResetAspect();RenderTexture.active=previous;
                        RenderTexture.ReleaseTemporary(target);
                    }
                    host.ReviewFinale(24);
                    Check(host.Finale.Upstairs && host.Finale.GroundDone && !host.Finale.Read,"restore");
                    yield return null;
                }
                Status="PASS eight house viewports, "+frames+" frames";
            }
            finally
            {
                host.ManualAdvance=false;Application.runInBackground=background;AudioListener.volume=volume;
            }
        }
        static IEnumerator Play(Overtime host,bool record,Touchscreen screen=null,List<HouseInput> tape=null,Action<string> inspect=null)
        {
            var r=host.Finale;
            void Step(HouseInput k=default)
            {
                tape?.Add(k);
                float x=r.X,y=r.Y;
                host.HouseStep(.08f,k);
                inspect?.Invoke(null);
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
            Wait(21);inspect?.Invoke("Arrival");if(record)yield return Shot("Arrival");
            Reach(Beat.Outside);Wait(6);Check(r.State==Beat.Outside,"wait for deliberate entry");
            Step(press);Wait(10);if(record)yield return Shot("PorchSteps");
            Wait(7);Check(r.PorchSwing==0 && r.X<0,"plant before pushing");
            if(record)yield return Shot("FrontDoor");
            Wait(5);Check(r.PorchSwing>0 && r.Entry<1,"push porch door");
            if(record)yield return Shot("Entrance");
            Wait(6);Check(r.PorchSwing==1 && r.Entry<1,"clear door before crossing");
            if(record)yield return Shot("Sill");
            Wait(3);Check(r.Entry==1 && r.Speed>0,"carry movement into lounge");
            if(record)yield return Shot("Inside");
            Reach(Beat.Room);Wait(5);
            inspect?.Invoke("Living");
            if(record)yield return Shot("Living");
            Walk(-1.32f);Step(press);Wait(11);if(record)yield return Shot("Photo");
            Reach(Beat.Room);
            void Wall(int dir,string side)
            {
                var key=new HouseInput{left=dir<0,right=dir>0};
                for(int n=0;n<110;n++)Step(key);
                float x=r.X;
                for(int n=0;n<66;n++)Step(key);
                Check(r.State==Beat.Room && r.Inside && r.X==x && r.Speed==0 && r.Action=="EXIT ROOM","solid "+side);
                inspect?.Invoke(side);
                Step(press);Wait(10);inspect?.Invoke(side+"Open");
                Reach(Beat.Hall);
                for(int i=0;i<6;i++)Step(new HouseInput{held=true});
                Check(r.State==Beat.Hall && r.Door==0 && Mathf.Abs(r.X-dir*(FinaleRun.LoungeDoor+.76f))<.02f,"arrival "+side);
                inspect?.Invoke(side+"Hall");
                for(int n=0;n<86;n++)Step(new HouseInput{left=dir>0,right=dir<0});
                Check(r.State==Beat.Hall && r.Speed==0 && r.Door==0 &&
                    Mathf.Abs(r.X-dir*FinaleRun.LoungeDoor)<.01f,"independent "+side);
                inspect?.Invoke(side+"End");
                Step(press);Reach(Beat.Room);Wait(6);
                Check(r.Room==FinaleRun.Site.Living && r.Visited(0) && Mathf.Sign(r.X)==dir,"lounge return "+side);
            }
            if(inspect!=null)
            {
                Wall(-1,"Left");yield return null;Wall(1,"Right");yield return null;
            }
            Walk(-4.47f);
            if(record){yield return Shot("LoungeLeft");yield return Touch(2,true);yield return Touch(2,false);}
            else Step(press);
            Reach(Beat.Hall);
            Walk(-10.91f);if(record)yield return Shot("Depth");
            Walk(-8.75f);Step(press);Wait(11);if(record)yield return Shot("Latch");Wait(30);
            Check(r.Learned && !r.Keys && r.State==Beat.Hall,"locked");
            if(record)yield return Shot("Locked");
            Walk(-5.9f);Step(press);Reach(Beat.Room);
            Walk(1.42f);Step(press);Wait(9);Step(press);Check(!r.Keys,"wait for drawer");Wait(8);if(record)yield return Shot("Drawer");
            if(record){yield return Touch(9,true);yield return Touch(9,false);}else Step(press);
            Reach(Beat.Room);Check(r.Keys,"manual keys");
            Walk(-4.38f);
            if(record){yield return Shot("ExitWithKeys");yield return Touch(2,true);yield return Touch(2,false);}
            else Step(press);
            Reach(Beat.Hall);
            Check(r.LeftWing,"left hallway");
            if(inspect!=null){Walk(-17.6f);inspect("LeftWing");}
            for(int i=1;i<=6;i++)
            {
                if(i==5)
                {
                    if(inspect!=null){Walk(17.6f);inspect("Approach");}
                    if(record){Walk(17.6f);yield return Shot("StairJoin");}
                    Walk(20);Step(new HouseInput{up=true});Wait(49);
                    if(inspect!=null)yield return null;
                    inspect?.Invoke("Stairs");if(record)yield return Shot("Stairs");
                    Reach(Beat.Hall);inspect?.Invoke("Landing");if(record)yield return Shot("Landing");Check(r.Save==24 && r.Upstairs,"climb");
                    Walk(35);inspect?.Invoke("Upper");if(record)yield return Shot("Upper");
                    Walk(46.24f);Step(press);Check(r.State==Beat.Hall && !r.Read && r.Opening==0,"master gate");
                }
                if(i==3)
                {
                    Walk(-5.9f);Step(press);Reach(Beat.Room);
                    Check(r.Room==FinaleRun.Site.Living && r.Keys && r.Count==3,"through lounge");
                    Walk(4.38f);
                    if(record){yield return Shot("LoungeRight");yield return Touch(2,true);yield return Touch(2,false);}
                    else Step(press);
                    Reach(Beat.Hall);
                    Check(!r.LeftWing && r.Door==0,"right hallway");
                    Walk(11);inspect?.Invoke("RightWing");
                    if(record)yield return Shot("LivingJoin");
                }
                if(record && i==4){Walk(11.7f);yield return Shot("Gallery");}
                float x=FinaleRun.Centres[i];
                Walk(x-.77f);inspect?.Invoke(((FinaleRun.Site)i)+"Door");Step(press);Wait(10);if(record && i==1)yield return Shot("Threshold");
                Reach(Beat.Room);
                if(inspect!=null)
                {
                    void Edge(int direction)
                    {
                        for(int j=0;j<88;j++)Step(new HouseInput{left=direction<0,right=direction>0});
                        Wait(40);
                        Check(Mathf.Abs(r.X-(direction<0?r.LeftLimit:r.RightLimit))<.01f && r.Speed==0,"edge "+i);
                        inspect(r.Room+(direction<0?"Left":"Right"));
                    }
                    Edge(-1);Walk(r.InteriorX+.55f);inspect(r.Room+"Middle");Edge(1);
                }
                else Walk(r.InteriorX+1.21f);
                if(record)yield return Shot(r.Room.ToString());
                if(i==1){Walk(r.InteriorX-.99f);Check(r.Action=="INSPECT","broken cup");inspect?.Invoke("KitchenCup");}
                Step(press);Wait(13);inspect?.Invoke(r.Room+"Inspect");
                if(i==5 && record)yield return Shot("Bear");
                Reach(Beat.Room);Check(r.Visited(i),"inspection "+i);
                Walk(x+.76f);Step(press);Reach(Beat.Hall);
                Check(r.Door==i && Mathf.Abs(r.X-x+.76f)<.02f,"paired door "+i);
                if(inspect!=null)
                {
                    yield return null;
                    Step(press);Reach(Beat.Room);Check(r.Visited(i),"re-entry");
                    Step(press);Reach(Beat.Hall);
                }
            }
            Check(r.All,"all rooms");Walk(45.8f);
            Walk(46.16f);Check(r.Action=="READ LETTER","physical note");
            if(record)yield return Shot("Note");
            Step(press);Reach(Beat.Pickup);Wait(29);if(record)yield return Shot("Pickup");
            Wait(16);if(record)yield return Shot("Lift");
            Reach(Beat.Letter);
            if(record)
            {
                InputSystem.QueueStateEvent(screen,new TouchState{touchId=2,position=host.HousePoint(10),phase=Phase.Began});
                yield return new WaitForEndOfFrame();
                Check(host.ReadHouse().skipLetter,"skip touch");
                InputSystem.QueueStateEvent(screen,new TouchState{touchId=2,position=host.HousePoint(10),phase=Phase.Ended});
                yield return new WaitForEndOfFrame();
            }
            Wait(10);
            for(int page=0;page<=FinaleRun.LastPage;page++)
            {
                Check(r.Page==page,"page "+page);
                if(record)yield return Shot(page==0?"Letter":"Letter"+(page+1));
                if(page==FinaleRun.LastPage)break;
                if(record){yield return Touch(2,true);yield return Touch(2,false);}else Step(press);
            }
            if(record)
            {
                float read=r.Age;Step(new HouseInput{pause=true});Wait(18);
                Check(r.Age==read,"paused letter");host.Menu.ReviewResumeForAccess();
            }
            Check(r.Age<3 && r.CanContinue && !r.Read && !host.ReviewSource.isPlaying,"immediate Continue");
            if(inspect!=null){Wait(380);Check(r.CanContinue && !r.Read,"unlimited reading");}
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
            Reach(Beat.Give);
            for(int frame=1;frame<=40;frame++)
            {
                Step();
                if(record && frame==13)yield return Shot("Opening");
                if(record && frame%4==0)yield return Shot("Threshold"+frame);
            }
            Reach(Beat.Reunion);Wait(26);inspect?.Invoke("Family");if(record)yield return Shot("Found");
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
