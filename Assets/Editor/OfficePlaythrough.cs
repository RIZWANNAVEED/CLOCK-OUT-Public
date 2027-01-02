using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    // Play-mode smoke test. Only send events through an isolated virtual touchscreen.
    public static class OfficePlaythrough
    {
        const int Fps = 60;
        const int InputHz = 30;
        public static string Status { get; private set; }
        static bool active;

        [MenuItem("CLOCK OUT/Record touch playthrough")]
        public static void Start()
        {
            var room = UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if (!Application.isPlaying || !room || room.Game == null || active)
                throw new InvalidOperationException("Start a fresh OvertimePrototype in Play mode first.");
            room.BeginReview();
            room.StartCoroutine(Replay(room));
        }

        static IEnumerator Replay(Overtime room)
        {
            int previousRate = Time.captureFramerate;
            bool background = Application.runInBackground;
            Touchscreen screen = null;
            var settings = InputSystem.settings;
            bool transient = !EditorUtility.IsPersistent(settings);
            var oldRouting = settings.editorInputBehaviorInPlayMode;
            var oldFocus = settings.backgroundBehavior;
            var ui = GameObject.Find("Overtime HUD").transform;
            var player = new RigReview("Ayaan", false);
            var walker = new RigReview("Walker", true);
            var door = UnityEngine.Object.FindFirstObjectByType<OfficeDoor>();
            var shirt = GameObject.Find("Ayaan/Body/Spine").GetComponent<SpriteRenderer>();
            var lead = GameObject.Find("Ayaan").transform;
            var guard = GameObject.Find("Walker").GetComponent<CharacterMotion>();
            var floor = room.GetComponent<EngineeringFloor>();
            int crossing = 0, engineeringFrames = 0;
            var observed = new HashSet<int>();
            float lastCamera = 0;
            var pose = lead.GetComponent<CharacterMotion>();
            var light = UnityEngine.Object.FindFirstObjectByType<OfficeAtmosphere>();
            var cloud = GameObject.Find("Monsoon bank").GetComponent<SpriteRenderer>();
            var reflection = GameObject.Find("Storm reflection").GetComponent<SpriteRenderer>();
            bool lightning = false, startled = false, guarded = false, recovered = false;
            bool checkingDesk = false, scanning = false;
            bool released = false, pairSeen = false;
            int sections = 0;
            var view = Camera.main;
            float startSize = 0;
            Vector3 startPosition = default;
            void CheckReset()
            {
                if (door.Opening != 0 || lead.localScale != Vector3.one ||
                    Mathf.Abs(lead.position.y + 3.115f) > .001f || !ui.Find("Safe area").gameObject.activeSelf ||
                    Mathf.Abs(view.orthographicSize - startSize) > .001f ||
                    Vector3.Distance(view.transform.position, startPosition) > .001f)
                    throw new InvalidOperationException("Camera, door, controls or actor failed to reset. " + Status);
            }
            bool crossed = false, grapple = false, bitten = false;
            var sampled = new HashSet<int>();
            int cell = Mathf.CeilToInt(2.55f * Screen.height / (Camera.main.orthographicSize * 2));
            var sheet = new Texture2D(cell * 8, cell * 8, TextureFormat.RGB24, false);
            sheet.SetPixels32(new Color32[sheet.width * sheet.height]);
            var wait = new WaitForEndOfFrame();
            var video = new VideoTrackAttributes
            {
                width = (uint)Screen.width,
                height = (uint)Screen.height,
                frameRate = new MediaRational(Fps),
                includeAlpha = false
            };
            Directory.CreateDirectory("Builds");
            Directory.CreateDirectory("Library/ArtReview");
            string path = "Builds/Overtime-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".mp4";
            string previous = "", second = "";
            int stage = 0, age = 0, serviceStep = 0;
            void Touch(string key, int id, TouchPhase phase)
            {
                var parent = key == "RETRY" ? "Fade/" : "Safe area/";
                var button = (RectTransform)ui.Find(parent + key);
                InputSystem.QueueStateEvent(screen, new TouchState
                {
                    touchId = id, phase = phase, position = button.TransformPoint(button.rect.center)
                });
            }
            void Hold(ref string last, string next, int id)
            {
                if (last == next) return;
                if (last != "") Touch(last, id, TouchPhase.Ended);
                if (next != "") Touch(next, id, TouchPhase.Began);
                last = next;
            }
            void Next() { stage++; age = 0; }
            active = true;
            Status = "Starting";
            try
            {
                Application.runInBackground = true;
                // Only route virtual touch in the Editor's transient settings. Never edit
                // a saved project settings asset to run a background test.
                if (transient)
                {
                    settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                }
                screen = InputSystem.AddDevice<Touchscreen>("OfficeReplay");
                Time.captureFramerate = Fps;
                int turns;
                try { turns = player.CheckSprintTurns(); }
                finally { room.SendMessage("Restart"); }
                using var encoder = new MediaEncoder(path, video);
                for (int i = 0; i < Fps * 212; i++)
                {
                    yield return wait;
                    // Original button timings are in 1/30 second ticks. Capture the in-between poses too.
                    if (i % (Fps / InputHz) == 0) age++;
                    var game = room.Game;
                    if (stage == 0 && i == 2)
                    {
                        startSize = view.orthographicSize;
                        startPosition = view.transform.position;
                        var keys = ui.Find("Safe area").GetComponentsInChildren<OfficeKey>();
                        if (keys.Length != 5) throw new InvalidOperationException("Missing touch controls");
                        foreach (var key in keys)
                        {
                            var renderer = key.GetComponent<CanvasRenderer>();
                            if (!renderer || renderer.cull || !renderer.GetMesh() || renderer.GetMesh().vertexCount == 0)
                                throw new InvalidOperationException("Invisible touch control " + key.name);
                        }
                    }
                    player.Observe(game);
                    walker.Observe(game);
                    Status = $"{game.Section} bay {game.Bay + 1} stage {stage}, frame {i}, {game.Player:F2}, {game.Local.State}, {game.Outcome}";
                    bool first = game.Section == OfficeEncounter.Area.Engineering;
                    bool print = game.Section == OfficeEncounter.Area.PrintRoom;
                    if (first && game.Outcome == OfficeEncounter.Result.Playing && stage < 7)
                    {
                        float x = view.transform.position.x;
                        if (Mathf.Abs(x - lastCamera) > .15f || Mathf.Abs(game.Player - x) > 7.7f)
                            throw new InvalidOperationException("Camera lost the player. " + Status);
                        lastCamera = x;
                    }
                    string press = "", other = "", still = "";
                    switch (stage)
                    {
                        case 0:
                            if (age == 10) still = "Start";
                            if (age == 46) still = "Glance";
                            if (age == 79) still = "Flinch";
                            lightning |= light.StormLevel > 0 || cloud.color.a > 0 || reflection.enabled;
                            startled |= pose.Flinch > 0;
                            if (age >= 85) Next();
                            break;
                        case 1:
                            float goal=!first?OfficeEncounter.Station(1):game.Shelter;
                            if (game.Player > goal + .09f) press = "<";
                            else if (game.Player < goal - .09f) press = ">";
                            else Next();
                            if (age == 62 && !first) still = print ? "Print" : "Meeting";
                            break;
                        case 2:
                            if (age == 9) press = "USE";
                            if (game.Hidden && age >= 38) Next();
                            break;
                        case 3:
                            if (age == 1) press = "CALL";
                            if (first && game.Hidden && Mathf.Abs(game.Local.X - game.Player) < .85f && i % 2 == 0)
                            {
                                var live = floor.WalkerAt(crossing);
                                if (game.Bay != crossing || game.CallingBay != crossing ||
                                    !live.transform.Find("Body/Head").GetComponent<SpriteRenderer>().isVisible ||
                                    Mathf.Abs(live.transform.position.x - game.Local.X) > .01f)
                                    throw new InvalidOperationException("Wrong Walker or phone. " + Status);
                                if (observed.Add(crossing)) still = "Bay" + (crossing + 1);
                            }
                            if (age == 53 && game.Ringing && first) still = "Ringing";
                            if (game.Hidden && pose.HoldBreath > .9f && pose.ReachPhone < .01f)
                            {
                                if (!guarded && i % (Fps / InputHz) == 0) { still = "Brace"; guarded = true; }
                            }
                            if (age == 115 && first) still = "Passing";
                            if (game.Second != null && game.Walker < game.Player - .55f && game.Second.X > game.Player &&
                                !pairSeen && i % 2 == 0)
                            {
                                var follower = GameObject.Find("Second Walker").transform;
                                var head = follower.Find("Body/Head").GetComponent<SpriteRenderer>();
                                pairSeen = head.isVisible && head.sprite.name.StartsWith("Grey_") &&
                                    Mathf.Abs(follower.position.x - game.Second.X) < .01f;
                                still = "Pair";
                            }
                            if (game.SafeToLeave && game.Passed(1.3f) && !game.Ringing) Next();
                            break;
                        case 4:
                            if (age == 8) press = "USE";
                            if (age > 24 && game.Cover == 0) Next();
                            break;
                        case 5:
                            if (i % (Fps / InputHz) == 0)
                            {
                                if (guard.Inspect > .9f && !checkingDesk) { still = "Reach"; checkingDesk = true; }
                                if (guard.SearchTurn > .95f && !scanning) { still = "Scan"; scanning = true; }
                            }
                            recovered |= guarded && pose.HoldBreath < .08f && game.Cover == 0;
                            if (first && crossing < OfficeEncounter.BayCount - 1)
                            {
                                float from = OfficeEncounter.Desk + crossing * OfficeEncounter.Span;
                                if (game.Player < from + OfficeEncounter.Span - .12f)
                                {
                                    press = ">";
                                    if (game.Player > from + 1.8f) other = "RUN";
                                    if (age == 82 && crossing == 0) still = "Scrolling";
                                }
                                else
                                {
                                    crossing++;
                                    stage = 1;
                                    age = 0;
                                }
                            }
                            else if(game.Power)
                            {
                                switch(serviceStep)
                                {
                                    case 0:
                                        if(game.Panel==OfficeEncounter.View.Gate){game.Close();serviceStep++;}
                                        else press=game.AtDoor?"USE":">";
                                        break;
                                    case 1:
                                        if(game.Hidden)serviceStep++;
                                        else if(!game.Busy)press=game.Player>OfficeEncounter.Station(3)+.06f?"<":"USE";
                                        break;
                                    case 2:
                                        if(Mathf.Min(game.Walker,game.Second.X)>game.Player+1.3f){press="USE";serviceStep++;}
                                        break;
                                    case 3:
                                        if(game.Cover>0)break;
                                        if(!game.LockboxSeen)
                                        {
                                            if(game.Panel==OfficeEncounter.View.Closed){game.Inspect();game.Examine();}
                                            else if(game.BoxVisible)game.TryOpenBox();
                                            break;
                                        }
                                        if(game.Panel!=OfficeEncounter.View.Closed)game.Close();
                                        if(game.Player>OfficeEncounter.Station(game.BoxKeyDesk)+.1f)press="<";
                                        else {game.Inspect();game.Examine();serviceStep++;}
                                        break;
                                    case 4:
                                        if(game.BoxKeyVisible){game.TakeKey();serviceStep++;}
                                        break;
                                    case 5:
                                        if(game.Hidden){press="CALL";serviceStep++;}
                                        else if(!game.Busy)press="USE";
                                        break;
                                    case 6:
                                        if(game.SafeToLeave && !game.Ringing){press="USE";serviceStep++;}
                                        break;
                                    case 7:
                                        if(game.Cover>0)break;
                                        if(game.Player<OfficeEncounter.Station(OfficeEncounter.Supervisor)-.1f)press=">";
                                        else if(game.Panel==OfficeEncounter.View.Closed){game.Inspect();game.Examine();}
                                        else if(game.KeyVisible){game.TakeKey();serviceStep++;}
                                        else if(game.BoxVisible)game.TryOpenBox();
                                        break;
                                    default:
                                        if(game.Departing)Next();
                                        else if(game.Panel==OfficeEncounter.View.Closed)
                                            press=game.AtDoor && game.Locked?"USE":">";
                                        break;
                                }
                            }
                            else if (game.Panel==OfficeEncounter.View.Circuit && game.Locked)AccessReview.Route(game);
                            else if (game.Panel==OfficeEncounter.View.Pad && game.Locked)AccessReview.Code(game,game.File.access);
                            else if (game.Locked && (game.NearBox || print && game.AtDoor))
                            {
                                if(i%2==0) still="Release";
                                if(previous!="USE")press="USE";
                            }
                            else if (game.Player < game.ExitX - .2f)
                            {
                                press = ">";
                                if (game.Player > game.Shelter + 1.8f) other = "RUN";
                                if (print && !game.Locked) released = true;
                                if (age == 47 && first) still = "Run";
                            }
                            else Next();
                            break;
                        case 6:
                            if (age == 6) still = "Door";
                            if (age == 20) press = "USE";
                            if (age == 57) still = "Departure";
                            crossed |= door.Opening > .95f && shirt.sprite.name == "Ayaan_Back" && lead.position.y > -2.12f;
                            // Both interludes keep the last office outcome until the lobby opens.
                            if(room.Crossing!=null)CrossingReview.Traverse(room);
                            if (room.Rescue != null)
                            {
                                if (sections != 2 || !game.Power || !game.GateOpen ||
                                    game.Outcome != OfficeEncounter.Result.Crossing ||
                                    room.Rescue.Save != 19 || room.Rescue.State != RescueRun.Beat.GlassRoom)
                                    throw new InvalidOperationException("Incorrect service gate handoff. " + Status);
                                sections++;
                                still = "Escaped";
                                Next();
                                break;
                            }
                            if (game.Outcome == OfficeEncounter.Result.Playing && game.Elapsed < .3f && age > 60)
                            {
                                sections++;
                                if (sections == 1) engineeringFrames = i;
                                if ((int)game.Section != sections || game.Cooldown != 0 || game.Hidden || door.Opening != 0)
                                    throw new InvalidOperationException("Incorrect section transition. " + Status);
                                age = 0;
                                stage = 1;
                            }
                            break;
                        case 7:
                            if (age == 10 && room.Rescue != null)
                            {
                                // Accelerated handoff check. No retry button exists after a successful crossing.
                                float volume = AudioListener.volume;
                                try
                                {
                                    AudioListener.volume = 0;
                                    RescueReview.Traverse(room);
                                    if (!room.Game.Lobby || room.Game.Outcome != OfficeEncounter.Result.Playing)
                                        throw new InvalidOperationException("Missing reception handoff");
                                    LobbyReview.Traverse(room);
                                    if (room.Home?.State != HomeRun.Beat.Complete)
                                        throw new InvalidOperationException("Missing arrival at number 27");
                                }
                                finally { AudioListener.volume = volume; }
                                room.BeginReview();
                            }
                            if (room.Rescue == null && game.Engineering &&
                                game.Outcome == OfficeEncounter.Result.Playing && game.Elapsed < .3f) Next();
                            break;
                        case 8:
                            if (age == 1) CheckReset();
                            if (age > 18) press = game.State == OfficeEncounter.Guard.Chase ? "<" : ">";
                            if (age == 60) still = "Chase";
                            if (game.Outcome == OfficeEncounter.Result.Caught) Next();
                            break;
                        case 9:
                            if (age == 12)
                            {
                                still = "Grab";
                                grapple |= game.Captor == game.Lead && door.Opening == 0 &&
                                    guard.transform.Find("Body/Head").GetComponent<SpriteRenderer>().sprite.name == "Walker_Snarl";
                            }
                            if (age == 21)
                            {
                                still = "Bite";
                                bitten |= game.Outcome == OfficeEncounter.Result.Caught && view.orthographicSize < 1.5f &&
                                    guard.transform.Find("Body/Head").GetComponent<SpriteRenderer>().sprite.name == "Walker_Bite" &&
                                    lead.Find("Body/Head").GetComponent<SpriteRenderer>().sprite.name == "Ayaan_Wince";
                            }
                            if (age == 44) still = "Struggle";
                            if (age == 67) still = "Caught";
                            if (age == 74) press = "RETRY";
                            if (game.Outcome == OfficeEncounter.Result.Playing && game.Elapsed < .3f) Next();
                            break;
                        case 10:
                            CheckReset();
                            if (ShaderUtil.ShaderHasError(cloud.sharedMaterial.shader) || !cloud.sharedMaterial.shader.isSupported)
                                throw new InvalidOperationException("Storm shader failed to render");
                            if (lightning || startled || !guarded || !recovered || pose.HoldBreath > 0)
                                throw new InvalidOperationException($"Storm {lightning}, flinch {startled}, brace {guarded}, release {recovered}");
                            if (observed.Count != OfficeEncounter.BayCount || engineeringFrames <= 0)
                                throw new InvalidOperationException("One or more Engineering encounters missing");
                            if (!released || !pairSeen || sections != 3)
                                throw new InvalidOperationException($"Release {released}, pair {pairSeen}, transitions {sections}");
                            if (!crossed || !grapple || !bitten)
                                throw new InvalidOperationException($"Result or reset failed. Exit {crossed}, grab {grapple}, bite {bitten}");
                            if (game.Cooldown != 0 || game.Hidden || game.State != OfficeEncounter.Guard.Patrol ||
                                Mathf.Abs(game.Player - .32f) > .01f)
                                throw new InvalidOperationException("Incomplete reset. " + Status);
                            File.WriteAllBytes("Library/ArtReview/TouchMotion.png", sheet.EncodeToPNG());
                            player.Verify();
                            walker.Verify();
                            Status = $"PASS. {turns} turns. Four Engineering crossings in {engineeringFrames} frames. Blind Spot, pair, gate, accelerated Rescue to house, office restart, capture, retry. {player.Summary}. {walker.Summary}. {i} frames. {path}";
                            yield break;
                    }

                    var capture = ScreenCapture.CaptureScreenshotAsTexture();
                    try
                    {
                        if (game.Outcome == OfficeEncounter.Result.Playing)
                        {
                            player.Sample(game, capture, sheet, cell, sampled);
                            walker.Sample(game, capture, sheet, cell, sampled);
                        }
                        if (!encoder.AddFrame(capture)) throw new InvalidOperationException("Video frame failed");
                        if (still != "" && i % (Fps / InputHz) == 0)
                            File.WriteAllBytes("Library/ArtReview/Touch" + still + ".png", capture.EncodeToPNG());
                    }
                    finally { UnityEngine.Object.Destroy(capture); }
                    Hold(ref previous, press, 1);
                    Hold(ref second, other, 2);
                    if (age > (game.Power && stage==5?90:16) * InputHz) break;
                }
                throw new InvalidOperationException("Touch replay timed out. " + Status);
            }
            finally
            {
                UnityEngine.Object.Destroy(sheet);
                if (screen != null) InputSystem.RemoveDevice(screen);
                if (transient && settings)
                {
                    settings.editorInputBehaviorInPlayMode = oldRouting;
                    settings.backgroundBehavior = oldFocus;
                }
                Time.captureFramerate = previousRate;
                Application.runInBackground = background;
                active = false;
            }
        }
    }
}
