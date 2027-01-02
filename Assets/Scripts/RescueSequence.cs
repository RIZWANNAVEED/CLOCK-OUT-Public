using UnityEngine;
using Beat=ClockOut.RescueRun.Beat;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        internal void RescueContact(RescueRun r)
        {
            Player=r.SanaCaught?r.Sana.X:r.X;
            Look=r.Side;Cover=0;Captor=r.Infected[r.Attacker];Outcome=Result.Caught;
        }
    }

    public sealed partial class Overtime
    {
        public RescueRun Rescue {get;private set;}
        RescuePanel rescuePanel;
        RescueStage rescueStage;
        AudioSource rescueAudio;
        AudioClip[] rescueSounds;
        float nextPackStep,nextPackVoice;
        void BeginRescue(int id,bool retry=false,CrossingRun arrival=null)
        {
            ApplyQueuedDifficulty();
            ReleaseRoad();ReleaseHome();
            hud.SetVisible(false);sound.EndTitle();
            Rescue=new RescueRun(id,retry,retry && Rescue?.BrokenGrille==true);
            if(arrival!=null)Rescue.EnterWorkshop(arrival);
            if(rescueStage==null)
            {
                rescueStage=new RescueStage(player,walker,wings.SecondWalker);
                rescuePanel=new RescuePanel();
                rescueAudio=runtime.AddComponent<AudioSource>();
                AudioClip Clip(string n)=>Resources.Load<AudioClip>("Workday/"+n);
                rescueSounds=new[]{null,Clip("Knock"),Clip("Knock"),Clip("Impact"),Clip("Impact"),Clip("Growl")};
            }
            rescueAudio.Stop();
            nextPackStep=nextPackVoice=0;
            if(saving)profile.Reach(id);
            rescueStage.Render(Rescue,Game,0);
        }
        internal void ReleaseRescue()
        {
            if(rescueStage==null)return;
            rescueStage.Dispose();rescueStage=null;Rescue=null;rescuePanel=null;
            if(rescueAudio){rescueAudio.Stop();Destroy(rescueAudio);}
            rescueSounds=null;
        }
        void RescueFrame(float dt,RescueInput input)
        {
            if(Menu.Visible)return;
            if(input.pause){Menu.Pause();return;}
            if(Rescue.State==Beat.Retry && Rescue.Age>.25f && input.action){BeginRescue(Rescue.Save,true);return;}
            int previous=Rescue.Save;
            var before=Rescue.State;
            float remaining=Mathf.Min(.25f,dt);
            while(remaining>.000001f)
            {
                float step=Mathf.Min(remaining,1f/60);
                Rescue.Tick(step,input);remaining-=step;input=input.Held();
            }
            if(Rescue.State==Beat.Complete && Rescue.Age>1.1f)
            {
                if(saving)profile.rescueComplete=true;
                Enter(OfficeEncounter.Area.Lobby);
                hud.SetVisible(true);hud.Show(Game,default,0);return;
            }
            if(saving && previous!=Rescue.Save)profile.Reach(Rescue.Save);
            if(Rescue.State==Beat.Capture && before!=Beat.Capture)Game.RescueContact(Rescue);
            var cue=Rescue.CueSound;
            if(cue!=RescueRun.Sound.None)
            {
                rescueAudio.volume=profile.effects*.1f;
                if(cue==RescueRun.Sound.Foot)sound.DayStep(rescueAudio);
                else if(rescueSounds[(int)cue])rescueAudio.PlayOneShot(rescueSounds[(int)cue],.58f);
                Rescue.CueSound=RescueRun.Sound.None;
            }
            if(Rescue.PackNear)
            {
                if(Rescue.Clock>=nextPackStep)
                {
                    sound.WalkerStep(rescueAudio);
                    nextPackStep=Rescue.Clock+.37f;
                }
                if(Rescue.Clock>=nextPackVoice)
                {
                    if(Rescue.Age>1)rescueAudio.PlayOneShot(rescueSounds[(int)RescueRun.Sound.Growl],.18f);
                    nextPackVoice=Rescue.Clock+4.6f;
                }
            }
            rescueStage.Render(Rescue,Game,dt);
        }
#if UNITY_EDITOR
        public void ReviewRescue(int id=19){saving=false;BeginRescue(id);}
        public void RescueStep(float dt,RescueInput input)=>RescueFrame(dt,input);
        public Vector2 RescuePoint(int i)=>rescuePanel.Point(i);
        public RescueInput ReadRescue()=>rescuePanel.Read(Rescue);
#endif
    }
}
