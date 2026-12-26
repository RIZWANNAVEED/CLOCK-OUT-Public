using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.UI;
using Object=UnityEngine.Object;

namespace ClockOut.Editor
{
    // Exercise the real presentation and clock. BeginReview leaves the normal player save alone.
    public static class PromiseReview
    {
        public static string Status { get; private set; }
        static bool running;

        [MenuItem("CLOCK OUT/Record The Promise")]
        public static void Record()
        {
            var room=Object.FindFirstObjectByType<Overtime>();
            if (!Application.isPlaying || !room || running || room.ManualAdvance || Time.captureFramerate!=0)
                throw new InvalidOperationException("Use an idle Overtime Play session.");
            room.StartCoroutine(Film(room));
        }

        static void Require(bool condition,string failure)
        {
            if(condition) return;
            Status="FAIL. "+failure;
            throw new InvalidOperationException(failure);
        }

        static IEnumerator Film(Overtime room)
        {
            const int fps=24;
            bool previous=Application.runInBackground, recording=false;
            var wait=new WaitForEndOfFrame();
            var path="Builds/The-Promise-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mp4";
            var frames=new Dictionary<int,string>
            {
                {48,"Office"},{138,"Keyboard"},{178,"Monitor"},{253,"Family"},{310,"Notification"},
                {336,"Pocket"},{379,"Alert"},{395,"Tap"},{658,"Conversation"},{739,"Smile"},
                {822,"Typing"},{881,"Sent"},{950,"Promise"}
            };
            var counts=new HashSet<string>();
            float peak=0, early=0, ping=0, late=0;
            Directory.CreateDirectory("Builds");
            Directory.CreateDirectory("Library/ArtReview");
            Status="Starting";
            running=true;
            try
            {
                Application.runInBackground=true;
                Time.captureFramerate=fps;
                yield return wait;
                var video=new VideoTrackAttributes {width=(uint)Screen.width,height=(uint)Screen.height,
                    frameRate=new MediaRational(fps), includeAlpha=false};
                var stereo=new AudioTrackAttributes {sampleRate=new MediaRational(AudioSettings.outputSampleRate),
                    channelCount=2,language="und"};
                recording=AudioSettings.speakerMode==AudioSpeakerMode.Stereo && AudioRenderer.Start();
                Require(recording,"Stereo output is required for the story recording");
                // Reset after the warm-up frame so no gameplay update can slip in before the story.
                room.BeginReview();
                room.Menu.ReviewPromise();
                var root=GameObject.Find("The Promise");
                var audio=root.GetComponent<AudioSource>();
                Require(audio.clip!=null && Mathf.Abs(audio.clip.length-42)<.01f,"Office sound duration");
                // Preserve the Editor's mute setting. When muted, mux the exact 48 kHz source into
                // the screening copy and check the live Unity source clock separately.
                byte[] pcm=null;
                if (EditorUtility.audioMasterMute)
                {
                    pcm=File.ReadAllBytes(AssetDatabase.GetAssetPath(audio.clip));
                    Require(AudioSettings.outputSampleRate==48000 && pcm.Length==44+42*48000*4 &&
                        BitConverter.ToInt16(pcm,20)==1 && BitConverter.ToInt16(pcm,22)==2 &&
                        BitConverter.ToInt32(pcm,24)==48000 && BitConverter.ToInt16(pcm,34)==16 &&
                        System.Text.Encoding.ASCII.GetString(pcm,36,4)=="data","Expected the Daybreak stereo WAV");
                }
                float lastSourceTime=0;
                int sample=44;
                var rain=Array.Find(room.GetComponentsInChildren<AudioSource>(),s=>s.clip && s.clip.name=="Window rain");
                Require(rain && rain.mute,"Rain during the workday");
                var conversation=root.transform.Find("Camera gate/Phone glass/Conversation");
                Require(conversation,"Phone layout missing");
                using(var encoder=new MediaEncoder(path,video,stereo))
                {
                    for (int i=0;i<fps*42;i++)
                    {
                        yield return wait;
                        Require(room.Menu.ScreenPage==ShiftMenu.Page.Story && room.Game.Elapsed==0,
                            $"Clock at frame {i} on {room.Menu.ScreenPage}, game {room.Game.Elapsed}");
                        Require(Mathf.Abs(room.Menu.StoryTime-i/(float)fps)<.05f,"Timeline drift at "+i);
                        counts.Add(room.Menu.StoryShot);
                        if(i==881)
                        {
                            foreach(var text in conversation.GetComponentsInChildren<Text>())
                            {
                                if(text.text=="Sent" || text.text.Length>12)
                                {
                                    var corners=new Vector3[4];
                                    text.rectTransform.GetWorldCorners(corners);
                                    Require(corners[0].y>0 && corners[2].y<Screen.height,"Clipped message "+text.text);
                                    Require(text.preferredWidth<=text.rectTransform.rect.width+2,"Message too wide "+text.text);
                                }
                            }
                        }
                        var frame=ScreenCapture.CaptureScreenshotAsTexture();
                        try
                        {
                            Require(encoder.AddFrame(frame),"Video frame "+i);
                            if(frames.TryGetValue(i,out var name))
                                File.WriteAllBytes("Library/ArtReview/Promise"+name+".png",frame.EncodeToPNG());
                        }
                        finally { Object.Destroy(frame); }
                        int n=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                        using var buffer=new NativeArray<float>(n,Allocator.Temp);
                        Require(AudioRenderer.Render(buffer),"Sound frame "+i);
                        if(audio.isPlaying)lastSourceTime=Mathf.Max(lastSourceTime,audio.time);
                        // The renderer consumes whole DSP blocks. The WAV has exactly 2000 stereo
                        // samples per frame, including any tail beyond the final rendered block.
                        using var source=new NativeArray<float>(pcm==null?0:48000*2/fps,Allocator.Temp);
                        var data=pcm==null?buffer:source;
                        if(pcm!=null)
                            for(int j=0;j<data.Length;j++,sample+=2)
                                data[j]=BitConverter.ToInt16(pcm,sample)/32768f;
                        Require(encoder.AddSamples(data),"Encode sound at "+i);
                        float max=0;
                        for(int j=0;j<data.Length;j++) max=Mathf.Max(max,Mathf.Abs(data[j]));
                        peak=Mathf.Max(peak,max);
                        if(i<fps*11)early=Mathf.Max(early,max);
                        if(i>=fps*12 && i<fps*13)ping=Mathf.Max(ping,max);
                        if(i>=fps*32)late=Mathf.Max(late,max);
                        if(i%fps==0) Status=room.Menu.StoryShot+" "+i+" frames, peak "+peak;
                    }
                }
                for (int i=0;i<4 && !room.Menu.Daytime;i++)yield return wait;
                Require(room.Menu.Daytime && room.Menu.StoryShot=="Rise" && room.Game.Elapsed==0 &&
                    rain.mute && GameObject.Find("Morning HUD"),"Handoff to Scene 02");
                Require(counts.Count==15,"Shot coverage "+string.Join(", ",counts));
                Require(early>0 && ping>0 && late>0 && peak<1,"Missing or clipped sound");
                Require(pcm==null || sample==pcm.Length,"Source length");
                Status=$"PASS. 1008 frames, 42 s, {counts.Count} beats. Peak {peak:F3}, early {early:F3}, ping {ping:F3}, late {late:F3}. " +
                    $"Audio from {(pcm==null?"mix":"source WAV")}, Unity playhead {lastSourceTime:F2}. {path}";
            }
            finally
            {
                if(recording)AudioRenderer.Stop();
                Time.captureFramerate=0;
                Application.runInBackground=previous;
                running=false;
                if(room)room.BeginReview();
            }
        }
    }
}
