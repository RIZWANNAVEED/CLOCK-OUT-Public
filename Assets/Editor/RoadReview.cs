using System;
using System.Collections;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static UnityEngine.Mathf;
using Beat=ClockOut.RoadRun.Beat;
using Kind=ClockOut.RoadRun.Kind;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class RoadReview
    {
        public static string Status;
        static void Check(bool ok,string why)
        {
            if(!ok)throw new Exception(Status="FAIL "+why);
        }

        // Editor driver receives only the same steering, gas and brake commands as a player.
        static DriveInput Navigate(RoadRun r,float speed)
        {
            float nearest=999;
            foreach(var h in r.Items)
            {
                if(h.z-r.Z<-.35f || h.z-r.Z>=nearest)continue;
                nearest=h.z-r.Z;
            }
            // Read the free lane from the visible hazard group, including the moving actor's span.
            int occupied=0;
            foreach(var h in r.Items)
                if(Abs(h.z-r.Z-nearest)<3)occupied|=1<<(RoundToInt(h.x/RoadRun.Lane)+1);
            int aim=0;
            if((occupied&2)!=0)aim=(occupied&1)==0?-1:1;
            if((occupied&2)==0 && (occupied&(1<<(RoundToInt(r.X/RoadRun.Lane)+1)))==0)
                aim=Clamp(RoundToInt(r.X/RoadRun.Lane),-1,1);
            float dx=aim*RoadRun.Lane-r.X-r.Lateral*.19f-r.Wheel*.27f;
            return new DriveInput{steer=Abs(dx)<.24f?0:dx>0?1:-1,gas=r.Speed<speed,brake=r.Speed>speed+3};
        }

        static RoadRun Impact(Kind k,float speed)
        {
            var r=new RoadRun{Speed=speed};
            r.Items[0]=new RoadRun.Hazard{kind=k,z=2.88f};
            for(int i=0;i<3;i++)r.Advance(0,false,false);
            return r;
        }
        public static string Rules()
        {
            var empty=new RoadRun();
            for(int i=0;i<empty.Mob.Length;i++)empty.Mob[i].active=false;
            for(int i=0;i<840;i++)empty.Advance(0,false,true);
            Check(empty.Stage==0 && empty.Driving && empty.Speed==0,"slow without infected");
            var pavement=new RoadRun{Speed=53};
            var person=pavement.Mob[4];
            Check(person.x>6 && person.z>30,"pavement start");
            for(int i=0;i<91;i++)
            {
                var previous=pavement.Mob[4];
                pavement.Advance(0,false,false);
                var next=pavement.Mob[4];
                Check(next.x<=previous.x && next.z<previous.z && next.headingLeft,"approach car without reversing");
            }
            person=pavement.Mob[4];
            Check(person.x<3 && person.z>0 && person.sprinting && !pavement.Near,"runner enters road at speed");
            var r=new RoadRun{Speed=40.3f};
            r.Advance(0,false,false);Check(!r.Near,"above 40");
            r.Speed=40;r.Advance(0,false,false);Check(r.Near && r.Riders==0,"40 threshold");
            for(int i=0;i<192;i++)r.Advance(0,false,false);
            Check(r.Grip>0 && r.Riders==1 && r.Speed<36,"contact");
            for(int i=0;i<100 && r.Near;i++)r.Advance(0,true,false);
            Check(r.FallingAway && r.Speed>40 && r.Riders==0,"release");
            for(int i=0;i<49;i++)r.Advance(0,true,false);
            Check(r.Grip==0 && r.Stage==0 && r.Driving,"escape");
            var unsafeSave=new RoadRun{Ticks=1799,Speed=0};
            unsafeSave.Advance(0,false,true);
            Check(unsafeSave.Checkpoint==14,"do not save an attack");
            bool sawRelease=false;
            for(int i=0;i<270 && unsafeSave.Checkpoint==14;i++)
            {
                unsafeSave.Advance(0,true,false);
                if(!unsafeSave.FallingAway)continue;
                Check(unsafeSave.Checkpoint==14,"no save during release");
                sawRelease=true;
            }
            Check(sawRelease && unsafeSave.Checkpoint==15 && unsafeSave.Speed>40 &&
                !unsafeSave.Near && !unsafeSave.FallingAway,"save on recovery");
            // Contact offset and actor choice must survive the road-to-glass cut.
            // A pre-batch save has only Glass and no per-impact coordinates.
            var legacy=JsonUtility.FromJson<RoadRun>("{\"Glass\":4}");
            for(int i=0;i<3;i++)Check(legacy.Fracture(i).x>0 && legacy.Fracture(i).x<1,"legacy glass");
            for(int look=0;look<4;look++)
            {
                float lateral=look%2==0?-.56f:.61f;
                var h=new RoadRun.Hazard{kind=Kind.Crossing,z=2.8f,x=lateral,look=look};
                var trial=new RoadRun{Speed=81,Ticks=RoadRun.Half-1};
                trial.Items[0]=h;
                trial.Advance(0,false,false);
                var origin=trial.Fracture(0);
                Check(trial.FrontLook==look && trial.FrontHit>0 && trial.Impacts==1 &&
                    trial.Glass==2 && trial.FrontX==origin.x && (origin.x-.5f)*lateral>0,"matching contact "+look);
                while(trial.FrontHit>0)
                {
                    Check(trial.Checkpoint==14,"no save inside a windshield hit");
                    trial.Advance(0,false,false);
                }
                var resumed=JsonUtility.FromJson<RoadRun>(JsonUtility.ToJson(trial));
                Check(resumed.Midtown && resumed.Fracture(0)==origin && resumed.Glass==2,"saved crack "+look);
            }
            var runner=Impact(Kind.Crossing,82);
            Check(runner.Body>0 && runner.Body<100 && runner.Impacts==1 && runner.Glass==2 && runner.Speed<82,"crossing");
            var stop=Impact(Kind.Car,54);
            Check(stop.Z<1 && stop.Speed==0 && stop.Body>0 && stop.Body<100,"solid stop");
            for(int i=0;i<165;i++)stop.Advance(1,true,false);
            Check(stop.X>2 && stop.Z>2.88f && stop.Driving,"recovery");
            Check(Impact(Kind.Lorry,110).State==Beat.Wrecked,"fatal truck");
            foreach(int pace in new[]{42,65,84,110})
            {
                r=new RoadRun();
                for(int i=0;i<3600;i++)
                {
                    var input=Navigate(r,pace);
                    r.Advance(input.steer,input.gas,input.brake);
                    Check(r.Ticks==i+1 && (i==3599 || r.Driving),"clock at "+i);
                    Check(r.Impacts==0,"route "+pace+" km/h, step "+i+" x "+r.X+" z "+r.Z);
                }
                Check(r.State==Beat.Blockade && !r.FrontStrike,"story handover");
                float start=r.CrossingX;
                for(int i=0;i<72;i++)r.Advance(0,false,false);
                Check(r.CrossingX<start && r.CrossingX>0 && !r.FrontStrike && r.Speed<76,"brake on sight");
                float brakeSpeed=r.Speed;
                for(int i=72;i<90;i++)r.Advance(0,false,false);
                Check(r.Wheel<0 && r.X<0 && r.Speed<brakeSpeed && !r.FrontStrike,"avoid before contact");
                for(int i=90;i<130;i++)r.Advance(0,false,false);
                Check(r.FrontLook==RoadRun.StoryLook && r.FrontX>.5f,"same runner glances right glass");
                Check(r.Glass==5 && r.FrontStrike && r.FrontHit>0,"front strike");
                float previousZ=r.Z;
                for(int i=0;i<182;i++)
                {
                    r.Advance(0,false,false);
                    Check(r.Z>=previousZ && r.Z-previousZ<.32f,"continuous braking distance");
                    previousZ=r.Z;
                }
                Check(r.State==Beat.Crash && r.Ticks==3600 && !r.Failed && r.X<-7 &&
                    r.Z<r.CrashZ && r.CrashZ-r.Z<2.5f && r.BlockZ>r.CrashZ+6,"tree before truck");
            }
            return "PASS threshold, grips, release, stall, impacts, two retries, four routes, four identities, persistent glass, braking, forced runner and tree";
        }

        [MenuItem("CLOCK OUT/Check The Road Home")]
        public static void Run()
        {
            var r=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !r.ManualAdvance)r.StartCoroutine(Review(r));
        }
        static IEnumerator Review(Overtime host)
        {
            bool bg=Application.runInBackground;
            var settings=InputSystem.settings;
            var mode=settings.editorInputBehaviorInPlayMode;
            var focus=settings.backgroundBehavior;
            float old=AudioListener.volume;
            var screen=InputSystem.AddDevice<Touchscreen>("Driving");
            var keys=InputSystem.AddDevice<Keyboard>("Road keys");
            var wait=new WaitForEndOfFrame();
            void Touch(int id,Vector2 point,Phase phase)=>InputSystem.QueueStateEvent(screen,
                new TouchState{touchId=id,position=point,phase=phase});
            void Step(bool gas=false,bool brake=false)=>host.RoadStep(1f/60,new DriveInput{gas=gas,brake=brake});
            void Retry()
            {
                for(int i=0;i<210;i++)host.Advance(1f/60,default);
                host.Advance(1f/60,new OfficeHud.Commands{Retry=true});
            }
            try
            {
                Application.runInBackground=true;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                AudioListener.volume=0;host.ManualAdvance=true;host.ReviewRoad();
                Status="Controls";yield return wait;
                var left=host.DrivePoint(0);
                var gas=host.DrivePoint(3);
                Touch(1,left,Phase.Began);Touch(2,gas,Phase.Began);yield return wait;
                var cmd=host.ReadDriver();
                Check(cmd.gas && cmd.steer==-1 && !cmd.brake,"simultaneous gas and steering");
                yield return wait;
                cmd=host.ReadDriver();Check(cmd.gas && cmd.steer==-1,"held fingers");
                Touch(1,left,Phase.Ended);Touch(2,gas,Phase.Ended);yield return wait;
                foreach(var key in new[]{Key.LeftArrow,Key.RightArrow,Key.UpArrow,Key.DownArrow})
                {
                    InputSystem.QueueStateEvent(keys,new KeyboardState(key));yield return wait;
                    cmd=host.ReadDriver();
                    Check(key==Key.LeftArrow?cmd.steer==-1:key==Key.RightArrow?cmd.steer==1:key==Key.UpArrow?cmd.gas:cmd.brake,"key "+key);
                }
                InputSystem.QueueStateEvent(keys,new KeyboardState());yield return wait;
                host.RoadStep(.1f,new DriveInput{pause=true});
                for(int i=0;i<160;i++)Step(true);
                Check(host.Menu.Visible && host.Game.Road.Ticks==0,"pause");
                host.Menu.ReviewResumeForAccess();
                var impact=host.Game.Road;
                impact.Speed=82;
                impact.Items[0]=new RoadRun.Hazard{kind=Kind.Crossing,z=27f};
                for(int i=0;i<69;i++)Step();
                Check(impact.Impacts==1 && impact.Glass==2 && impact.Driving,"windshield hit");
                yield return Shot(host,"Hit");
                for(int look=0;look<4;look++)
                {
                    host.ReviewRoad();
                    var trial=host.Game.Road;
                    trial.Speed=82;
                    float at=look%2==0?-.57f:.58f;
                    trial.Items[0]=new RoadRun.Hazard{kind=Kind.Crossing,z=27,x=at,look=look};
                    for(int i=0;i<51;i++)Step();
                    Check(!trial.Items[0].struck && trial.Impacts==0,"visible approach");
                    yield return Shot(host,"Before"+look);
                    for(int i=0;i<24;i++)Step();
                    Check(trial.FrontLook==look && trial.Impacts==1 && trial.FrontHit>0,"contact "+look);
                    yield return Shot(host,"Contact"+look);
                    for(int i=0;i<42;i++)Step();
                    Check(trial.Glass==2 && trial.FrontHit==0 && trial.Fracture(0).x==trial.FrontX,"fallen "+look);
                    yield return Shot(host,"Chip"+look);
                }
                host.ReviewRoad();
                var release=host.Game.Road;
                release.Speed=40;
                for(int i=0;i<195;i++)Step();
                Check(release.Riders==1,"single rider");
                for(int i=0;i<80 && release.Near;i++)Step(true);
                for(int i=0;i<15;i++)Step(true);
                Check(release.FallingAway && release.Riders==0 && release.Speed>40,"shed first attacker");
                yield return Shot(host,"Shed");
                host.ReviewRoad();
                var testRoad=host.Game.Road;
                testRoad.Speed=40;
                float drag=0;
                for(int n=1;n<=4;n++)
                {
                    for(int tick=0;tick<520 && testRoad.Riders<n;tick++)Step();
                    Check(testRoad.Riders==n && testRoad.Drag>drag,"consecutive contacts "+n);
                    int attached=0;
                    foreach(var person in testRoad.Mob)
                        if(person.slot>0 && person.active && Abs(person.z-testRoad.Z)<2.5f)attached++;
                    Check(attached==n,"physical contacts "+n);
                    drag=testRoad.Drag;
                    for(int i=0;i<26;i++)Step();
                    yield return Shot(host,"Hood"+n);
                }
                Check(testRoad.Speed==0 && testRoad.Glass==5,"stall and front cracks");
                for(int i=0;i<310;i++)Step(brake:true);
                Check(host.Game.Road.State==Beat.Overrun && testRoad.Stalled && host.Game.Outcome==OfficeEncounter.Result.Caught,"game over");
                for(int i=0;i<179;i++)host.Advance(1f/60,default);
                yield return Shot(host,"Overrun");
                Retry();Check(host.Game.Road.Ticks==0 && host.Game.Road.Speed==45,"restart");
                var test=Play(host,true);
                while(test.MoveNext())yield return test.Current;
                var snapshot=host.ReviewHalf;
                host.ReviewRoad(15);
                Check(host.Game.Road.Ticks==1800 && JsonUtility.ToJson(host.Game.Road)==snapshot,"exact saved state");
                for(int i=0;i<930;i++)Step(brake:true);
                Check(host.Game.Road.State==Beat.Overrun,"second capture");
                Retry();
                Check(JsonUtility.ToJson(host.Game.Road)==snapshot,"midpoint retry");
                Status=Rules();
            }
            finally
            {
                InputSystem.RemoveDevice(keys);InputSystem.RemoveDevice(screen);
                settings.backgroundBehavior=focus;settings.editorInputBehaviorInPlayMode=mode;
                Application.runInBackground=bg;AudioListener.volume=old;
                host.ManualAdvance=false;
            }
        }

        static IEnumerator Shot(Overtime host,string name)
        {
            Status=name;
            Directory.CreateDirectory("Library/ArtReview");
            host.RenderRoad();
            yield return new WaitForEndOfFrame();yield return new WaitForEndOfFrame();
            var frame=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes("Library/ArtReview/Road"+name+".png",frame.EncodeToPNG());
            UnityEngine.Object.Destroy(frame);
        }
        public static IEnumerator Play(Overtime host,bool record)
        {
            var r=host.Game.Road;
            Check(r!=null && r.Ticks<240,"garage handoff");
            while(r.Driving)
            {
                int t=r.Ticks;
                host.RoadStep(1f/60,Navigate(r,66));
                Check(r.Ticks==t+1,"timing "+t);
                Check(r.Impacts==0,"avoidance "+r.Ticks+" at "+r.Z);
                if(!record)continue;
                string name=t switch {165=>"Cockpit",234=>"Obstacle",1125=>"Shops",1918=>"Crossing",
                    2833=>"District",3131=>"Canal",3422=>"Approach",_=>null};
                if(name!=null)yield return Shot(host,name);
            }
            Check(r.Ticks==3600 && r.State==Beat.Blockade,"exact 60 seconds");
            for(int i=0;i<800 && !r.Done;i++)
            {
                host.RoadStep(1f/60,default);
                if(!record)continue;
                string name=i switch {25=>"Blind",48=>"Emerge",72=>"Runner",87=>"Avoid",99=>"Glance",122=>"Strike",
                    151=>"Slide",193=>"Blockade",246=>"Left",279=>"Belt",295=>"Tree",306=>"Crash",610=>"Aftermath",_=>null};
                if(name!=null)yield return Shot(host,name);
            }
            Check(r.State==Beat.End && host.Home?.Save==16,"story handoff");
            Status="PASS muted Road Home to the wreck";
        }
    }
}
