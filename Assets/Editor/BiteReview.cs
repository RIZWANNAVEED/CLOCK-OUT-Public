using System;
using System.Collections;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using static ClockOut.OfficeEncounter;

namespace ClockOut.Editor
{
    // Exercise the real patrol, rig and camera. No cutscene player or separate review scene.
    public static class BiteReview
    {
        enum Approach { Front, Fleeing, Witnessed, Left, Second }
        public static string Status { get; private set; }

        static void Require(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }

        static Overtime Room()
        {
            var room = UnityEngine.Object.FindFirstObjectByType<Overtime>();
            Require(Application.isPlaying && room && room.Game != null && !room.ManualAdvance,
                "Run this review in a fresh Overtime play session.");
            return room;
        }

        // Approach the desk with ordinary inputs. For the final pair, leave before
        // the second Walker passes. For a left attack, double back into the phone.
        static void Prepare(Overtime room, Approach scenario, float dt)
        {
            room.ReviewFrom(scenario == Approach.Second ? Area.MeetingSuite : Area.Engineering);
            if (scenario == Approach.Front || scenario == Approach.Fleeing) return;
            var game = room.Game;
            float target=game.Power?Station(1):Desk;
            int direction = game.Player < target ? 1 : -1;
            for (int i = 0; i < 5 / dt && Mathf.Abs(game.Player - target) > .08f; i++)
                room.Advance(dt, new OfficeHud.Commands { Move = direction });
            if (scenario == Approach.Witnessed)
            {
                room.Advance(dt, new OfficeHud.Commands { Call = true });
                for (int i = 0; i < 5 / dt && !game.Chase; i++) room.Advance(dt, default);
            }
            else
            {
                room.Advance(dt, new OfficeHud.Commands { Use = true });
                for (int i = 0; i < 10 / dt && game.Walker > game.Player - 1; i++)
                    room.Advance(dt, new OfficeHud.Commands { Call = i == Mathf.RoundToInt(.6f / dt) });
            }
            Require(game.Outcome == Result.Playing && game.AtDesk, "Could not reach the review desk");
        }

        static OfficeHud.Commands Input(Approach scenario, OfficeEncounter game, int frame)
        {
            // Leave in the gap between the two patrols, before the rear Walker passes.
            if(scenario==Approach.Second)return new OfficeHud.Commands { Use=frame==0 };
            if (frame < 12) return default;
            if (scenario == Approach.Front || scenario == Approach.Fleeing)
                return new OfficeHud.Commands { Move = scenario == Approach.Fleeing && game.Chase ? -1 : 1 };
            return new OfficeHud.Commands { Use = frame == 12, Move = scenario == Approach.Left ? -1 : 0 };
        }

        [MenuItem("CLOCK OUT/Check Walker attacks")]
        public static void Verify()
        {
            var room = Room();
            var player = GameObject.Find("Ayaan/Body/Head").GetComponent<SpriteRenderer>();
            var framing = Camera.main.GetComponent<OfficeFraming>();
            int count = 0, frames = 0;
            float error = 0;
            try
            {
                foreach (int rate in new[] { 24, 30, 60, 120 })
                foreach (Approach scenario in Enum.GetValues(typeof(Approach)))
                {
                    float dt = 1f / rate;
                    Prepare(room, scenario, dt);
                    var game = room.Game;
                    string tag = $"{scenario} at {rate} Hz";
                    for (int i = 0; i < 8 * rate && game.Outcome == Result.Playing; i++)
                        room.Advance(dt, Input(scenario, game, i));
                    bool pair = scenario == Approach.Second;
                    var enemy = pair ? room.GetComponent<OfficeWings>().SecondWalker :
                        room.GetComponent<EngineeringFloor>().WalkerAt(0);
                    var head = enemy.transform.Find("Body/Head").GetComponent<SpriteRenderer>();
                    Require(game.Outcome == Result.Caught && game.Captor == (pair ? game.Second : game.Lead) &&
                        game.AttackDirection == (scenario == Approach.Left ? 1 : -1), "Wrong captor " + tag);
                    bool opened = false, closed = false, released = false;
                    for (int i = 1; i * dt < game.FadeAt + .45f; i++)
                    {
                        room.Advance(dt, new OfficeHud.Commands { Retry = i * dt < game.FadeAt });
                        framing.SendMessage("LateUpdate");
                        float t = i * dt - game.BiteAt;
                        Require(room.Game == game, "Skipped bite " + tag);
                        if (t < -.05f && t > -.2f) opened |= head.sprite.name.EndsWith("_Snarl");
                        if (t > .85f) released |= head.sprite.name.EndsWith("_Snarl");
                        if (t < .01f || t > .54f) continue;
                        Require(head.sprite.name == (pair ? "Grey_Bite" : "Walker_Bite") &&
                            player.sprite.name == "Ayaan_Wince", "Wrong jaw or reaction " + tag);
                        if (pair) Require(GameObject.Find("Walker/Body/Head").GetComponent<SpriteRenderer>().sprite.name !=
                            "Walker_Bite", "Both Walkers bit the player");
                        Vector3 mouth = head.transform.TransformPoint(new Vector3(.185f, .061f));
                        Vector3 collar = player.transform.position + new Vector3(
                            game.AttackDirection * (game.Look == game.AttackDirection ? -.079f : -.147f),
                            game.Look == game.AttackDirection ? -.104f : -.133f);
                        error = Mathf.Max(error, Vector3.Distance(mouth, collar));
                        var view = Camera.main.WorldToViewportPoint(mouth);
                        Require(error < .005f && view.x > .15f && view.x < .85f && view.y > .2f && view.y < .9f,
                            $"Missed bite {tag}, offset {error:F4}, viewport {view}");
                        closed = true;
                        frames++;
                    }
                    Require(opened && closed && released, "Incomplete attack " + tag);
                    room.Advance(dt, new OfficeHud.Commands { Retry = true });
                    Require(room.Game != game && room.Game.Captor == null && room.Game.Section == game.Section &&
                        !player.sprite.name.EndsWith("_Wince"), "Retry failure " + tag);
                    count++;
                }
                Status = $"PASS. {count} attacks, {frames} jaw checks, max offset {error:F6}";
            }
            finally { room.ReviewFrom(Area.Engineering); }
        }

