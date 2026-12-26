using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using Object=UnityEngine.Object;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    [InitializeOnLoad]
    public static class WorkdayReview
    {
        const string Jump="ClockOut.PreviewScene02";
        public static string Status {get;private set;}
        static bool running;
        static WorkdayReview()
        {
            EditorApplication.playModeStateChanged+=state=>
            {
                if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Jump,false))
                {
                    SessionState.EraseBool(Jump);
                    StartPreview();
                }
                if(state==PlayModeStateChange.EnteredEditMode)SessionState.EraseBool(Jump);
            };
        }
        const string Seek="ClockOut.AfterHours";
        [MenuItem("CLOCK OUT/Preview/03 - Passage of time")]
        public static void Passage()=>SeekTo(0);
        [MenuItem("CLOCK OUT/Preview/04 - Exhaustion")]
        public static void Sleep()=>SeekTo(22);
        [MenuItem("CLOCK OUT/Preview/05 - Alarm")]
        public static void Alarm()=>SeekTo(35);
        [MenuItem("CLOCK OUT/Preview/06 - Calls")]
        public static void Calls()=>SeekTo(43);
        [MenuItem("CLOCK OUT/Preview/07 - Outside")]
        public static void Outside()=>SeekTo(57);
        [MenuItem("CLOCK OUT/Preview/08 - Emergency")]
        public static void Alert()=>SeekTo(69);
        [MenuItem("CLOCK OUT/Preview/09 - Hide")]
        public static void Hide()=>SeekTo(83);
        [MenuItem("CLOCK OUT/Preview/10 - Handoff")]
        public static void Handoff()=>SeekTo(93);
        static void SeekTo(int seconds)
        {
            SessionState.SetInt(Seek,seconds);
            Preview();
        }

        [MenuItem("CLOCK OUT/Preview Scene 02 - The Overtime")]
        public static void Preview()
        {
            if (running || Time.captureFramerate!=0 || EditorApplication.isCompiling)return;
            if (!Object.FindFirstObjectByType<Overtime>())throw new InvalidOperationException("Open OvertimePrototype.");
            if (Application.isPlaying)StartPreview();
            else
            {
                SessionState.SetBool(Jump,true);
                EditorApplication.EnterPlaymode();
            }
        }
        static Overtime StartPreview()
        {
            var room=Object.FindFirstObjectByType<Overtime>();
            if(!room || room.ManualAdvance)throw new InvalidOperationException("Use an idle Overtime session.");
            room.BeginReview();
            int from=SessionState.GetInt(Seek,-1);
            SessionState.EraseInt(Seek);
            if(from<0)room.Menu.ReviewWorkday();
            else room.Menu.ReviewOutbreak(from);
            return room;
        }

        static void Check(bool ok,string message)
        {
            if(!ok)throw new InvalidOperationException(Status="FAILED. "+message);
        }

        [MenuItem("CLOCK OUT/Record Scene 02 touch review")]
        public static void Record()
        {
            if(running || !Application.isPlaying || Time.captureFramerate!=0)
                throw new InvalidOperationException("Enter a fresh Overtime Play session.");
            var room=Object.FindFirstObjectByType<Overtime>();
            room.StartCoroutine(Film(room));
        }

        static IEnumerator Film(Overtime room)
        {
            const int fps=24;
            var file="Builds/The-Overtime-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".mp4";
            Directory.CreateDirectory("Builds");
            Directory.CreateDirectory("Library/ArtReview");
            var old=ShiftProfile.Read();
            var wait=new WaitForEndOfFrame();
            bool bg=Application.runInBackground,record=false;
            var settings=InputSystem.settings;
            bool transient=!EditorUtility.IsPersistent(settings);
            var routing=settings.editorInputBehaviorInPlayMode;
            var focus=settings.backgroundBehavior;
            Touchscreen touch=null;
            int frames=0, down=0;
            float peak=0,meeting=0;
            var history=new HashSet<string>();
            var stills=new HashSet<string>();
            int id=0;
            Vector2 point=default;
            void Release()
            {
                InputSystem.QueueStateEvent(touch,new TouchState {touchId=id,position=point,phase=Phase.Ended});
                down=0;
            }
            void Press(string button,bool tap)
            {
                var rect=(RectTransform)GameObject.Find("The Promise/Morning HUD/Movement/"+button).transform;
                point=rect.TransformPoint(rect.rect.center);
                Check(Screen.safeArea.Contains(point),button+" outside safe area");
                InputSystem.QueueStateEvent(touch,new TouchState {touchId=++id,position=point,phase=Phase.Began});
                down=tap?1:2;
            }
            try
            {
                running=true;
                Status="Starting";
                Application.runInBackground=true;
                if(transient)
                {
                    settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                    settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                }
                touch=InputSystem.AddDevice<Touchscreen>("Morning review");
                Time.captureFramerate=fps;
                yield return wait;
                record=AudioSettings.speakerMode==AudioSpeakerMode.Stereo && AudioRenderer.Start();
                Check(record,"Stereo recording unavailable");
                StartPreview();
                var video=new VideoTrackAttributes{width=(uint)Screen.width,height=(uint)Screen.height,frameRate=new MediaRational(fps)};
                var audio=new AudioTrackAttributes{channelCount=2,sampleRate=new MediaRational(AudioSettings.outputSampleRate),language="und"};
                var menu=room.Menu;
                using(var encoder=new MediaEncoder(file,video,audio))
                {
                    while(frames<fps*185)
                    {
                        yield return wait;
                        if(!menu.Daytime)break;
                        string tag=menu.StoryShot;
                        float age=menu.DayAge;
                        if(frames%24==0)Status=$"{tag} {age:F2}, frame {frames}, Ayaan {menu.DayX:F2}";
                        Check(room.Game.Elapsed==0 && !GameObject.Find("Overtime HUD"),"Night started early");
                        Check(!menu.StoryPaused,"Unexpected pause on "+tag);
                        bool first=history.Add(tag);
                        if(first)
                        {
                            Check(room.PresentingThreat==(tag=="Calls" || tag=="Outside" || tag=="Broadcast" ||
                                tag=="Hide" || tag=="Chapter"),"Incorrect posture during "+tag);
                        }
                        if(tag=="Meeting")
                        {
                            if(first)meeting=Camera.main.transform.position.x;
                            Check(Mathf.Abs(Camera.main.transform.position.x-meeting)<.001f,"Camera moved at door");
                        }
                        bool route=tag=="Visit" || tag=="Return";
                        if(down==1 || down==2 && menu.CanInteract)Release();
                        else if(route && down==0 && age>.94f)
                        {
                            if(menu.CanInteract)Press("Interact",true);
                            else Press(tag=="Visit"?"Left":"Right",false);
                        }
                        var frame=ScreenCapture.CaptureScreenshotAsTexture();
                        try
                        {
                            Check(encoder.AddFrame(frame),"Video frame");
                            void Save(string name,float time)
                            {
                                if(age>=time && stills.Add(name))
                                    File.WriteAllBytes("Library/ArtReview/Day"+name+".png",frame.EncodeToPNG());
                            }
                            if(tag=="Rise"){Save("Seated",1.95f);Save("Stand",3.6f);}
                            if(tag=="Visit"){Save("Objective",.85f);Save("Walk",3.39f);if(menu.CanInteract)Save("Enter",0);}
                            if(tag=="Meeting"){Save("Knock",.78f);Save("Open",2.75f);Save("Later",5.4f);Save("Back",8.09f);Save("Complete",9.86f);}
                            if(tag=="Return"){Save("Return",.64f);if(menu.CanInteract)Save("Chair",0);}
                            if(tag=="Sit")Save("Sit",3.32f);
                            if(tag=="Passage"){Save("Ten",1.1f);Save("Afternoon",4.2f);Save("Gold",7.2f);Save("Departure",10.68f);Save("Evening",17.29f);Save("Night",20.4f);}
                            if(tag=="Exhaustion"){Save("Rub",24.91f);Save("Sleep",33.25f);}
                            if(tag=="Wake")Save("Alarm",37.41f);
                            if(tag=="Calls"){Save("Missed",44.4f);Save("First",46.62f);Save("Ear",48.53f);Save("Failed",50.04f);Save("Second",51.93f);Save("RetryFailed",56.24f);}
                            if(tag=="Outside"){Save("Terror",59.1f);Save("Noise",65.72f);Save("Entrance",68.21f);}
                            if(tag=="Broadcast")
                            {
                                Save("Alert",73.52f);
                                if(age>70 && age<70.1f)Check(GameObject.Find("Emergency alert"),"Broadcast missing");
                            }
                            if(tag=="Hide"){Save("Lower",88.47f);Save("Under",90.0f);}
                            if(tag=="Chapter")Save("Chapter",96.54f);
                            if(tag=="Update")
                            {
                                Save("Thread",12.4f);Save("Sent",17);Save("Frame",22.26f);Save("Office",29.63f);
                                if(age>17 && age<17.06f)
                                {
                                    var t=GameObject.Find("Overtime messages");
                                    Check(t,"Thread missing");
                                    Check(!GameObject.Find("Emergency alert"),"Premature emergency alert");
                                    foreach(var label in t.GetComponentsInChildren<Text>())
                                        Check(label.preferredWidth<=label.rectTransform.rect.width+2,"Message width "+label.text);
                                }
                            }
                        }
                        finally { Object.Destroy(frame); }
                        using var samples=new NativeArray<float>(AudioRenderer.GetSampleCountForCaptureFrame()*2,Allocator.Temp);
                        Check(AudioRenderer.Render(samples) && encoder.AddSamples(samples),"Audio frame");
                        for(int j=0;j<samples.Length;j++)peak=Mathf.Max(peak,Mathf.Abs(samples[j]));
                        frames++;
                    }
                }
                Check(history.Count==16 && stills.Count==39,"Coverage "+history.Count+" / "+stills.Count);
                Check(!room.Menu.Visible && room.Game.Engineering && room.Game.Bay==0 && GameObject.Find("Overtime HUD"),"Return to Software");
                Check(room.Game.Hidden && room.Game.AtDesk && room.Game.Captor==null,"Initial cover");
                yield return wait;
                var ending=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes("Library/ArtReview/DaySafe.png",ending.EncodeToPNG());
                Object.Destroy(ending);
                const string keys="Overtime HUD/Safe area/";
                Check(!GameObject.Find(keys+"CALL").activeInHierarchy && !GameObject.Find(keys+"INSPECT").activeInHierarchy,"Early controls");
                room.Game.Tick(0,0,false,false,true);
                Check(!room.Game.Ringing,"Premature call");
                for(int i=0;i<fps*11;i++)
                {
                    yield return wait;
                    Check(GameObject.Find(keys+"CALL").activeInHierarchy==room.Game.CanCall,"Call reveal");
                    if(i==fps*1 || i==fps*4 || i==fps*7 || i==fps*9)
                    {
                        var still=ScreenCapture.CaptureScreenshotAsTexture();
                        File.WriteAllBytes("Library/ArtReview/DayThought"+i/fps+".png",still.EncodeToPNG());
                        Object.Destroy(still);
                    }
                }
                var phoneButton=(RectTransform)GameObject.Find(keys+"CALL").transform;
                point=phoneButton.TransformPoint(phoneButton.rect.center);
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=++id,position=point,phase=Phase.Began});
                yield return wait;
                Release();
                yield return wait;
                Check(room.Game.Ringing && room.Game.Luring,"Call after realization");
                Check(room.Game.Hidden && room.Game.Captor==null && !room.Game.Chase,"Unwitnessed cover");
                for(int i=0;i<fps*9 && !room.Game.SafeToLeave;i++)yield return wait;
                var use=(RectTransform)GameObject.Find("Overtime HUD/Safe area/USE").transform;
                point=use.TransformPoint(use.rect.center);
                InputSystem.QueueStateEvent(touch,new TouchState{touchId=++id,position=point,phase=Phase.Began});
                yield return wait;
                Release();
                for(int i=0;i<18;i++)yield return wait;
                Check(room.Game.Cover==0 && room.Game.Captor==null,"Leave with real USE");
                Check(old.current==ShiftProfile.Read().current && old.furthest==ShiftProfile.Read().furthest,"Real save changed");
                Status=$"PASS. {frames} frames, {history.Count} stages, {stills.Count} stills, peak {peak:F3}, {file}";
            }
            finally
            {
                if(record)AudioRenderer.Stop();
                if(touch!=null)InputSystem.RemoveDevice(touch);
                if(transient && settings)
                {
                    settings.editorInputBehaviorInPlayMode=routing;
                    settings.backgroundBehavior=focus;
                }
                Time.captureFramerate=0;
                Application.runInBackground=bg;
                running=false;
                if(room)room.BeginReview();
            }
        }
    }
}
