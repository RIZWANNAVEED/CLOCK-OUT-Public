using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using System.Collections;
using Phase = UnityEngine.InputSystem.TouchPhase;
using B = ClockOut.CrossingRun.Beat;
using Page = ClockOut.ShiftMenu.Page;

namespace ClockOut.Editor
{
    public static class CrossingLifecycleReview
    {
        public static string Status;
        static void Check(bool value,string label)
        {
            if(!value)throw new System.Exception(Status="FAIL "+label);
        }
        [MenuItem("CLOCK OUT/Check crossing lifecycle")]
        public static void Run()
        {
            var room=Object.FindFirstObjectByType<Overtime>();
            Check(Application.isPlaying && room,"Enter Play Mode");
            Status="Preparing";
            room.StartCoroutine(Review(room));
        }

        static IEnumerator Review(Overtime room)
        {
            var input=InputSystem.settings;
            var policy=input.editorInputBehaviorInPlayMode;
            var background=input.backgroundBehavior;
            bool bg=Application.runInBackground;
            var touch=InputSystem.AddDevice<Touchscreen>("Crossing lifecycle touch");
            var k=InputSystem.AddDevice<Keyboard>("Crossing lifecycle keys");
            var wait=new WaitForEndOfFrame();
            var menu=room.Menu;
            var original=ShiftProfile.ReadReview();
            IEnumerator Keypress(Key key)
            {
                InputSystem.QueueStateEvent(k,new KeyboardState(key));
                yield return wait;
                menu.Update();
                InputSystem.QueueStateEvent(k,new KeyboardState());
                yield return wait;
                menu.Update();
            }
            void Finger(int id,int button,Phase phase)
            {
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,phase=phase,position=room.CrossPoint(button)});
            }
            try
            {
                Application.runInBackground=true;
                input.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                input.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                room.ManualAdvance=true;
                var p=ShiftProfile.ReadReview();
                p.leftHanded=false;p.toggleRun=true;p.effects=0;p.music=7;p.difficulty="Medium";
                foreach(int cp in Campaign.Slots)p.Reach(cp);
                p.Save();
                room.BeginReview(true);
                menu.Title();
                yield return wait;
                Status="Keyboard paging";
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.Enter);
                Check(menu.ScreenPage==Page.Load && menu.LoadPage==1,"last page");
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.Enter);
                Check(menu.ScreenPage==Page.Main,"last row to Back");
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.Enter);
                yield return Keypress(Key.Enter);
                Check(room.Finale!=null && room.Finale.Save==24,"keyboard last playable row");
                menu.Title();
                for(int cp=26;cp<=29;cp++)
                {
                    Status="Continue "+cp;
                    p=ShiftProfile.ReadReview();p.Reach(cp);
                    room.BeginReview(true);menu.Title();
                    yield return wait;
                    yield return Keypress(Key.Enter);
                    Check(room.Crossing?.Save==cp && !menu.Visible && room.Crossing.Delay==0,"restore "+cp);
                    room.SendMessage("OnApplicationPause",true);
                    var before=room.Crossing.Time;
                    room.CrossStep(.1f,new(){move=1});
                    Check(menu.ScreenPage==Page.Paused && room.Crossing.Time==before,"pause "+cp);
                    room.SendMessage("OnApplicationPause",false);
                    yield return Keypress(Key.Escape);
                    Check(!menu.Visible,"resume "+cp);
                    menu.Title();
                    yield return wait;
                    Check(GameObject.Find("04 • No Way Down")==null && room.Crossing==null,"stage cleanup "+cp);
                }
                Status="Touch and queued sound";
                p=ShiftProfile.ReadReview();p.Reach(27);
                room.BeginReview(true);menu.Title();
                yield return wait;
                yield return Keypress(Key.Enter);
                Check(!menu.Visible && room.Crossing?.State==B.Plan,"open console");
                yield return wait;
                room.ReadCrossing();
                room.CrossStep(.02f,new(){zone=1});
                room.CrossStep(.02f,new(){zone=3});
                room.CrossStep(.02f,new(){start=true});
                var r=room.Crossing;
                Check(r.Watching,"watch after start");
                room.CrossStep(.02f,new(){back=true});
                Check(!r.Watching,"leave console");
                float delay=r.Delay;
                Check(delay>0,"queued announcement");
                var root=GameObject.Find("04 • No Way Down");
                var voices=root.GetComponents<AudioSource>();
                Check(voices.Length==5,"audio pool");
                foreach(var voice in voices)Check(voice.volume==0,"effects mute");
                Finger(1,1,Phase.Began);
                Finger(2,3,Phase.Began);
                yield return wait;
                var c=room.ReadCrossing();
                Check(c.sprint && c.move==1,"two simultaneous controls");
                Finger(2,3,Phase.Ended);
                yield return wait;
                Check(room.ReadCrossing().sprint,"toggle");
                room.SendMessage("OnApplicationPause",true);
                for(int i=0;i<30;i++)room.CrossStep(.2f,c);
                Check(r.Delay==delay,"paused announcement");
                room.SendMessage("OnApplicationPause",false);
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.Enter);
                Check(menu.ScreenPage==Page.DifficultySelect,"difficulty menu");
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.Enter);
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.DownArrow);
                yield return Keypress(Key.Enter);
                Check(menu.ScreenPage==Page.Paused && ShiftProfile.ReadReview().Mode==GameDifficulty.Hard &&
                      Difficulty.Mode==GameDifficulty.Medium && r.Delay==delay,"defer while committed");
                yield return Keypress(Key.Escape);
                c=room.ReadCrossing();
                Check(!c.sprint && c.move==0,"stale touch");
                Finger(1,1,Phase.Ended);
                yield return wait;
                room.ReadCrossing();
                room.CrossStep(.1f,new(){retry=true});
                Check(room.Crossing.Delay==0 && room.Crossing.Spent==0,"pending announcement on restart");
                foreach(var voice in voices)Check(!voice.isPlaying,"retry audio");
                Check(Difficulty.Mode==GameDifficulty.Hard && room.Crossing.Charges==2,"apply on retry");
                Status="Repeated retries";
                var memory=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
                for(int attempt=0;attempt<15;attempt++)
                {
                    room.CrossStep(.02f,new(){zone=1});
                    room.CrossStep(.02f,new(){zone=3});
                    room.CrossStep(.02f,new(){start=true});
                    Check(room.Crossing.Delay>0,"cue scheduled");
                    room.CrossStep(.02f,new(){retry=true});
                    yield return wait;
                    Check(root.GetComponentsInChildren<Camera>(true).Length==4 &&
                          root.GetComponentsInChildren<AudioSource>(true).Length==5,"reused views and voices");
                    Check(room.Crossing.Spent==0 && room.Crossing.Delay==0,"retry clean");
                }
                var delta=UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()-memory;
                Debug.Log("Crossing review, Editor memory delta over 15 retries in bytes " + delta);
                Status="Bolt drag";
                room.LoadCheckpoint(29);
                for(int i=0;i<300 && room.Crossing.State!=B.Bolt;i++)
                    room.CrossStep(.06f,CrossingReview.Pilot(room.Crossing));
                Check(room.Crossing.State==B.Bolt,"bolt approach");
                room.ReadCrossing();
                Finger(3,4,Phase.Began);yield return wait;room.ReadCrossing();
                Finger(3,3,Phase.Moved);yield return wait;room.ReadCrossing();
                Finger(3,4,Phase.Ended);yield return wait;
                Check(!room.ReadCrossing().bolt,"drag off cancellation");
                Finger(4,4,Phase.Began);yield return wait;room.ReadCrossing();
                room.SendMessage("OnApplicationFocus",false);
                room.SendMessage("OnApplicationFocus",true);
                Finger(4,4,Phase.Ended);yield return wait;
                Check(!room.ReadCrossing().bolt,"no bolt on lost focus");

                Status="Suspend at each beat";
                room.LoadCheckpoint(26);
                yield return wait;
                var visited=new System.Collections.Generic.HashSet<B>();
                for(int i=0;i<4000 && room.Crossing!=null;i++)
                {
                    var run=room.Crossing;
                    if(visited.Add(run.State))
                    {
                        var state=run.State;
                        float age=run.Age,clock=run.Time,position=run.X;
                        room.SendMessage("OnApplicationPause",true);
                        room.CrossStep(.2f,new(){move=1,act=true,bolt=true,retry=true});
                        yield return wait;
                        Check(room.Crossing==run && run.State==state && run.Time==clock &&
                              run.Age==age && run.X==position && menu.ScreenPage==Page.Paused,"freeze "+state);
                        room.SendMessage("OnApplicationPause",false);
                        menu.ReviewResumeForAccess();
                        yield return wait;
                    }
                    room.CrossStep(1f/30,CrossingReview.Pilot(run,true));
                }
                Check(room.Rescue?.Save==19 && visited.Contains(B.Plan) && visited.Contains(B.Recover) &&
                      visited.Contains(B.Bolt) && visited.Contains(B.Safe),"paused route to Sana");
                menu.Title();yield return wait;
                Status="PASS difficulty deferral, retries, Continue, keyboard last row and Back, suspend/resume, delayed cue, simultaneous touches, toggle, mute, drag cancellation and cleanup";
            }
            finally
            {
                original.Save();
                room.ManualAdvance=false;
                InputSystem.RemoveDevice(k);InputSystem.RemoveDevice(touch);
                input.editorInputBehaviorInPlayMode=policy;
                input.backgroundBehavior=background;Application.runInBackground=bg;
            }
        }
    }
}
