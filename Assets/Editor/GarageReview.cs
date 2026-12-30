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
            Check(car.Patrols.Length==7 && car.Parking.HasWire && car.Parking.CarOpen && !car.Parking.HasPass && car.Parking.Linked && exit.Parking.Linked && exit.Parking.HasPass,"garage-only patrols and access restore");
            for(int i=0;i<Garage.WalkerCount;i++)Check(exit.Patrols[i].X==Sample(13).Patrols[i].X,"spawn");
            for(int i=0;i<210;i++)car.Tick(1/60f,0,false,false,false,true);
            Check(car.Outcome==Result.Playing && car.Parking.InCover,"cross-car grab");
            // Aiming from a gap must not function as a pause or a hiding place.
            var risk=Sample(11);
            for(int i=0;i<800 && risk.Player<2.55f;i++)risk.Tick(1f/60,1,false,false,false,true);
            risk.Tick(1f/60,0,false,true,false,true);
            for(int i=0;i<60;i++)risk.Tick(1f/60,0,false,false,false,true);
            // The slower Easy patrol turns near x=7.07, beyond crouched sight
            // from the middle of the gap. Stop on its exposed B-02 side.
            float exposed=Garage.Bay(1)-2.46f;
            for(int i=0;i<230 && risk.Player<exposed;i++)risk.Tick(1f/60,1,false,false,false,true);
            risk.Tick(1f/60,0,false,true,false,true);
            Check(risk.Parking.Aiming && !risk.Parking.InCover,"exposed aim");
            for(int i=0;i<1050 && risk.Captor==null;i++)risk.Tick(1f/60,0,false,false,false,true);
            Check(risk.Captor!=null && !Garage.Solid(risk.Captor.X),"live threat during aim");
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
            var keys=record?InputSystem.AddDevice<Keyboard>("Parking keys"):null;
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
            IEnumerator KeyPress(Key key)
            {
                InputSystem.QueueStateEvent(keys,new KeyboardState(key));
                for(int i=0;i<3;i++){yield return wait;r.ReadParking();Step();}
                InputSystem.QueueStateEvent(keys,new KeyboardState());yield return wait;
                r.ReadParking();Step();
            }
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
                if(record)
                {
                    IEnumerator Toss(float x,int direction)
                    {
                        Walk(x-.43f);
                        yield return HudTap("USE");Wait(25);
                        yield return Shot(direction>0?"Pickup":"SecondPickup");
                        Wait(33);
                        Check(p.Carrying && p.Free,"collected trim");
                        yield return HudTap("USE");Check(p.Aiming,"aim");
                        yield return Tap(700,285);Check(!p.Aiming && p.Carrying,"stow");
                        yield return HudTap("USE");
                        if(direction>0)yield return Shot("Aim");
                        if(direction>0)yield return Tap(1020,285);
                        else yield return KeyPress(Key.A);
                        Wait(23);Check(p.Carrying && p.ThrowTime>0,"windup");
                        if(direction>0)yield return Shot("Windup");
                        Wait(25);Check(!p.Carrying && p.AirTime>0 && p.Ring==0,"flight");
                        yield return Shot(direction>0?"Right":"Left");
                        Wait(27);
                        Check(p.Ring>0 && (p.Landing-p.TossX)*direction>5,"directional landing");
                        bool heard=false;
                        foreach(var w in g.Patrols)
                            if(Mathf.Abs(w.X-p.Landing)<10*Difficulty.Hearing &&
                                (w.State==Guard.Search || w.State==Guard.Investigate && (p.Landing-w.X)*w.Facing>0))heard=true;
                        Check(heard,"local sound at trim");
                        Wait(27);yield return Shot(direction>0?"Impact":"LeftImpact");
                    }
                    yield return Toss(3,1);
                    Walk(8f);yield return Shot("Aisle");
                    yield return Toss(39,-1);
                }
                else Walk(8f);
                Walk(Garage.Handle);
                if(record)yield return Shot("B12");
                if(record)yield return HudTap("USE");else Step(use:true);
                Check(p.Missing && !p.HasWire && p.State==Beat.Search,"missing key keeps car closed");
                Wait(38);
                if(record)yield return Shot("Missing");
                Step(use:true);Check(p.State==Beat.Search,"cannot skip bag");
                Walk(Garage.Bag);
                if(record)yield return Shot("Bag");
                if(record)yield return HudTap("USE");else Step(use:true);
                Check(p.Inspecting && !p.HasWire,"bag requires manual search");
                if(record)
                {
                    yield return Shot("BagSearch");
                    yield return Tap(454,269);
                    Check(p.Examined==0 && !p.HasWire && p.Inspecting,"tape measure");
                    yield return Tap(732,250);
                    Check(p.Examined==1 && p.Inspecting,"glove");
                    yield return Tap(985,253);
                    Check(p.Examined==2 && p.Inspecting,"screwdriver");
                    yield return Tap(443,507);
                    Check(p.Examined==3 && p.Inspecting,"torch");
                    yield return Tap(949,483);
                    Check(p.Examined==5 && p.Inspecting,"wrench");
                    yield return KeyPress(Key.Q);
                    Check(!p.Inspecting && !p.HasWire,"close without collecting");
                    Step(use:true);
                    yield return Tap(686,515);
                }
                else p.ExamineItem(4);
                Check(p.HasWire && !p.Inspecting && p.Save==11,"tool bag wire");
                Walk(Garage.Handle);
                if(record)yield return HudTap("USE");else Step(use:true);
                Check(p.PickingLock && !p.CarOpen && p.Tip==14,"wire entry");
                p.Guide(1,0);Check(p.Tip==14,"solid wall");
                if(record)yield return KeyPress(Key.UpArrow);else p.Guide(0,-1);
                Check(p.Tip==7,"one movement per press");
                if(record)yield return Tap(1100,600);else p.ClosePanel();
                Check(!p.PickingLock && !p.CarOpen,"back from lock");
                Step(use:true);
                Check(p.PickingLock && p.Tip==7,"wire resumes");
                foreach(int cell in new[]{8,9,2,9,16,23,30,29,30,23,16,17,18,11,12,11,18,25,26,27,20})
                {
                    int dx=cell%7-p.Tip%7,dy=cell/7-p.Tip/7;
                    if(record)yield return Tap(1100+122*dx,365+99*dy);
                    else p.Guide(dx,dy);
                    Check(p.Tip==cell,"wire path "+cell);
                    if(record && cell==29){Wait(6);yield return Shot("Wire");}
                }
                Check(p.CarOpen && p.State==Beat.EnterCar && p.Catches==7,"driver door released");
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
                Check(p.Routing && !p.Aligned && !p.Motor,"ignition link before ignition");
                // Every dial cycles through three connections. Visit the whole product
                // and return to straight before exercising the visible controls.
                int patterns=1,best=100;
                for(int i=0;i<p.Gates;i++)patterns*=3;
                for(int n=0;n<patterns;n++)
                {
                    int cost=0;
                    for(int i=0;i<p.Gates;i++)cost+=p.Selector(i);
                    if(p.Aligned)best=Math.Min(best,cost);
                    for(int i=0;i<p.Gates;i++){p.Route(i);if(p.Selector(i)!=0)break;}
                }
                Check(best==(Difficulty.Guided?1:Difficulty.Minimal?4:3) && !p.Aligned,"ignition routing minimum");
                if(record)yield return Shot("Routing");
                p.Power(4);
                Check(!p.Linked && p.Failed>0 && p.Routing,"reject mismatch");
                Wait(43);
                if(record)yield return KeyPress(Key.Digit1);else p.Route(0);
                if(record)yield return Tap(431,587);else p.ClosePanel();
                Check(!p.Routing && p.Selector(0)==1 && p.PowerVisible,"preserve link progress");
                p.Power(4);
                Check(p.Routing,"reopen routing");
                // AB, then BC, then AB. Easy needs just AB, Medium both, Hard all three.
                for(int i=1;i<p.Gates-1;i++)
                {
                    for(int j=0;j<(i==1?2:1);j++)
                        if(record)yield return Tap(332+776f*(i+.5f)/p.Gates,344);else p.Route(i);
                }
                Check(p.Aligned && !p.Motor,"matching requires manual confirmation");
                if(record){yield return Shot("Linked");yield return Tap(920,605);}else p.Power(4);
                Check(p.State==Beat.Started && p.Linked && p.Motor && p.Headlights==((p.Accessories&1)!=0),"ignition");
                float before=Mathf.Abs(g.Patrols[Garage.WalkerCount-1].X-Garage.Car);
                Wait(211);
                Check(Mathf.Abs(g.Patrols[Garage.WalkerCount-1].X-Garage.Car)<before-2,"first start draws infected");
                if(record)yield return Shot("FirstStart");
                Wait(310);
                Check(!p.Motor && !p.Headlights,"shutdown");
                if(record)yield return Shot("Shutdown");
                Wait(194);
                Check(p.Save==12,"second checkpoint");
                Walk(Garage.Booth);
                if(record)yield return Shot("Booth");
                if(record)yield return HudTap("USE");else Step(use:true);
                Check(p.NeedPass && !p.HasPass && !p.LockVisible && p.State==Beat.ToBooth,"booth locked");
                Step(use:true);Check(!p.LockVisible && p.State==Beat.ToBooth,"no booth bypass");
                Walk(Garage.PassX);
                Check(p.AtPass,"security card reachable");
                if(record)yield return Shot("SecurityID");
                if(record)yield return HudTap("USE");else Step(use:true);
                Check(p.Inspecting && !p.HasPass,"inspect before taking ID");
                if(record)
                {
                    yield return Shot("GuardSearch");
                    yield return KeyPress(Key.Digit2);
                    Check(p.Examined==1 && !p.HasPass && p.Inspecting,"receipt is not a pass");
                    yield return Shot("Receipt");
                    yield return Tap(458,246);
                    Check(p.Examined==0 && p.Inspecting,"radio");
                    yield return Tap(428,478);
                    Check(p.Examined==3 && p.Inspecting,"wallet");
                    yield return Tap(650,490);
                    Check(p.Examined==4 && p.Inspecting,"flask");
                    yield return Tap(973,508);
                    Check(p.Examined==5 && p.Inspecting,"cap");
                    yield return Tap(1081,54);
                    Check(!p.Inspecting && !p.HasPass,"leave pile");
                    Step(use:true);
                    yield return Tap(922,248);
                }
                else p.ExamineItem(2);
                Check(p.HasPass && !p.AtPass && !p.Inspecting,"collect pass");
                Walk(Garage.Booth);
                if(record)yield return HudTap("USE");else Step(use:true);
                Wait(26);if(record)yield return Shot("SwipeID");Wait(72);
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
                Wait(64);
                Check(!p.Locked && p.Door>.8f,"door open before locking");
                Wait(64);
                Check(p.Locked && p.Caption.Contains("locks"),"lock after seating");
                if(record)yield return Shot("Locked");
                Wait(57);
                Check(p.PowerVisible && p.Final && !p.Routing && !p.Motor,"manual final entry");
                if(record)yield return KeyPress(Key.Enter);else p.Power(4);
                for(int i=0;i<1080 && !p.AtWindow;i++)Step();
                Check(p.AtWindow,"Walkers reaching the driver window");
                Wait(116);
                if(record)yield return Shot("Surrounded");
                Wait(334);
                if(record)yield return Shot("Drive");
                Wait(82);
                if(record)
                {
                    Check(p.State==Beat.Drive && p.Headlights && p.CarX>91 && p.CarX<99,"booth crossing");
                    var paint=GameObject.Find("B-12").GetComponent<UnityEngine.Rendering.SortingGroup>();
                    Check(paint.enabled && paint.sortingOrder>109,"booth behind driving car");
                    yield return Shot("Crossing");
                }
                Wait(50);
                if(record)yield return Shot("Ramp");
                Wait(154);
                if(record)yield return Shot("City");
                Wait(300);
                if(record)yield return Shot("Next");
                Wait(246);Check(g.Road!=null && g.Road.Driving,"Road Home");
                Status="PASS garage, battery, lock, gate, chase and title";
            }
            finally {if(record){InputSystem.RemoveDevice(touch);InputSystem.RemoveDevice(keys);}}
        }
    }
}
