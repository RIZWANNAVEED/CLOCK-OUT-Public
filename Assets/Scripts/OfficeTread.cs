using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    // Keep the occlusion under the sole and the ripple at the point of impact.
    // Each foot reuses its two renderers. No particles or allocations per contact.
    internal sealed class OfficeTread
    {
        const float Floor = -3.115f;
        readonly SpriteRenderer shade, ripple;
        readonly Vector2 size;
        float age = 1;
        Vector3 hit;
        Color tint;

        public OfficeTread(Transform parent, string side, SpriteRenderer ground, Sprite quad, Material water)
        {
            shade = Child(" sole");
            shade.sprite = ground.sprite;
            shade.sharedMaterial = ground.sharedMaterial;
            shade.sortingOrder = ground.sortingOrder;
            size = shade.sprite.bounds.size;
            ripple = Child(" ripple");
            ripple.sprite = quad;
            ripple.sharedMaterial = water;
            ripple.sortingOrder = ground.sortingOrder - 1;
            ripple.enabled = false;

            SpriteRenderer Child(string suffix)
            {
                string name = side + suffix;
                var existing = parent.Find(name);
                if (existing) return existing.GetComponent<SpriteRenderer>();
                var renderer = new GameObject(name, typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                renderer.transform.SetParent(parent, false);
                return renderer;
            }
        }

        public void Hide()
        {
            shade.enabled = ripple.enabled = false;
            age = 1;
        }

        public void Place(float dt, float root, float facing, (Vector2 ankle, float pitch) shoe,
            float sole, bool landed, float run, bool engineering)
        {
            float roll = InverseLerp(0, 33, -shoe.pitch);
            float x = Sign(facing) * shoe.ankle.x + facing * (.082f + .087f * roll);
            float gap = Max(0, shoe.ankle.y - sole - .12f * roll);
            float load = 1 - SmoothStep(0, 1, gap / .244f);
            shade.enabled = load > .005f;
            if (shade.enabled)
            {
                shade.transform.localPosition = new Vector3(x, .001f, 0);
                shade.transform.localScale = new Vector3((.59f + gap - .13f * roll) / size.x,
                    (.095f + .55f * gap) / size.y, 1);
                shade.color = new Color(.002f, .004f, .006f, .91f * load);
            }

            age = dt == 0 ? 1 : Min(1, age + dt / .52f);
            if (landed)
            {
                float location = x + root;
                float local = engineering ? location - OfficeEncounter.BayAt(location) * OfficeEncounter.Span : location;
                // Most water has pooled by the glass. Keep the open space below the desks dry.
                if ((local > .25f && local < 4.7f) || local > 5.96f || local < -5.5f)
                {
                    hit = new Vector3(location, Floor - .015f, 0);
                    tint = local > 5.96f ? new Color(.17f,.50f,.32f) :
                        local < -5.5f ? new Color(.53f,.35f,.17f) : new Color(.27f,.54f,.73f);
                    float radius = Lerp(.50f, .78f, run);
                    var quad = ripple.sprite.bounds.size;
                    ripple.transform.localScale = new Vector3(2 * radius / quad.x, .37f * radius / quad.y, 1);
                    age = 0;
                }
            }
            ripple.enabled = age < 1;
            if (ripple.enabled)
            {
                ripple.transform.position = hit;
                tint.a = age;
                ripple.color = tint;
            }
        }
    }
}
