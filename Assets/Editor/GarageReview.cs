using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEditor;
using static ClockOut.OfficeEncounter;
using Beat=ClockOut.OfficeEncounter.GarageBeat;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class GarageReview
    {
        public static string Status;
        static void Check(bool ok,string reason)
        {
            if(!ok)throw new Exception(Status="FAIL "+reason);
        }
        static OfficeEncounter Sample(int cp)
        {
            var g=new OfficeEncounter(Area.Lift,true);
            g.BeginParking(cp);return g;
        }
        // Count an arbitrary unobstructed displacement along one rail as one move.
        static List<(int id,int delta)> Solve()
        {
            long Code(ParkingLock b)
            {
                long key=0;
                for(int k=0;k<ParkingLock.Count;k++)key=(key<<5)+b.Cell(k);
                return key;
            }
            var queue=new Queue<List<(int,int)>>();
            var seen=new HashSet<long>();
            var board=new ParkingLock();
            queue.Enqueue(new List<(int,int)>());seen.Add(Code(board));
            while(queue.Count>0)
            {
                var path=queue.Dequeue();
                board.Reset();
                foreach(var move in path)Check(board.Slide(move.Item1,move.Item2),"solver replay");
                for(int i=0;i<ParkingLock.Count;i++)
                for(int d=-3;d<=3;d++)
                {
                    if(!board.Slide(i,d))continue;
                    if(seen.Add(Code(board)))
                    {
                        var next=new List<(int,int)>(path){(i,d)};
                        if(board.Released)return next;
                        queue.Enqueue(next);
                    }
                    board.Undo();
                }
            }
            throw new Exception("Lock cannot open");
        }

        public static string Rules()
        {
            var path=Solve();
            Check(path.Count==(Difficulty.Guided?4:Difficulty.Minimal?8:7),"minimum slide count");
            var b=new ParkingLock();
            Check(!b.Slide(0,5) && !b.Slide(5,4) && !b.Slide(4,-3),"edge, pin or occupied track");
            if(Difficulty.Mode==GameDifficulty.Medium)Check(!b.Slide(0,3) && !b.Slide(0,-1) && !b.Slide(5,2),"rail boundary, collision or pin");
            var car=Sample(12);
            Check(car.LowMode && car.Parking.Available>=70 && car.Parking.GateLift==0,"B12 save");
            var exit=Sample(13);
            Check(exit.LowMode && exit.Parking.GateLift==1 && exit.Parking.Final,"booth save");
            for(int i=0;i<5;i++)Check(exit.Patrols[i].X==Sample(13).Patrols[i].X,"spawn");
            for(int i=0;i<210;i++)car.Tick(1/60f,0,false,false,false,true);
            Check(car.Outcome==Result.Playing && car.Parking.InCover,"cross-car grab");
            bool chased=false,caught=false;
            for(int fps=30;fps<=120;fps*=2)
            {
                var g=Sample(11);
                for(int i=0;i<fps*30 && g.Captor==null;i++)
                {
                    g.Tick(1f/fps,1,true,false,false);
                    chased|=g.Chase;
                }
                if(g.Captor!=null)
                {
                    Check(!Garage.Solid(g.Player) && !Garage.Solid(g.Captor.X),"false contact");caught=true;
                }
            }
            Check(chased && caught,"exposed runner");
            return $"PASS {path.Count} slides, constraints, checkpoints, cover and capture";
        }

        [MenuItem("CLOCK OUT/Check The Last Exit")]
        public static void Run()
        {
            var r=UnityEngine.Object.FindFirstObjectByType<Overtime>();
            if(Application.isPlaying && !r.ManualAdvance)r.StartCoroutine(Isolated(r));
        }
        static IEnumerator Isolated(Overtime r)
        {
            var settings=InputSystem.settings;
            var old=settings.editorInputBehaviorInPlayMode;
            var bg=settings.backgroundBehavior;
            bool background=Application.runInBackground;
            float volume=AudioListener.volume;
            try
            {
                Application.runInBackground=true;
                settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
                settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                AudioListener.volume=0;r.ManualAdvance=true;r.ReviewParking(11);
                var test=Play(r,true);while(test.MoveNext())yield return test.Current;
                Retries(r);
                Status="PASS garage and captures with retries at all three saves";
            }
            finally
            {
                AudioListener.volume=volume;r.ManualAdvance=false;
                settings.backgroundBehavior=bg;settings.editorInputBehaviorInPlayMode=old;
                Application.runInBackground=background;
            }
        }
        static void Retries(Overtime r)
        {
            for(int cp=11;cp<=13;cp++)
            {
                r.ReviewParking(cp);
                var g=r.Game;
                float spawn=g.Player;
                for(int i=0;i<2000 && g.Outcome==Result.Playing;i++)
                    r.Advance(1f/60,new OfficeHud.Commands{Move=cp==11?1:-1,Run=true,ToggleDown=i==0 && g.LowMode});
                Check(g.Captor!=null,"exposed run from "+cp);
                for(int i=0;i<220;i++)r.Advance(1f/60,default);
                r.Advance(1f/60,new OfficeHud.Commands{Retry=true});
                g=r.Game;
                Check(g.Parking?.Save==cp && g.Outcome==Result.Playing && g.Player==spawn &&
                    g.Parking.GateLift==(cp==13?1:0) && (g.Parking.Available>=70)==(cp>11),"retry "+cp);
            }
        }
        public static IEnumerator Play(Overtime r,bool record)
        {
            Status="Rules";Rules();
            var path=Solve();
            var wait=new WaitForEndOfFrame();
            var touch=record?InputSystem.AddDevice<Touchscreen>("Parking check"):null;
            var g=r.Game;
            var p=g.Parking;
            Directory.CreateDirectory("Library/ArtReview");
            int id=65;
            void Step(int dir=0,bool use=false,bool low=false,bool run=false)
            {
                r.Advance(1/60f,new OfficeHud.Commands{Move=dir,Down=low,Run=run,Use=use});
                Check(g.Outcome!=Result.Caught,"capture at "+g.Player+" in "+p.State+" time "+p.Time);
            }
            void Wait(int ticks){for(int t=0;t<ticks;t++)Step();}
            IEnumerator Shot(string name)
            {
                Status=name;
                yield return wait;yield return wait;
                var frame=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes("Library/ArtReview/Parking"+name+".png",frame.EncodeToPNG());
                UnityEngine.Object.Destroy(frame);
            }
            IEnumerator Finger(Vector2 start,Vector2 end)
            {
                var a=Screen.safeArea;
                float scale=Mathf.Min(a.width/1440,a.height/800);
                int frames=start==end?1:6;
                id++;
                for(int n=0;n<=frames;n++)
                {
                    var v=Vector2.Lerp(start,end,(float)n/frames);
                    var point=a.center+new Vector2(v.x-720,400-v.y)*scale;
                    InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=point,phase=n==0?Phase.Began:n==frames?Phase.Ended:Phase.Moved});
                    yield return wait;
                    r.ReadParking();Step();
                }
            }
            IEnumerator Tap(float x,float y)=>Finger(new Vector2(x,y),new Vector2(x,y));
            IEnumerator HudTap(string key)
            {
                var rect=(RectTransform)GameObject.Find("Overtime HUD/Safe area/"+key).transform;
                var pt=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.center));
                id++;
                foreach(var phase in new[]{Phase.Began,Phase.Ended})
                {
                    InputSystem.QueueStateEvent(touch,new TouchState{touchId=id,position=pt,phase=phase});
                    yield return wait;
                    r.Advance(1f/60,r.ReadLobbyInput());
                }
            }
            IEnumerator Slide(int i,int d)
            {
                int c=p.Bolt.Cell(i);
                var axis=ParkingLock.Vertical(i)?Vector2.up:Vector2.right;
                Vector2 at=new Vector2(145,170)+106*new Vector2(c%5,c/5)+53*axis;
                if(record)yield return Finger(at,at+d*106*axis);
                else p.Bolt.Slide(i,d);
                Check(p.Bolt.Cell(i)==c+d*(ParkingLock.Vertical(i)?5:1),"slide "+i);
            }
            void Walk(float target,bool run=false)
            {
                int direction=target>g.Player?1:-1;
                for(int t=0;t<6400 && direction*(target-g.Player)>.03f;t++)
                {
                    bool waitAtCover=false;
                    if(!run && Garage.Solid(g.Player) && !Garage.Solid(g.Player+direction*.11f))
                        foreach(var w in g.Patrols)
                            if(Mathf.Abs(w.X-(g.Player+direction*.82f))<2.48f)waitAtCover=true;
                    Step(waitAtCover?0:direction,false,!run,run);
                }
                Check(Mathf.Abs(g.Player-target)<.11f,"walk "+target+" actual "+g.Player);
            }
            try
            {
                Wait(85);
                if(record)yield return Shot("Arrival");
                Wait(171);
                if(record){yield return HudTap("CALL");Check(g.LowMode,"crouch toggle");}
                Walk(8f);
                if(record)yield return Shot("Aisle");
                Walk(Garage.Handle);
                if(record)yield return Shot("B12");
                if(record)yield return HudTap("USE");else Step(use:true);
                Wait(57);
                if(record)yield return Shot("Door");
                Wait(95);
                if(record)yield return Shot("Cabin");
                Wait(175);
                Check(p.Available==25 && p.PowerVisible,"load");
                if(record)yield return Shot("Power");
                if(record)yield return Tap(340,630);else p.Power(4);
                Check(p.Failed>0 && p.Available==25,"failed start");
                Wait(74);
                if(record){yield return Tap(380,347);yield return Tap(380,434);}
                else {p.Power(1);p.Power(2);}
                Check(p.Available==70,"ignition threshold");
                if(Difficulty.Minimal)p.Power(0);
                if(record)yield return Tap(348,638);else p.Power(4);
                Check(p.State==Beat.Started,"ignition");
                Wait(715);
                Check(p.Save==12,"second checkpoint");
                Walk(Garage.Booth);
                if(record)yield return Shot("Booth");
                if(record)yield return HudTap("USE");else Step(use:true);
                Wait(98);
                Check(p.LockVisible,"jam");
                if(record)yield return Shot("Latch");
                var first=path[0];
                if(record)yield return Slide(first.id,first.delta);else p.Bolt.Slide(first.id,first.delta);
                if(record)yield return Tap(785,150);else p.ClosePanel();
                Check(!p.LockVisible,"close");
                Step(use:true);Wait(61);Check(p.Bolt.Moves==1,"persist");
                if(record)yield return Tap(792,478);else p.Bolt.Undo();
                Check(p.Bolt.Moves==0,"undo");
                if(record)yield return Slide(first.id,first.delta);else p.Bolt.Slide(first.id,first.delta);
                if(record)yield return Tap(761,571);else p.Bolt.Reset();
                Check(p.Bolt.Moves==0,"reset");
                Wait(630);
                if(record)yield return Shot("Outside");
                foreach(var move in path)
                    if(record)yield return Slide(move.id,move.delta);else p.Bolt.Slide(move.id,move.delta);
                Wait(9);
                if(record)yield return Shot("Released");
                Wait(185);
                if(record)yield return Shot("Gate");
                Wait(60);
                Check(p.GateLift==1 && p.Save==13,"gate");
                Walk(77.52f);
                Step();r.Advance(1/60f,new OfficeHud.Commands{ToggleDown=true});
                Walk(Garage.Handle,true);
                if(record)yield return HudTap("USE");else Step(use:true);
                Wait(185);
                Check(p.PowerVisible && p.Final,"final entry");
                if(record)yield return Tap(300,631);else p.Power(4);
                for(int i=0;i<1080 && !p.AtWindow;i++)Step();
                Check(p.AtWindow,"Walkers reaching the driver window");
                Wait(116);
                if(record)yield return Shot("Surrounded");
                Wait(334);
                if(record)yield return Shot("Drive");
                Wait(132);
                if(record)yield return Shot("Ramp");
                Wait(154);
                if(record)yield return Shot("City");
                Wait(300);
                if(record)yield return Shot("Next");
                Wait(246);Check(g.Road!=null && g.Road.Driving,"Road Home");
                Status="PASS garage, battery, lock, gate, chase and title";
            }
            finally {if(record)InputSystem.RemoveDevice(touch);}
        }
    }
}
