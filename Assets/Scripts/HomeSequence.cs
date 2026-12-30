using UnityEngine;

namespace ClockOut
{
    public sealed partial class OfficeEncounter
    {
        // The street uses the same two-actor capture geometry as a frontal office encounter.
        internal void StreetContact(bool fromWall)
        {
            Player=0;Look=1;Cover=0;Captor=new Patrol(fromWall?-.775f:.775f,0,1);Outcome=Result.Caught;
        }
    }

    public sealed partial class Overtime
    {
        public HomeRun Home {get;private set;}
        HomeStage street;
        HomePanel homePanel;
        AudioSource homeAudio;
        AudioClip[] streetCues;
        void BeginHome(int checkpoint)
        {
            ApplyQueuedDifficulty();
            ReleaseFinale();ReleaseRescue();ReleaseRoad();
            Game.Drive(null);
            Home=new HomeRun(checkpoint);
            hud.SetVisible(false);
            sound.EndTitle();
            if(street==null)
            {
                street=new HomeStage(player,walker,wings.SecondWalker);
                homePanel=new HomePanel();
                homeAudio=runtime.AddComponent<AudioSource>();
                AudioClip Clip(string path)=>Resources.Load<AudioClip>("Workday/"+path);
                streetCues=new[]{null,Clip("Knock"),Clip("Growl"),Clip("Impact"),Clip("Glass"),
                    Clip("Breath"),Clip("Buzz"),null};
            }
            homeAudio.Stop();
            if(saving)profile.Reach(Home.Save);
            street.Render(Home,Game,0,profile.reduceFlashes);
        }
        internal void ReleaseHome()
        {
            if(street==null)return;
            street.Dispose();street=null;Home=null;homePanel=null;
            if(homeAudio){homeAudio.Stop();Destroy(homeAudio);}
            streetCues=null;
        }
        void HomeFrame(float dt,RunInput input)
        {
            if(Menu.Visible)return;
            if(input.pause){Menu.Pause();return;}
            if(Home.State==HomeRun.Beat.Complete && Home.Age>3.5f){BeginFinale(Campaign.House);return;}
            if(input.action && Home.Age>.32f)
            {
                if(Home.State==HomeRun.Beat.Complete){BeginFinale(Campaign.House);return;}
                if(Home.State==HomeRun.Beat.Retry){BeginHome(Home.Save);return;}
            }
            int previous=Home.Save;
            var state=Home.State;
            // Substep slow frames without multiplying an input edge.
            float remaining=Mathf.Min(dt,.25f);
            while(remaining>.000001f)
            {
                float step=Mathf.Min(remaining,1f/60);
                Home.Tick(step,input);remaining-=step;
                if(Home.State!=HomeRun.Beat.Walk)input=default;
            }
            if(saving && previous!=Home.Save)profile.Reach(Home.Save);
            if(Home.State==HomeRun.Beat.Capture && state!=Home.State)Game.StreetContact(Home.FromGate);
            if(Home.Sound!=HomeRun.Cue.None)
            {
                var clip=streetCues[(int)Home.Sound];
                homeAudio.volume=profile.effects*.1f;
                if(Home.Sound==HomeRun.Cue.Step)sound.DayStep(homeAudio);
                else if(clip)homeAudio.PlayOneShot(clip,.59f);
                Home.Sound=HomeRun.Cue.None;
            }
            street.Render(Home,Game,dt,profile.reduceFlashes);
        }
#if UNITY_EDITOR
        public static bool ReviewFlatRunner {set=>RoadCity.UseFlatRunner=value;}
        public void ReviewHome(int checkpoint=16){saving=false;BeginHome(checkpoint);}
        public void RunStep(float dt,RunInput input)=>HomeFrame(dt,input);
        public Vector2 HomePoint(int i)=>homePanel.Point(i,Home);
        public RunInput ReadHome()=>homePanel.Read(Home);
#endif
    }
}
