using UnityEngine;
using Beat=ClockOut.FinaleRun.Beat;

namespace ClockOut
{
    public sealed partial class Overtime
    {
        public FinaleRun Finale{get;private set;}
        FinaleStage houseStage;
        FinalePanel finalePanel;
        AudioSource houseAudio;
        AudioClip knock,impact,latch,breathing;
        AudioSource houseBreath,endingSong;
        bool liveTrack=true;
#if UNITY_EDITOR
        public bool ReviewSong;
        public AudioSource ReviewSource=>endingSong;
#endif
        void PrepareSong()
        {
            endingSong=runtime.AddComponent<AudioSource>();
            endingSong.playOnAwake=false;
            endingSong.loop=false;
            endingSong.pitch=1;
            endingSong.spatialBlend=0;
            endingSong.priority=8;
            endingSong.clip=Resources.Load<AudioClip>("TheBrokenPromise_Ending");
            if(endingSong.clip)endingSong.clip.LoadAudioData();
            else Debug.LogError("Ending song unavailable");
        }

        void FollowSong(FinaleRun r,HouseInput k)
        {
            endingSong.volume=profile.music*.1f;
            var clip=endingSong.clip;
            if(endingSong.isPlaying)
            {
                r.ScoreAt(endingSong.timeSamples/(float)clip.frequency,k.act,false,true);
                return;
            }
            if(r.SongTime>=clip.length-.5f)
                r.ScoreAt(clip.length,false,true);
            else if(!AudioListener.pause && clip.loadState==AudioDataLoadState.Loaded)
            {
                // Restore the last heard sample if Android lost its output device.
                endingSong.timeSamples=(int)(r.SongTime*clip.frequency);
                endingSong.Play();
            }
        }
        float lastFoot;
        void BeginFinale(int checkpoint)
        {
            ApplyQueuedDifficulty();
            ReleaseHome();ReleaseRescue();ReleaseRoad();ReleaseFinale();
            hud.SetVisible(false);sound.EndTitle();
            Finale=new FinaleRun(checkpoint);
            houseStage=new FinaleStage(player);
            finalePanel=new FinalePanel();
            houseAudio=runtime.AddComponent<AudioSource>();
            knock=Resources.Load<AudioClip>("Workday/Knock");impact=Resources.Load<AudioClip>("Workday/Impact");
            latch=Resources.Load<AudioClip>("Workday/Latch");
            breathing=Resources.Load<AudioClip>("Workday/Breath");
            houseBreath=runtime.AddComponent<AudioSource>();
            houseBreath.loop=true;houseBreath.clip=breathing;houseBreath.volume=0;
            if(breathing)houseBreath.Play();
            lastFoot=0;
            if(saving)profile.Reach(checkpoint);
            houseStage.Render(Finale,0);
        }
        internal void ReleaseFinale()
        {
            if(houseStage==null)return;
            sound.HouseRain(1,1);
            sound.HouseMix(1,profile);
            if(endingSong){endingSong.Stop();Destroy(endingSong);endingSong=null;}
            houseStage.Dispose();houseStage=null;finalePanel=null;Finale=null;
            if(houseAudio){houseAudio.Stop();Destroy(houseAudio);}
            if(houseBreath){houseBreath.Stop();Destroy(houseBreath);}
            knock=impact=latch=breathing=null;
        }
        void FinaleFrame(float dt,HouseInput k,bool simulated=false)
        {
            if(Menu.Visible)return;
            if(k.pause){Menu.Pause();return;}
            if(Finale.State==Beat.Complete && Finale.Age>.32f)
            {
                switch(k.choice)
                {
                    case 1:Menu.Title();return;
                    case 2:BeginFinale(Campaign.House);return;
                    case 3:Menu.AfterCredits(false);return;
                    case 4:Menu.AfterCredits(true);return;
                }
            }
            var r=Finale;var previous=r.State;int cp=r.Save;float age=r.Age,stroke=r.Stroke;
            if(r.Scored && liveTrack)FollowSong(r,k);
            else for(float left=Mathf.Min(dt,.24f);left>.000001f;)
            {
                float frame=Mathf.Min(left,1f/60);
                r.Tick(frame,k);left-=frame;k=k.Held();
                if(previous==Beat.Letter && r.Read)break;
            }
            if(r.State==Beat.Pickup && !endingSong)PrepareSong();
            if(r.State>=Beat.Pickup)
                sound.HouseMix(r.State==Beat.Pickup?Mathf.Clamp01(1-r.Age/3):0,profile);
            if(previous==Beat.Letter && r.Read)
            {
                liveTrack=endingSong && endingSong.clip;
#if UNITY_EDITOR
                liveTrack&=!simulated && !ManualAdvance || ReviewSong;
#endif
                if(liveTrack){endingSong.volume=profile.music*.1f;endingSong.Play();}
            }
            if(saving && cp!=r.Save)profile.Reach(r.Save);
            float hush=r.State>=Beat.Grief?.23f:r.State==Beat.Letter?.37f:1;
            sound.HouseRain(hush,dt);
            houseAudio.volume=profile.effects*.1f*hush;
            bool upset=r.State is Beat.Grief or Beat.Blocked or Beat.Push or Beat.Knock or Beat.Collapse or Beat.Reach;
            float breathLevel=upset?.068f+.021f*Mathf.Sin(3*r.Age+Mathf.Sin(r.Age*1.64f)):r.State>=Beat.Memory?0:.043f*hush;
            houseBreath.volume=Mathf.MoveTowards(houseBreath.volume,breathLevel*profile.effects*.1f,dt*.14f);
            houseBreath.pitch=upset?1.075f+.053f*Mathf.Sin(2.36f*r.Age):.924f;
            if(previous!=r.State)
            {
                if(r.State==Beat.Complete && saving)profile.CompleteStory();
                var clip=r.State switch
                {
                    Beat.Drawer or Beat.KeyTaken or Beat.Blocked=>latch,
                    Beat.Give=>impact,_=>null
                };
                if(clip)houseAudio.PlayOneShot(clip,.44f);
            }
            else
            {
                bool At(float sec)=>age<sec && r.Age>=sec;
                AudioClip clip=null;
                if(r.State==Beat.Enter && At(FinaleRun.PorchContact) ||
                   r.State==Beat.TryLatch && At(.83f) || r.Crossing && At(r.Age-r.DoorTime+.51f))clip=latch;
                if(r.State==Beat.Knock && (At(1.45f)||At(2.84f)||At(5.11f)) ||
                   r.State==Beat.Blocked && (At(3.27f)||At(3.99f)||At(5.72f)))clip=knock;
                if(r.State==Beat.Push && stroke>r.Duration*.54f && r.Stroke<=r.Duration*.54f)
                    clip=r.Attempts<3?latch:r.Attempts==3?knock:impact;
                if(clip)houseAudio.PlayOneShot(clip,.47f);
                float phase=r.State==Beat.Climb?r.StairIndex:r.Stride*2;
                bool land=r.State==Beat.Enter
                    ?At(.35f)||At(.73f)||At(1.05f)||At(1.46f)||At(2.47f)||At(2.94f)
                    :Mathf.Floor(lastFoot)!=Mathf.Floor(phase) && Mathf.Abs(r.Speed)>.1f;
                if(land)sound.DayStep(houseAudio);
                lastFoot=phase;
            }
            houseStage.Render(r,dt);
        }
#if UNITY_EDITOR
        public void ReviewFinale(int slot=23){saving=false;BeginFinale(slot);}
        // The campaign review steps synchronously while keeping its isolated save profile.
        public void HouseStep(float dt,HouseInput k)=>FinaleFrame(dt,k,true);
        public Vector2 HousePoint(int i)=>finalePanel.Point(i);
        public HouseInput ReadHouse()=>finalePanel.Read(Finale);
#endif
    }
}
