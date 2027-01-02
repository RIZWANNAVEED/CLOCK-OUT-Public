using UnityEngine;

namespace ClockOut
{
    // Short, mono shoe contacts shared by the campaign. Infected use the two duller takes.
    sealed class FootstepSet
    {
        readonly AudioClip[] clips=new AudioClip[5];
        int player,infected;
        public FootstepSet()
        {
            for(int i=0;i<clips.Length;i++)clips[i]=Resources.Load<AudioClip>("Workday/TileFoot"+i);
        }
        public AudioClip Next(bool walker=false)
        {
            int i=walker?3+infected:player;
            if(walker)infected=1-infected;
            else player=(player+1)%3;
            return clips[i];
        }
        public void Play(AudioSource source,float gain,bool walker=false)
        {
            var clip=Next(walker);
            if(clip)source.PlayOneShot(clip,gain);
        }
    }

    // Tile foley follows the rig contacts. Alert and attack cues use the game clock.
    public sealed class OfficeSound
    {
        const int Rate = 22050;
        const float RainVolume = .075f;
        readonly AudioSource ring, room, steps, heart, music;
        public bool HasMusic => music.clip != null;
        float level = 1;
        readonly AudioClip drag, latch;
        readonly AudioClip snarl, grab, bite, fall;
        bool chasing;
        readonly FootstepSet feet=new();
        float nextScuff;

        public OfficeSound(GameObject owner)
        {
            room = owner.AddComponent<AudioSource>();
            ring = owner.AddComponent<AudioSource>();
            steps = owner.AddComponent<AudioSource>();
            heart = owner.AddComponent<AudioSource>();
            music = owner.AddComponent<AudioSource>();
            music.loop = true;
            music.clip = Resources.Load<AudioClip>("OvertimeMusic");
            if (music.clip) music.Play();
            var random = new System.Random(1147);
            float Noise() => (float)random.NextDouble() * 2 - 1;
            float low = 0;
            float rain = 0;
            room.clip = Clip("Window rain", 6, t =>
            {
                // Two low-pass stages soften the hiss. Taper only the noise at the loop seam.
                low += .14f * (Noise() - low);
                rain += .18f * (low - rain);
                float edge = Mathf.Clamp01(Mathf.Min(t, 6 - t) * 80);
                return .43f * rain * edge;
            });
            room.volume = RainVolume;
            room.loop = true;
            room.Play();
            // A quiet two-part beat under the rain. It is private to Ayaan and cannot alert the guard.
            float Thump(float t, float frequency) => t < 0 ? 0 :
                Mathf.Clamp01(t * 150) * Mathf.Exp(-26 * t) * (Wave(frequency,t) + .23f * Wave(frequency*2,t));
            heart.clip = Clip("Pulse", .69f, t => .86f * Thump(t, 87) + .58f * Thump(t - .158f, 104));
            heart.loop = true;
            heart.volume = 0;
            heart.Play();
            ring.clip = Clip("Desk extension", 1.5f, t =>
            {
                float hit = t % .36f;
                if (t >= .72f) return 0;
                float envelope = Mathf.Clamp01(hit * 105) * Mathf.Clamp01((.275f - hit) * 55);
                return envelope * (.32f * Wave(852, t) + .29f * Wave(1164, t)) * (.8f + .2f * Wave(24, t));
            });
            ring.volume = .42f;
            ring.panStereo = -.55f;
            ring.loop = true;
            drag = Clip("Scuff", .36f, t => (.44f * lowPass(Noise()) + .37f * Wave(73, t)) * Mathf.Exp(-10 * t));
            latch = Clip("Fire door", 1.42f, t =>
            {
                float u = t - OfficeDoor.ReleaseTime;
                if (u < 0) return 0;
                float knock = (.41f * Noise() + .36f * Wave(114, u)) * Mathf.Exp(-22 * u);
                float spring = .12f * Wave(189 - 45*u, u) * Mathf.Sin(Mathf.Min(1, u/OfficeDoor.SwingTime)*Mathf.PI);
                return knock + spring + .58f * Thump(u - OfficeDoor.SwingTime, 76);
            });
            // Rough, irregular vocal pulse under a rush of breath, followed by short
            // cloth and impact layers. Cue them from the animation clock.
            float phase = 0;
            snarl = Clip("Walker rush", .78f, t =>
            {
                phase += (89 + 18 * Wave(3.8f, t) + 6 * Wave(22, t) - 25 * t) / Rate;
                float voice = Wave(1, phase) + .56f * Wave(2, phase) + .38f * Wave(5, phase);
                return Mathf.Min(1, t * 20) * Mathf.Clamp01((.78f - t) * 2.5f) *
                    (.27f * voice + (.41f + .25f * Wave(1, phase)) * lowPass(Noise()));
            });
            grab = Clip("Sleeve and shoulder", .43f, t => .46f * Thump(t, 95) +
                .58f * lowPass(Noise()) * Mathf.Sin(t * 7.3f) * Mathf.Exp(-4 * t));
            bite = Clip("Jaw impact", .55f, t => .64f * Thump(t, 82) + .33f * Thump(t - .055f, 167) +
                (.21f * Noise() + .5f * lowPass(Noise())) * Mathf.Exp(-17 * t) +
                .18f * Wave(283 - 118 * t, t) * Mathf.Clamp01(t * 13) * Mathf.Exp(-6 * t));
            fall = Clip("Knee on tile", .32f, t => .65f * Thump(t, 71) +
                .35f * Thump(t - .07f, 118) + .37f * lowPass(Noise()) * Mathf.Exp(-14 * t));
            float lowPass(float n) => low += .26f * (n - low);
        }

