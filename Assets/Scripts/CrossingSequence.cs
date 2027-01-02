using UnityEngine;

namespace ClockOut
{
    public sealed partial class Overtime
    {
        public CrossingRun Crossing {get;private set;}
        CrossingStage crossStage;
        CrossingPanel crossPanel;
        void BeginCrossing(int id,bool retry=false)
        {
            bool ledge=retry && Crossing.LocalRetry;
            bool seen=retry && Crossing.CarSeen;
            bool scare=retry && Crossing.ScareSeen;
            ApplyQueuedDifficulty();
            ReleaseRescue();ReleaseFinale();ReleaseHome();ReleaseRoad();
            hud.SetVisible(false);sound.EndTitle();
            crossPanel??=new CrossingPanel(profile);
            crossStage??=new CrossingStage(player,walker,wings.SecondWalker,profile);
            crossPanel.Cancel();crossStage.Reset();
            var previous=Crossing;
            Crossing=new CrossingRun(id,ledge,seen,scare){Play=crossStage.Sound};
            if(retry)Crossing.RestoreNotes(previous);
            crossStage.Render(Crossing,0);
            if(saving)profile.Reach(id);
        }
        internal void RetryCrossing()=>BeginCrossing(Crossing.Save,true);
        internal void ReleaseCrossing()
        {
            if(Crossing==null)return;
            sound.Apply(profile);
            Crossing.Play=null;Crossing=null;crossPanel=null;
            crossStage.Dispose();crossStage=null;
        }
        void CrossFrame(float dt,CrossInput c)
        {
            if(Menu.Visible)return;
            if(c.pause){Menu.Pause();return;}
            if(c.retry || Crossing.State==CrossingRun.Beat.Retry && Crossing.Age>.22f && c.act)
            {RetryCrossing();return;}
            int previous=Crossing.Save;
            var reading=Crossing.Reading;
            float remaining=Mathf.Min(.25f,dt);
            while(remaining>.000001f)
            {
                float step=Mathf.Min(remaining,1f/60);
                Crossing.Tick(step,c);remaining-=step;c=c.Held();
                if(reading!=Crossing.Reading){crossPanel.Cancel();break;}
            }
            if(Crossing.State==CrossingRun.Beat.Complete)
            {
                // Move the feet and walk cycle across the shared doorway in one frame.
                var crossing=Crossing;
                ReleaseCrossing();BeginRescue(19,arrival:crossing);return;
            }
            if(previous!=Crossing.Save && saving)profile.Reach(Crossing.Save);
            if(Crossing.Reading!=CrossingRun.Sheet.None && reading==Crossing.Reading)return;
            sound.HouseRain(Crossing.Inside?.67f:Crossing.Heavy?1.36f:.93f,dt);
            crossStage.Render(Crossing,dt);
        }
#if UNITY_EDITOR
        public void ConfigureCrossReview(GameDifficulty mode,bool left)
        {
            if(saving)throw new System.InvalidOperationException("Review profile only");
            profile.leftHanded=left;
            profile.difficulty=mode.ToString();
        }
        public void CrossStep(float dt,CrossInput c)=>CrossFrame(dt,c);
        public CrossInput ReadCrossing()=>crossPanel.Read(Crossing);
        public Vector2 CrossPoint(int key)=>crossPanel.Point(key);
        public Rect CrossBounds(int key,Rect safe)=>crossPanel.Bounds(key,safe);
#endif
    }
}