        [MenuItem("CLOCK OUT/Record Walker attacks")]
        public static void Record()
        {
            var room = Room();
            room.StartCoroutine(Film(room));
        }

        static IEnumerator Film(Overtime room)
        {
            const int fps = 60;
            const float dt = 1f / fps;
            int previous = Time.captureFramerate;
            bool background = Application.runInBackground;
            bool recording = false;
            var wait = new WaitForEndOfFrame();
            var path = "Builds/Bite-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".mp4";
            Directory.CreateDirectory("Builds");
            Directory.CreateDirectory("Library/ArtReview");
            Status = "Starting " + path;
            try
            {
                room.ManualAdvance = true;
                Time.captureFramerate = fps;
                Application.runInBackground = true;
                var video = new VideoTrackAttributes { width = (uint)Screen.width, height = (uint)Screen.height,
                    frameRate = new MediaRational(fps), includeAlpha = false };
                var sound = new AudioTrackAttributes { sampleRate = new MediaRational(AudioSettings.outputSampleRate),
                    channelCount = 2, language = "und" };
                recording = AudioSettings.speakerMode == AudioSpeakerMode.Stereo && AudioRenderer.Start();
                using var encoder = recording ? new MediaEncoder(path, video, sound) : new MediaEncoder(path, video);
                int frames = 0;
                float peak = 0;
                foreach (var scenario in new[] { Approach.Front, Approach.Fleeing, Approach.Second })
                {
                    Prepare(room, scenario, dt);
                    // Preparing the meeting suite advances several seconds in a single frame.
                    // Discard the queued footsteps from that lead-in before recording live sound.
                    foreach (var audio in room.GetComponentsInChildren<AudioSource>())
                        if (!audio.loop) audio.Stop();
                    var game = room.Game;
                    int age = -1;
                    for (int i = 0; i < fps * 8; i++)
                    {
                        room.Advance(dt, Input(scenario, game, i));
                        if (game.Outcome == Result.Caught) age++;
                        yield return wait;
                        var frame = ScreenCapture.CaptureScreenshotAsTexture();
                        try
                        {
                            Require(encoder.AddFrame(frame), "Could not encode frame");
                            if (age == Mathf.RoundToInt((game.BiteAt + .06f) * fps))
                                File.WriteAllBytes($"Library/ArtReview/Bite{scenario}.png", frame.EncodeToPNG());
                        }
                        finally { UnityEngine.Object.Destroy(frame); }
                        if (recording)
                        {
                            int samples = AudioRenderer.GetSampleCountForCaptureFrame() * sound.channelCount;
                            using var buffer = new NativeArray<float>(samples, Allocator.Temp);
                            Require(AudioRenderer.Render(buffer) && encoder.AddSamples(buffer), "Could not encode audio");
                            for (int j = 0; j < samples; j++) peak = Mathf.Max(peak, Mathf.Abs(buffer[j]));
                        }
                        Status = $"{scenario} frame {++frames}, audio peak {peak:F3}";
                        if (age > 0 && age * dt > game.FadeAt + .55f) break;
                    }
                    Require(age > 0, "No capture during " + scenario);
                }
                Status = $"PASS. {frames} frames, audio peak {peak:F3}, {path}";
            }
            finally
            {
                if (recording) AudioRenderer.Stop();
                Time.captureFramerate = previous;
                Application.runInBackground = background;
                room.ManualAdvance = false;
                room.ReviewFrom(Area.Engineering);
            }
        }
    }
}
