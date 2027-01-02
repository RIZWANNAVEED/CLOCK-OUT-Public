using Tuning = ClockOut.Difficulty;
using UnityEngine;

namespace ClockOut
{
    public sealed partial class Overtime : MonoBehaviour
    {
        [SerializeField] CharacterMotion player, walker;
        [SerializeField] OfficeAtmosphere atmosphere;
        [SerializeField] OfficeDoor door;
        [SerializeField] OfficeWings wings;
        [SerializeField] EngineeringFloor floor;
        public OfficeEncounter Game { get; private set; }
        internal CharacterMotion DayActor => player;
        OfficeHud hud;
        AccessDisplay access;
        [SerializeField,Range(12,18)] int trolleyPresses=15;
        [SerializeField,Min(5)] float circuitSeconds=35;
        void OnGUI()
        {
            if(Event.current.type==EventType.Repaint && Menu!=null && !Menu.Visible && access!=null)
            {
                if(Crossing!=null){crossPanel.Draw(Crossing,crossStage);return;}
                if(Finale!=null){finalePanel.Draw(Finale);return;}
                if(Rescue!=null){rescuePanel.Draw(Rescue);return;}
                if(Home!=null){homePanel.Draw(Home,profile.reduceFlashes);return;}
                if(Game.Road!=null){if(!Game.Road.Done)cockpit.Draw(Game.Road,profile.reduceFlashes);return;}
                access.Draw(Game);
                access.Cinematic(Game);
            }
        }
        OfficeSound sound;
        ShiftProfile profile;
        public ShiftMenu Menu { get; private set; }
        bool saving;
        GameObject runtime;
        float endAge;

        void OnEnable()
        {
            profile = ShiftProfile.Read();
            Difficulty.Use(profile.Mode);
            saving = false;
            // The Editor also calls OnEnable after recompiling during a live session.
            runtime = new GameObject("Office presentation");
            runtime.transform.SetParent(transform, false);
            hud = new OfficeHud(runtime.transform);
            sound = new OfficeSound(runtime);
            access=new AccessDisplay(runtime);
            ApplySettings();
            Restart();
            Menu = new ShiftMenu(this, runtime.transform, profile, sound);
        }

        // Keep the resume preference separate from the tuning used by a live challenge.
        bool queuedDifficulty;
        internal bool CanRetune
        {
            get
            {
                if(Crossing!=null)return Crossing.Resting;
                if(Finale!=null)return true;
                if(Home!=null)return Home.State is HomeRun.Beat.Blackout or HomeRun.Beat.Memory or
                    HomeRun.Beat.Wake or HomeRun.Beat.Wreck or HomeRun.Beat.Exit or HomeRun.Beat.Gate or HomeRun.Beat.Walk or HomeRun.Beat.Outside;
                if(Rescue!=null)return Rescue.State is RescueRun.Beat.GlassRoom or RescueRun.Beat.Rescue or
                    RescueRun.Beat.Briefing or RescueRun.Beat.Goodbye || Rescue.State==RescueRun.Beat.Escort && Rescue.BothLow;
                if(Game==null || Game.Road!=null || Game.Outcome!=OfficeEncounter.Result.Playing ||
                    Game.Panel!=OfficeEncounter.View.Closed || Game.Busy || Game.Chase)return false;
                if(Game.Parking!=null)return Game.Parking.Free && Game.Parking.InCover;
                if(Game.Floor!=null)return !Game.Floor.Modal && Game.Floor.Cover;
                if(Game.InLiftArea)return Game.Phase is OfficeEncounter.LiftPhase.Landing or OfficeEncounter.LiftPhase.Ready;
                return !Game.Timed && Game.Turn==0 && !Game.Gripping && (Game.Broken || Game.Pushes==0) && !Game.Ringing && !Game.Luring;
            }
        }

        internal void RequestDifficulty(GameDifficulty mode)
        {
            profile.difficulty=mode.ToString();
            profile.Save();
            queuedDifficulty=mode!=Difficulty.Mode;
            ApplyWhenSafe();
        }

        void ApplyWhenSafe()
        {
            if(!queuedDifficulty || !CanRetune)return;
            ApplyQueuedDifficulty();
            if(Home!=null && Home.Metres>=HomeRun.Length)Home.Index=HomeRun.RowCount;
            if(Crossing!=null)Crossing.Retune();
            else if(Finale==null && Home==null && Rescue==null)
                Game.RetuneUnstarted(circuitSeconds,trolleyPresses);
        }

