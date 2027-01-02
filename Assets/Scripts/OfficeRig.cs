using UnityEngine;
using UnityEngine.Rendering;

namespace ClockOut
{
    // All joint positions use the lane floor as origin and face right. The root handles facing.
    // Sorting groups keep the far sleeve behind the torso even while crossing the Walker.
    internal sealed class OfficeRig
    {
        internal enum Piece
        {
            Profile, Turn, Chest, Sleeve, NearArm, Thigh, Calf, Shoe, FarArm, Action,
            Fear, FearQuarter, FearCentre, FearReverse, FearBack,
            Quarter, Front, ShoeQuarter, ShoeFront, HeadFront,
            BackAngle, Back, Heel, NapeAngle, Nape, HeelAngle
        }
        internal enum Joint { FarShoe, FarShin, FarThigh, FarWrist, FarElbow, NearShoe, NearShin, NearThigh, Head, Spine, NearWrist, NearElbow }
        const int Count = 12;
        readonly Sprite[] sprites;
        internal WalkerRole Role {get;private set;}
        Sprite[] wardrobe;
        internal void Dress(WalkerRole role)
        {
            if(Role==role)return;
            Role=role;
            wardrobe=WalkerCast.Wardrobe(role);
        }
        readonly Sprite[] views;
        readonly SpriteRenderer[] layers = new SpriteRenderer[Count * 3];
        readonly Transform[] roots = new Transform[3];
        readonly SortingGroup front;
        SortingGroup resistingArm;
        bool crouched;
        bool across, liftedHead;
        float previousSquare = -1;
        readonly bool walker;
        readonly Color jacket;
        readonly Vector2[] scale;
        readonly float[] axis;

        public OfficeRig(bool enemy, Sprite[] parts, Sprite[] turnArt, SpriteRenderer body, SpriteRenderer reflection, SpriteRenderer shadow)
        {
            walker = enemy;
            jacket = body.color;
            sprites = parts;
            views = turnArt;
            // Source dimensions and neutral bone axes are specific to the two packed atlases.
            scale = enemy ? new Vector2[] {
                new(.88f,.96f),new(.96f,.96f),new(1.73f,1.77f),new(1.22f,1.61f),new(1.24f,1.30f),
                new(1.45f,1.90f),new(1.35f,1.56f),new(.95f,.94f),new(1.24f,1.29f),new(1.24f,1.29f),
                default,default,default,default,default,
                new(1.62f,1.77f),new(1.65f,1.77f),new(.80f,.66f),new(.82f,.60f),new(.92f,.93f)
            } : new Vector2[] {
                new(.9f,1.02f),new(.99f,1.02f),new(1.56f,1.52f),new(1.17f,1.58f),new(1.24f,1.32f),
                new(1.38f,1.88f),new(1.32f,1.56f),new(.92f,.92f),new(1.24f,1.32f),new(1.24f,1.32f),
                new(.69f,.754f),new(.72f,.754f),new(.72f,.754f),new(.72f,.754f),new(.72f,.754f),
                new(1.56f,1.52f),new(1.54f,1.52f),new(.77f,.60f),new(.75f,.56f),default,
                new(1.56f,1.52f),new(1.54f,1.52f),new(.78f,.56f),new(.92f,.97f),new(.92f,.97f),new(.82f,.58f)
            };
            axis = enemy ? new float[] {0,0,0,-3,10,-2,-6,0,9,8} : new float[] {0,0,0,-3,19,0,-2,0,8,14};
            var templates = new[] { body, reflection, shadow };
            for (int pass = 0; pass < 3; pass++)
            {
                SpriteRenderer template = templates[pass];
                template.enabled = false;
                var parent = roots[pass] = template.transform;
                parent.localPosition = Vector3.zero;
                var group = parent.GetComponent<SortingGroup>();
                if (!group) group = parent.gameObject.AddComponent<SortingGroup>();
                group.sortingOrder = template.sortingOrder;
                if (pass == 0) front = group;
                for (int j = 0; j < Count; j++)
                {
                    string label = ((Joint)j).ToString();
                    var child = parent.Find(label);
                    if (!child)
                    {
                        child = new GameObject(label, typeof(SpriteRenderer)).transform;
                        child.SetParent(parent, false);
                    }
                    var renderer = child.GetComponent<SpriteRenderer>();
                    layers[pass * Count + j] = renderer;
                    renderer.sortingOrder = j;
                    renderer.sharedMaterial = template.sharedMaterial;
                    if (pass == 0) renderer.color = Fabric((Joint)j) *
                        (j <= (int)Joint.FarElbow ? new Color(.68f, .74f, .79f) : Color.white);
                    else renderer.color = Color.white;
                }
            }
        }

