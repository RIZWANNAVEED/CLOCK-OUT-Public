using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace ClockOut.Editor
{
    // Validate the actual joint transforms and materials. The legacy body sprite is an Edit mode preview.
    internal sealed class RigReview
    {
        readonly CharacterMotion actor;
        readonly Transform body, shin, sleeve, wrist;
        readonly SpriteRenderer head;
        readonly HashSet<int> angles = new();
        readonly HashSet<string> faces = new();
        readonly HashSet<string> shirts = new();
        readonly SpriteRenderer chest;
        readonly bool enemy;
        readonly Transform[] shoes;
        readonly bool[] planted = new bool[2];
        readonly float[] last = new float[2];
        readonly float[] height = new float[2];
        float lastRoot;
        float stopShift;
        int comparisons;
        float drift, lastYaw;
        bool tracking;
        bool raised, alarm, looked, reached;
        bool listened, inspected, scanned, splashed;
        readonly SpriteRenderer[] ripples;

        public RigReview(string name, bool isWalker)
        {
            enemy = isWalker;
            actor = GameObject.Find(name).GetComponent<CharacterMotion>();
            body = actor.transform.Find("Body");
            if (body.childCount != 12 || body.GetComponent<SpriteRenderer>().enabled)
                throw new InvalidOperationException("Incomplete rig on " + name);
            head = body.Find("Head").GetComponent<SpriteRenderer>();
            chest = body.Find("Spine").GetComponent<SpriteRenderer>();
            shin = body.Find("NearShin");
            sleeve = body.Find("NearElbow");
            wrist = body.Find("NearWrist");
            shoes = new[] { body.Find("NearShoe"), body.Find("FarShoe") };
            ripples = new[] { actor.transform.Find("Near ripple").GetComponent<SpriteRenderer>(),
                actor.transform.Find("Far ripple").GetComponent<SpriteRenderer>() };
            foreach (var part in body.GetComponentsInChildren<SpriteRenderer>())
            {
                if (part.transform == body) continue;
                if (!part.sprite || !part.enabled || !part.sharedMaterial || !part.sharedMaterial.shader.isSupported)
                    throw new InvalidOperationException("Missing rig part " + part.name);
            }
        }

        public string Summary => $"{actor.name} {angles.Count} knee angles, {comparisons} stance checks, {drift:F5} max drift, {stopShift:F4} near-floor stop shift";

        // Run synchronously before the replay resets the scene. Track each
        // shoe by name even when the two legs cross in screen space.
        public int CheckSprintTurns()
        {
            int cases = 0;
            foreach (int hz in new[] { 24, 30, 60, 120 })
            foreach (bool interrupt in new[] { false, true })
            for (int start = 0; start < hz; start++)
            {
                var trial = new OfficeEncounter();
                float dt = 1f / hz;
                actor.Pose(trial, 0, 0);
                for (int frame = -start - 3; frame < hz * .36f; frame++)
                {
                    Vector3 near = shoes[0].position, far = shoes[1].position;
                    float x = trial.Player;
                    int direction = frame < 0 || (interrupt && frame > hz * .085f) ? -1 : 1;
                    trial.Tick(dt, direction, true, false, false);
                    actor.Pose(trial, trial.Player - x, dt);
                    if (frame < 0) continue;
                    float step = Mathf.Max(Vector3.Distance(near, shoes[0].position),
                        Vector3.Distance(far, shoes[1].position));
                    if (!float.IsFinite(step) || step > 11 * dt)
                        throw new InvalidOperationException($"Shoe jumped {step:F3} in turn at {hz} Hz, start {start}, frame {frame}");
                }
                if (actor.FacingAngle != trial.Look)
                    throw new InvalidOperationException($"Incomplete turn at {hz} Hz");
                cases++;
            }
            return cases;
        }

        public void Observe(OfficeEncounter game)
        {
            if (game.Outcome != OfficeEncounter.Result.Playing)
            {
                tracking = false;
                planted[0] = planted[1] = false;
                return;
            }
            float maxTurn = 2 * Time.deltaTime / (enemy ? .24f : .19f);
            bool stopped = tracking && lastRoot == actor.transform.position.x && lastYaw == actor.FacingAngle &&
                Mathf.Abs(lastYaw) == 1 && (enemy || game.Cover == 0);
            lastRoot = actor.transform.position.x;
            if (tracking && Mathf.Abs(actor.FacingAngle - lastYaw) > maxTurn + .0001f)
                throw new InvalidOperationException($"Abrupt reversal on {actor.name} from {lastYaw} to {actor.FacingAngle}");
            tracking = true;
            lastYaw = actor.FacingAngle;
            // Validate the section's wardrobe separately from the actual pose count.
            string View(string name)
            {
                if (!enemy) return name;
                string prefix = game.Records ? "Executive_" : game.Power ? "Service_" : "Walker_";
                if (!name.StartsWith(prefix, StringComparison.Ordinal))
                    throw new InvalidOperationException($"Expected {prefix} in {game.Section}, got {name}");
                return name.Substring(prefix.Length);
            }
            faces.Add(View(head.sprite.name));
            if (!enemy && (actor.FaceView > 3 || Mathf.Abs(actor.FaceView - actor.ChestView) > 1 ||
                head.sprite.name.EndsWith("_4")))
                throw new InvalidOperationException($"Excess head turn on {actor.name} with {head.sprite.name}");
            shirts.Add(View(chest.sprite.name));
            angles.Add(Mathf.RoundToInt(shin.localEulerAngles.z * 10));
            looked |= actor.LookingBack;
            listened |= actor.Listen > .86f && game.InvestigatingPhone;
            inspected |= actor.Inspect > .86f && Mathf.Abs(game.Walker - OfficeEncounter.Phone) < 1;
            scanned |= actor.SearchTurn > .92f && game.State == OfficeEncounter.Guard.Search;
            splashed |= actor.Impacts > 0 && (ripples[0].isVisible && ripples[0].enabled ||
                ripples[1].isVisible && ripples[1].enabled);
            alarm |= actor.Fear > .9f && game.State == OfficeEncounter.Guard.Chase;
            raised |= game.Hidden && game.Ringing && actor.ReachPhone > .95f &&
                wrist.GetComponent<SpriteRenderer>().sprite.name == "Ayaan_Action";
            reached |= game.State == OfficeEncounter.Guard.Chase &&
                Mathf.DeltaAngle(0,sleeve.localEulerAngles.z) > 55;
            for (int i = 0; i < shoes.Length; i++)
            {
                float x = shoes[i].position.x;
                float y = shoes[i].localPosition.y;
                if (stopped && Mathf.Max(y, height[i]) < .117f)
                    stopShift = Mathf.Max(stopShift, Mathf.Abs(x - last[i]));
                height[i] = y;
                bool stance = i == 0 ? actor.NearPlanted : actor.FarPlanted;
                if (stance && planted[i])
                {
                    comparisons++;
                    drift = Mathf.Max(drift, Mathf.Abs(x - last[i]));
                }
                last[i] = x;
                planted[i] = stance;
            }
        }

        public void Verify()
        {
            if (enemy && !(listened && inspected && scanned))
                throw new InvalidOperationException($"Listen {listened}, reach {inspected}, scan {scanned}");
            foreach (var renderer in new[] { head, ripples[0] })
                if (!splashed || ShaderUtil.ShaderHasError(renderer.sharedMaterial.shader) ||
                    !renderer.sharedMaterial.shader.isSupported)
                    throw new InvalidOperationException($"Check {actor.name} materials and foot contacts. Water {splashed}");
            if (angles.Count < 90 || comparisons < 60 || drift > .002f || stopShift > .035f || !looked || !alarm ||
                shirts.Count != 3 || (enemy ? !reached || !faces.SetEquals(new[]{"Profile","Turn","HeadFront","Snarl"}) ||
                    !shirts.SetEquals(new[]{"Chest","Quarter","Front"}) : !raised || faces.Count != 4))
                throw new InvalidOperationException($"{Summary}, faces {faces.Count}, torso views {shirts.Count}, glance {looked}, fear {alarm}, phone {raised}, reach {reached}");
        }

        public void Sample(OfficeEncounter game, Texture2D screen, Texture2D sheet, int cell, HashSet<int> sampled)
        {
            if (!head.isVisible) return;
            int phase = (int)(actor.StridePhase * 8);
            int row, col = phase;
            if (enemy)
            {
                if (game.State == OfficeEncounter.Guard.Search)
                {
                    row = 6;
                    col = Mathf.Clamp((int)((Mathf.DeltaAngle(0, sleeve.localEulerAngles.z) + 3) / 3f), 0, 7);
                }
                else row = game.State == OfficeEncounter.Guard.Chase ? 7 : 5;
            }
            else if (game.Cover > 0)
            {
                row = game.Ringing ? 4 : 3;
                col = Mathf.RoundToInt(7 * (game.Ringing ? actor.ReachPhone : game.Cover));
            }
            else if (game.Elapsed < 2.7f)
            {
                row = 0;
                col = head.sprite.name[^1] - '0';
            }
            else row = game.Running ? 2 : 1;
            if (!sampled.Add(row*8 + col)) return;
            var feet = Camera.main.WorldToScreenPoint(body.position);
            int x = Mathf.Clamp(Mathf.RoundToInt(feet.x) - cell/2, 0, screen.width - cell);
            int y = Mathf.Clamp(Mathf.RoundToInt(feet.y) - cell/20, 0, screen.height - cell);
            sheet.SetPixels(col * cell, (7-row) * cell, cell, cell, screen.GetPixels(x,y,cell,cell));
        }
    }
}
