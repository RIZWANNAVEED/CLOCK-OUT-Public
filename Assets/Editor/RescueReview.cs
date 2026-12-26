using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Beat=ClockOut.RescueRun.Beat;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class RescueReview
    {
        public static string Status;
        static void Check(bool ok,string note)
        {
            if(!ok)throw new Exception(Status="FAIL "+note);
        }
        [UnityEditor.MenuItem("CLOCK OUT/Check The Rescue")]
        public static void Run()
        {
            var r=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !r.ManualAdvance)r.StartCoroutine(Review(r));
        }
        static IEnumerator Shot(string shot)
        {
            Status=shot;
            Directory.CreateDirectory("Library/ArtReview");
            yield return new WaitForEndOfFrame();yield return new WaitForEndOfFrame();
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes("Library/ArtReview/Rescue"+shot+".png",frame.EncodeToPNG());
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
            var keyboard=InputSystem.AddDevice<Keyboard>("Rescue keys");
            var wait=new WaitForEndOfFrame();
            void Touch(int key,Phase phase)=>InputSystem.QueueStateEvent(screen,
                new TouchState{touchId=1,position=host.RescuePoint(key),phase=phase});
            void Wait(int n){for(int i=0;i<n;i++)host.RescueStep(.1f,default);}
            try
            {
                Application.runInBackground=true;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                AudioListener.volume=0;host.ManualAdvance=true;host.ReviewRescue();
                Status="Input";yield return wait;
                Touch(1,Phase.Began);yield return wait;
                Check(!host.ReadRescue().right,"dialogue walk blocked");Touch(1,Phase.Ended);yield return wait;
                host.RescueStep(.1f,new RescueInput{pause=true});Wait(8);
                Check(host.Menu.Visible && host.Rescue.Clock==0,"pause");host.Menu.ReviewResumeForAccess();
                for(int id=20;id<=22;id++)
                {
                    host.ReviewRescue(id);
                    var p=host.Rescue;
                    Check(p.Save==id && p.Case==RescueRun.Vent && p.Open==(id==22),"restore "+id);
                    if(id==22)continue;
                if(id==21){Wait(55);Check(p.BothLow && p.Crouched && p.State==Beat.Controls,"loaded cover");}
                    Touch(2,Phase.Began);yield return wait;Check(host.ReadRescue().duck,"touch crouch");
                if(id==21)host.RescueStep(.1f,host.ReadRescue());
                    Touch(2,Phase.Ended);yield return wait;
                if(id==21)
                {
                    Wait(4);Check(!p.Crouched && p.Low==0,"intentional stand");
                    for(int j=0;j<3 && p.State==Beat.Controls;j++)host.RescueStep(.1f,new RescueInput{right=true});
                    Check(!RescueRun.Covered(p.X),"standing in gap");
                    Wait(100);Check(p.State==Beat.Retry && p.Attacker==2,"exposure "+p.State+" "+p.X);
                    host.RescueStep(.1f,new RescueInput{action=true});Wait(55);
                    Check(host.Rescue.BothLow && host.Rescue.State==Beat.Controls,"retry cover");
                }
                    Touch(6,Phase.Began);yield return wait;Check(host.ReadRescue().wait,"touch wait");Touch(6,Phase.Ended);yield return wait;
                    Touch(7,Phase.Began);yield return wait;Check(host.ReadRescue().hide,"touch hide");Touch(7,Phase.Ended);yield return wait;
                    Touch(1,Phase.Began);yield return wait;Check(host.ReadRescue().right,"touch right");
                    Touch(1,Phase.Ended);yield return wait;
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.F,Key.E,Key.UpArrow,Key.Space));yield return wait;
                    var cmd=host.ReadRescue();Check(cmd.follow && cmd.activate && cmd.climb && cmd.action,"key mapping");
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return wait;
                }
                host.ReviewRescue(22);Wait(122);
                Check(host.Rescue.State==Beat.Retry,"stationary capture "+host.Rescue.State);
                host.RescueStep(.1f,new RescueInput{action=true});Check(host.Rescue.State==Beat.Crash,"retry at chase");

                var test=new ShiftProfile();test.Reach(4);test.Reach(19);test.Reach(22);
                Check(test.Available(22) && !test.Available(5) && test.furthest==4,"no chapter skip");
                test.Reach(5);Check(test.Available(5) && !test.Available(6),"lobby");
                host.ReviewRescue();yield return Play(host,true,screen);
                Status="PASS muted 04, input, commands, missed sync, capture, retries, shutter, farewell and lobby";
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);InputSystem.RemoveDevice(screen);
                settings.backgroundBehavior=focus;settings.editorInputBehaviorInPlayMode=mode;
                Application.runInBackground=bg;AudioListener.volume=old;
                host.ManualAdvance=false;
            }
        }
        public static void Traverse(Overtime host)
        {
            Check(!GameObject.Find("Overtime HUD"),"outgoing chapter curtain still active");
            CheckChaseTiming();
            var e=Play(host,false);while(e.MoveNext()){}
        }
        public static void CheckChaseTiming()
        {
            foreach(int fps in new[]{24,30,45,60,72,90,120,144})
            {
                var run=new RescueRun(22);
                float dt=1f/fps;
                for(int i=0;i<fps*30 && run.State==Beat.Crash;i++)run.Tick(dt,default);
                for(int i=0;i<fps*4 && run.State==Beat.Chase;i++)
                    run.Tick(dt,new RescueInput{right=true});
                Check(run.State==Beat.Grab,"held right at "+fps+" fps, "+run.State+" x="+run.X+" sana="+run.Sana.X);
            }
        }
        static IEnumerator Play(Overtime host,bool record,Touchscreen panel=null)
        {
            var r=host.Rescue;
            IEnumerator Edge(int index)
            {
                void Queue(Phase phase)=>InputSystem.QueueStateEvent(panel,new TouchState{touchId=3,position=host.RescuePoint(index),phase=phase});
                Queue(Phase.Began);yield return new WaitForEndOfFrame();Step(host.ReadRescue());
                yield return new WaitForEndOfFrame();Step(host.ReadRescue());
                Queue(Phase.Ended);yield return new WaitForEndOfFrame();
            }
            void Step(RescueInput cmd=default)
            {
                var b=r.State;float x=r.X,s=r.Sana.X;
                host.RescueStep(.1f,cmd);
                if(b==Beat.Rejoin)Check(Mathf.Abs(r.X-x)<.32f && Mathf.Abs(r.Sana.X-s)<.32f,"door continuity");
                if(r.State==Beat.Briefing)Check(r.BothLow && r.Crouched,"briefing cover");
            }
            void Wait(int count){for(int i=0;i<count;i++)Step();}
            void Reach(Beat target,RescueInput cmd=default,int limit=480)
            {
                for(int i=0;i<limit && r.State!=target;i++)Step(cmd);
                Check(r.State==target,"expected "+target+" at "+r.State+" x "+r.X+" Sana "+r.Sana.X);
            }
            void Walk(float x)
            {
                for(int i=0;i<168 && r.X<x;i++)Step(new RescueInput{right=true});
                Check(r.X>=x,"blocked "+x+" at "+r.State+" / "+r.X+" / "+r.Sana.X);
            }
            var run=new RescueInput{right=true};
            var duck=new RescueInput{duck=true};
            var key=new RescueInput{action=true};
            var signal=new RescueInput{activate=true};
            Check(r!=null && r.Save==19,"power failure handoff");
            Wait(35);if(record)yield return Shot("Sana");
            Reach(Beat.Cabinet);Walk(1.32f);Wait(4);
            for(int i=0;i<(Difficulty.Minimal?12:9) && !r.AtVent;i++)
            {
                if(record && i==0)yield return Edge(4);else {Step(key);Wait(1);}if(i==3 && record)yield return Shot("Cabinet");
                Wait(Difficulty.Minimal?13:5);
            }
            Check(r.AtVent && r.State==Beat.Cabinet,"pushing "+r.State+" "+r.Case);
            if(record)yield return Edge(4);else Step(new RescueInput{climb=true});Wait(12);if(record)yield return Shot("Climb");
            Reach(Beat.Crawl);Walk(10.31f);if(record){for(int i=0;i<12;i++)Step(run);Check(r.Brace,"unsafe crossing");}Wait(6);Walk(11.05f);if(record)yield return Shot("Duct");
            Wait(6);Reach(Beat.Drop,run);Wait(14);if(record)yield return Shot("Drop");
            Reach(Beat.Rescue);Wait(7);if(record)yield return Shot("Conference");
            Reach(Beat.Rejoin);Wait(10);Check(r.DoorSlide==1 && r.SanaDepth==1,"door open");
            if(record)yield return Shot("Doorway");
            Wait(15);if(record)yield return Shot("Following");
            Reach(Beat.Escort);Check(r.Save==20,"checkpoint 2");
            Step(new RescueInput{hide=true});Wait(6);
            Check(r.Sana.Mode==RescueCompanion.Order.Hide && r.Sana.Low>.5f,"hide");
            Step(new RescueInput{follow=true,duck=true});
            Walk(19.4f);if(record)yield return Shot("Cover");
            Reach(Beat.Briefing,run);Wait(30);if(record)yield return Shot("Briefing");
            Reach(Beat.Controls);Wait(55);Check(r.BothLow && r.Crouched,"resumed cover");
            if(record)yield return Shot("Hidden");
            Check(r.Save==21 && !r.Open,"checkpoint 3");
            Step(signal);Check(r.State==Beat.Controls,"remote activation denied");
            // Wait under the backrest until the walker clears the crossing.
            for(int j=0;j<180 && r.Infected[2].X>22.5f;j++)Step();
            Walk(26.94f);Wait(3);Check(r.Crouched,"crouch walk");
            Check(r.CanWait,"wait position "+r.X+" / "+r.Sana.X);
            Step(new RescueInput{wait=true});Wait(5);
            Check(r.Sana.Ready,"held switch");
            if(record)yield return Shot("Station");
            Walk(31.08f);Wait(3);Check(r.Pair,"second position");
            Step(signal);Reach(Beat.Sync);
            Step(key);Wait(Difficulty.Guided?46:33);
            Check(!r.RightOn && !r.Open && r.Pair,"timeout rearmed");
            if(record)yield return Edge(6);else Step(signal);
            Reach(Beat.Sync);
            if(record)yield return Edge(8);else Step(signal);
            Wait(5);
            Check(r.LeftOn && !r.RightOn,"independent");
            if(record)yield return Shot("Switches");
            if(record)yield return Edge(3);else Step(key);Wait(11);if(record)yield return Shot("Shutter");
            Reach(Beat.Passage);
            Check(r.Open,"gate");
            // Let Sana cross from her lever to the sofa before leaving the cabinet.
            for(int j=0;j<180 && (r.Sana.X<29.6f || r.Infected[3].X>29.15f);j++)Step();
            Reach(Beat.Crash,run);Wait(5);Check(r.Save==22,"checkpoint 4");
            if(record)yield return Shot("Chair");
            Reach(Beat.Chase);Walk(41.8f);if(record)yield return Shot("Chase");
            Reach(Beat.Grab,run);Wait(6);
            Step(key);Check(r.Hits==0,"out of reach");
            for(int i=0;i<10 && !r.Close;i++)Step(new RescueInput{left=true});
            if(record)yield return Edge(4);else Step(key);Wait(3);
            Check(r.Hits==1,"one edge "+r.Hits);
            if(record)
            {
                yield return Shot("Grab");Wait(98);
                Check(r.State==Beat.Retry && r.SanaCaught,"grab timeout");
                Step(key);r=host.Rescue;Check(r.State==Beat.Crash && r.Hits==0,"restore encounter");
                Reach(Beat.Chase);Reach(Beat.Grab,run);Wait(6);
                for(int i=0;i<10 && !r.Close;i++)Step(new RescueInput{left=true});
                Step(key);Wait(3);
            }
            for(int i=0;i<RescueRun.Pushes-1;i++){Step(key);Wait(3);}
            Check(r.Infected[5].X<RescueRun.Snare-1.4f,"knockback");
            if(record)
            {
                yield return Shot("Released");
                Reach(Beat.FinalRun);Walk(55);Reach(Beat.Capture);
                Check(Mathf.Abs(r.Infected[r.Attacker].X-r.Sana.X)<.53f,"physical contact");
                yield return Shot("Contact");Wait(35);
                Check(r.State==Beat.Retry && r.Attacker==5 && r.SanaCaught,"pursuer contact "+r.State);
                Step(key);r=host.Rescue;
                Reach(Beat.Chase);Reach(Beat.Grab,run);Wait(6);
                for(int i=0;i<10 && !r.Close;i++)Step(new RescueInput{left=true});
                for(int i=0;i<RescueRun.Pushes;i++){Step(key);Wait(3);}
            }
            Reach(Beat.FinalRun);Wait(9);
            var camera=GameObject.Find("Rescue camera").GetComponent<Camera>();
            int samples=0,visible=0;
            void Sprint(float end)
            {
                for(int j=0;j<120 && r.X<end;j++)
                {
                    Step(run);
                    float u=camera.WorldToViewportPoint(new Vector3(r.Infected[5].X,1,0)).x;
                    if(u>.01f && u<.65f)visible++;
                    samples++;
                }
                Check(r.X>=end,"stair sprint "+r.State);
            }
            Sprint(64);
            Check(r.PackNear && r.Infected[5].X>57,"visible pursuit "+r.Infected[5].X);
            if(record)yield return Shot("Lead");
            Sprint(76.2f);Check(visible>.8f*samples,"chaser framing "+visible+"/"+samples);
            if(record)yield return Shot("Approach");
            Reach(Beat.Goodbye,run);Wait(11);if(record)yield return Shot("Secured");Wait(119);
            Check(r.Seal==1 && r.Infected[5].X<RescueRun.FireDoor && r.State==Beat.Goodbye,"safe farewell");
            if(record)yield return Shot("Farewell");
            Reach(Beat.Stairs);Wait(23);if(record)yield return Shot("Stairs");
            Reach(Beat.Exit);Wait(14);Check(host.Rescue!=null,"manual exit");Walk(58.5f+RescueRun.Extension);
            if(record)yield return Shot("Reception");
            Reach(Beat.Complete,run);
            for(int i=0;i<20 && host.Rescue!=null;i++)Step();
            Check(host.Game.Lobby && host.Rescue==null,"lobby");
            if(record){for(int i=0;i<50;i++)host.Advance(1f/60,default);yield return Shot("Lobby");}
        }
    }
}