        void ApplyQueuedDifficulty()
        {
            if(!queuedDifficulty)return;
            Difficulty.Use(profile.Mode);
            queuedDifficulty=false;
        }

        public void ApplySettings()
        {
            hud.Apply(profile);
            sound.Apply(profile);
            atmosphere.ReduceFlashes = profile.reduceFlashes;
#if UNITY_ANDROID && !UNITY_EDITOR
            Application.targetFrameRate = profile.batterySaver ? 30 : 60;
#endif
        }

        public void SetHud(bool visible){hud.SetVisible(visible && Crossing==null && Finale==null && Rescue==null && Home==null && Game.Panel==OfficeEncounter.View.Closed && (Game.Road==null || Game.Road.Done));
            // A gesture belongs to one uninterrupted stretch of play, including Android suspension.
            if(!visible)CancelHomeInput();
            crossPanel?.Cancel();
            crossStage?.Pause(!visible);
            if(driveFX){if(visible)driveFX.UnPause();else driveFX.Pause();}
            if(endingSong){if(visible)endingSong.UnPause();else endingSong.Pause();}
            if(houseAudio){if(visible)houseAudio.UnPause();else houseAudio.Pause();}
            if(houseBreath){if(visible)houseBreath.UnPause();else houseBreath.Pause();}
            if(rescueAudio){if(visible)rescueAudio.UnPause();else rescueAudio.Pause();}
            if(homeAudio){if(visible)homeAudio.UnPause();else homeAudio.Pause();}
            access.Pause(!visible);}

        public void LoadCheckpoint(int index)
        {
            if(!Campaign.Playable(index) && index!=Campaign.Finished)return;
            ReleaseCrossing();
            queuedDifficulty=false;
            Difficulty.Use(profile.Mode);
            saving = true;
            if(Campaign.Crossing(index)){BeginCrossing(index);return;}
            if(Campaign.Finale(index)){BeginFinale(index);return;}
            if(index>=19){BeginRescue(index);return;}
            if(index>=16){BeginHome(index);return;}
            if(index>=14)
            {
                halfway=profile.roadHalf;
                BeginRoad(index);
                return;
            }
            var section = index >=6 ? OfficeEncounter.Area.Lift : index == 5 ? OfficeEncounter.Area.Lobby : index == 4 ? OfficeEncounter.Area.MeetingSuite :
                index == 3 ? OfficeEncounter.Area.PrintRoom : OfficeEncounter.Area.Engineering;
            StartSection(section,index==2 || index>=7,false,index>=8?index:0);
            hud.Show(Game,default,0);
        }

        internal void BeginMorning()
        {
            queuedDifficulty=false;
            saving=false;
            Restart();
        }

        internal void StageDoor(float age)
        {
            if(door)door.Present(age);
        }

        internal void StageNight(float x,float dx,float cover,int facing,float dt)
        {
            Game.StageShelter(x,cover,facing);
            player.Pose(Game,dx,dt);
        }

        internal void StartHidden()
        {
            saving=true;
            profile.BeginStory();
            Game.StageShelter(OfficeEncounter.Desk,1,1);

            hud.ResetRun();
            Present(0);
            hud.Show(Game,default,0);
        }

        void Restart() => Enter(OfficeEncounter.Area.Engineering);

        void Enter(OfficeEncounter.Area section) => StartSection(section, false);

