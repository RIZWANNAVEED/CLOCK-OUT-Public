using static UnityEngine.Mathf;

namespace ClockOut
{
    // One continuous stance and one continuous swing per stride. Once a toe
    // lifts, slowing down cannot replant it behind the pelvis.
    internal struct OfficeFoot
    {
        float anchor, previous, takeoff, releaseX, reach;
        bool swinging, first;
        public bool Planted { get; private set; }
        public float Swing { get; private set; }
        public float Pitch { get; private set; }
        public float Offset { get; private set; }

        public void Advance(float phase, float distance, float stride, float root,
            float rest, float run, bool starting, bool walker)
        {
            float target = walker ? .392f : .408f;
            float step = distance / stride;
            if (starting)
            {
                first = true;
                anchor = root - distance + rest;
                reach = rest;
                swinging = rest < 0;
                if (swinging)
                {
                    takeoff = Max(0,phase - step);
                    releaseX = rest;
                }
            }
            if (phase < previous && !starting)
            {
                // Contact may fall between updates. Subtract exactly the distance
                // travelled since that instant, including during a speed change.
                first = swinging = false;
                reach = target;
                anchor = root + reach - phase * stride;
            }
            previous = phase;
            float x = anchor - root;
            float trailing = walker ? -.435f : -.431f;
            if (!swinging && (x <= trailing || phase >= .61f))
            {
                float extra = Max((trailing - x) / stride, phase - .61f);
                takeoff = phase - Clamp(extra, 0, step);
                releaseX = x + (phase - takeoff) * stride;
                swinging = true;
            }
            Swing = swinging ? InverseLerp(takeoff, 1, phase) : 0;
            if (swinging)
            {
                float advance = SmoothStep(0, 1, Swing);
                // The heel moves backwards just before it touches down.
                bool pushOff = first && releaseX > -.2f;
                float roll = pushOff ? Lerp(.098f, .047f, advance) : .047f;
                float swingX = Lerp(releaseX, target, advance) - roll * Sin(2 * PI * Swing);
                // On the first push the toe stays over the starting tile while
                // the ankle rolls up. Transfer to the forward arc after lift-off.
                x = pushOff ? Lerp(x, swingX, SmoothStep(0, 1, (Swing - .06f) / .32f)) : swingX;
            }
            float heel = first ? 0 : 1 - SmoothStep(0, 1, (reach - x) / .124f);
            float toe = SmoothStep(0, 1, (trailing + .162f - x) / .162f);
            if (swinging)
            {
                heel = SmoothStep(0, 1, (Swing - .69f) / .31f);
                toe = (first && releaseX > -.2f ? SmoothStep(0, 1, Swing / .23f) : 1)
                    * (1 - SmoothStep(0, 1, Swing / .69f));
            }
            Pitch = heel * 10 - toe * Lerp(22, 41, run);
            Planted = !swinging && heel <= 0 && toe <= 0;
            Offset = x;
        }
    }
}
