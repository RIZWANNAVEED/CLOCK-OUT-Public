using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object = UnityEngine.Object;
using Page = ClockOut.ShiftMenu.Page;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class ShiftReview
    {
        public static string Status { get; private set; }
        static bool running;

        [MenuItem("CLOCK OUT/Check and record opening")]
        public static void Check()
        {
            var room = Object.FindFirstObjectByType<Overtime>();
            if (!room || !Application.isPlaying || room.ManualAdvance || running || Time.captureFramerate!=0)
                throw new InvalidOperationException("Start Overtime in a fresh Play session.");
            room.StartCoroutine(Verify(room));
        }

        static void Require(bool ok, string reason)
        {
            if (ok) return;
            Status = "FAIL. "+reason;
            throw new InvalidOperationException(Status);
        }

        static IEnumerator Verify(Overtime room)
        {
            const int fps=30;
            var wait = new WaitForEndOfFrame();
            var settings = InputSystem.settings;
            var transient = !EditorUtility.IsPersistent(settings);
            var routing = settings.editorInputBehaviorInPlayMode;
            var focus = settings.backgroundBehavior;
            bool background = Application.runInBackground;
            var path = "Builds/Opening-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mp4";
            Touchscreen device = null;
            bool audio = false;
            running = true;
            Directory.CreateDirectory("Builds");
            Directory.CreateDirectory("Library/ArtReview");
            Status = "Opening";
            int taps = 0;
            try
            {
                if (transient)
                {
                    settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                }
                Application.runInBackground = true;
                device = InputSystem.AddDevice<Touchscreen>("Title review");
                Time.captureFramerate = fps;
                ShiftProfile.ClearReview();
                room.BeginReview(true);
                var picture = new VideoTrackAttributes { width=(uint)Screen.width, height=(uint)Screen.height,
                    frameRate=new MediaRational(fps), includeAlpha=false };
                var track = new AudioTrackAttributes { sampleRate=new MediaRational(AudioSettings.outputSampleRate),
                    channelCount=2, language="und" };
                audio = AudioSettings.speakerMode == AudioSpeakerMode.Stereo && AudioRenderer.Start();
                float peak = 0;
                using (var encoder = audio ? new MediaEncoder(path,picture,track) : new MediaEncoder(path,picture))
                {
                    for (int i=0;i<fps*6;i++)
                    {
                        yield return wait;
                        var frame = ScreenCapture.CaptureScreenshotAsTexture();
                        try
                        {
                            Require(encoder.AddFrame(frame),"Frame encoding");
                            if (i==32 || i==54 || i==150)
                                File.WriteAllBytes("Library/ArtReview/Opening"+i+".png",frame.EncodeToPNG());
                        }
                        finally { Object.Destroy(frame); }
                        if (audio)
                        {
                            int count = AudioRenderer.GetSampleCountForCaptureFrame()*2;
                            using var data = new NativeArray<float>(count,Allocator.Temp);
                            Require(AudioRenderer.Render(data) && encoder.AddSamples(data),"Audio encoding");
                            for(int j=0;j<count;j++) peak=Mathf.Max(peak,Mathf.Abs(data[j]));
                        }
                    }
                }
                if (audio) { AudioRenderer.Stop(); audio=false; }
                Require(room.Game.Elapsed==0 && room.Menu.ScreenPage==Page.Main,
                    "Opening ended at "+room.Menu.ScreenPage+" with game clock "+room.Game.Elapsed);
                int id = 1;
                IEnumerator Tap(string key, Page expected)
                {
                    yield return wait;
                    string target = key=="Pause" ? "Overtime HUD/Safe area/Pause button" :
                        key=="Film" ? "The Promise/Camera gate" :
                        key=="Skip" || key=="Resume film" ? "The Promise/Playback/"+(key=="Skip"?"Skip":"Resume") :
                        "CLOCK OUT/Title safe area/"+room.Menu.ScreenPage+"/"+key;
                    Vector2 pos;
                    if(key=="Pause" && room.Finale!=null)pos=room.HousePoint(3);
                    else if(key=="Pause" && room.Home!=null)pos=room.HomePoint(5);
                    else if(key=="Pause" && room.Game.Road!=null)pos=room.DrivePoint(4);
                    else
                    {
                        var obj=GameObject.Find(target);
                        Require(obj, "Missing "+target);
                        var rect=(RectTransform)obj.transform;
                        pos=rect.TransformPoint(rect.rect.center);
                    }
                    Require(Screen.safeArea.Contains(pos), "Outside safe area "+target);
                    InputSystem.QueueStateEvent(device,new TouchState { touchId=id, position=pos,phase=TouchPhase.Began });
                    yield return wait;
                    InputSystem.QueueStateEvent(device,new TouchState { touchId=id++, position=pos,phase=TouchPhase.Ended });
                    yield return wait;
                    Require(room.Menu.ScreenPage==expected,key+" reached "+room.Menu.ScreenPage+" expected "+expected);
                    taps++;
                }
                Status = "Touch navigation";
                yield return Tap("Continue",Page.Main);
                yield return Tap("Load Game",Page.Load);
                yield return Tap("Checkpoint 1",Page.Load);
                yield return Tap("Back",Page.Main);
                yield return Tap("Quit Game",Page.Quit);
                yield return Tap("Cancel",Page.Main);
                yield return Tap("Settings",Page.Settings);
                yield return Tap("Music -",Page.Settings);
                yield return Tap("Sound effects -",Page.Settings);
                yield return Tap("Video",Page.Settings);
                yield return Tap("Frame limit -",Page.Settings);
                yield return Tap("Reduce flashes +",Page.Settings);
                yield return Tap("Gameplay",Page.Settings);
                yield return Tap("Objective hints +",Page.Settings);
                yield return Tap("Controls",Page.Settings);
                yield return Tap("Move buttons +",Page.Settings);
                yield return Tap("Run button +",Page.Settings);
                var prefs = ShiftProfile.ReadReview();
                Require(prefs.music==6 && prefs.effects==9 && prefs.batterySaver && prefs.reduceFlashes &&
                    prefs.leftHanded && prefs.toggleRun && prefs.hideHints && prefs.current==0,"Preference round trip");
                yield return Tap("Back",Page.Main);
                yield return Tap("New Game",Page.DifficultySelect);
                yield return Tap("Confirm difficulty",Page.Story);
                Require(ShiftProfile.ReadReview().current==0 && room.Menu.StoryTime>=0,"Saved before the scene finished");
                yield return Tap("Film",Page.Story);
                float sceneTime=room.Menu.StoryTime;
                yield return wait;
                Require(room.Menu.StoryPaused && room.Menu.StoryTime==sceneTime,"Story pause");
                yield return Tap("Resume film",Page.Story);
                Require(!room.Menu.StoryPaused && room.Menu.StoryTime>sceneTime,"Story resume");
                yield return Tap("Film",Page.Story);
                yield return Tap("Skip",Page.Story);
                Require(room.Menu.Daytime && ShiftProfile.ReadReview().current==0,"Morning first checkpoint");
                yield return Tap("Film",Page.Story);
                yield return Tap("Skip",Page.Playing);
                Require(ShiftProfile.ReadReview().current==1,"First save");
                var left = GameObject.Find("Overtime HUD/Safe area/<");
                Require(left && left.transform.position.x > Screen.width*.5f,"Reversed control layout");
                var run = GameObject.Find("Overtime HUD/Safe area/RUN").transform;
                Require(run.position.x<Screen.width*.5f,"Run did not swap sides");
                IEnumerator Key(Transform key)
                {
                    var button=(RectTransform)key;
                    var point=button.TransformPoint(button.rect.center);
                    InputSystem.QueueStateEvent(device,new TouchState {touchId=id,position=point,phase=TouchPhase.Began});
                    yield return wait;
                    if (key==left.transform) Require(room.Game.Running && room.Game.Player<.32f,"Toggle run and direction");
                    InputSystem.QueueStateEvent(device,new TouchState {touchId=id++,position=point,phase=TouchPhase.Ended});
                    yield return wait;
                    taps++;
                }
                Require(room.Game.Hidden && room.Game.AtDesk,"New Game starts hidden");
                yield return Key(GameObject.Find("Overtime HUD/Safe area/USE").transform);
                for(int i=0;i<18;i++)yield return wait;
                Require(room.Game.Cover==0,"Leaving cover after opening");
                yield return Key(run);
                yield return Key(left.transform);
                yield return Key(run);
                yield return Tap("Pause",Page.Paused);
                float paused = room.Game.Elapsed;
                yield return Tap("Settings",Page.Settings);
                yield return Tap("Back",Page.Paused);
                Require(room.Game.Elapsed==paused,"Encounter moved while paused");
                yield return Tap("Resume",Page.Playing);
                Require(room.Game.Elapsed>paused,"Resume");
                Status = "Checkpoints";
                Traverse(room);
                Require(ShiftProfile.ReadReview().current==18,"Gate save");
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id,position=room.HomePoint(4),phase=TouchPhase.Began});
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id++,position=new Vector2(96,96),phase=TouchPhase.Ended});
                yield return wait;
                Require(room.Finale!=null && ShiftProfile.ReadReview().current==23,"level 09 to 10");
                FinaleReview.Traverse(room);
                Require(ShiftProfile.ReadReview().completed && ShiftProfile.ReadReview().current==25,"saved ending");
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id,position=room.HousePoint(5),phase=TouchPhase.Began});
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id++,position=new Vector2(96,96),phase=TouchPhase.Ended});
                yield return wait;
                Require(room.Menu.ScreenPage==Page.Main,"Escape to menu");
                taps++;
                room.BeginReview(true);
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id,position=new Vector2(96,96),phase=TouchPhase.Began});
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id++,position=new Vector2(96,96),phase=TouchPhase.Ended});
                yield return wait;
                Require(room.Menu.ScreenPage==Page.Main,"Skip opening");
                yield return Tap("Continue",Page.Playing);
                Require(room.Finale?.State==FinaleRun.Beat.Complete,"Reload completion");
                for(int f=0;f<23;f++)yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id,position=room.HousePoint(7),phase=TouchPhase.Began});
                yield return wait;
                InputSystem.QueueStateEvent(device,new TouchState {touchId=id++,position=new Vector2(96,96),phase=TouchPhase.Ended});
                yield return wait;
                Require(room.Menu.ScreenPage==Page.Load,"select after credits");
                taps++;
                ScreenCapture.CaptureScreenshot("Library/ArtReview/OpeningLoad.png");
                Require(ShiftProfile.ReadReview().rescueComplete,"saved Rescue completion");
                foreach(int slot in new[]{26,27,28,29,19,20,21,22,23,24})
                {
                    if(room.Menu.LoadPage!=ShiftMenu.PageOf(slot))yield return Tap("Turn page",Page.Load);
                    yield return Tap("Checkpoint "+slot,Page.Playing);
                    Require((room.Crossing?.Save==slot || room.Rescue?.Save==slot || room.Finale?.Save==slot) && ShiftProfile.ReadReview().current==slot,"restore interlude "+slot);
                    if(room.Finale!=null)yield return Tap("Pause",Page.Paused);
                    else {room.Menu.Pause();yield return wait;}
                    yield return Tap("Main Menu",Page.Main);
                    Require(room.Rescue==null,"release interlude");
                    yield return Tap("Load Game",Page.Load);
                }
                if(room.Menu.LoadPage!=0)yield return Tap("Turn page",Page.Load);
                yield return Tap("Checkpoint 2",Page.Playing);
                Require(room.Game.Checkpoint && room.Game.Bay==2 && ShiftProfile.ReadReview().furthest==18,"Midpoint replay");
                yield return Tap("Pause",Page.Paused);
                yield return Tap("Main Menu",Page.Main);
                yield return Tap("Load Game",Page.Load);
                yield return Tap("Checkpoint 3",Page.Playing);
                Require(room.Game.Locked && room.Game.Section==OfficeEncounter.Area.PrintRoom,"Printer replay");
                yield return Tap("Pause",Page.Paused);
                yield return Tap("Main Menu",Page.Main);
                yield return Tap("New Game",Page.Confirm);
                yield return Tap("Cancel",Page.Main);
                Require(ShiftProfile.ReadReview().current==3,"Cancelled overwrite");
                yield return Tap("New Game",Page.Confirm);
                yield return Tap("Confirm",Page.DifficultySelect);
                yield return Tap("Confirm difficulty",Page.Story);
                Require(ShiftProfile.ReadReview().current==3,"Replaced old checkpoint during opening");
                yield return Tap("Film",Page.Story);
                yield return Tap("Skip",Page.Story);
                Require(room.Menu.Daytime && ShiftProfile.ReadReview().current==3,"Replaced old checkpoint in tutorial");
                yield return Tap("Film",Page.Story);
                yield return Tap("Skip",Page.Playing);
                Require(room.Game.Bay==0 && ShiftProfile.ReadReview().current==1 &&
                    ShiftProfile.ReadReview().furthest==18,"Restart keeps unlocked checkpoints");
                Status = $"PASS. {taps} touch checks, eleven levels, original and added checkpoints, completion, settings, escape. Peak {peak:F3}. {path}";
            }
            finally
            {
                if (audio) AudioRenderer.Stop();
                if (device!=null) InputSystem.RemoveDevice(device);
                if (transient && settings)
                {
                    settings.editorInputBehaviorInPlayMode=routing;
                    settings.backgroundBehavior=focus;
                }
                Time.captureFramerate=0;
                Application.runInBackground=background;
                ShiftProfile.ClearReview();
                running=false;
                if (room) room.BeginReview();
            }
        }

        internal static void Traverse(Overtime room)
        {
            void Step(int direction=0,bool use=false,bool call=false) =>
                room.Advance(1f/60,new OfficeHud.Commands { Move=direction, Use=use, Call=call });
            void Wait(int frames) { for (int j=0;j<frames;j++) Step(); }
            void Walk(float target)
            {
                for (int i=0;i<840 && Mathf.Abs(room.Game.Player-target)>.08f;i++)
                    Step(room.Game.Player < target ? 1 : -1);
                Require(Mathf.Abs(room.Game.Player-target)<=.08f,"Approach "+target+" from "+room.Game.Player+" in "+room.Game.Section+" "+room.Game.Outcome);
            }
            foreach (OfficeEncounter.Area area in Enum.GetValues(typeof(OfficeEncounter.Area)))
            {
                var game=room.Game;
                Require(game.Section==area,"Entry "+area);
                if(game.Lobby){LobbyReview.Traverse(room);break;}
                for (int bay=0;bay<(game.Engineering?4:1);bay++)
                {
                    Walk(!game.Engineering ? OfficeEncounter.Station(1) : OfficeEncounter.Desk + bay*OfficeEncounter.Span);
                    int expected=game.Engineering ? (bay<2?1:2) : (int)area+2;
                    Require(ShiftProfile.ReadReview().current==expected,"Save "+expected);
                    Step(use:true);
                    Wait(36);
                    if(!game.CanCall)Wait(540);
                    Step(call:true);
                    for (int j=0;j<780 && (!game.SafeToLeave || game.Ringing);j++) Step();
                    Require(game.Hidden && game.SafeToLeave,"Cover "+area);
                    Step(use:true);
                    Wait(36);
                }
                if(game.Engineering){Walk(game.ExitX-.94f);Step(use:true);Step(use:true);AccessReview.Route(game);Wait(2);
                    if(game.DoublePanel){Require(game.Locked && game.BoardNumber==2,"Second circuit");AccessReview.Route(game);}
                    Wait(40);}
                if(game.Records)
                {
                    if(Difficulty.Mode!=GameDifficulty.Medium)
                    {
                        Walk(OfficeEncounter.Station(game.File.slip));
                        game.Inspect();game.Examine();Wait(30);
                        Require(game.File.found,"Manual slip discovery");
                        game.Close();
                    }
                    Walk(game.ExitX);Step(use:true);AccessReview.Code(game,game.File.access);Wait(40);
                }
                Walk(game.ExitX);
                Step(use:true);
                if(game.Power)
                {
                    Require(game.GateSeen && game.Locked,"Discover lock");
                    game.Close();
                    Walk(OfficeEncounter.Station(3));Step(use:true);Wait(34);
                    for(int j=0;j<900 && Mathf.Min(game.Walker,game.Second.X)<game.Player+1.3f;j++)Step();
                    Step(use:true);Wait(35);
                    game.Inspect();game.Examine();Wait(32);game.TryOpenBox();game.Close();
                    Require(game.LockboxSeen && !game.HasKey,"Discover supervisor box");
                    Walk(OfficeEncounter.Station(game.BoxKeyDesk));
                    game.Inspect();game.Examine();Wait(32);game.TakeKey();
                    Require(game.HasBoxKey && !game.HasKey,"Collect small key");
                    Step(use:true);Wait(34);Step(call:true);
                    for(int j=0;j<1100 && (!game.SafeToLeave || game.Ringing);j++)Step();
                    Step(use:true);Wait(35);
                    Walk(OfficeEncounter.Station(OfficeEncounter.Supervisor));
                    game.Inspect();game.Examine();Wait(32);game.TryOpenBox();game.TakeKey();
                    Require(game.HasKey && !game.HasBoxKey,"Collect gate key");
                    Walk(game.ExitX);Step(use:true);Wait(222);for(int j=0;j<60 && !game.Departing;j++)Step(1);
                }
                Require(game.Departing,"Departure "+area);
                if(game.Outcome==OfficeEncounter.Result.Crossing) Wait(128);
                if(room.Crossing!=null)CrossingReview.Traverse(room);
                if(room.Rescue!=null)RescueReview.Traverse(room);
            }
            Require(room.Home?.State==HomeRun.Beat.Complete,"Reach the doorstep");
        }
    }
}