        void StartSection(OfficeEncounter.Area section, bool checkpoint,bool retryBox=false,int detour=0)
        {
            ApplyQueuedDifficulty();
            ReleaseCrossing();ReleaseFinale();ReleaseRescue();ReleaseHome();
            ReleaseRoad();
            Game = new OfficeEncounter(section, checkpoint,profile,retryBox){Limit=circuitSeconds*Tuning.TimeBudget,RequiredPushes=Tuning.Trolley(trolleyPresses)};
            if(detour>=11)Game.BeginParking(detour);
            else if(detour>0)Game.BeginFloor(detour);
            access.Reset(Game);
            access.SetLobby(Game,player,walker);
            hud.ResetRun();
            if (saving) profile.Reach(detour>0?detour:Game.InLiftArea?(checkpoint?7:6):Game.Engineering ? (checkpoint ? 2 : 1) : (int)section + 2);
            wings.Enter(Game);
            floor.Enter(Game);
            door.SelectView(Game);
            endAge = 0;
            door.Present(0);
            Present(0);
        }

#if UNITY_EDITOR
        // The capture review drives the same Advance loop at the recording rate.
        public OfficeHud.Commands ReadLobbyInput()=>hud.Read();
        public void ReviewParking(int cp){saving=false;StartSection(OfficeEncounter.Area.Lift,true,false,cp);}
        public void ReadParking()=>access.ReadParking(Game.Parking);
        public void ReadDetour()=>access.ReadFloor(Game.Floor,hud.Read());
        public bool ReadPanel()=>access.Read(Game);
        public Vector2 PanelPoint(Vector2 p)=>AccessDisplay.ScreenPoint(p,AccessDisplay.OnLeft(Game));
        public bool PresentingThreat=>player.State==CharacterMotion.Presentation.Survival;
        bool manual;
        public bool ManualAdvance
        {
            get => manual;
            set { if (value) BeginReview(); manual = value; }
        }
        public void BeginReview(bool poster = false)
        {
            saving = false;
            queuedDifficulty=false;
            profile = poster ? ShiftProfile.ReadReview() : new ShiftProfile();
            Difficulty.Use(profile.Mode);
            ApplySettings();
            Menu.Review(profile,poster);
            Restart();
            hud.Show(Game,default,0);
        }
        public void ReviewFrom(OfficeEncounter.Area area)
        {
            if (Menu.Visible || saving) BeginReview();
            Enter(area);
        }
#endif
        void CancelHomeInput()
        {
            Home?.CancelTap();
            homePanel?.CancelSwipe();
        }
        void OnApplicationFocus(bool focused)
        {
            if(!focused){CancelHomeInput();crossPanel?.Cancel();
#if !UNITY_EDITOR
                if(Crossing!=null)Menu.Pause();
#endif
            }
        }
        void OnApplicationPause(bool paused)
        {
            if (paused && Menu != null) Menu.Pause();
        }

        void Update()
        {
#if UNITY_EDITOR
            if (ManualAdvance) return;
#endif
            if (Menu.Visible) { Menu.Update(); return; }
            if (Time.deltaTime <= 0) return;
            ApplyWhenSafe();
            if(Crossing!=null){CrossFrame(Time.deltaTime,crossPanel.Read(Crossing));return;}
            if(Finale!=null){FinaleFrame(Time.deltaTime,finalePanel.Read(Finale));return;}
            if(Rescue!=null){RescueFrame(Time.deltaTime,rescuePanel.Read(Rescue));return;}
            if(Home!=null){HomeFrame(Time.deltaTime,homePanel.Read(Home));return;}
            if(Game.Road!=null && !Game.Road.Done){RoadFrame(Time.deltaTime,cockpit.Read());return;}
            var input = Game.Panel==OfficeEncounter.View.Closed ? hud.Read() : new OfficeHud.Commands{Pause=access.Read(Game)};
            if(Game.Parking!=null && !Game.Parking.Free && Game.Outcome==OfficeEncounter.Result.Playing)
            {
                access.ReadParking(Game.Parking);
                if(Game.Parking.Pause){Game.Parking.Pause=false;Menu.Pause();return;}
                input=new OfficeHud.Commands{Pause=input.Pause};
            }
            if(Game.Floor!=null && Game.Floor.Modal)
            {
                access.ReadFloor(Game.Floor,input);
                if(Game.Floor.Pause){Game.Floor.Pause=false;Menu.Pause();return;}
                input.Move=0;input.Run=input.Use=input.ToggleDown=false;
            }
            if (input.Title && endAge > Game.FadeAt+.3f) { Menu.Title(); return; }
            if (input.Pause) { Menu.Pause(); return; }
            Advance(Time.deltaTime, input);
        }

