using Tuning = ClockOut.Difficulty;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace ClockOut
{
    // All input uses the same screen rects that draw the controls, including on cutout displays.
    public sealed class OfficeHud
    {
        public struct Commands
        {
            public int Move;
            public bool ToggleDown, Down, Basement, Push, Up, Inspect, Run, Use, Call, Retry, Pause, Title;
        }

        // Ringing ends at three seconds. Reuse labels instead of formatting every frame.
        static readonly string[] CallLabels = { "CALL", "CALL  1", "CALL  2", "CALL  3" };
        static readonly Color Paper = new(.93f, .91f, .83f);
        static readonly Color Amber = new(1f, .74f, .35f);
        static readonly Color Ice = new(.59f, .85f, .93f);
        static readonly Color Danger = new(1, .38f, .29f);
        static readonly Color Muted = new(.45f, .54f, .57f);
        readonly Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        readonly RectTransform safe;
        readonly Text inspect,thought;
        readonly CanvasGroup innerVoice;
        readonly OfficeKey inspectKey;
        readonly OfficeKey[] motionKeys;
        readonly Text section, objective, alert, use, call, left, right, run, ending, retry, pause, resultMenu;
        readonly GameObject root;
        bool toggle, latched, lastPressed;
        readonly OfficeKey leftKey, rightKey, runKey, callKey, useKey, retryKey;
        readonly CanvasGroup fade;
        readonly Image curtain;
        Rect lastArea;

        public OfficeHud(Transform owner)
        {
            var canvas = new GameObject("Overtime HUD", typeof(Canvas), typeof(CanvasScaler));
            root = canvas;
            canvas.transform.SetParent(owner, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scale = canvas.GetComponent<CanvasScaler>();
            scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution = new Vector2(1920, 900);
            scale.matchWidthOrHeight = .5f;
            safe = Box(canvas.transform, "Safe area", Vector2.zero, Vector2.zero, Vector2.zero);
            Fit();
            var top = new Vector2(0, 1);
            var strip = Box(safe, "Objective", top, new Vector2(32, -26), new Vector2(550, 86));
            strip.gameObject.AddComponent<Image>().color = new Color(.012f, .026f, .037f, .78f);
            Box(strip, "Mark", top, new Vector2(0, -11), new Vector2(3, 62)).gameObject.AddComponent<Image>().color = Ice;
            section = Label(strip, "", top, 18, -7, 520, 28, 20, TextAnchor.MiddleLeft);
            section.color = Ice;
            objective = Label(strip, "", top, 18, -34, 525, 44, 30, TextAnchor.MiddleLeft);

            pause = Label(safe,"",Vector2.one,-83,-64,108,102,28);
            pause.name = "Pause button";
            for (int i=0;i<2;i++)
                Box(pause.transform,"Pause",Vector2.one*.5f,new Vector2(-9+18*i,0),new Vector2(8,33))
                    .gameObject.AddComponent<Image>().color = Paper;
            left = Key(safe, "<", 0, 26, 136, out leftKey);
            right = Key(safe, ">", 0, 178, 136, out rightKey);
            run = Key(safe, "RUN", 1, -26, 146, out runKey);
            motionKeys=new[]{leftKey,rightKey,runKey};
            alert = Label(safe, "", new Vector2(.5f, 0), -110, 26, 360, 68, 25);
            call = Key(safe, "CALL", 1, -377, 182, out callKey);
            use = Key(safe, "USE", 1, -188, 173, out useKey);

            inspect=Key(safe,"INSPECT",1,-188,205,out inspectKey);
            inspect.transform.parent.gameObject.SetActive(false);
            var stripThought=Box(safe,"Ayaan's thoughts",new Vector2(.5f,0),new Vector2(0,152),new Vector2(940,74));
            stripThought.gameObject.AddComponent<Image>().color=new Color(.01f,.018f,.028f,.86f);
            innerVoice=stripThought.gameObject.AddComponent<CanvasGroup>();
            innerVoice.alpha=0;
            thought=Label(stripThought,"",Vector2.one*.5f,0,0,910,68,33);
            thought.fontStyle=FontStyle.Italic;
            var shade = Box(canvas.transform, "Fade", Vector2.zero, Vector2.zero, Vector2.zero);
            shade.anchorMax = Vector2.one;
            curtain = shade.gameObject.AddComponent<Image>();
            fade = shade.gameObject.AddComponent<CanvasGroup>();
            fade.alpha = 0;
            ending = Label(shade, "", Vector2.one * .5f, 0, 54, 1050, 150, 44);
            retry = Key(shade, "RETRY", .5f, 0, 280, out retryKey, .5f, -110);
            resultMenu = Label(shade,"MAIN MENU",Vector2.one*.5f,0,-224,280,91,27,TextAnchor.MiddleCenter);
        }

        public void SetVisible(bool visible) => root.SetActive(visible);

        public void ResetRun() => latched = lastPressed = false;

        public void Apply(ShiftProfile profile)
        {
            objective.enabled = !profile.hideHints;
            if (toggle != profile.toggleRun) ResetRun();
            toggle = profile.toggleRun;
            bool swap = profile.leftHanded;
            void Place(Text button, bool rightSide, float x)
            {
                var r = (RectTransform)button.transform.parent;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(rightSide ? 1 : 0,0);
                r.anchoredPosition = new Vector2(x,14);
            }
            Place(left,swap,swap ? -314 : 26);
            Place(right,swap,swap ? -162 : 178);
            Place(run,!swap,swap ? 26 : -26);
            Place(use,!swap,swap ? 188 : -188);
            Place(inspect,!swap,swap?188:-188);
            ((RectTransform)inspect.transform.parent).anchoredPosition+=Vector2.up*120;
            Place(call,!swap,swap ? 377 : -377);
            alert.rectTransform.anchoredPosition = new Vector2(swap ? 110 : -110,26);
        }

        void Fit()
        {
            Rect area = Screen.safeArea;
            if (lastArea == area) return;
            lastArea = area;
            var size = new Vector2(Screen.width, Screen.height);
            safe.anchorMin = area.min / size;
            safe.anchorMax = area.max / size;
        }

        static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.sizeDelta = size;
            rect.anchoredPosition = position;
            return rect;
        }

        Text Label(Transform parent, string caption, Vector2 anchor, float x, float y, float w, float h,
            int points, TextAnchor alignment = TextAnchor.MiddleCenter)
        {
            var text = Box(parent, caption.Length == 0 ? "Status" : caption, anchor,
                new Vector2(x,y), new Vector2(w,h)).gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = points;
            text.alignment = alignment;
            text.text = caption;
            text.color = Paper;
            text.raycastTarget = false;
            return text;
        }

        Text Key(Transform parent, string name, float side, float x, float width, out OfficeKey key,
            float anchorY = 0, float y = 14)
        {
            var background = Box(parent, name, new Vector2(side, anchorY),
                new Vector2(x, y), new Vector2(width, 94));
            key = background.gameObject.AddComponent<OfficeKey>();
            int direction = name == "<" ? -1 : name == ">" ? 1 : 0;
            key.Configure(direction);
            var label = Label(background, direction == 0 ? name : "", Vector2.one * .5f, 0, 0, width, 94, 28);
            return label;
        }

        static bool Hit(Text key, Vector2 point) =>
            key.isActiveAndEnabled && RectTransformUtility.RectangleContainsScreenPoint(key.rectTransform, point);

        void Pointer(ref Commands input, ref bool west, ref bool east, Vector2 point, bool pressed)
        {
            input.ToggleDown |= pressed && call.isActiveAndEnabled && (call.text=="DOWN" || call.text=="STAND") && Hit(call,point);
            west |= Hit(left, point);
            east |= Hit(right, point);
            input.Run |= Hit(run, point);
            if (!pressed) return;
            input.Pause |= Hit(pause, point);
            input.Title |= Hit(resultMenu,point);
            input.Inspect |= Hit(inspect,point);
            input.Use |= Hit(use, point);
            input.Push |= input.Use && use.text=="PUSH";
            input.Basement |= input.Use && use.text=="B";
            if(use.isActiveAndEnabled && use.text=="B")
            {
                Vector2 key=Camera.main.WorldToScreenPoint(new Vector3(OfficeEncounter.BankX,OfficeEncounter.ButtonY,0));
                input.Basement |= Vector2.Distance(point,key)<=Screen.safeArea.height*.06f;
            }
            input.Call |= Hit(call, point);
            input.Retry |= Hit(retry, point);
        }

        public Commands Read()
        {
            Fit();
            var input = new Commands();
            bool west = false, east = false;
            var k = Keyboard.current;
            if (k != null)
            {
                west = k.aKey.isPressed || k.leftArrowKey.isPressed;
                east = k.dKey.isPressed || k.rightArrowKey.isPressed;
                input.Run = k.shiftKey.isPressed;
                input.Pause = k.escapeKey.wasPressedThisFrame;
                input.ToggleDown=k.downArrowKey.wasPressedThisFrame;
                input.Basement=k.bKey.wasPressedThisFrame;
                input.Push=k.spaceKey.wasPressedThisFrame;
                input.Up=k.upArrowKey.wasPressedThisFrame;
                input.Inspect=k.iKey.wasPressedThisFrame;
                input.Use = k.eKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame;
                input.Call = call.isActiveAndEnabled && k.cKey.wasPressedThisFrame;
                input.Retry = k.rKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame;
            }
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.isPressed)
                Pointer(ref input, ref west, ref east, mouse.position.ReadValue(), mouse.leftButton.wasPressedThisFrame);
            var screen = Touchscreen.current;
            if (screen != null)
                foreach (var touch in screen.touches)
                    if (touch.press.isPressed || touch.press.wasPressedThisFrame)
                        Pointer(ref input, ref west, ref east, touch.position.ReadValue(), touch.press.wasPressedThisFrame);
            // Opposing directions cancel regardless of which finger acquired the first touch slot.
            input.Move = (east ? 1 : 0) - (west ? 1 : 0);
            if (toggle)
            {
                if (input.Run && !lastPressed) latched = !latched;
                lastPressed = input.Run;
                input.Run = latched;
            }
            return input;
        }

        static readonly string[] RecordNames={"REGISTER","HAMZA","BILAL","SARA"};
        static readonly string[] RecordTips={"","Hamza · Operations — lift the keyboard.","Bilal · Accounts — move the mug.","Sara · Records — open the folder."};
        static string RecordsObjective(OfficeEncounter game)
        {
            if(!game.Locked)return "Access granted. Walk to the exit.";
            if(game.File.found)return game.AtDoor?"Enter the four-digit access code.":"Return to the keypad.";
            if(game.ByFurniture)return "Storage only. Move left to the desk.";
            if(game.AtDesk && game.DeskIndex==0 && !game.RegisterRead)return "Open the register to identify the slip holder.";
            if(game.AtDesk && !game.RegisterRead && !Tuning.Guided)
                return "Check this desk or trace the slip in the register.";
            if(Tuning.Guided || game.RegisterRead && !Tuning.Minimal)return RecordTips[game.File.slip];
            return game.RegisterRead?"Find the slip holder named in the register.":"Trace the access slip in the supervisor’s register.";
        }
        static readonly string[] GateTips={"Check Administration for the box key.","Check Technical Support for the box key.",
            "Check Maintenance for the box key."};
        static string GateObjective(OfficeEncounter g)
        {
            if(g.GateOpen)return "Walk through the open gate.";
            if(g.HasKey)return "Return to the locked gate.";
            if(!g.GateSeen)return "Reach the service gate.";
            if(!g.LockboxSeen)return Tuning.Minimal?"Search the office for the gate key.":"Check the supervisor’s desk for the gate key.";
            if(g.LockboxOpen)return "Take the gate key from the supervisor’s box.";
            if(g.RecentBoxThought)return OfficeEncounter.BoxThought;
            if(g.HasBoxKey)return "Unlock the box at the supervisor’s desk.";
            return Tuning.Guided?GateTips[g.BoxKeyDesk]:"Find the box key at another desk.";
        }

        public void Show(OfficeEncounter game, Commands input, float endAge)
        {
            bool crossing = game.Outcome == OfficeEncounter.Result.Crossing;
            bool won = game.Departing;
            fade.alpha = Mathf.SmoothStep(0, 1, (endAge - game.FadeAt) / .49f);
            bool playing = game.Outcome == OfficeEncounter.Result.Playing;
            bool arriving = playing && game.Section != OfficeEncounter.Area.Engineering && game.Elapsed < .38f;
            curtain.color = new Color(.006f, .012f, .018f, crossing || arriving ? 1 : .84f);
            if (arriving) fade.alpha = 1 - Mathf.SmoothStep(0, 1, game.Elapsed / .38f);
            if (safe.gameObject.activeSelf != playing) safe.gameObject.SetActive(playing);
            retry.transform.parent.gameObject.SetActive(!crossing && !playing);
            resultMenu.enabled = ending.enabled = !playing && !crossing;
            if (crossing)
            {
                ending.text = "";
                return;
            }
            if (game.Outcome != OfficeEncounter.Result.Playing)
            {
                ending.text = game.Road!=null?(won?"END OF LEVEL "+Campaign.Number(14):
                    game.Road.State==RoadRun.Beat.Overrun?"GAME OVER\nOverrun by the infected.":"GAME OVER\nVehicle destroyed."):won ? "B   /   BASEMENT\nLobby escaped" : "CAUGHT\nThe Walker bit you.";
                ending.color = won ? Ice : Danger;
                retry.text = won ? "PLAY AGAIN" : "RETRY";
                retryKey.Display(ending.color, input.Retry);
                return;
            }
            inspect.transform.parent.gameObject.SetActive(game.CanInspect || game.ByCart || game.Gripping);
            inspect.text=game.Records && game.AtDesk?RecordNames[game.DeskIndex]:
                game.Records && game.ByFurniture?"STORAGE":"INSPECT";
            bool assist=Tuning.Guided && game.AtDesk && (game.SearchingKey && game.DeskIndex==game.SearchTarget ||
                game.Records && !game.File.found && game.DeskIndex==game.File.slip);
            inspect.color=assist?Amber:Paper;
            inspectKey.Display(assist?Amber:Paper,assist);
            if (section.text != game.Title) section.text = game.Title;
            bool chase = game.Chase;
            bool lure = game.Luring;
            bool clear = game.SafeToLeave;
            bool anotherDesk = game.Engineering && game.Bay < OfficeEncounter.BayCount - 1;
            objective.text = chase ? "Run. Get out of sight." :
                game.CheckpointTime > 0 && game.Elapsed - game.CheckpointTime < 1.5f && !game.AtDesk ?
                    "Checkpoint reached. Find cover." :
                game.AtRelease ? "Restore power at the panel." :
                game.AtDoor ? game.Locked ? "Restore power at the panel." : "Open the exit door." :
                game.Hidden ? clear ? "The way is clear. Leave cover." :
                    game.LongRound ? "Let it pass the desk, or call to draw it away." :
                    game.HardwareRound ? "Wait for the patrol or call the phone." :
                    !lure && !game.Ringing && game.Cooldown == 0 ? "Call the desk phone on the left." :
                    game.Local.X < game.Player || lure ? game.Second != null ? "Wait for both Walkers to pass." :
                    "Stay low. Let it pass." : "Call the desk phone on the left." :
                clear || game.Passed(0) ? anotherDesk ? "Move right to the next blue desk." :
                    game.Locked ? "Reach the security panel." : "Reach the green exit." :
                game.AtDesk ? "Hide under the monitor desk." : "Find cover at the blue monitor.";
            callKey.gameObject.SetActive(!game.InLiftArea && game.CanCall);
            innerVoice.alpha=0;
            if(game.FromOpening && game.Elapsed<10.1f && game.Cooldown<=0 && !game.Chase)
            {
                float t=game.Elapsed;
                float start=t<3.15f?.47f:t<6.35f?3.15f:6.35f;
                float end=t<3.15f?3.15f:t<6.35f?6.35f:10.1f;
                thought.text=t<3.15f?"What should I do now?":t<6.35f?
                    "If I make a sound over there, I can distract him…":
                    "The office phone. I can call it from here.";
                innerVoice.alpha=Mathf.SmoothStep(0,1,Mathf.Min(t-start,end-t)/.28f);
            }
            if(!game.CanCall && game.Hidden)
            {
                section.text="STAY HIDDEN";
                objective.text="Wait until it is safe to move.";
            }
            if(game.Records && !chase)
                objective.text=RecordsObjective(game);
            if(game.Engineering && game.Locked && (game.AtDoor||game.NearBox))
                objective.text=!game.NearBox?"Door locked. Check the panel on the left.":
                    game.BoxInspected?(Tuning.Minimal?"No power. Reconnect both boards to unlock the door.":"No power. Open the panel to reconnect the wires."):"Inspect the electrical panel.";
            if(game.Timed)objective.text=(game.DoublePanel?game.BoardNumber==1?"Board 1 of 2   /   ":"Board 2 of 2   /   ":"Power panel   /   ")+Mathf.CeilToInt(game.TimeLeft)+" s remaining";
            if(game.Power && !chase)
                objective.text=GateObjective(game);
            // The key is already in hand. Route guidance alone can send a hidden
            // player straight into the returning pair after the lure ends.
            if(game.Power && (game.HasKey || game.HasBoxKey) && game.Hidden && !chase && !lure && !Tuning.Minimal)
                objective.text=clear?"Clear to leave cover.":game.Cooldown<=0 && game.CanCall?
                    "Call to draw both Walkers away.":"Stay hidden. Watch both Walkers.";
            if(game.Lobby)
            {
                objective.text=game.Chase?"Run. Get out of sight.":game.LobbyGoal;
                inspectKey.gameObject.SetActive(game.ByCart || game.Gripping);
                inspect.text=game.Gripping?"↑  "+game.Pushes+" / "+game.RequiredPushes:"↑  GRAB";
                inspectKey.Display(Amber,input.Up || input.Inspect,(float)game.Pushes/game.RequiredPushes);
            }
            if(game.EmptyNotice>0 && !chase)objective.text="Nothing to inspect here.";
            if((game.Power || game.Records) && game.Hidden && !chase && lure)
                objective.text=clear?"Clear to leave cover.":game.Power?"Stay hidden. Let both Walkers pass.":"Stay hidden until the Walker passes.";
            objective.resizeTextForBestFit=true;
            objective.resizeTextMinSize=17;
            objective.resizeTextMaxSize=30;
            alert.text = chase ? "SPOTTED" : lure ? "INVESTIGATING" :
                game.Nearest.State == OfficeEncounter.Guard.Search ? "SEARCHING" :
                game.Nearest.State == OfficeEncounter.Guard.Return ? "RETURNING" :
                game.Hidden ? "HIDDEN" : "PATROLLING";
            alert.color = chase ? Danger : lure ? Amber : Ice;
            use.text = game.Hidden ? "LEAVE" : game.AtRelease ? (game.BoxInspected?"OPEN":"INSPECT") :
                game.AtDoor ? game.Locked ? game.Records?"KEYPAD":"LOCKED" : "EXIT" : "HIDE";
            use.color = game.AtRelease || game.Records && game.AtDoor ? Amber : !game.Busy && (game.Hidden || game.AtDesk || game.AtDoor && !game.Locked) ? Ice : Muted;
            if(!game.Engineering && !game.Hidden && !game.AtDoor)use.color=Paper;
            if(game.Power && game.AtDoor)
            {
                use.text=game.GateOpen?"MOVE →":game.HasKey?"UNLOCK":"GATE";
                use.color=Ice;
            }
            if(game.Lobby)
            {
                use.text=game.Hidden?"LEAVE":game.AtDoor?(!game.Locked?"MOVE →":game.HasKey && game.AlarmUsed?"UNLOCK":"SCAN"):
                    game.ByBell?"WIND":game.ByDrawer && game.ClearDesk?(game.KeyStaged?"TAKE KEY":"DRAWER"):"HIDE";
                if(game.Nearest.GrabWindup>0)alert.text="MOVE!";
                else if(game.Delay>0)alert.text="BELL   "+Mathf.CeilToInt(game.Delay);
                else if(game.Ring>0)alert.text="RINGING   "+Mathf.CeilToInt(game.Ring);
            }
            call.text = game.Ringing ? "RINGING" : CallLabels[Mathf.CeilToInt(game.Cooldown)];
            call.color = game.Ringing || game.Cooldown <= 0 ? Amber : Muted;
            if(game.Lobby){call.text=game.LowMode?"STAND":"DOWN";call.color=game.Crouch>.5f?Ice:Paper;}
            foreach(var key in motionKeys)key.gameObject.SetActive(!game.Inside);
            if(game.InLiftArea)
            {
                objective.text=game.Phase==OfficeEncounter.LiftPhase.Descend && !game.Returned && game.Age>=5?"02   /   SYSTEM FAULT":game.LiftGoal;
                use.text=game.Phase==OfficeEncounter.LiftPhase.Defend?"PUSH":game.Inside?"B":
                    game.AtPanel && game.Phase==OfficeEncounter.LiftPhase.Fault?"PANEL":game.AtLift?"CALL":"USE";
                use.color=Amber;
                alert.text=game.Phase==OfficeEncounter.LiftPhase.Defend?game.Hits+" / "+Tuning.Defence:
                    game.Inside && game.Phase==OfficeEncounter.LiftPhase.BasementButton && Tuning.ShowBasementCount?"B   "+Mathf.Min(game.Buttons,Tuning.Basement)+" / "+Tuning.Basement:game.Inside?"":game.Phase==OfficeEncounter.LiftPhase.Fault?"CALL CIRCUIT FAULT":"";
                useKey.gameObject.SetActive(game.Phase<OfficeEncounter.LiftPhase.Closing &&
                    (game.Phase!=OfficeEncounter.LiftPhase.BasementButton || game.Buttons<Tuning.Basement));
            }
            else useKey.gameObject.SetActive(true);
            if(game.Floor!=null)
            {
                var f=game.Floor;
                section.text=Campaign.Number(8)+"   /   THE DETOUR";
                objective.text=f.Goal;
                callKey.gameObject.SetActive(playing);
                call.text=game.LowMode?"STAND":"DOWN";
                call.color=Ice;
                use.text=f.Action;
                alert.text=f.Restored?"[INFECTED APPROACHING]":f.Cover?"IN COVER":f.Alert>0?"INVESTIGATING":"";
            }
            if(game.Parking!=null)
            {
                section.text=Campaign.Number(11)+"    /    THE LAST EXIT";
                objective.text=game.Parking.Objective;
                callKey.gameObject.SetActive(true);
                call.text=game.LowMode?"STAND":"DOWN";
                call.color=game.LowMode?Ice:Paper;
                use.text=game.Parking.Action;
                useKey.gameObject.SetActive(use.text.Length>0);
                alert.text=game.Parking.Warning;
            }
            left.color = input.Move < 0 ? Amber : Paper;
            right.color = input.Move > 0 ? Amber : Paper;
            run.color = input.Run ? Amber : Paper;
            leftKey.Display(left.color, input.Move < 0);
            rightKey.Display(right.color, input.Move > 0);
            runKey.Display(run.color, input.Run);
            callKey.Display(call.color, game.Ringing, game.Cooldown / 8f);
            useKey.Display(use.color, game.Busy || game.AtDoor && !game.Locked || game.AtRelease);
        }
    }
}
