using UnityEngine;
using static UnityEngine.Mathf;
using Joint = ClockOut.OfficeRig.Joint;
using Piece = ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    public sealed partial class CharacterMotion : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body, reflection, castShadow;
        [SerializeField] Sprite[] pieces;
        [SerializeField] Sprite[] turnArt;
        [SerializeField] Sprite tile;
        [SerializeField] Material water;
        OfficeTread nearTread, farTread;
        public int Impacts { get; private set; }
        [SerializeField] bool walker;
        OfficeRig rig;
        OfficeFoot nearFoot, farFoot;
        OfficePivot pivot;
        OfficeStop stop;
        WalkerAttention attention;
        public float Listen => attention.Listen;
        public float Inspect => attention.Reach;
        public float SearchTurn => attention.Scan;
        float glanceTime, twist, glanceWeight;
        public int FaceView { get; private set; }
        public int ChestView { get; private set; }
        public float FacingAngle => pivot.Yaw;
        float phase, travel, sprint, clock, breath, shock, lastStride, turn;
        float drive, shoulderLag, bob, alertAge;
        bool wasMoving, wasChased;
        int oldFacing;
        public float Fear { get; private set; }
        public float Inhale { get; private set; }
        public float HoldBreath { get; private set; }
        public float Flinch { get; private set; }
        public float ReachPhone { get; private set; }
        public Vector2 PhonePosition { get; private set; }
        public bool LookingBack { get; private set; }
        public bool NearPlanted { get; private set; }
        public bool FarPlanted { get; private set; }
        public float StridePhase => phase;
        public int StepCount { get; private set; }

        static float Ease(float t) => SmoothStep(0, 1, Clamp01(t));
        static Vector2 Rotate(float x, float y, float degrees)
        {
            float a = degrees * Deg2Rad;
            return new Vector2(x * Cos(a) - y * Sin(a), x * Sin(a) + y * Cos(a));
        }
        static float DownAngle(Vector2 delta) => Atan2(delta.x, -delta.y) * Rad2Deg;

        internal WalkerRole Role;
        public bool Pose(OfficeEncounter game, float travelled, float dt, float endAge = 0,
            OfficeEncounter.Patrol actor = null)
        {
            actor ??= walker ? game.Lead : game.Nearest;
            rig ??= new OfficeRig(walker, pieces, turnArt, body, reflection, castShadow);
            if(walker)rig.Dress(Role);
            if (nearTread == null && tile && water)
            {
                var ground = transform.Find("Floor Contact").GetComponent<SpriteRenderer>();
                nearTread = new OfficeTread(transform, "Near", ground, tile, water);
                farTread = new OfficeTread(transform, "Far", ground, tile, water);
                var color = ground.color;
                color.a = .54f;
                ground.color = color;
            }
            if (dt == 0)
            {
                transform.localScale = Vector3.one;
                rig.Depart(false);
                rig.Resist(false);
                if (!walker) SetFloorVisible(true);
            }
            if (!walker && !game.InLiftArea && game.Departing && endAge > 0)
            {
                nearTread?.Hide();
                farTread?.Hide();
                Depart(game, endAge);
                return false;
            }
            bool grapple = game.Captor != null && (!walker || actor == game.Captor);
            if (grapple && endAge > 0)
            {
                if(game.Engineering || game.Records || game.Power)
                {
                    var root=transform.position;
                    root.y=MoveTowards(root.y,-3.115f,dt*1.4f);
                    transform.position=root;
                }
                Grapple(game, dt, endAge);
                return false;
            }
            float x = walker ? actor.X : game.Player;
            int facing = walker ? actor.Facing : game.Look;
            bool chase = walker ? actor.State == OfficeEncounter.Guard.Chase : game.Chase;
            bool running = walker ? chase : game.Running;
            bool moving = Abs(travelled) > .00001f;
            float cover = walker ? 0 : Ease(game.Cover);
            bool cabin=!walker && game.Phase==OfficeEncounter.LiftPhase.Descend;
            if(cabin){cover=0;moving=false;chase=false;}
            if(!walker && game.Parking!=null)cover=.78f*game.Parking.Sit;
            float danger = 1 - InverseLerp(.65f, 5.5f, Abs(game.Player - actor.X));
            float targetFear = chase || game.Lobby && game.HasKey && game.SpillAge<2.6f ? 1 : .31f + .62f * danger;
            if(cabin)targetFear=game.Returned?.27f:game.Age<5?.35f:.70f;
            if (dt <= 0)
            {
                clock = phase = travel = sprint = breath = shock = turn = 0;
                wasMoving = wasChased = false;
                oldFacing = facing;
                glanceWeight = 0;
                glanceTime = twist = drive = shoulderLag = bob = 0;
                alertAge = 1;
                HoldBreath = 0;
                Fear = targetFear;
                StepCount = 0;
                Impacts = 0;
            }
            // Push a hiding player into the desk recess, leaving the patrol on the aisle plane.
            float recess=0;
            if(game.Engineering || game.Records || game.Power)
            {
                // The open knee space ends behind the front legs. Passing patrols
                // take the near aisle. Keep gameplay X and witnessed entry intact.
                if(!walker)recess=cover*.21f;
                else if(!chase)
                    recess=-.24f*Ease(game.Cover)*Ease(1-InverseLerp(.8f,2.6f,Abs(x-game.Player)));
            }
            transform.position = new Vector3(x, -3.115f+recess, 0);
            clock += dt;
            alertAge = chase && !wasChased ? 0 : alertAge + dt;
            wasChased = chase;
            shock = Ease(alertAge / .08f) * (1 - Ease((alertAge - .08f) / .4f));
            Fear = MoveTowards(Fear, targetFear, dt * (targetFear > Fear ? 3.7f : .47f));
            float close = 1 - InverseLerp(.86f, 2.6f, Abs(actor.X - game.Player));
            float brace = !walker && game.Hidden && !chase ? Ease(close) : 0;
            HoldBreath = MoveTowards(HoldBreath, brace, dt * (brace > HoldBreath ? 3.7f : 1.23f));
            Flinch = 0;
            breath += dt * (2.55f + 3.35f * Fear + .22f * Sin(clock * 2.1f)) * (1 - HoldBreath);
            Inhale = .5f - .5f * Cos(breath);
            if (oldFacing != facing)
            {
                travel = 0;
                wasMoving = false;
            }
            oldFacing = facing;
            pivot.Advance(facing, walker ? (chase ? .24f : .42f) : (game.Inside?.118f:cover > 0 || running ? .19f : .25f), dt, moving);
            stop.Advance(wasMoving && !moving, !wasMoving && moving, sprint, pivot, dt);
            travel = MoveTowards(travel, moving ? 1 : 0, dt / (moving ? .13f : .18f));
            sprint = MoveTowards(sprint, running && moving ? 1 : 0, dt / .19f);
            bool footfall = false;
            if (moving)
            {
                lastStride = walker ? Lerp(1.44f, 2.42f, sprint) : Lerp(1.62f, 2.64f, sprint);
                if(walker)lastStride*=WalkerCast.Stride(Role);
                else lastStride=Lerp(lastStride,1.04f,game.Crouch);
                if (!wasMoving) phase = stop.Lead > 0 ? .115f : .615f;
                float next = phase + Abs(travelled) / lastStride;
                footfall = phase < .5f && next >= .5f || next >= 1;
                phase = Repeat(next, 1);
                if (footfall) StepCount++;
                float distance = Abs(travelled);
                float rest = .162f * stop.Lead;
                nearFoot.Advance(phase, distance, lastStride, x * facing, rest, sprint, !wasMoving, walker);
                farFoot.Advance(Repeat(phase + .5f, 1), distance, lastStride, x * facing, -rest, sprint, !wasMoving, walker);
            }
            wasMoving = moving;
            float square = pivot.Frontal;
            rig.FoldKnee(cover > .73f);

            float weight = Ease(travel) * (1 - cover);
            var near = Foot(nearFoot, 1, cover, moving);
            var far = Foot(farFoot, -1, cover, moving);
            stop.Place(ref near, ref far);
            pivot.Feet(x, ref near, ref far);
            bool impact = footfall && !pivot.Active && weight > .85f;
            if (impact) Impacts++;
            float sole = walker ? .106f : .097f;
            nearTread?.Place(dt, x, pivot.Yaw, near, sole, impact && phase < .5f, sprint, game.Engineering);
            farTread?.Place(dt, x, pivot.Yaw, far, sole, impact && phase >= .5f, sprint, game.Engineering);
            bool striding = !pivot.Active && !stop.Settling && moving && cover == 0;
            NearPlanted = striding && nearFoot.Planted;
            FarPlanted = striding && farFoot.Planted;

            // The pelvis unloads before toe-off. The ribcage and wrists follow on
            // different time scales instead of snapping to a new gait at a reversal.
            float compression = Cos(4 * PI * (phase - .275f + .145f * sprint));
            float targetDrive = Cos(2 * PI * (phase - .025f)) * weight;
            drive = Lerp(drive, targetDrive, 1 - Exp(-27 * dt));
            shoulderLag = Lerp(shoulderLag, drive, 1 - Exp(-18 * dt));
            float lift = Lerp(.026f, -.052f, sprint) * compression + (walker ? .032f * drive : 0);
            bob = Lerp(bob, lift * weight, 1 - Exp(-29 * dt));
            float y = (walker ? 1.107f : 1.103f - .04f * Fear) + bob;
            if(cabin)y=1.145f;
            y -= .045f * Flinch;
            if(!walker)y-=.41f*game.Crouch*(1-cover);
            // Keep both feet planted as weight shifts into each shove.
            if(!walker && game.Phase==OfficeEncounter.LiftPhase.Defend)
                y-=(game.Hits%2==0?.044f:.023f)*game.Strike;
            float hipX = (-.043f * (1 - weight) - .06f * shock) * (1 - square);
            Vector2 hip = Vector2.Lerp(new Vector2(hipX, y), new Vector2(-.215f, .264f), cover);
            float length = walker ? .555f : .538f;
            hip.y = Min(hip.y, Min(HeightLimit(near.ankle), HeightLimit(far.ankle)));
            float HeightLimit(Vector2 ankle)
            {
                float dx = ankle.x - hip.x;
                float reach = length * 2 - .007f;
                return ankle.y + Sqrt(Max(0, reach * reach - dx * dx));
            }
            float fold = Ease((cover - .58f) / .42f);
            float shift = walker ? 0 : .062f * twist * (1 - weight) * (1 - square) * (1 - cover);
            var spread = Vector2.right * (.105f * square * pivot.HipSide - shift);
            Leg(hip + spread, near.ankle, near.pitch, length, true, fold);
            Leg(hip - spread, far.ankle, far.pitch, length, false, fold);
            UpperBody(game, actor, hip, drive, weight, cover, chase, dt);
            if (grapple) RememberImpact(hip, near, far);
            return footfall;
        }

        (Vector2 ankle, float pitch) Foot(OfficeFoot foot, int side, float cover, bool moving)
        {
            float sole = walker ? .106f : .097f;
            float x = side * stop.Lead * Lerp(.162f, .172f, cover);
            float pitch = -(side < 0 ? 19 : 2) * cover;
            float arc = 0;
            if (moving)
            {
                x = foot.Offset;
                pitch = foot.Pitch;
                float lift = Sin(PI * foot.Swing);
                arc = (walker ? Lerp(.095f, .248f, sprint) : Lerp(.118f, .344f, sprint)) * lift * lift;
                if (walker && side < 0)
                {
                    pitch *= .52f;
                    arc *= Lerp(.38f, .87f, sprint);
                }
            }
            // Roll around heel or toe instead of driving the tip through the tile.
            float pivot = pitch < 0 ? .239f : -.075f;
            var roll = new Vector2(pivot, 0) + Rotate(-pivot, sole, pitch);
            return (new Vector2(x, arc) + roll, pitch);
        }

        void Leg(Vector2 hip, Vector2 ankle, float pitch, float length, bool near, float fold)
        {
            Vector2 delta = ankle - hip;
            float bend = Sqrt(Max(0, length * length - delta.sqrMagnitude * .25f));
            Vector2 knee = hip + .5f * delta + Vector2.Perpendicular(delta).normalized * bend;
            float square = pivot.Frontal;
            knee = Vector2.Lerp(knee, (hip + ankle) * .5f + Vector2.right * (pivot.HipSide * (near ? .038f : -.038f)), square);
            // The knees open to either side in deep cover. Their projected lengths
            // shorten as they turn out of the side plane. Keep both heels anchored.
            float thigh = 1, shin = 1;
            if (fold > 0 || square > 0)
            {
                var seated = hip + (ankle.x > 0 ? new Vector2(.445f,.212f) : new Vector2(.394f,.284f));
                knee = Vector2.Lerp(knee, seated, fold);
                thigh = (knee - hip).magnitude / length;
                shin = (ankle - knee).magnitude / length;
            }
            Piece shoe = square > .72f ? Piece.ShoeFront : square > .19f ? Piece.ShoeQuarter : Piece.Shoe;
            rig.Place(near ? Joint.NearThigh : Joint.FarThigh, Piece.Thigh, hip, DownAngle(knee - hip), thigh);
            rig.Place(near ? Joint.NearShin : Joint.FarShin, Piece.Calf, knee, DownAngle(ankle - knee), shin);
            rig.Place(near ? Joint.NearShoe : Joint.FarShoe, shoe, ankle, pitch);
        }

        void UpperBody(OfficeEncounter game, OfficeEncounter.Patrol actor, Vector2 hip, float drive, float weight, float cover, bool chase, float dt)
        {
            float shiver = Sin(clock * 23) * .57f + Sin(clock * 31) * .43f;
            float caution=!walker && game.Engineering ? weight*(1-sprint)*(1-cover)*(1-game.Crouch):0;
            float tension = Fear * Fear;
            float check = Repeat(clock, 4.2f);
            float glance = Ease((check - .74f) / .17f) * Ease((1.88f - check) / .24f);
            bool behind = (actor.X - game.Player) * game.Look < 0;
            if (walker) attention.Advance(game, actor, dt);
            // Start the first frightened glance when he actually has a pursuer behind him.
            // Return his gaze to the escape route between shorter checks over the shoulder.
            glanceTime = behind && chase ? glanceTime + dt : 0;
            bool cabin=!walker && game.Phase==OfficeEncounter.LiftPhase.Descend;
            float rest=cabin?Ease(game.Age/.86f)*(game.Returned?1:1-Ease((game.Age-5)/.59f)):0;
            bool look = !game.Inside && !game.Gripping && !walker && behind && cover < .05f && (chase ? Repeat(glanceTime, 1.95f) < .59f : glance > .48f);
            float square = pivot.Frontal;
            // A look uses eyes, neck and ribcage together. The head can lead the
            // shirt by one illustrated angle. Never show the opposite profile.
            glanceWeight = MoveTowards(glanceWeight, look ? 1 : 0, dt / (look ? .34f : .28f));
            twist = MoveTowards(twist, Ease((glanceWeight - .13f) / .82f), dt * 4.8f);
            // With a foot in flight he only checks from the corner of his eye.
            // At rest he can shift his hips and open both shoulders.
            float shoulderTurn = twist * (1 - square) * (1 - .48f * weight);
            float open = square + shoulderTurn;
            rig.Face(pivot.Side, cover >= .93f, square + .67f * shoulderTurn);
            ChestView = open > .72f ? 2 : open > .16f ? 1 : 0;
            turn = walker ? 0 : Lerp((.71f - .18f * weight) * Ease(glanceWeight), .5f, square);
            FaceView = Clamp(RoundToInt(turn * 4), Max(0, ChestView - 1), ChestView + 1);
            turn = Min(turn, (ChestView + 1) * .25f);
            LookingBack = walker ? SearchTurn > .36f : glanceWeight > .76f && !pivot.Active;
            float age = 8 - game.Cooldown;
            // Lower the screen after dialing. The desk phone continues ringing on its own.
            ReachPhone = walker || !game.Ringing ? 0 :
                Ease(Min(age / .81f, (2.64f - age) / .73f)) * cover * (1 - HoldBreath);
            float inhale = Inhale * (walker ? .009f : .018f + .016f * Fear);
            float sway = Sin(4 * PI * phase) * weight;
            float lean = walker
                ? 23 + 5 * drive + 8 * sprint - 13 * SearchTurn - 9 * Listen +
                    7 * Inspect + 2 * Sin(clock * 2.6f)
                : Lerp(11 + 9 * Fear + 10 * sprint - 13 * shock + sway * 1.9f - 3 * Inhale, 51 - 1.7f * Inhale, cover);
            if(!walker)lean+=5*caution+20*game.Crouch*(1-cover)+game.Strike*(game.Phase==OfficeEncounter.LiftPhase.BasementButton?3:12);
            if(!walker && game.Gripping)lean+=game.Depth*(9+9*game.Effort);
            if(!walker && game.Parking!=null)lean+=game.Parking.PickReach*29;
            if(walker)lean+=WalkerCast.Posture(Role,phase,weight)*(1-square);
            if(walker)lean+=actor.Pound*18-actor.Windup*10-actor.Stumble*22;
            lean += 4 * Flinch + 6 * HoldBreath * cover;
            if (chase && !behind && !game.Inside)
            {
                float contact = 1 - InverseLerp(.85f, 1.6f, Abs(actor.X - game.Player));
                lean -= (walker ? 7 : 29) * Ease(contact) * (1 - cover);
            }
            if(cabin)
            {
                inhale=Inhale*.034f;
                lean=Lerp(7-Inhale*3,-5.5f+2.8f*Inhale,rest);
            }
            lean *= (1 - square) * (1 - .69f * shoulderTurn);
            Vector2 waist = hip + Rotate(0, walker ? .065f : .119f, -lean * .52f);
            waist.y += inhale * .42f;
            var jacket = ChestView == 2 ? Piece.Front :
                ChestView == 1 || SearchTurn > .55f ? Piece.Quarter : Piece.Chest;
            rig.Place(Joint.Spine, jacket, waist, -lean);
            Vector2 neck = waist + Rotate(.001f, walker ? .55f : .522f, -lean);
            neck.y += inhale * .43f - .014f * turn;
            // Keep the chin over the shirt opening when the jacket turns.
            neck += new Vector2(.062f, .043f) * SearchTurn;
            float gaze = walker ? -13 + 18 * Listen - 11 * Inspect + 17 * SearchTurn +
                6 * attention.Tilt + 8 * sprint + 4 * shoulderLag :
                -5 + 4 * Inhale + 5 * shock - 6 * glance + 3 * sway -
                23 * ReachPhone * (1 - Ease((age - 1.18f) / .49f));
            if (!walker)
            {
                neck.x -= .018f * turn * (1 - square);
                gaze = Lerp(gaze, 1.5f, turn) + 4 * Sin(PI * turn) - 12 * Flinch - 11 * HoldBreath * cover;
            }
            Piece head = walker ? (square > .72f || SearchTurn > .91f ? Piece.HeadFront :
                square > .14f || LookingBack ? Piece.Turn : Piece.Profile) :
                Piece.Fear + FaceView;
            if(cabin)
                gaze=Lerp(-10+4*Inhale,9+2*Inhale,Ease((game.Age-3.6f)/1.1f));
            rig.Place(Joint.Head, head, neck, gaze * (1 - square),
                expression: walker && chase && head == Piece.Profile ? openJaw : null);
            var socket = waist + Rotate(-.028f, walker ? .431f : .408f, -lean);
            socket.y += inhale * .72f + .04f * Flinch + .026f * HoldBreath * cover;
            socket.y -= .044f * shoulderTurn;
            Arm(false);
            Arm(true);

            void Arm(bool near)
            {
                float side = near ? 1 : -1;
                var shoulder = socket + new Vector2(-side * (.039f + .045f * drive + .077f * shoulderTurn + .085f * SearchTurn),
                    (near ? .034f : -.008f) * shoulderTurn);
                shoulder.x = Lerp(shoulder.x, waist.x - side * (walker ? .202f : .19f), open);
                float upper, lower;
                Piece forearm = near ? Piece.NearArm : Piece.FarArm;
                if (walker)
                {
                    float lift = Ease(sprint);
                    float drag = Sin(clock * 2.9f + side);
                    upper = 3 - 19 * drive * side + (near ? -9 : 9) + (near ? -8 : 14) * Listen;
                    lower = upper + 18 + 8 * drag + 15 * side * (drive - shoulderLag);
                    upper = Lerp(upper, near ? 53 : -12, Inspect);
                    lower = Lerp(lower, near ? 89 + 6 * drag : 6, Inspect);
                    upper += (near ? 27 : 5) * SearchTurn;
                    lower += (near ? 41 : 10) * SearchTurn + 7 * attention.Tilt;
                    upper = Lerp(upper, 58 - 22 * side * drive, lift);
                    lower = Lerp(lower, 86 - 13 * side * shoulderLag + 4 * drag, lift);
                    WalkerCast.Arms(Role,near,drive,ref upper,ref lower);
                    if(game.Lobby && actor.GrabWindup>0)
                    {
                        upper=Lerp(upper,79,actor.GrabWindup);
                        lower=Lerp(lower,96,actor.GrabWindup);
                    }
                    if(game.Phase==OfficeEncounter.LiftPhase.Defend || game.Phase==OfficeEncounter.LiftPhase.Closing)
                    {
                        float pressure=Sin(clock*3.8f+actor.X*3.1f+side);
                        float brace=actor==game.Lead?.81f:.48f+.2f*pressure;
                        upper=LerpAngle(upper,52+17*pressure,brace);
                        lower=LerpAngle(lower,81+12*pressure,brace);
                    }
                    if(actor.Stumble>0)
                    {
                        upper=LerpAngle(upper,near?14:35,actor.Stumble);
                        lower=LerpAngle(lower,near?67:115,actor.Stumble);
                    }
                    if(actor.Windup>0)
                    {
                        upper=LerpAngle(upper,near?6:34,actor.Windup);
                        lower=LerpAngle(lower,near?129:121,actor.Windup);
                    }
                    if(actor.Pound>0)
                    {
                        upper=Lerp(upper,near?73:50,actor.Pound);
                        lower=Lerp(lower,near?94:112,actor.Pound);
                    }
                    if (near && lift < .5f) forearm = Piece.Action;
                }
                else
                {
                    // Guard the chest. Arms oppose the leading knee and recoil on first sight.
                    float tremor = tension * shiver;
                    float swing = -drive * side;
                    upper = Lerp(near ? -21 : 13, -9, weight) + 33 * swing + 17 * shock - 4 * Inhale;
                    lower = (near ? 65 : 78) - 32 * shoulderLag * side + 20 * tension + 22 * shock + 4 * Inhale + 2.3f * tremor;
                    upper=Lerp(upper,11+16*swing,caution*.65f);
                    lower=Lerp(lower,94-16*shoulderLag*side,caution*.6f);
                    upper = Lerp(upper, -11 + 49 * swing, sprint);
                    lower = Lerp(lower, 79 - 53 * shoulderLag * side, sprint);
                    if (near)
                    {
                        upper += 8 * shoulderTurn;
                        lower += 11 * shoulderTurn;
                        float guard = Max(HoldBreath, Ease((Fear - .52f) / .32f));
                        upper = Lerp(upper, Lerp(-15 + 36 * guard, 20, ReachPhone), cover);
                        lower = Lerp(lower, Lerp(80 + 83 * guard, 140, ReachPhone) + tremor, cover);
                        if (ReachPhone > .02f) forearm = Piece.Action;
                    }
                    else
                    {
                        upper = Lerp(upper, -8, cover);
                        lower = Lerp(lower, 128, cover);
                    }
                    upper += (near ? 15 : 7) * Flinch * (1 - cover);
                    lower += (near ? 37 : 18) * Flinch * (1 - cover);
                }
                float guardPose = square + (.58f - .29f * weight) * shoulderTurn;
                upper = LerpAngle(upper, -side * 18, guardPose);
                lower = Lerp(lower, walker ? side * 4 : near ? 147 : 220, guardPose);
                if(!walker && game.Inside)
                {
                    if(cabin)
                    {
                        upper=LerpAngle(upper,near?3:13,.64f+.36f*rest);
                        lower=LerpAngle(lower,(near?12:24)+3*Inhale,.64f+.36f*rest);
                    }
                    if(game.Phase==OfficeEncounter.LiftPhase.BasementButton && game.Look<0 && near)
                        Reach(game.Player-OfficeEncounter.BankX,OfficeEncounter.ButtonY-game.LiftFeet,
                            (.56f+.44f*game.Strike)*(1-square));
                    if(game.Phase==OfficeEncounter.LiftPhase.Defend || game.Phase==OfficeEncounter.LiftPhase.Closing)
                        Reach(game.Lead.X-game.Player-.33f,near?1.49f:1.36f,Min(1,game.Strike*1.15f)*(1-square));
                }
                if(game.Parking!=null)
                {
                    float reach=walker?game.Parking.Strike(actor):game.Parking.Door;
                    upper=LerpAngle(upper,walker?76:near?38:23,reach);
                    lower=LerpAngle(lower,walker?96:near?78:104,reach);
                    if(!walker && near)
                    {
                        var park=game.Parking;
                        if(park.PickReach>0)Reach(park.TrimReach,.27f,park.PickReach);
                        float t=park.ThrowTime;
                        if(t>=0)
                        {
                            float swing=SmoothStep(0,1,(t-.24f)/.25f);
                            float strength=SmoothStep(0,1,t/.24f)*(1-SmoothStep(0,1,(t-.51f)/.27f));
                            upper=LerpAngle(upper,Lerp(-48,79,swing),strength);
                            lower=LerpAngle(lower,Lerp(21,107,swing),strength);
                        }
                    }
                }
                if(!walker && game.Gripping)
                    Reach(game.Player-game.CartX-OfficeEncounter.HandleX,OfficeEncounter.HandleHeight+(near?0:-.05f),
                        game.Depth*(1-InverseLerp(.84f,1.02f,game.Player-game.CartX-OfficeEncounter.HandleX)));
                // Targets are in facing space, measured from the planted feet.
                // Solve the sleeve and forearm without scaling either sprite.
                void Reach(float x,float y,float mix)
                {
                    Vector2 delta=new Vector2(x,y)-shoulder;
                    const float a=.419f,b=.406f;
                    float d=Clamp(delta.magnitude,.02f,a+b);
                    float bend=Acos(Clamp((d*d-a*a-b*b)/(2*a*b),-1,1))*Rad2Deg;
                    float aim=DownAngle(delta)-Acos(Clamp((d*d+a*a-b*b)/(2*d*a),-1,1))*Rad2Deg;
                    upper=LerpAngle(upper,aim,mix);
                    lower=LerpAngle(lower,aim+bend,mix);
                }
                if(!walker && game.Panel==OfficeEncounter.View.Gate)
                {
                    float reach=SmoothStep(0,1,game.HasKey?game.Turn*3:game.RattleAge*4);
                    upper=LerpAngle(upper,near?44:33,reach);
                    lower=LerpAngle(lower,103+7*Sin(9*game.Elapsed),reach);
                }
                Vector2 elbow = shoulder + Rotate(0, walker ? -.435f : -.419f, upper);
                rig.Place(near ? Joint.NearElbow : Joint.FarElbow, Piece.Sleeve, shoulder, upper);
                rig.Place(near ? Joint.NearWrist : Joint.FarWrist, forearm, elbow, lower);
                if (near) PhonePosition = elbow + Rotate(0, -.406f, lower);
            }
        }
    }
}
