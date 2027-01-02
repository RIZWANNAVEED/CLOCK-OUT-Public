using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using static ClockOut.OfficeEncounter;
using Phase=UnityEngine.InputSystem.TouchPhase;

namespace ClockOut.Editor
{
    public static class AccessReview
    {
        public static string Status;
        static readonly int[][] Lines={new[]{5,6,7,12,17,18,19,14,9},new[]{10,11,16,21,22,23,24},new[]{1,2,3,8,13}};
        static void Check(bool ok,string label)
        {
            if(!ok)throw new System.Exception(Status="FAILED "+label);
        }
        // Find a solution independently of the definitions used by the player.
        static int[][] Solve(AccessCircuit c)
        {
            var paths=new System.Collections.Generic.List<int>[c.Wires.Length];
            var used=new bool[c.Width*c.Width];
            used[c.Damage]=true;
            for(int j=0;j<paths.Length;j++)paths[j]=new(){c.Ends[2*j]};
            int nodes=0;
            bool Visit(int pair,int cell)
            {
                if(++nodes>100000)return false;
                if(cell==c.Ends[2*pair+1])return pair+1==paths.Length || Visit(pair+1,c.Ends[2*pair+2]);
                used[cell]=true;
                var path=paths[pair];
                for(int next=0;next<used.Length;next++)
                {
                    if(used[next] || c.Terminal(next)>=0 && next!=c.Ends[2*pair+1])continue;
                    if(Mathf.Abs(cell%c.Width-next%c.Width)+Mathf.Abs(cell/c.Width-next/c.Width)!=1)continue;
                    path.Add(next);
                    if(Visit(pair,next))return true;
                    path.RemoveAt(path.Count-1);
                }
                used[cell]=false;
                return false;
            }
            Check(Visit(0,c.Ends[0]),"Unsolvable board "+c.Width+" "+c.Damage);
            return System.Array.ConvertAll(paths,p=>p.ToArray());
        }
        public static void Route(OfficeEncounter g)
        {
            Check(g.Panel==View.Circuit,"Panel closed");
            var routes=Difficulty.Guided ? new[]{new[]{0,1,2,3,4},new[]{5,6,7,8,9},new[]{20,21,22,23,24}} :
                g.DoublePanel ? Solve(g.Circuit) : Lines;
            foreach(var line in routes)
            {
                g.Circuit.Start(line[0]);
                for(int i=1;i<line.Length;i++)Check(g.Circuit.Extend(line[i]),"wire "+line[i]);
            }
        }
        public static void Code(OfficeEncounter g,int n)
        {
            foreach(char c in n.ToString("D4"))g.Key(c-'0');
            g.Key(11);
        }
        [UnityEditor.MenuItem("CLOCK OUT/Check security doors")]
        public static void Run()
        {
            var r=Object.FindFirstObjectByType<Overtime>();
            if(!Application.isPlaying || r.ManualAdvance)return;
            r.StartCoroutine(Test(r));
        }
        static IEnumerator Test(Overtime r)
        {
            Status="Starting";
            var wait=new WaitForEndOfFrame();
            var previous=Difficulty.Mode;
            bool bg=Application.runInBackground;
            var settings=InputSystem.settings;
            var old=settings.backgroundBehavior;
            var route=settings.editorInputBehaviorInPlayMode;
            var mouse=InputSystem.AddDevice<Mouse>("Access mouse");
            var device=InputSystem.AddDevice<Touchscreen>("Security review");
            Directory.CreateDirectory("Library/ArtReview");
            r.ManualAdvance=true;
            Application.runInBackground=true;
            settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
            settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            void Step(int d=0,bool use=false,bool call=false,bool inspect=false,bool retry=false)=>
                r.Advance(1f/60,new OfficeHud.Commands{Move=d,Use=use,Call=call,Inspect=inspect,Retry=retry});
            void Wait(int n){for(int j=0;j<n;j++)Step();}
            void Walk(float goal)
            {
                for(int j=0;j<900 && Mathf.Abs(goal-r.Game.Player)>.06f;j++)Step(goal>r.Game.Player?1:-1);
                Check(Mathf.Abs(goal-r.Game.Player)<.08f,"Walk "+goal+" from "+r.Game.Player+" "+r.Game.Outcome);
            }
            IEnumerator Shot(string name)
            {
                Status=name;
                yield return wait;yield return wait;
                var pic=ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes("Library/ArtReview/Access"+name+".png",pic.EncodeToPNG());
                Object.Destroy(pic);
            }
            int id=0;
            IEnumerator Touch(float x,float y,Phase phase)
            {
                if(phase==Phase.Began)id++;
                InputSystem.QueueStateEvent(device,new TouchState{touchId=id,position=r.PanelPoint(new Vector2(x,y)),phase=phase});
                yield return wait;
                r.ReadPanel();
                Step();
            }
            IEnumerator Tap(float x,float y)
            {
                yield return Touch(x,y,Phase.Began);
                yield return Touch(x,y,Phase.Ended);
            }
            IEnumerator CabinetPress(string label)
            {
                var key=(RectTransform)GameObject.Find("Overtime HUD/Safe area/USE").transform;
                Check(key.GetComponentInChildren<UnityEngine.UI.Text>().text==label,"expected "+label);
                var point=key.TransformPoint(key.rect.center);
                id++;
                foreach(var phase in new[]{Phase.Began,Phase.Stationary,Phase.Ended})
                {
                    InputSystem.QueueStateEvent(device,new TouchState{touchId=id,position=point,phase=phase});
                    yield return wait;
                    if(r.Game.Panel==View.Closed)r.Advance(1f/60,r.ReadLobbyInput());
                    else {r.ReadPanel();Step();}
                }
            }
            try
            {
                var issued=new ShiftProfile();
                int desks=0;
                var codes=new System.Collections.Generic.HashSet<int>();
                for(int n=0;n<100;n++){
                    issued.Issue();codes.Add(issued.access);desks|=1<<issued.slip;
                    Check(issued.access>=1000&&issued.access<=9999,"four digits");
                }
                Check(desks==14 && codes.Count>1,"randomization");
                for(int stage=0;stage<2;stage++)
                for(int index=0;index<AccessCircuit.LayoutCount;index++)
                for(int turn=0;turn<4;turn++)
                {
                    var board=AccessCircuit.HardBoard(stage,index,turn);
                    for(int i=0;i<board.Width*board.Width;i++)Check(board.Cell(board.Center(i))==i,"touch mapping");
                    foreach(var line in Solve(board))
                    {
                        board.Start(line[^1]);
                        for(int j=line.Length-2;j>=0;j--)Check(board.Extend(line[j]),"reverse drag");
                    }
                    Check(board.Powered,"Hard orientation");
                }
                var c=new AccessCircuit();
                c.Start(10);
                Check(!c.Extend(15)&&!c.Extend(16)&&!c.Extend(5),"damage diagonal terminal");
                c.Extend(11);c.Extend(16);c.Extend(21);c.Extend(22);c.Extend(23);c.Extend(24);
                c.Start(5);c.Extend(6);
                Check(!c.Extend(11)&&c.Complete(1),"overlap");
                c.Start(24);Check(!c.Complete(1),"redraw");
                for(int i=0;i<4;i++)
                {
                    Walk(Desk+i*Span);Step(use:true);Wait(33);Step(call:true);
                    for(int j=0;j<640 && (!r.Game.SafeToLeave||r.Game.Ringing);j++)Step();
                    Step(use:true);Wait(36);
                }
                Walk(r.Game.ExitX);
                Check(r.Game.Locked,"early unlock");
                yield return Shot("Locked");
                Walk(r.Game.ExitX-.94f);
                Check(!r.Game.BoxInspected && !r.Game.BoxOpen && GameObject.Find("Interlock lid").GetComponent<SpriteRenderer>().enabled,"closed cabinet");
                yield return Shot("Inspect");
                yield return CabinetPress("INSPECT");
                var g=r.Game;
                Wait(12);
                Check(g.BoxInspected && !g.Timed && g.Panel==View.Closed && !g.BoxOpen,"inspect before open");
                yield return Shot("Inspected");
                yield return CabinetPress("OPEN");
                Check(g.Timed,"Timer");
                float start=g.Local.X;
                Wait(22);
                Check(g.BoxOpen && !GameObject.Find("Interlock lid").GetComponent<SpriteRenderer>().enabled,"open cabinet");
                yield return Shot("Board");
                foreach(int cell in Lines[2])
                {
                    var p=r.PanelPoint(new Vector2(143+114*(cell%5),197+114*(cell/5)));
                    InputSystem.QueueStateEvent(mouse,new MouseState{position=p}.WithButton(MouseButton.Left));
                    yield return wait;r.ReadPanel();Step();
                }
                InputSystem.QueueStateEvent(mouse,new MouseState());
                yield return wait;r.ReadPanel();Step();
                Check(g.Circuit.Complete(2),"mouse drag");
                g.Circuit.Start(1);g.Circuit.Release();
                foreach(var line in Lines)
                {
                    foreach(int cell in line)yield return Touch(143+114*(cell%5),197+114*(cell/5),cell==line[0]?Phase.Began:Phase.Moved);
                    yield return Touch(143+114*(line[^1]%5),197+114*(line[^1]/5),Phase.Ended);
                }
                yield return Shot("Powered");
                g.Close();
                Check(g.Circuit.Powered,"reopen");
                Step();
                Check(!g.Locked,"activation");
                Wait(42);
                Walk(g.ExitX);yield return Shot("EngineeringExit");Step(use:true);Wait(132);
                Check(r.Game.Records,"records");
                g=r.Game;
                int code=g.File.access,site=g.File.slip;
                Step(inspect:true);
                Check(g.CanInspect && g.Panel==View.Closed && g.EmptyNotice>0,"empty inspection");
                Walk(Station(0)+1.5f);Step(inspect:true);
                Check(g.Panel==View.Furniture,"ordinary furniture");g.Close();
                Walk(Station(0));Step();yield return Shot("Supervisor");Step(inspect:true);
                float x=g.Walker;
                yield return Tap(233,376);Wait(28);
                Check(g.Lift>.99f && g.RegisterRead && g.Walker<x,"register and patrol");
                yield return Shot("Register");
                g.Close();
                Step();yield return Shot("Assignment");
                Walk(Station(1));Step(use:true);Wait(34);Step(call:true);Wait(420);
                Check(g.Hidden&&!g.Chase,"second cover");
                Step(use:true);Wait(35);
                for(int i=1;i<4;i++)
                {
                    Walk(Station(i));Step(inspect:true);
                    yield return Tap(250,380);Wait(26);
                    Check(g.Lift>.99f && g.DeskIndex==i,"desk "+i);
                    yield return Shot(i==site?"Code":"Desk"+i);
                    g.Close();
                }
                Check(g.File.found,"discovery");
                Step();yield return Shot("Records");
                Walk(g.ExitX);Step(use:true);
                Check(g.Panel==View.Pad && g.Locked,"pad");
                yield return Shot("Keypad");
                for(int i=0;i<3;i++){Code(g,0);Check(g.Locked && g.Digits=="","wrong code");Wait(43);}
                Check(g.Lead.State==Guard.Investigate,"alarm");
                foreach(char ch in code.ToString()){
                    int k=ch=='0'?10:ch-'1';yield return Tap(180+k%3*179,330+k/3*103);
                }
                yield return Tap(540,641);Wait(40);
                Check(!g.Locked,"touch code "+g.Digits);
                yield return Shot("Unlocked");
                Wait(10);yield return Shot("RecordsExit");
                Step(use:true);Wait(132);
                Check(r.Game.Second!=null,"service patrol");
                g=r.Game;
                g.File.keyDesk=1;
                Step(inspect:true);
                Check(!g.CanInspect && g.Panel==View.Closed,"premature inspection");
                Walk(Station(1));Step(use:true);Wait(35);Step(call:true);
                yield return Shot("ServiceCover");
                bool sawPass=false;
                for(int j=0;j<800 && (!g.SafeToLeave||g.Ringing);j++)
                {
                    Step();
                    if(!sawPass && Mathf.Abs(g.Walker-g.Player)<.2f)
                    {
                        Check(g.Hidden && g.Outcome==Result.Playing,"sheltered crossing");
                        yield return Shot("ServicePass");
                        sawPass=true;
                    }
                }
                Check(sawPass,"Walker crossed service desk");
                Check(g.SafeToLeave,"initial cover");
                Step(use:true);Wait(34);
                Walk(Station(2));Step(inspect:true);
                Check(g.Panel==View.Closed,"early desk");
                yield return Shot("Service");
                Walk(g.ExitX);Step(1);
                Check(g.Locked && !g.Departing && g.Player<=g.ExitX,"barrier");
                Step(use:true);Wait(20);
                Check(g.GateSeen && g.SearchingKey && g.Luring,"lock discovery");
                yield return Shot("Gate");
                yield return Tap(670,60);
                Walk(Station(3));Step(use:true);Wait(35);
                for(int i=0;i<900 && Mathf.Min(g.Walker,g.Second.X)<g.Player+1.3f;i++)Step();
                Check(g.Hidden && g.Second.X>g.Player && g.Walker>g.Player,"patrol crossing");
                Step(use:true);Wait(35);
                for(int i=3;i>=0;i--)
                {
                    Walk(Station(i));Step(inspect:true);
                    Check(g.Panel==View.Desk,"desk "+i);
                    float before=g.Walker;
                    yield return Tap(230,320);Wait(29);
                    Check(g.Lift>.9f && g.BoxKeyVisible==(i==0) && !g.KeyVisible,"search "+i);
                    if(i==Supervisor)
                    {
                        Check(g.BoxVisible && !g.LockboxSeen && !g.ShowBoxThought,"papers only reveal box");
                        yield return Shot("PlainBox");
                        yield return Tap(250,376);
                        Check(!g.HasKey && !g.LockboxOpen && g.LockboxSeen && !g.ShowBoxThought,"lock message first");
                        yield return Shot("BoxLocked");
                        Wait(45);yield return Tap(230,320);Wait(32);
                        Check(g.ShowBoxThought && g.BoxVisible && !g.LockboxOpen,"thought follows, repeated tap keeps box visible");
                    }
                    if(i==2)Check(before!=g.Walker || g.State==Guard.Search,"active AI");
                    yield return Shot("Search"+i);
                    if(i==0)yield return Tap(250,376);
                    else yield return Tap(675,58);
                }
                Check(g.HasBoxKey && !g.HasKey && g.SearchingKey && g.Locked,"small key only");
                Step(use:true);Wait(35);Step(call:true);
                for(int j=0;j<1100 && (!g.SafeToLeave||g.Ringing);j++)Step();
                Check(g.SafeToLeave,"return distraction");
                Step(use:true);Wait(35);
                Walk(Station(Supervisor));Step(inspect:true);
                yield return Tap(230,320);Wait(29);
                yield return Shot("BoxReturn");
                yield return Tap(250,376);
                Check(!g.HasBoxKey && !g.HasKey && g.KeyVisible,"unlock separately");
                yield return Shot("BoxOpen");
                yield return Tap(675,58);
                Step(inspect:true);yield return Tap(230,320);Wait(29);
                Check(g.KeyVisible,"box stays unlocked");
                yield return Tap(250,376);
                Check(g.HasKey && !g.SearchingKey && g.Locked,"manual pickup");
                Walk(g.ExitX);yield return Shot("Carrying");
                Step(use:true);Wait(80);yield return Shot("Turning");
                yield return Tap(675,58);
                Check(g.HasKey && g.Locked && g.Turn==0,"cancel");
                Step(use:true);Wait(45);yield return Shot("KeyInsert");
                Wait(105);yield return Shot("KeyDrop");Wait(29);
                Check(g.Locked,"early release");
                Wait(50);
                Check(g.GateOpen && !g.Departing && !g.HasKey,"unlock");
                yield return Shot("GateOpen");
                for(int j=0;j<60 && !g.Departing;j++)Step(1);
                Check(g.Outcome==Result.Crossing,"walk through gate");
                r.ReviewFrom(Area.Engineering);
                for(int i=0;i<4;i++){
                    Walk(Desk+i*Span);Step(use:true);Wait(33);Step(call:true);
                    for(int j=0;j<640 && (!r.Game.SafeToLeave||r.Game.Ringing);j++)Step();
                    Step(use:true);Wait(36);
                }
                g=r.Game;
                Walk(g.ExitX-.94f);Step(inspect:true);Step(use:true);
                foreach(int cell in Lines[0])yield return Touch(143+114*(cell%5),197+114*(cell/5),cell==5?Phase.Began:Phase.Moved);
                yield return Touch(599,311,Phase.Ended);
                Check(g.Circuit.Complete(0),"drag");
                float frozen=g.TimeLeft;
                r.Menu.Pause();
                yield return wait;
                Check(g.TimeLeft==frozen,"pause");
                r.Menu.ReviewResumeForAccess();
                g.Close();Wait(60);Step(use:true);
                Check(g.TimeLeft<34 && g.Circuit.Complete(0),"reopen timer");
                while(g.TimeLeft>4 && g.Outcome==Result.Playing)Step();
                Check(g.Local.X>start+2 && g.Panel==View.Circuit,"approach");
                yield return Shot("Danger");
                Check(g.TimeLeft>3.97f,"clock drift");
                Wait(238);
                Check(g.Outcome==Result.Playing,"premature capture");
                Wait(8);
                Check(g.Outcome==Result.Caught && g.Panel==View.Closed,"timeout");
                Wait(160);Difficulty.ReviewMode(GameDifficulty.Hard);Step(retry:true);
                Check(r.Game.NearBox && r.Game.Locked && !r.Game.BoxInspected && !r.Game.BoxOpen &&
                    r.Game.File.slip==site && r.Game.File.access==code,"retry");
                g=r.Game;
                Step(inspect:true);Step(use:true);
                Check(g.DoublePanel && g.BoardNumber==1 && g.Circuit.Width==5,"first Hard board");
                Check(Mathf.Abs(g.Limit-26.25f)<.01f && g.TimeLeft>0,"Hard timer");
                var previousFirst=g.Circuit;
                Wait(300);
                float walker=g.Local.X;
                Route(g);Step();
                Check(g.Locked && g.BoardNumber==2 && g.Local.X>=walker-.01f,"Walker must not rewind");
                var previousSecond=g.Circuit;
                Wait(60*28);
                Check(g.Outcome==Result.Caught,"second board timeout");
                Wait(170);Step(retry:true);g=r.Game;
                Step(inspect:true);Step(use:true);
                Check(g.BoardNumber==1 && g.Locked && !g.Circuit.Powered && !System.Linq.Enumerable.SequenceEqual(
                    g.Circuit.Ends,previousFirst.Ends),"retry changes first board");
                for(int stage=1;stage<=2;stage++)
                {
                    var board=g.Circuit;
                    yield return Shot("Hard"+stage);
                    foreach(var line in Solve(board))
                    {
                        foreach(int cell in line)
                        {
                            var point=board.Center(cell);
                            yield return Touch(point.x,point.y,cell==line[0]?Phase.Began:Phase.Moved);
                        }
                        var end=board.Center(line[^1]);
                        yield return Touch(end.x,end.y,Phase.Ended);
                    }
                    Check(board.Powered,"touch solution "+stage);
                    if(stage==1)
                    {
                        Check(g.Locked && g.BoardNumber==2 && g.Circuit.Width==6 && g.TimeLeft>g.Limit-.1f,"second Hard board");
                        var next=g.Circuit;
                        Check(!System.Linq.Enumerable.SequenceEqual(next.Ends,previousSecond.Ends),"retry changes second board");
                        g.Close();Wait(25);Step(use:true);
                        Check(next==g.Circuit && g.TimeLeft<g.Limit-.3f,"reopen second board");
                    }
                }
                Check(!g.Locked,"both boards required");
                yield return Shot("HardPowered");
                Status="PASS. Touch, 24 Hard layouts, two stages, desks, pad, patrol, retry, box, gate and escape";
            }
            finally{
                Difficulty.ReviewMode(previous);
                InputSystem.RemoveDevice(mouse);
                InputSystem.RemoveDevice(device);
                settings.backgroundBehavior=old;
                settings.editorInputBehaviorInPlayMode=route;
                Application.runInBackground=bg;r.ManualAdvance=false;
            }
        }
    }
}
