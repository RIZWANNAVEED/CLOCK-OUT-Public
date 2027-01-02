using System;
using System.Collections;
using System.IO;
using System.Text;
using Unity.Collections;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace ClockOut.Editor
{
    // Editor-only measurements. Run separately from video capture in Overtime Play mode.
    public static class PrototypeAudit
    {
        public static string Result { get; private set; }
        const string Output = "Library/OvertimeAudit/";
        static bool running;
        static double requested;

        static Overtime Current()
        {
            var room = UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if (running || !Application.isPlaying || !room || room.ManualAdvance || Time.captureFramerate != 0 ||
                SceneManager.sceneCount != 1 || SceneManager.GetActiveScene().path != "Assets/Scenes/OvertimePrototype.unity")
                throw new InvalidOperationException("Use an idle OvertimePrototype Play session.");
            Directory.CreateDirectory(Output);
            return room;
        }

        [MenuItem("CLOCK OUT/Audit/Profile prototype")]
        public static void Profile()
        {
            Current();
            running = true;
            Result = "Reloading the single scene in Play mode";
            requested = EditorApplication.timeSinceStartup;
            SceneManager.sceneLoaded += Loaded;
            SceneManager.LoadSceneAsync("OvertimePrototype");
        }

        static void Loaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= Loaded;
            double ms = (EditorApplication.timeSinceStartup - requested) * 1000;
            var room = UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if (!room) { running = false; Result = "No room after reload"; return; }
            room.StartCoroutine(Measure(room, ms));
        }

        static ProfilerRecorder Counter(string name)
        {
            var handles = new System.Collections.Generic.List<ProfilerRecorderHandle>();
            ProfilerRecorderHandle.GetAvailable(handles);
            foreach (var handle in handles)
            {
                var desc = ProfilerRecorderHandle.GetDescription(handle);
                if (desc.Name == name) return ProfilerRecorder.StartNew(desc.Category, name);
            }
            return default;
        }

        static IEnumerator Measure(Overtime room, double load)
        {
            var end = new WaitForEndOfFrame();
            bool previous = Application.runInBackground;
            var log = new StringBuilder(120000);
            try
            {
                room.ManualAdvance = true;
                Application.runInBackground = true;
                yield return end;
                double first = (EditorApplication.timeSinceStartup - requested) * 1000;
                using var main = Counter("Main Thread");
                using var cpu = Counter("CPU Total Frame Time");
                using var gpu = Counter("GPU Frame Time");
                using var gc = Counter("GC Allocated In Frame");
                using var audio = Counter("Audio Used Memory");
                using var textures = Counter("Texture Memory");
                // Managed byte counters can return zero even for a known allocation under Mono.
                // Count main-thread GC.Alloc events instead, with a positive control.
                using var allocations = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC.Alloc", 4096,
                    ProfilerRecorderOptions.CollectOnlyOnCurrentThread);
                allocations.Reset();
                allocations.Start();
                var positive = new byte[4096];
                allocations.Stop();
                GC.KeepAlive(positive);
                bool markers = allocations.Valid && allocations.Count > 0;
                long Value(ProfilerRecorder r) => r.Valid ? r.LastValue : -1;
                log.AppendLine("case,frame,wallUs,mainNs,cpuNs,gpuNs,draws,batches,setPass,triangles,advanceUs,advanceAllocEvents,wholeFrameGcB,lights,particles,audioB,textureB");
                int records = 0;
                foreach (string label in new[] { "Software", "Hardware", "Print", "Pair", "Cooldown", "Scroll", "Capture" })
                {
                    Result = "Measuring " + label;
                    room.ReviewFrom(label == "Pair" ? OfficeEncounter.Area.MeetingSuite :
                        label == "Print" ? OfficeEncounter.Area.PrintRoom : OfficeEncounter.Area.Engineering);
                    const float dt = 1f / 60;
                    var game = room.Game;
                    if (label != "Capture")
                    {
                        int target = label == "Hardware" ? 1 : 0;
                        // Warm the target with ordinary gameplay commands. Keep setup out of the timed samples.
                        for (int bay = 0; bay <= target; bay++)
                        {
                            float desk = !game.Engineering ? OfficeEncounter.Station(1) :
                                OfficeEncounter.Desk + bay * OfficeEncounter.Span;
                            for (int j = 0; j < 700 && Mathf.Abs(desk - game.Player) > .07f; j++)
                                room.Advance(dt, new OfficeHud.Commands { Move = desk > game.Player ? 1 : -1 });
                            room.Advance(dt, new OfficeHud.Commands { Use = true });
                            if (bay == target) break;
                            for (int j = 0; j < 445; j++) room.Advance(dt, new OfficeHud.Commands { Call = j == 40 });
                            room.Advance(dt, new OfficeHud.Commands { Use = true });
                            for (int j = 0; j < 36; j++) room.Advance(dt, default);
                        }
                        if (game.Outcome != OfficeEncounter.Result.Playing || game.Bay != target || !game.AtDesk)
                            throw new InvalidOperationException("Failed to stage " + label);
                        if (label == "Cooldown" || label == "Scroll")
                        {
                            int prep = label == "Cooldown" ? 305 : 450;
                            for (int j = 0; j < prep; j++)
                                room.Advance(dt, new OfficeHud.Commands { Call = j == 40 });
                            if (label == "Scroll") room.Advance(dt, new OfficeHud.Commands { Use = true });
                        }
                    }
                    foreach (var source in room.GetComponentsInChildren<AudioSource>())
                        if (!source.loop) source.Stop();
                    var lights = UnityEngine.Object.FindObjectsByType<Light2D>(FindObjectsSortMode.None);
                    var rain = UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
                    long last = Stopwatch.GetTimestamp();
                    for (int i = -36; i < 156; i++)
                    {
                        var cmd = label == "Capture" || label == "Scroll" ?
                            new OfficeHud.Commands { Move = i >= 0 ? 1 : 0, Run = label == "Scroll" && i > 75 } :
                            new OfficeHud.Commands { Call = label != "Cooldown" && i == 0 };
                        allocations.Reset();
                        allocations.Start();
                        long start = Stopwatch.GetTimestamp();
                        room.Advance(dt, cmd);
                        long us = (Stopwatch.GetTimestamp() - start) * 1000000 / Stopwatch.Frequency;
                        allocations.Stop();
                        int events = markers ? allocations.Count : -1;
                        yield return end;
                        long now = Stopwatch.GetTimestamp();
                        long wall = (now - last) * 1000000 / Stopwatch.Frequency;
                        last = now;
                        if (i < 0) continue;
                        int active = 0, particles = 0;
                        foreach (var light in lights) if (light.isActiveAndEnabled) active++;
                        foreach (var system in rain) particles += system.particleCount;
                        log.Append(label).Append(',').Append(i).Append(',').Append(wall).Append(',').Append(Value(main))
                            .Append(',').Append(Value(cpu)).Append(',').Append(Value(gpu)).Append(',').Append(UnityStats.drawCalls)
                            .Append(',').Append(UnityStats.batches).Append(',').Append(UnityStats.setPassCalls).Append(',')
                            .Append(UnityStats.triangles).Append(',').Append(us).Append(',').Append(events).Append(',')
                            .Append(Value(gc)).Append(',').Append(active).Append(',').Append(particles).Append(',')
                            .Append(Value(audio)).Append(',').Append(Value(textures)).AppendLine();
                        records++;
                    }
                    bool valid = label switch
                    {
                        "Capture" => game.Captor != null,
                        "Scroll" => game.Outcome == OfficeEncounter.Result.Playing && game.Player > 4,
                        "Cooldown" => game.Hidden && game.Cooldown > 0 && !game.Ringing,
                        _ => game.Hidden && game.Ringing
                    };
                    if (!valid)
                        throw new InvalidOperationException("Unexpected workload " + label);
                }
                File.WriteAllText(Output + "profile.csv", log.ToString());
                Result = FormattableString.Invariant($"Profile complete. {records} samples. Warm reload callback {load:F1} ms and first frame {first:F1} ms.");
            }
            finally
            {
                room.ManualAdvance = false;
                room.ReviewFrom(OfficeEncounter.Area.Engineering);
                Application.runInBackground = previous;
                running = false;
            }
        }

        [MenuItem("CLOCK OUT/Audit/Capture audio")]
        public static void Sound()
        {
            var room = Current();
            if (AudioSettings.speakerMode != AudioSpeakerMode.Stereo)
                throw new InvalidOperationException("A stereo output is required for this recording.");
            room.StartCoroutine(Mix(room));
        }

        [MenuItem("CLOCK OUT/Audit/Capture lobby audio")]
        public static void LobbySound()
        {
            var room=Current();
            if(AudioSettings.speakerMode!=AudioSpeakerMode.Stereo)
                throw new InvalidOperationException("Stereo required for lobby recording.");
            room.StartCoroutine(Mix(room,true));
        }

        // Existing game output only. Keep audio capture separate from profiling and video.
        static IEnumerator Mix(Overtime room,bool lobby=false)
        {
            int rate = AudioSettings.outputSampleRate;
            int original = Time.captureFramerate;
            bool background = Application.runInBackground;
            bool started = false;
            var end = new WaitForEndOfFrame();
            var report = new StringBuilder("segment,frame,playerX,guardX,state,ring,peak,rms\n");
            int count = 0;
            try
            {
                running = room.ManualAdvance = true;
                Application.runInBackground = true;
                Time.captureFramerate = 30;
                started = AudioRenderer.Start();
                if (!started) throw new InvalidOperationException("Audio capture unavailable");
                string path=Output+(lobby?"lobby":"mix");
                using var file = new BinaryWriter(File.Create(path+".wav"));
                file.Write(Encoding.ASCII.GetBytes("RIFF"));
                file.Write(0);
                file.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                file.Write(16);
                file.Write((short)1);
                file.Write((short)2);
                file.Write(rate);
                file.Write(rate * 4);
                file.Write((short)4);
                file.Write((short)16);
                file.Write(Encoding.ASCII.GetBytes("data"));
                file.Write(0);
                foreach (var label in lobby?new[]{"Lobby"}:new[] { "Ambience", "Printer", "Attack" })
                {
                    Result = "Capturing " + label;
                    room.ReviewFrom(lobby?OfficeEncounter.Area.Lobby:label == "Printer" ? OfficeEncounter.Area.PrintRoom : OfficeEncounter.Area.Engineering);
                    var game = room.Game;
                    var sources = room.GetComponentsInChildren<AudioSource>();
                    var ring = Array.Find(sources, x => x.clip && x.clip.name == "Desk extension");
                    bool leave = false, opened = false;
                    int ticks = 0;
                    int scannerFrames=0,cartFrames=0;
                    for (int i = 0; i < (lobby?2100:600); i++)
                    {
                        var cmd = new OfficeHud.Commands();
                        if(lobby)
                        {
                            // Render the approach too. Advancing the scanner and return trip in
                            // one Editor frame would sum all those footsteps into one transient.
                            cmd.Down=!game.Gripping && !game.Broken;
                            if(!game.ScannerOffline)
                            {
                                if(game.Player<game.ExitX-.05f)cmd.Move=1;
                                else cmd.Use=true;
                            }
                            else if(game.Panel==OfficeEncounter.View.Scanner)
                            {
                                if(++scannerFrames>=78)game.Close();
                            }
                            else if(!game.Gripping && !game.Broken && game.Player>OfficeEncounter.Cart+.98f)cmd.Move=-1;
                            else if(!game.Broken)
                            {
                                cmd.Up=cartFrames==0 || cartFrames>=21 && (cartFrames-21)%12==0;
                                cartFrames++;
                            }
                            else if(game.CrashAge>1.1f && !game.Hidden && !game.Busy)
                            {
                                if(game.Player<OfficeEncounter.Sofas[0]-.04f)cmd.Move=1;
                                else cmd.Use=true;
                            }
                        }
                        if (label == "Attack") cmd.Move = 1;
                        if (label == "Printer" && !game.Departing)
                        {
                            if (!leave)
                            {
                                if (game.Player < OfficeEncounter.Station(1)-.06f) cmd.Move = 1;
                                else if (!game.Hidden && !game.Busy) cmd.Use = true;
                                else if (game.Hidden && game.Cooldown == 0 && !game.SafeToLeave) cmd.Call = true;
                                else if (game.Hidden && !game.Ringing && game.SafeToLeave) leave = cmd.Use = true;
                            }
                            else if(game.Panel==OfficeEncounter.View.Pad && game.Locked) AccessReview.Code(game,game.File.access);
                            else if (game.AtDoor) cmd.Use = true;
                            else { cmd.Move = 1; cmd.Run = game.Player > 2.2f; }
                        }
                        room.Advance(1f / 30, cmd);
                        yield return end;
                        int length = AudioRenderer.GetSampleCountForCaptureFrame() * 2;
                        using var data = new NativeArray<float>(length, Allocator.Temp);
                        if (length == 0 || !AudioRenderer.Render(data)) throw new InvalidOperationException("Empty capture");
                        float max = 0;
                        double sum = 0;
                        for (int j = 0; j < length; j++)
                        {
                            max = Mathf.Max(max, Mathf.Abs(data[j]));
                            sum += data[j] * data[j];
                            file.Write((short)(Mathf.Clamp(data[j], -1, 1) * 32767));
                        }
                        report.AppendLine(FormattableString.Invariant($"{label},{i},{game.Player:F2},{game.Walker:F2},{game.State},{ring.isPlaying},{max:F6},{Math.Sqrt(sum / length):F6}"));
                        count++;
                        if(lobby && max>=1)throw new InvalidOperationException("Clipped lobby mix at frame "+i);
                        if(lobby && game.CrashAge>=16)break;
                        if (label == "Ambience" && i == 119) break;
                        if (game.Departing) opened = true;
                        if (game.Outcome != OfficeEncounter.Result.Playing && ++ticks >= 60) break;
                    }
                    if(lobby && (!game.Hidden || !game.ClearDesk || game.Patrols.Length!=5))
                        throw new InvalidOperationException("Missing five-patrol pass");
                    if (label == "Printer" && !opened || label == "Attack" && game.Captor == null)
                        throw new InvalidOperationException("Incomplete cue sequence " + label);
                }
                int bytes = (int)file.BaseStream.Position;
                file.Seek(4, SeekOrigin.Begin);
                file.Write(bytes - 8);
                file.Seek(40, SeekOrigin.Begin);
                file.Write(bytes - 44);
                File.WriteAllText(path+".csv", report.ToString());
                Result = $"Audio complete. {count} frames at 30 Hz, {rate} Hz stereo.";
            }
            finally
            {
                if (started) AudioRenderer.Stop();
                Time.captureFramerate = original;
                Application.runInBackground = background;
                running = room.ManualAdvance = false;
                room.ReviewFrom(OfficeEncounter.Area.Engineering);
            }
        }
    }
}
