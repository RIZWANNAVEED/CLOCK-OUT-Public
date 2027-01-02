using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Page=ClockOut.ShiftMenu.Page;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class DifficultyReview
    {
        public static string Status;
        const string Save="ClockOut.Overtime.1.test";

        [MenuItem("CLOCK OUT/Check difficulty")]
        public static void Run()
        {
            var room=Object.FindFirstObjectByType<Overtime>();
            if(!room || !Application.isPlaying || room.ManualAdvance)
                throw new System.InvalidOperationException("Use a fresh Play session");
            room.StartCoroutine(CheckModes(room));
        }

        static void Check(bool ok,string why)
        {
            if(!ok)throw new System.Exception(why);
        }

        static void Routes()
        {
            var requirements=Difficulty.Mode switch
            {
                GameDifficulty.Easy=>new[]{3,10,3,7,3,3,7},
                GameDifficulty.Hard=>new[]{7,20,5,14,6,7,14},
                _=>new[]{5,15,4,10,4,5,10}
            };
            var counters=new[]{RescueRun.Pushes,Difficulty.Trolley(15),Difficulty.Basement,
                Difficulty.Defence,Difficulty.Wreck,HomeRun.EscapeTaps,HomeRun.ClimbTaps};
            for(int i=0;i<counters.Length;i++)Check(counters[i]==requirements[i],"press count "+i);
            foreach(int fps in new[]{24,30,60,90,120})
            {
                HomeReview.Lanes(fps);
                var r=new HomeRun(17);
                int last=-1;
                float nextInput=0;
                for(int t=0;t<fps*145 && r.Save==17;t++)
                {
                    var input=new RunInput();
                    if(r.HasNext && r.Metres>=8 && r.Gap<r.Warning)
                    {
                        if(last!=r.Index)
                        {
                            last=r.Index;
                            nextInput=r.Clock+.65f;
                            Check(!r.Next.Occupies(r.Next.Exit(r.Lane)),"no exit "+last);
                        }
                        if(r.Clock>=nextInput && r.Next.Occupies(r.Lane))
                        {
                            input.left=r.Next.Exit(r.Lane)<r.Lane;
                            input.right=!input.left;
                            nextInput=r.Clock+.28f;
                        }
                    }
                    r.Tick(1f/fps,input);
                    Check(r.State!=HomeRun.Beat.Grab && r.Stumble==0,"dodge "+last+" at "+fps);
                }
                Check(r.Save==18,"gate "+fps);
            }
        }

        static IEnumerator CheckModes(Overtime room)
        {
            var touch=InputSystem.AddDevice<Touchscreen>("Difficulty screen");
            var keyboard=InputSystem.AddDevice<Keyboard>("Difficulty keys");
            var settings=InputSystem.settings;
            var route=settings.editorInputBehaviorInPlayMode;
            var focus=settings.backgroundBehavior;
            var bg=Application.runInBackground;
            float volume=AudioListener.volume;
            var wait=new WaitForEndOfFrame();
            string previous=PlayerPrefs.GetString(Save,null);
            int id=1;
            IEnumerator Tap(string name,Page page)
            {
                yield return wait;
                string path=name=="Film"?"The Promise/Camera gate":name=="Skip"?"The Promise/Playback/Skip":
                    "CLOCK OUT/Title safe area/"+room.Menu.ScreenPage+"/"+name;
                var node=GameObject.Find(path);
                Check(node,path);
                var rect=(RectTransform)node.transform;
                Vector2 p=rect.TransformPoint(rect.rect.center);
                Check(Screen.safeArea.Contains(p),"offscreen "+name);
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=p,phase=Phase.Began});
                yield return wait;
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=id++,position=p,phase=Phase.Ended});
                yield return wait;
                Check(room.Menu.ScreenPage==page,name+" reached "+room.Menu.ScreenPage);
            }
            IEnumerator KeyTap(Key key)
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState(key));
                yield return wait;
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return wait;
            }
            IEnumerator Shot(string title)
            {
                yield return wait;
                yield return wait;
                var tex=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes("Library/ArtReview/Difficulty"+title+".png",tex.EncodeToPNG());
                Object.Destroy(tex);
            }
            try
            {
                Status="Menu";
                Directory.CreateDirectory("Library/ArtReview");
                Application.runInBackground=true;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                AudioListener.volume=0;
                foreach(string data in new[]{"{}","{\"difficulty\":\"Corrupt\"}","{\"difficulty\":77}"})
                {
                    PlayerPrefs.SetString(Save,data);
                    Check(ShiftProfile.ReadReview().Mode==GameDifficulty.Medium,"migration "+data);
                }
                foreach(var mode in new[]{GameDifficulty.Hard,GameDifficulty.Easy,GameDifficulty.Medium})
                {
                    Status=mode+" selection";
                    const string legacy="{\"current\":3,\"furthest\":18,\"access\":4170,\"slip\":1,\"keyDesk\":3}";
                    PlayerPrefs.SetString(Save,legacy);
                    room.BeginReview(true);
                    room.Menu.Title();
                    yield return Tap("New Game",Page.Confirm);
                    yield return Tap("Confirm",Page.DifficultySelect);
                    yield return Tap("HARD",Page.DifficultySelect);
                    yield return Tap("Back",Page.Main);
                    Check(PlayerPrefs.GetString(Save)==legacy && Difficulty.Mode==GameDifficulty.Medium,"cancel");
                    yield return Tap("New Game",Page.Confirm);
                    yield return Tap("Confirm",Page.DifficultySelect);
                    if(mode==GameDifficulty.Hard)
                    {
                        yield return KeyTap(Key.DownArrow);
                        yield return KeyTap(Key.Enter);
                    }
                    if(mode==GameDifficulty.Easy)yield return Tap("EASY",Page.DifficultySelect);
                    yield return Shot(mode.ToString());
                    var sheet=(RectTransform)GameObject.Find("CLOCK OUT/Title safe area/DifficultySelect").transform;
                    foreach(var label in sheet.GetComponentsInChildren<UnityEngine.UI.Text>())
                        Check(label.preferredHeight<=label.rectTransform.rect.height+1,"text clipped "+label.text);
                    foreach(float aspect in new[]{4f/3,16f/9,18f/9,19.5f/9,20f/9,21f/9})
                    {
                        float width=Mathf.Max(1230,900*aspect);
                        foreach(RectTransform card in sheet)
                        {
                            Vector2 top=card.anchoredPosition;
                            Check(width*.077f+top.x+card.rect.width<=width && card.rect.height-top.y<=900,
                                "unsafe "+card.name+" at "+aspect);
                        }
                    }
                    yield return Tap("Confirm difficulty",Page.Story);
                    Check(PlayerPrefs.GetString(Save)==legacy && Difficulty.Mode==mode,"pending selection");
                    yield return Tap("Film",Page.Story);
                    yield return Tap("Skip",Page.Story);
                    yield return Tap("Film",Page.Story);
                    yield return Tap("Skip",Page.Playing);
                    Check(ShiftProfile.ReadReview().Mode==mode && room.Game.Hidden,"handoff");
                    room.BeginReview();
                    room.BeginReview(true);
                    room.Menu.Title();
                    yield return Shot("Continue"+mode);
                    yield return Tap("Continue",Page.Playing);
                    Check(Difficulty.Mode==mode && room.Game.Limit==35*Difficulty.TimeBudget,"continue");
                    room.Menu.Pause();
                    yield return Shot("Pause"+mode);
                    var next=mode==GameDifficulty.Hard?GameDifficulty.Easy:GameDifficulty.Hard;
                    var oldGame=room.Game;
                    string before=PlayerPrefs.GetString(Save);
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(next.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return KeyTap(Key.Escape);
                    Check(room.Menu.ScreenPage==Page.Paused && before==PlayerPrefs.GetString(Save) && Difficulty.Mode==mode,"cancel pause choice");
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(next.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return Shot("Change"+mode);
                    yield return Tap("Confirm difficulty",Page.Paused);
                    Check(room.Game==oldGame && Difficulty.Mode==next && ShiftProfile.ReadReview().Mode==next &&
                        room.Game.Limit==35*Difficulty.TimeBudget,"live mode without restart");
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(mode.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return Tap("Confirm difficulty",Page.Paused);
                    Check(Difficulty.Mode==mode && room.Game==oldGame,"restore mode");

                    yield return Tap("Resume",Page.Playing);
                    room.LoadCheckpoint(7);
                    var solved=room.Game.Relays;
                    room.Menu.Pause();
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(next.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return Tap("Confirm difficulty",Page.Paused);
                    Check(room.Game.Relays==solved && solved.Solved && Difficulty.Mode==next &&
                        ShiftProfile.ReadReview().current==7,"preserve restored relay");
                    yield return Tap("Resume",Page.Playing);
                    room.LoadCheckpoint(6);
                    var unseen=room.Game.Relays;
                    room.Menu.Pause();
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(mode.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return Tap("Confirm difficulty",Page.Paused);
                    Check(room.Game.Relays!=unseen && !room.Game.Relays.Solved && Difficulty.Mode==mode,"retune unseen relay");
                    yield return Tap("Resume",Page.Playing);
                    Status=mode+" routes";
                    Routes();
                    var sample=new OfficeEncounter(OfficeEncounter.Area.Lobby);
                    Check(sample.RequiredPushes==Difficulty.Trolley(15),"trolley");
                    var h=new HomeRun(18);
                    for(int i=0;i<220;i++)h.Tick(.1f,default);
                    Check(h.State==HomeRun.Beat.Retry,"gate timeout");
                    room.LoadCheckpoint(17);
                    for(int i=0;i<28;i++)room.RunStep(.1f,default);
                    yield return Shot("Dodge"+mode);
                    room.LoadCheckpoint(18);
                    for(int i=0;i<58;i++)room.RunStep(.1f,default);
                    yield return Shot("Gate"+mode);
                    for(int i=0;i<160;i++)room.RunStep(.1f,default);
                    room.RunStep(.1f,new RunInput{action=true});
                    Check(room.Home.State==HomeRun.Beat.Gate && Difficulty.Mode==mode,"retry");
                    for(int i=0;i<58;i++)room.RunStep(.1f,default);
                    var gate=room.Home;
                    room.RunStep(.08f,new RunInput{climb=true});
                    int presses=gate.Count;
                    Check(presses==1,"first climb tap");
                    room.Menu.Pause();
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(next.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return Tap("Confirm difficulty",Page.Paused);
                    yield return Shot("Deferred"+mode);
                    var gateSave=ShiftProfile.ReadReview();
                    Check(Difficulty.Mode==mode && gateSave.Mode==next && gateSave.current==18 &&
                        room.Home==gate && gate.Count==presses,"gate attempt stays on its original rules");
                    yield return Tap("Resume",Page.Playing);
                    for(int i=0;i<160;i++)room.RunStep(.1f,default);
                    room.RunStep(.1f,new RunInput{action=true});
                    Check(room.Home.State==HomeRun.Beat.Gate && Difficulty.Mode==next,"retry applies queued mode");
                    room.Menu.Title();
                    yield return Tap("Continue",Page.Playing);
                    Check(Difficulty.Mode==next && room.Home.State==HomeRun.Beat.Gate,"continue applies preference");
                    room.Menu.Pause();
                    yield return Tap("Difficulty",Page.DifficultySelect);
                    yield return Tap(mode.ToString().ToUpperInvariant(),Page.DifficultySelect);
                    yield return Tap("Confirm difficulty",Page.Paused);
                    yield return Tap("Resume",Page.Playing);
                    Check(Difficulty.Mode==mode,"gate setup safe before climb");

                    room.Menu.Title();
                    room.LoadCheckpoint(1);
                    room.Menu.ReviewResumeForAccess();
                    Status=mode+" campaign";
                    ShiftReview.Traverse(room);
                    room.RunStep(.1f,new RunInput{action=true});
                    Check(room.Finale!=null,"finale");
                    FinaleReview.Traverse(room);
                    var saved=ShiftProfile.ReadReview();
                    Check(saved.completed && saved.current==25 && saved.Mode==mode,"campaign save");
                    for(int i=1;i<=29;i++)Check(saved.Available(i),"unavailable "+i);
                    room.Menu.Title();
                    foreach(int slot in Campaign.Slots)
                    {
                        Status=mode+" checkpoint "+slot;
                        yield return Tap("Load Game",Page.Load);
                        if(room.Menu.LoadPage!=ShiftMenu.PageOf(slot))yield return Tap("Turn page",Page.Load);
                        yield return Tap("Checkpoint "+slot,Page.Playing);
                        Check(Difficulty.Mode==mode && ShiftProfile.ReadReview().current==slot,"load "+slot);
                        room.Menu.Title();
                    }
                    File.AppendAllText("Library/difficulty-sessions.txt",mode+" campaign PASS\n");
                }
                Status="PASS three campaigns, pause changes, cancellation, relay retention, deferred climb, migration, Continue, retry and dodge timing";
            }
            finally
            {
                if(!Status.StartsWith("PASS"))Status="FAIL "+Status;
                InputSystem.RemoveDevice(touch);
                InputSystem.RemoveDevice(keyboard);
                settings.editorInputBehaviorInPlayMode=route;
                settings.backgroundBehavior=focus;
                Application.runInBackground=bg;
                AudioListener.volume=volume;
                room.BeginReview();
                if(string.IsNullOrEmpty(previous))ShiftProfile.ClearReview();
                else PlayerPrefs.SetString(Save,previous);
                PlayerPrefs.Save();
            }
        }
    }
}