        public void Advance(float dt, OfficeHud.Commands input)
        {
            if(Crossing!=null){CrossFrame(dt,default);return;}
            if(Finale!=null){FinaleFrame(dt,default);return;}
            if(Rescue!=null){RescueFrame(dt,default);return;}
            if(Home!=null){HomeFrame(dt,default);return;}
            if(Game.Road!=null)
            {
                if(Game.Road.Done)RoadEnd(dt,input);
                else RoadFrame(dt,default);
                return;
            }
            if (Game.Outcome != OfficeEncounter.Result.Playing)
            {
                float lastAge = endAge;
                endAge += dt;
                bool escaped = Game.Departing;
                if (Game.Outcome == OfficeEncounter.Result.Crossing && endAge >= 2.1f)
                {
                    if(Game.Section==OfficeEncounter.Area.MeetingSuite)
                    {
                        BeginCrossing(Campaign.Stairs);
                        // No Way Down now owns the view. Do not redraw the outgoing black curtain.
                        return;
                    }
                    else Enter(Game.Section + 1);
                }
                else if (Game.Outcome != OfficeEncounter.Result.Crossing && input.Retry &&
                    endAge > Game.FadeAt + .3f)
                    StartSection(escaped ? OfficeEncounter.Area.Engineering : Game.Section, !escaped && (Game.Checkpoint || Game.InLiftArea && Game.Relays.Solved),!escaped && Game.PanelRetry,Game.Parking?.Save??Game.Floor?.Save??0);
                else if (lastAge < Game.FadeAt + .49f)
                {
                    player.Pose(Game, 0, dt, endAge);
                    PoseWalkers(dt, endAge);
                    if (escaped && Game.UnlockedAge==0) door.Present(endAge);
                    else sound.Struggle(Game, lastAge, endAge);
                    atmosphere.Finish(Game, endAge, door.Opening);
                    floor.Illuminate(Game, atmosphere);
                }
            }
            else
            {
                float x = Game.Player;
                bool hadCheckpoint = Game.Checkpoint;
                if(Game.Lobby && (input.Up || input.Inspect))Game.Push();
                else if(input.Inspect && Game.NearBox)input.Use=true;
                else if(input.Inspect)Game.Inspect();
                if(input.ToggleDown)Game.ToggleLow();
                Game.Tick(dt, input.Move, input.Run, input.Use, input.Call,input.Down || Game.LowMode,input.Basement,input.Push);
                if(Game.Parking!=null && Game.Departing){BeginRoad(14);return;}
                if(saving && Game.InLiftArea && Game.Relays.Solved)profile.Reach(Game.Parking?.Save??Game.Floor?.Save??(Game.Returned?10:7));
                if (saving && Game.Engineering && !hadCheckpoint && Game.Checkpoint) profile.Reach(2);
                if(Game.Parking!=null)Game.Parking.Reduce=profile.reduceFlashes;
                Present(Game.Player - x, dt);
            }
            access.Update(Game,dt,profile.effects*.1f);
            hud.SetVisible(Game.Outcome!=OfficeEncounter.Result.Playing || Game.Panel==OfficeEncounter.View.Closed && Game.Floor?.Modal!=true && Game.Parking?.Free!=false);
            hud.Show(Game, input, endAge);
        }

        void Present(float dx, float dt = 0)
        {
            bool footfall = player.Pose(Game, dx, dt);
            float scuff = PoseWalkers(dt, 0);
            if(Game.UnlockedAge>0)door.Present(OfficeDoor.ReleaseTime+Game.UnlockedAge);
            wings.Present(Game);
            atmosphere.Present(Game, player, dt);
            floor.Illuminate(Game, atmosphere);
            sound.Update(Game, footfall, scuff, player.Fear);
        }

        float PoseWalkers(float dt, float age)
        {
            float volume = 0;
            for (int i = 0; i < Game.Patrols.Length; i++)
            {
                var patrol = Game.Patrols[i];
                var actor = (Game.Lobby || Game.InLiftArea) && i>0 ? access.LobbyActor(i,walker,wings.SecondWalker) : i == 0 ? walker : Game.Engineering ? floor.WalkerAt(i) : wings.SecondWalker;
                actor.Role=WalkerCast.Office(Game,i);
                float gap = Mathf.Abs(Game.Player - patrol.X);
                // Offscreen AI stays live. Warm up the rig before it enters the camera.
                if (Game.Engineering && i > 0 && gap > 13 ||
                    Game.Parking!=null && i>0 && Mathf.Abs(patrol.X-Game.Parking.CameraX)>13)
                {
                    if (actor.gameObject.activeSelf) actor.gameObject.SetActive(false);
                    continue;
                }
                bool waking = !actor.gameObject.activeSelf;
                if (waking) actor.gameObject.SetActive(true);
                float step = waking || dt == 0 ? 0 : patrol.X - actor.transform.position.x;
                if (actor.Pose(Game, step, waking ? 0 : dt, age, patrol))
                    volume = Mathf.Max(volume, Mathf.Lerp(.56f, 0, gap / 10));
            }
            if(Game.InLiftArea)access.LiftSort(Game,player,walker);
            if(Game.Lobby)access.DepthSort(Game,player,walker,age);
            return volume;
        }

        void OnDisable()
        {
            if (runtime)
            {
                ReleaseCrossing();ReleaseFinale();ReleaseRescue();ReleaseHome();
                ReleaseRoad();
                Menu?.Dispose();
                Menu = null;
                access?.Dispose();
                sound?.Release();
                Destroy(runtime);
            }
            runtime = null;
            sound = null;
            hud = null;
        }
    }
}