        // Reuse the only player rig. Reflections and shadows stay on the night layer.
        internal void DayArm(Joint joint, Sprite sprite,Vector2 elbow,float degrees)
        {
            var part=layers[(int)joint];
            part.sprite=sprite;
            part.transform.SetLocalPositionAndRotation(elbow,Quaternion.Euler(0,0,degrees));
            part.transform.localScale=Vector3.one;
        }
        internal void DeskReach(bool near,Sprite sprite,Vector2 elbow,Vector2 tip)
        {
            var joint=near?Joint.NearWrist:Joint.FarWrist;
            var delta=tip-elbow;
            DayArm(joint,sprite,elbow,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
            // The cutout runs from the elbow pivot at .091 to fingertips at .95.
            layers[(int)joint].transform.localScale=new Vector3(delta.magnitude/.464f,delta.x<0?-1:1,1);
        }
        internal void DayLayers(bool office,bool rearView=false)
        {
            // Place the rear hand behind BOTH legs. The visible arm swings outside the thigh.
            // Both forearms are beyond the shirt when seated facing the screen.
            layers[(int)Joint.NearWrist].sortingOrder=rearView?2:across?11:10;
            layers[(int)Joint.FarWrist].sortingOrder=office?-2:across?13:3;
            layers[(int)Joint.FarElbow].sortingOrder=office?-1:across?12:4;
            // Both sleeve caps tuck under the back of the shirt at the keyboard.
            layers[(int)Joint.NearElbow].sortingOrder=rearView?-1:across?10:11;
        }

        internal void PortraitMaterial(Material material)
        {
            var head=layers[(int)Joint.Head];
            if(head.sharedMaterial!=material)head.sharedMaterial=material;
        }

        internal void SetPresentation(Material material,int layer)
        {
            for(int i=0;i<Count;i++)
            {
                if(!layers[i])continue;
                layers[i].gameObject.layer=layer;
                layers[i].sharedMaterial=material;
            }
        }

        Color Fabric(Joint part) => walker && (part == Joint.Spine || part == Joint.NearElbow ||
            part == Joint.FarElbow) ? jacket : Color.white;

        public void Face(int dir, bool underDesk, float square)
        {
            int order = walker ? 6 : underDesk ? 1 : 4;
            if (front.sortingOrder != order) front.sortingOrder = order;
            roots[0].localScale = roots[2].localScale = new Vector3(dir, 1, 1);
            roots[1].localScale = new Vector3(dir, -.66f, 1);
            if (roots[2].gameObject.activeSelf == underDesk) roots[2].gameObject.SetActive(!underDesk);
            // The far arm moves in front of the shirt as the chest turns towards the camera.
            if (square == previousSquare) return;
            previousSquare = square;
            bool armAcross = square > .40f;
            if (across != armAcross)
            {
                across = armAcross;
                for (int j = 0; j < Count * 3; j += Count)
                {
                    layers[j + (int)Joint.FarWrist].sortingOrder = across ? 13 : 3;
                    layers[j + (int)Joint.FarElbow].sortingOrder = across ? 12 : 4;
                    layers[j + (int)Joint.NearWrist].sortingOrder = across ? 11 : 10;
                    layers[j + (int)Joint.NearElbow].sortingOrder = across ? 10 : 11;
                }
            }
            Color tint = Color.Lerp(new Color(.68f,.74f,.79f), Color.white, square);
            for (int j = 0; j <= (int)Joint.FarElbow; j++) layers[j].color = Fabric((Joint)j) * tint;
        }

        public void FoldKnee(bool fold)
        {
            if (crouched == fold) return;
            crouched = fold;
            // In a deep squat the near knee overlaps the shirt. The forearm stays in front.
            for (int pass = 0; pass < 3; pass++)
            {
                int start = pass * Count;
                layers[start + (int)Joint.NearThigh].sortingOrder = fold ? 9 : 7;
                layers[start + (int)Joint.Spine].sortingOrder = fold ? 7 : 9;
            }
        }

        public void Depart(bool behind)
        {
            // At the bar, his hands are on the far side of his shirt.
            for (int i = 0; i < Count * 3; i += Count)
            {
                layers[i + (int)Joint.NearWrist].sortingOrder = behind ? 3 : 10;
                layers[i + (int)Joint.NearElbow].sortingOrder = behind ? 9 : 11;
                layers[i + (int)Joint.Spine].sortingOrder = behind ? 10 : 9;
            }
        }

        // The player's forearm crosses in front of the attacker's jacket only
        // during the struggle. Keep both complete bodies grouped for normal play.
        public void Resist(bool active)
        {
            if (active && !resistingArm)
            {
                var wrist = layers[(int)Joint.NearWrist];
                if (!wrist.TryGetComponent(out resistingArm))
                    resistingArm = wrist.gameObject.AddComponent<SortingGroup>();
                resistingArm.sortAtRoot = true;
                resistingArm.sortingOrder = 7;
            }
            if (resistingArm && resistingArm.enabled != active) resistingArm.enabled = active;
        }

        public float Angle(Joint joint) => Mathf.DeltaAngle(0, layers[(int)joint].transform.localEulerAngles.z);

        public void Place(Joint joint, Piece art, Vector2 point, float angle, float projection = 1, Sprite expression = null)
        {
            if (joint == Joint.Head)
            {
                bool lift = across || art == Piece.HeadFront || (walker && art == Piece.Turn);
                if (lift != liftedHead)
                {
                    liftedHead = lift;
                    for (int i = (int)Joint.Head; i < layers.Length; i += Count)
                        layers[i].sortingOrder = lift ? 14 : 8;
                }
            }
            int id = (int)art;
            // A bite uses the snarling profile, never the donor rig's face.
            if(wardrobe!=null && expression && joint==Joint.Head)id=(int)Piece.Profile;
            var variant=wardrobe!=null && id<wardrobe.Length?wardrobe[id]:null;
            if(variant)expression=null;
            var sprite = variant ? variant : expression ? expression : art >= Piece.Quarter ? views[id - (int)Piece.Quarter] : sprites[id];
            var rotation = Quaternion.AngleAxis(id < axis.Length ? angle - axis[id] : angle, Vector3.forward);
            var size = expression ? Vector3.one : new Vector3(scale[id].x, scale[id].y * projection, 1);
            for (int j = (int)joint; j < layers.Length; j += Count)
            {
                var part = layers[j];
                if (part.sprite != sprite) part.sprite = sprite;
                part.transform.SetLocalPositionAndRotation(point, rotation);
                if (part.transform.localScale != size) part.transform.localScale = size;
            }
        }
    }
}
