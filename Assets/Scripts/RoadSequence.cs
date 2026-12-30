using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed partial class Overtime
    {
        RoadCity city;
        RoadCockpit cockpit;
        AudioSource driveFX;
        AudioClip roadImpact,window,grip,shatter,breath,skid;
        double balance;
        string halfway;
        int renderedFrame;
        void BeginRoad(int checkpoint)
        {
            ApplyQueuedDifficulty();
            ReleaseRescue();ReleaseHome();
            var run=new RoadRun();
            if(checkpoint==15 && !string.IsNullOrEmpty(halfway))
            {
                try
                {
                    var save=JsonUtility.FromJson<RoadRun>(halfway);
                    if(save!=null && save.Driving && save.Midtown && save.Ticks>=RoadRun.Half && save.Ticks<RoadRun.Finish && save.Items?.Length==12 &&
                        save.Mob?.Length==12 && save.Foe>=-1 && save.Foe<12)run=save;
                }
                catch(System.ArgumentException){Debug.LogWarning("Road checkpoint unavailable. Restarting at the garage exit.");}
            }
            Game.Drive(run);endAge=0;balance=0;
            sound.EndTitle();
            if(city==null)
            {
                city=new RoadCity();cockpit=new RoadCockpit();
                driveFX=runtime.AddComponent<AudioSource>();
                roadImpact=Resources.Load<AudioClip>("Workday/Impact");
                window=Resources.Load<AudioClip>("Workday/Knock");
                grip=Resources.Load<AudioClip>("Workday/Growl");
                shatter=Resources.Load<AudioClip>("Workday/Glass");
                breath=Resources.Load<AudioClip>("Workday/Breath");
                skid=BrakeSlip();
            }
            driveFX.Stop();
            if(saving)profile.Reach(run.Checkpoint);
            hud.SetVisible(false);
            city.Render(run,profile.reduceFlashes);
        }
        void ReleaseRoad()
        {
            if(city==null)return;
            city.Dispose();city=null;cockpit=null;
            if(driveFX)Destroy(driveFX);
            if(skid)Destroy(skid);
        }

        // Wet tyre chatter between brake application and the glass impact.
        // Synthesize once, outside the fixed-step driving loop.
        static AudioClip BrakeSlip()
        {
            const int hz=22050;
            var samples=new float[hz*7/10];
            float phase=0,residue=0;
            var random=new System.Random(34);
            for(int i=0;i<samples.Length;i++)
            {
                float t=(float)i/hz;
                float hiss=(float)random.NextDouble()*2-1;
                residue+=.17f*(hiss-residue);
                float load=SmoothStep(0,1,t*18)*(1-SmoothStep(0,1,(t-.26f)/.43f));
                phase+=2*PI*(703+119*load-155*t+23*Sin(71*t)+84*residue)/hz;
                samples[i]=load*(.58f*residue+.06f*hiss+
                    (.14f+.06f*Sin(t*92))*(Sin(phase)+.38f*Sin(phase*2.13f)));
            }
            var clip=AudioClip.Create("Canal Road • brake slip",samples.Length,1,hz,false);
            clip.SetData(samples,0);
            return clip;
        }
        void RoadSound(RoadRun r)
        {
            if(r.Cue==RoadRun.Sound.Silent)return;
            var clip=r.Cue switch
            {
                RoadRun.Sound.Crack=>shatter,RoadRun.Sound.Window=>window,
                RoadRun.Sound.Grab=>grip,RoadRun.Sound.Brakes=>breath,_=>roadImpact
            };
            if(clip)driveFX.PlayOneShot(clip,.068f*profile.effects);
            if(r.Cue==RoadRun.Sound.Brakes)driveFX.PlayOneShot(skid,.052f*profile.effects);
            if((r.Cue==RoadRun.Sound.Smash || r.Cue==RoadRun.Sound.Grab) && shatter)
                driveFX.PlayOneShot(shatter,.065f*profile.effects);
            r.Cue=RoadRun.Sound.Silent;
        }

        void RoadFrame(float dt,DriveInput input)
        {
            if(Menu.Visible)return;
            if(input.pause){Menu.Pause();return;}
            var r=Game.Road;
            balance+=dt*RoadRun.Hz;
            while(balance>=.999999 && !r.Done)
            {
                balance-=1;
                r.Advance(input.steer,input.gas,input.brake);
                if(r.SavingFrame && r.Driving)
                {
                    halfway=JsonUtility.ToJson(r);
                    if(saving)
                    {
                        profile.roadHalf=halfway;
                        profile.Reach(15);
                    }
                }
                RoadSound(r);
            }
            if(r.Done)
            {
                if(!r.Failed){BeginHome(16);return;}
                Game.EndDrive(false);
                hud.SetVisible(true);hud.Show(Game,default,0);
            }
            if(renderedFrame!=Time.frameCount || r.Done)
            {
                renderedFrame=Time.frameCount;city.Render(r,profile.reduceFlashes);
            }
        }
        void RoadEnd(float dt,OfficeHud.Commands input)
        {
            endAge+=dt;
            if(input.Retry && endAge>Game.FadeAt+.3f)
            {
                BeginRoad(Game.Departing?14:Game.Road.Checkpoint);
                return;
            }
            hud.Show(Game,input,endAge);
        }
#if UNITY_EDITOR
        public void ReviewRoad(int cp=14){saving=false;BeginRoad(cp);}
        public void RoadStep(float dt,DriveInput input)=>RoadFrame(dt,input);
        public Vector2 DrivePoint(int index)=>cockpit.ButtonPoint(index);
        public DriveInput ReadDriver()=>cockpit.Read();
        public string ReviewHalf=>halfway;
        public void RenderRoad()=>city.Render(Game.Road,profile.reduceFlashes);
#endif
    }
}
