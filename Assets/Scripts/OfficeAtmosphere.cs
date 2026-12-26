using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace ClockOut
{
    public sealed class OfficeAtmosphere : MonoBehaviour
    {
        [SerializeField] Light2D emergency, monitor, lamp;
        // Only Overtime has a live encounter and these additional cues.
        [SerializeField] Light2D handset;
        [SerializeField] SpriteRenderer beacon, threshold, telephone;
        [SerializeField] OfficeFraming framing;
        [SerializeField] SpriteRenderer centreTube;
        [SerializeField] Light2D window;
        [SerializeField] SpriteRenderer clouds, glimmer;
        public float StormLevel { get; private set; }
        public bool ReduceFlashes { get; set; }
        static readonly int StormId = Shader.PropertyToID("_OfficeStorm");

        void OnDisable() => Shader.SetGlobalFloat(StormId, 0);
        float windowLevel;
        float red, blue, amber, ring, exit;
        int callingBay;

        public float DeskIntensity(int bay) => amber * (1f + (bay == callingBay ? .45f * ring : 0));

        void Awake()
        {
            red = emergency.intensity;
            blue = monitor.intensity;
            amber = lamp.intensity;
            if (window) windowLevel = window.intensity;
        }

        static void Opacity(SpriteRenderer sprite, float level)
        {
            Color tint = sprite.color;
            tint.a = level;
            sprite.color = tint;
        }

        public void Present(OfficeEncounter game, CharacterMotion player, float dt)
        {
            framing.FrameCover(game.Cover, dt);
            framing.Track(game, dt);
            float age = 8 - game.Cooldown;
            bool calling = game.Ringing && game.Outcome == OfficeEncounter.Result.Playing;
            callingBay = game.CallingBay;
            // The desk telephone sounds twice in each 1.5 second period.
            float pair = age % 1.5f;
            float hit = pair % .36f;
            ring = calling && pair < .72f ? Mathf.Clamp01((.32f - hit) * 12) : 0;
            Opacity(telephone, .08f + .60f * ring);
            float raise = player.ReachPhone;
            handset.enabled = calling && game.Hidden && raise > .01f;
            handset.intensity = 1.35f * raise;
            handset.transform.localPosition = player.PhonePosition;
            exit = dt == 0 ? 0 : Mathf.MoveTowards(exit, game.AtDoor ? 1 : 0, dt * 2.5f);
            Opacity(threshold, .58f + .36f * exit);
            // Low, uneven fluorescent hum in the middle bay. Never switch the light off.
            float fluctuation = Mathf.PerlinNoise(.86f * game.Elapsed, 1.2f);
            Opacity(centreTube, .30f + .22f * fluctuation);
            StormLevel = ReduceFlashes ? 0 : OfficeStorm.Light(game.Elapsed);
            Shader.SetGlobalFloat(StormId, StormLevel);
            Opacity(clouds, StormLevel);
            glimmer.enabled = StormLevel > .002f;
            Opacity(glimmer, StormLevel);
            window.intensity = windowLevel * (.85f + .35f * fluctuation + .74f * StormLevel);
        }

        public void Finish(OfficeEncounter game, float age, float opening)
        {
            ring = 0;
            handset.enabled = false;
            // Let a strike finish if a result interrupts the weather cycle.
            float residual = StormLevel * (1 - Mathf.SmoothStep(0, 1, age / .5f));
            Shader.SetGlobalFloat(StormId, residual);
            Opacity(clouds, residual);
            Opacity(glimmer, residual);
            window.intensity = windowLevel * (1 + .74f * residual);
            bool won = game.Departing;
            if (won) framing.Finish(game.ExitX, Mathf.SmoothStep(0, 1, age / 1.55f));
            else framing.Capture(game, age);
            if (won) Opacity(threshold, .84f * (1 - opening));
        }

        void LateUpdate()
        {
            float t = Time.time;
            float pulse = .5f + .5f * Mathf.Cos(t * 2.35f);
            emergency.intensity = red * (.65f + .45f * pulse * pulse);
            if (beacon) Opacity(beacon, .13f + .34f * pulse * pulse);
            monitor.intensity = blue * (.93f + .13f * Mathf.PerlinNoise(t * 3f, 5f));
            lamp.intensity = DeskIntensity(0);
        }
    }
}