        static float Wave(float hz, float t) => Mathf.Sin(2 * Mathf.PI * hz * t);

        static AudioClip Clip(string name, float duration, System.Func<float, float> sample)
        {
            var data = new float[Mathf.RoundToInt(Rate * duration)];
            for (int i = 0; i < data.Length; i++) data[i] = sample((float)i / Rate);
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void Apply(ShiftProfile profile)
        {
            level = profile.effects * .1f;
            music.volume = profile.music * .1f * houseGain;
            room.volume = RainVolume * level;
            ring.volume = .42f * level;
            steps.volume = level;
        }

        float houseGain=1;
        public void HouseMix(float gain,ShiftProfile profile)
        {
            houseGain=gain;
            music.volume=profile.music*.1f*gain;
        }
        public void HouseRain(float gain,float dt)
        {
            if(room)room.volume=Mathf.MoveTowards(room.volume,RainVolume*level*gain,dt*.077f);
        }

        public void DayStep(AudioSource source) => feet.Play(source,.16f);
        public void WalkerStep(AudioSource source) => feet.Play(source,.15f,true);

        public void Morning(bool active)
        {
            room.mute = active;
            music.mute = active;
            Hold(active);
        }

        public void Hold(bool pause)
        {
            if (pause) { steps.Pause(); ring.Pause(); heart.Pause(); }
            else { steps.UnPause(); ring.UnPause(); heart.UnPause(); }
        }

        public void EndTitle()
        {
            steps.Stop();
            ring.Stop();
            heart.volume = 0;
            heart.UnPause();
            chasing = false;
        }

        public void Update(OfficeEncounter game, bool footfall, float scuff, float fear)
        {
            bool playing = game.Outcome == OfficeEncounter.Result.Playing;
            if (game.Elapsed == 0){steps.Stop();nextScuff=0;}
            bool lobby=game.Lobby || game.InLiftArea && game.Floor==null && game.Parking==null;
            float tension = Mathf.InverseLerp(.47f, 1, fear);
            heart.volume = playing ? (lobby?.13f:.29f) * tension * tension * level : 0;
            heart.pitch = Mathf.Lerp(.9f, 1.36f, tension);
            if (game.Ringing && playing && !ring.isPlaying) ring.Play();
            if ((!game.Ringing || !playing) && ring.isPlaying) ring.Stop();
            if (game.Chase && !chasing) steps.PlayOneShot(snarl,lobby?.24f:.51f);
            chasing = game.Chase;
            if (!playing)
            {
                if (game.Departing) steps.PlayOneShot(latch, .4f);
                else steps.PlayOneShot(grab, .68f);
                return;
            }
            if(footfall)feet.Play(steps,game.Crouch>.5f?.048f:game.Running?.22f:.16f);
            // PoseWalkers supplies the closest audible contact. Limit only crowd sound,
            // keeping the player's timing and the simulation's hearing rules independent.
            if(scuff>0 && game.Elapsed>=nextScuff)
            {
                nextScuff=game.Elapsed+(game.Chase?.19f:.26f);
                feet.Play(steps,scuff*(footfall?.18f:.32f),true);
            }
        }

        public void Struggle(OfficeEncounter game, float previous, float current)
        {
            bool Crossed(float time) => previous < time && current >= time;
            if (Crossed(game.BiteAt)) steps.PlayOneShot(bite, .81f);
            if (Crossed(game.BiteAt + .24f)) steps.PlayOneShot(drag, .55f);
            if (Crossed(game.BiteAt + .93f)) steps.PlayOneShot(fall, .64f);
        }

        public void Release()
        {
            foreach (var clip in new[] {room.clip, ring.clip, heart.clip, drag, latch, snarl, grab, bite, fall})
                Object.Destroy(clip);
        }
    }
}
