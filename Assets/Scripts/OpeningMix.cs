using UnityEngine;
using System.Collections.Generic;

namespace ClockOut
{
    // All times are seconds from the last shot of Scene 02. No wall-clock, network or OS calls.
    [System.Serializable]
    sealed class PrologueTiming
    {
        public float afternoon,golden,closing,dusk,night,exhaustion,wake,calls,outside,broadcast,hide,chapter,end;
        public float[] cues;
        public static PrologueTiming Read()=>JsonUtility.FromJson<PrologueTiming>(
            Resources.Load<TextAsset>("Workday/Timeline").text);
    }

    sealed partial class PromiseScene
    {
        PrologueTiming plan;
        AudioSource foley,air,breath;
        readonly Dictionary<string,AudioClip> sounds=new();
        readonly string[] eventNames={"Typing","Departure","Typing","Typing","Siren",null,"Calling",
            "Disconnect","Calling","Disconnect","Running","Bang","Scream","Growl","Glass","Burst",null,
            "Disconnect","Steps","Growl","Steps","Impact","Roll","Steps","Growl"};
        readonly float[] levels={.44f,.54f,.42f,.33f,.72f,.73f,.29f,.34f,.29f,.37f,.31f,.91f,.51f,
            .53f,.75f,.89f,.74f,.56f,.49f,.27f,.68f,.99f,.48f,.76f,.48f};
        float gain;
        int nextCue;
        AudioClip Clip(string name)
        {
            if(!sounds.TryGetValue(name,out var clip))
            {
                clip=Resources.Load<AudioClip>("Workday/"+name);
                if(!clip)throw new System.InvalidOperationException("Missing intro clip "+name);
                sounds.Add(name,clip);
            }
            return clip;
        }
        AudioSource Channel()
        {
            var s=root.gameObject.AddComponent<AudioSource>();
            s.playOnAwake=false;
            s.volume=gain;
            return s;
        }
        void PrepareOutbreak()
        {
            plan=PrologueTiming.Read();
            gain=preferences.effects*.1f;
            foley=Channel();
            air=Channel();
            breath=Channel();
            if(plan.cues.Length!=eventNames.Length)throw new System.InvalidOperationException("Intro cues");
            BuildNightUI();
        }
        void Cue(string key,float volume)=>foley.PlayOneShot(Clip(key),volume);

        void Mix(float t)
        {
            if(!air.clip)
            {
                air.loop=breath.loop=true;
                air.clip=Clip("Air");
                breath.clip=Clip("Breath");
                air.Play();
            }
            if(t>=plan.wake+.44f && !breath.isPlaying)breath.Play();
            while(nextCue<plan.cues.Length && t>=plan.cues[nextCue])
            {
                if(eventNames[nextCue]!=null && t-plan.cues[nextCue]<.25f)Cue(eventNames[nextCue],levels[nextCue]);
                nextCue++;
            }
            track.volume=gain*.82f*(1-Ease(t,plan.closing,plan.dusk+1));
            air.volume=gain*.058f*Ease(t,plan.closing,plan.night)*(1-Ease(t,plan.wake-3,plan.wake-.65f));
            breath.volume=gain*(.19f+.11f*Ease(t,plan.calls,plan.outside)+.19f*Ease(t,plan.broadcast+10,plan.hide))
                *(1-Ease(t,plan.chapter,plan.end));
        }
        void PauseMix(bool held)
        {
            if(!foley)return;
            if(held){foley.Pause();air.Pause();breath.Pause();}
            else {foley.UnPause();air.UnPause();breath.UnPause();}
        }
        void ReleaseMix()
        {
            if(!foley)return;
            foley.Stop();air.Stop();breath.Stop();
            air.clip=breath.clip=null;
            foreach(var clip in sounds.Values)if(clip)Resources.UnloadAsset(clip);
        }
    }
}
