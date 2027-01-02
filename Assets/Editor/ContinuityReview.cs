using System;
using System.Collections;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Phase = UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    // Exercise the actual input reader and rendered joints, not only simulation state.
    public static class ContinuityReview
    {
        public static string Status { get; private set; }

        [MenuItem("CLOCK OUT/Check input and turns")]
        static void Start()
        {
            var host = UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if (Application.isPlaying && host && !host.ManualAdvance) host.StartCoroutine(Run(host));
        }

        static IEnumerator Run(Overtime host)
        {
            Status = "Checking simultaneous touches";
            var wait = new WaitForEndOfFrame();
            var screen = InputSystem.AddDevice<Touchscreen>();
            var failures = new StringBuilder();
            void Check(bool ok, string detail) { if (!ok) failures.AppendLine(detail); }
            void Touch(int id, Vector2 position, Phase phase) =>
                InputSystem.QueueStateEvent(screen, new TouchState { touchId = id, position = position, phase = phase });
            Vector2 Centre(string name)
            {
                var key = (RectTransform)GameObject.Find("Overtime HUD/Safe area/" + name).transform;
                return RectTransformUtility.WorldToScreenPoint(null, key.TransformPoint(key.rect.center));
            }

            try
            {
                host.ManualAdvance = true;
                yield return wait;
                var left = Centre("<");
                var right = Centre(">");
                foreach (int side in new[] { -1, 1 })
                {
                    var first = side < 0 ? left : right;
                    var last = side < 0 ? right : left;
                    Touch(1, first, Phase.Began);
                    yield return wait;
                    Check(host.ReadLobbyInput().Move == side, "single direction");
                    Touch(2, last, Phase.Began);
                    yield return wait;
                    Check(host.ReadLobbyInput().Move == 0, "opposed fingers, first " + side);
                    Touch(1, first, Phase.Ended);
                    yield return wait;
                    Check(host.ReadLobbyInput().Move == -side, "out-of-order lift");
                    Touch(2, Screen.safeArea.center, Phase.Moved);
                    yield return wait;
                    Check(host.ReadLobbyInput().Move == 0, "drag off");
                    Touch(2, Screen.safeArea.center, Phase.Ended);
                    yield return wait;
                }
                host.Menu.Pause();
                Touch(1, left, Phase.Began);
                yield return wait;
                Check(host.ReadLobbyInput().Move == 0, "hidden movement key");
                Touch(1, left, Phase.Ended);
                yield return wait;
                host.Menu.ReviewResumeForAccess();

                host.ReviewHome(17);
                yield return wait;
                var centre = Screen.safeArea.center;
                Touch(2, centre, Phase.Began);
                yield return wait;
                host.ReadHome();
                var tap = new RunInput { right = true };
                host.RunStep(.016f, tap);
                host.RunStep(.016f, new RunInput { pause = true });
                Check(host.Menu.Visible && host.Home.Primed == 0, "tap retained on pause");
                host.Menu.ReviewResumeForAccess();
                Touch(2, centre + Vector2.right * (Screen.safeArea.width * .18f), Phase.Moved);
                yield return wait;
                Check(!host.ReadHome().swipe, "swipe spanned pause");
                Touch(2, centre, Phase.Ended);
                yield return wait;
                host.RunStep(.016f, tap);
                Check(host.Home.Lane == 0 && host.Home.Primed == 1, "one post-resume tap changed lane");

                Status = "Testing reversals";
                foreach (int hz in new[] { 24, 30, 60, 90, 120, 0 })
                {
                    foreach (float boundary in new[] { -.001f, 0f, .001f })
                    {
                        var sprint = new HomeRun(17);
                        sprint.Tick(.01f, tap);
                        float leftToTap = HomeRun.TapWindow + boundary;
                        for (int n = 0; ; n++)
                        {
                            float dt = hz == 0 ? (n % 2 == 0 ? .028f : .011f) : 1f / hz;
                            if (leftToTap <= dt) break;
                            sprint.Tick(dt, default);
                            leftToTap -= dt;
                        }
                        sprint.Tick(leftToTap, tap);
                        Check(sprint.Lane == (boundary < 0 ? 1 : 0), "tap boundary " + boundary + " at " + hz);
                    }
                    var house = new FinaleRun(24);
                    var rescue = new RescueRun(20);
                    int wrong = 0;
                    float time = 0;
                    for (int i = 0; time < 2.1f; i++)
                    {
                        float step = hz == 0 ? (i % 2 == 0 ? .041f : .009f) : 1f / hz;
                        bool forward = time < .86f || time >= 1.34f && time < 1.52f || time > 1.62f;
                        house.Tick(step, new HouseInput { left = !forward, right = forward });
                        rescue.Tick(step, new RescueInput { left = !forward, right = forward, duck = i == 0 });
                        if (house.Speed * house.Facing < -.01f || rescue.Speed * rescue.Side < -.01f) wrong++;
                        time += step;
                    }
                    Check(wrong == 0 && rescue.Crouched, "facing against velocity at " + hz + " Hz, frames " + wrong);
                }
                host.ReviewFinale(24);
                yield return wait;
                const int fps = 60;
                var video = new VideoTrackAttributes { width = (uint)Screen.width, height = (uint)Screen.height,
                    frameRate = new MediaRational(fps), includeAlpha = false };
                Directory.CreateDirectory("Builds");
                string path = "Builds/Turns-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                var trace = new StringBuilder("frame,x,speed,side,nearX,farX,nearY,farY\n");
                float jump = 0, near = 0, far = 0;
                using (var encoder = new MediaEncoder(path + ".mp4", video))
                {
                    for (int i = 0; i < 120; i++)
                    {
                        bool forward = i < 55 || i >= 91;
                        host.HouseStep(1f / fps, new HouseInput { right = forward, left = !forward });
                        yield return wait;
                        var actor = GameObject.Find("Ayaan • street/Actor").transform;
                        var p = actor.Find("NearShoe").position;
                        var q = actor.Find("FarShoe").position;
                        if (i > 2) jump = Mathf.Max(jump, Mathf.Max(Mathf.Abs(p.x - near), Mathf.Abs(q.x - far)));
                        near = p.x;
                        far = q.x;
                        var g = host.Finale;
                        trace.AppendLine(FormattableString.Invariant($"{i},{g.X},{g.Speed},{g.Facing},{p.x},{q.x},{p.y},{q.y}"));
                        var frame = ScreenCapture.CaptureScreenshotAsTexture();
                        try
                        {
                            if (!encoder.AddFrame(frame)) throw new InvalidOperationException("Turn recording failed");
                            if (i >= 58 && i <= 79 || i >= 97 && i <= 113)
                                File.WriteAllBytes(path + "-" + i + ".jpg", frame.EncodeToJPG(85));
                        }
                        finally { UnityEngine.Object.Destroy(frame); }
                    }
                }
                File.WriteAllText(path + ".csv", trace.ToString());
                Check(jump < .20f, "shoe discontinuity " + jump);
                Status = (failures.Length == 0 ? "PASS" : "FAIL " + failures) + " peak shoe dx " + jump + " " + path;
            }
            finally { InputSystem.RemoveDevice(screen); }
        }
    }
}
