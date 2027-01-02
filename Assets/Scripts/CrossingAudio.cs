using UnityEngine;
using static UnityEngine.Mathf;
using C=ClockOut.CrossingRun.Cue;

namespace ClockOut
{
    sealed partial class CrossingStage
    {
        // A single shoe, environmental, hardware and voice channel. No PlayOneShot pile-up.
        readonly AudioSource[] voices=new AudioSource[5];
        readonly AudioClip[] clips=new AudioClip[(int)C.PackStep+1];
        readonly float[] gain=new float[5];
        readonly FootstepSet feet=new();
        float listener,dripTime;
        void PrepareSound()
        {
            for(int i=0;i<voices.Length;i++)
            {
                var v=voices[i]=root.AddComponent<AudioSource>();v.playOnAwake=false;v.priority=130;
            }
            AudioClip Sample(string name)=>Resources.Load<AudioClip>("Workday/"+name);
            clips[(int)C.Handle]=clips[(int)C.Lock]=clips[(int)C.Latch]=Sample("Latch");
            clips[(int)C.Crack]=Sample("Knock");clips[(int)C.Shatter]=Sample("Glass");
            clips[(int)C.Slam]=Sample("Impact");clips[(int)C.Snarl]=Sample("Growl");
            // Original non-musical one-shots. Short material resonances, air and water.
            var rng=new System.Random(123);const int hz=24000;
            foreach(var cue in new[]{C.Metal,C.Splash,C.Chime,C.Tap,C.Wind,C.Scuff})
            {
                int length=(int)(hz*(cue==C.Wind?1.3f:cue==C.Chime?.78f:.38f));
                float[] pcm=new float[length];float filtered=0;
                for(int j=0;j<pcm.Length;j++)
                {
                    float t=j/(float)hz,n=(float)rng.NextDouble()*2-1;
                    filtered+=(n-filtered)*(cue==C.Wind?.036f:.26f);
                    float ping=Sin(t*2954)*.31f+Sin(t*4177)*.18f;
                    float impact=Sin(t*609)*.47f+Sin(t*1643)*.23f+filtered*.64f;
                    float wave=cue switch {
                        C.Chime=>ping*Exp(-4*t),C.Tap=>ping*Exp(-21*t),
                        C.Metal=>impact*Exp(-19*t)+ping*.24f*Exp(-8*t),
                        C.Wind=>filtered*2*Sin(PI*j/length),C.Scuff=>filtered*Exp(-10*t),
                        _=>(filtered*1.4f+.23f*Sin(t*(2100+3900*t)))*Exp(-11*t)};
                    pcm[j]=Clamp(wave,-.9f,.9f)*Min(1,t*420)*Min(1,(length-j)/400f);
                }
                var clip=clips[(int)cue]=AudioClip.Create("Bridge "+cue,length,1,hz,false);
                clip.SetData(pcm,0);
            }
        }
        public void Sound(C cue,float x)
        {
            int channel=cue switch {C.Step or C.QuietStep or C.Metal or C.Splash or C.Scuff=>0,C.Snarl=>1,C.PackStep or C.Wind or C.Tap=>2,C.Chime=>3,_=>4};
            if(channel==0 && Abs(x-listener)>1)channel=2;
            var v=voices[channel];
            v.clip=cue is C.Step or C.QuietStep or C.PackStep?feet.Next(cue==C.PackStep):clips[(int)cue];
            v.panStereo=Clamp((x-listener)/9,-.64f,.64f);
            float volume=cue switch
            {
                C.QuietStep=>.05f,C.Step=>.16f,C.PackStep=>.15f,
                C.Splash=>.018f,C.Scuff=>.052f,C.Metal=>.075f,
                _=>channel==2?.12f:channel==3?.25f:.24f
            };
            gain[channel]=volume*Clamp(1-Abs(x-listener)*.05f,.58f,1);
            v.volume=gain[channel]*settings.effects*.1f;
            v.pitch=cue==C.Handle?.83f:cue==C.Lock?.92f:1;
            if(v.clip)v.Play();
        }
        void Mix(CrossingRun r,float dt)
        {
            listener=r.X;
            for(int i=0;i<voices.Length;i++)voices[i].volume=gain[i]*settings.effects*.1f;
            if(!r.Inside && !r.OnRun && (dripTime-=dt)<0){Sound(C.Splash,listener+2);dripTime=5+.6f*Sin(r.Time);}
        }
        public void Reset(){foreach(var v in voices)v.Stop();rain=0;dripTime=3;}
        public void Pause(bool pause)
        {
            view.enabled=!pause;
            if(pause)foreach(var c in cams)c.enabled=false;
            foreach(var v in voices)if(pause)v.Pause();else v.UnPause();
        }
        void ReleaseSound()
        {
            foreach(var c in new[]{C.Metal,C.Splash,C.Chime,C.Tap,C.Wind,C.Scuff})Object.Destroy(clips[(int)c]);
        }
    }
}
