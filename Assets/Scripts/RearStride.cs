using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    public sealed partial class CharacterMotion
    {
        internal Sprite RunningPart(OfficeRig.Piece id)=>id>=OfficeRig.Piece.Quarter?
            turnArt[(int)id-(int)OfficeRig.Piece.Quarter]:pieces[(int)id];
    }

    // A forward-facing gait in the camera's travel frame. Solve the knees in depth,
    // then project the actor's existing rear, heel and limb art onto the joints.
    sealed class RearStride
    {
        readonly Transform frame;
        readonly System.Collections.Generic.Dictionary<Texture,Material> materials=new();
        Vector3 eye;
        internal void Dispose(){foreach(var mat in materials.Values)Object.Destroy(mat);}
        Vector3 Project(Vector3 p)=>eye+(p-eye)*(-eye.z/(p.z-eye.z));
        readonly SpriteRenderer back,nape;
        readonly SpriteRenderer[] legs=new SpriteRenderer[2],calves=new SpriteRenderer[2],
            heels=new SpriteRenderer[2],sleeves=new SpriteRenderer[2],hands=new SpriteRenderer[2];
        readonly int pursuit;
        public void Visible(bool show)
        {
            if(frame.gameObject.activeSelf!=show)frame.gameObject.SetActive(show);
        }
        public RearStride(Transform parent,int layer,CharacterMotion source,Material material,int pursuit=0)
        {
            this.pursuit=pursuit;
            frame=new GameObject(pursuit==0?"Ayaan • rear stride":"Infected • rear pursuit "+pursuit).transform;
            frame.SetParent(parent,false);
            var cast=pursuit==0?null:WalkerCast.Wardrobe(pursuit<0?WalkerRole.Service:WalkerRole.Executive);
            SpriteRenderer Make(OfficeRig.Piece piece,int order)
            {
                var item=new GameObject(piece.ToString()){layer=layer};
                item.transform.SetParent(frame,false);
                var part=item.AddComponent<SpriteRenderer>();
                part.sprite=source.RunningPart(piece);
                if(cast!=null && piece==OfficeRig.Piece.Nape)
                {
                    part.sprite=cast[(int)OfficeRig.Piece.Profile];
                    part.flipX=pursuit>0;
                }
                var sheet=part.sprite.texture;
                if(!materials.TryGetValue(sheet,out var skin))
                {
                    skin=new Material(material){mainTexture=sheet};
                    materials.Add(sheet,skin);
                }
                part.sharedMaterial=skin;part.sortingOrder=order;
                return part;
            }
            back=Make(OfficeRig.Piece.Back,38);
            nape=Make(OfficeRig.Piece.Nape,39);
            for(int i=0;i<2;i++)
            {
                legs[i]=Make(OfficeRig.Piece.Thigh,32);
                calves[i]=Make(OfficeRig.Piece.Calf,33);
                heels[i]=Make(OfficeRig.Piece.Heel,34);
                sleeves[i]=Make(OfficeRig.Piece.Sleeve,42);
                hands[i]=Make(i==0?OfficeRig.Piece.NearArm:OfficeRig.Piece.FarArm,37);
            }
        }
        void Set(SpriteRenderer piece,Vector3 anchor,float angle,float width,float height,Color shade)
        {
            var t=piece.transform;
            t.SetLocalPositionAndRotation(Project(anchor),Quaternion.Euler(0,0,angle));
            t.localScale=new Vector3(width,height,1);
            piece.color=shade;
        }
        void Bone(SpriteRenderer part,Vector3 a,Vector3 b,float width,float span,Color light,float axis=0)
        {
            Vector3 delta=Project(b)-Project(a);
            float angle=Atan2(delta.x,-delta.y)*Rad2Deg;
            // Depth-only bends shorten in projection. Preserve thickness around knees and elbows.
            float projection=Sqrt(delta.x*delta.x+delta.y*delta.y);
            Set(part,a,angle-Sign(width)*axis,width,Max(.28f,projection/span),light);
        }
        // Quaternius Universal Animation Library, CC0. KinemIQ Run_sprint.glb
        // https://github.com/Kinemiq/free-game-animations/releases
        // Neck-relative left shoulder, elbow and wrist in metres at 30 Hz.
        // Omit the duplicate loop endpoint. Mirror at half phase for the right.
        static readonly Vector3[] Sprint={
            new(0.124f,0.071f,-0.164f),new(0.21f,0.059f,-0.399f),new(0.371f,-0.122f,-0.379f),
            new(0.138f,0.06f,-0.159f),new(0.237f,0.031f,-0.387f),new(0.396f,-0.149f,-0.343f),
            new(0.163f,0.035f,-0.144f),new(0.286f,-0.024f,-0.354f),new(0.423f,-0.207f,-0.269f),
            new(0.187f,0.007f,-0.119f),new(0.33f,-0.084f,-0.304f),new(0.427f,-0.271f,-0.182f),
            new(0.203f,-0.019f,-0.091f),new(0.358f,-0.138f,-0.248f),new(0.409f,-0.325f,-0.1f),
            new(0.211f,-0.04f,-0.063f),new(0.371f,-0.18f,-0.196f),new(0.379f,-0.361f,-0.033f),
            new(0.213f,-0.055f,-0.041f),new(0.374f,-0.212f,-0.152f),new(0.348f,-0.38f,0.023f),
            new(0.212f,-0.068f,-0.025f),new(0.37f,-0.242f,-0.115f),new(0.319f,-0.387f,0.074f),
            new(0.21f,-0.079f,-0.015f),new(0.359f,-0.269f,-0.083f),new(0.295f,-0.384f,0.121f),
            new(0.207f,-0.088f,-0.01f),new(0.347f,-0.29f,-0.059f),new(0.279f,-0.376f,0.158f),
            new(0.204f,-0.094f,-0.007f),new(0.334f,-0.306f,-0.046f),new(0.27f,-0.368f,0.181f),
            new(0.209f,-0.079f,-0.021f),new(0.337f,-0.29f,-0.07f),new(0.282f,-0.357f,0.158f),
            new(0.212f,-0.031f,-0.063f),new(0.346f,-0.224f,-0.152f),new(0.304f,-0.331f,0.063f),
            new(0.195f,0.01f,-0.106f),new(0.322f,-0.16f,-0.239f),new(0.302f,-0.304f,-0.044f),
            new(0.17f,0.038f,-0.136f),new(0.287f,-0.101f,-0.309f),new(0.311f,-0.271f,-0.136f),
            new(0.15f,0.054f,-0.151f),new(0.258f,-0.049f,-0.353f),new(0.329f,-0.237f,-0.215f),
            new(0.138f,0.063f,-0.158f),new(0.237f,-0.008f,-0.378f),new(0.342f,-0.205f,-0.28f),
            new(0.13f,0.068f,-0.162f),new(0.222f,0.024f,-0.391f),new(0.352f,-0.173f,-0.331f),
            new(0.126f,0.07f,-0.163f),new(0.214f,0.046f,-0.397f),new(0.361f,-0.145f,-0.366f),
        };
        internal static Vector3 Sample(float phase,int joint)
        {
            int count=Sprint.Length/3;
            float t=phase*count;
            int i=FloorToInt(t);
            return Vector3.Lerp(Sprint[3*i+joint],Sprint[3*((i+1)%count)+joint],t-i);
        }
        public void Pose(HomeRun r,Vector3 origin,float yaw,float close,float kick,Vector3 camera)
        {
            frame.SetPositionAndRotation(origin,Quaternion.Euler(0,yaw,0));
            eye=frame.InverseTransformPoint(camera);
            float stride=r.Stride+.24f*pursuit;
            float turn=pursuit==0?r.Bank:pursuit*.23f, cycle=stride*2*PI;
            float pace=1-close;
            float weight=Cos(cycle-.82f)*pace;
            float step=Cos(cycle*2-1.75f)*pace;
            float breath=Sin(r.Clock*6.2f);
            float effort=r.Fatigue;
            float sag=.074f*effort+.118f*r.Stumble+.09f*close;
            float tilt=-turn*15f+weight*(3.4f+effort*1.64f)+breath*effort*1.3f;
            float ripple=.043f*step;
            var hips=new Vector3(-.029f*weight,.974f-ripple-sag-.046f*Abs(turn),0);
            var lumbar=hips+new Vector3(0,.061f,.023f);
            float bend=.209f+(1-close)*(.04f+.055f*(1-SmoothStep(0,1,r.Metres/12)))+.135f*effort+.17f*r.Stumble+.12f*close*kick;
            var neck=lumbar+new Vector3(-Sin(tilt*Deg2Rad)*.55f,.55f-bend*.29f+.008f*breath,bend);
            float lamp=.5f+.5f*Cos((r.Metres-16)*PI/12);
            var light=Color.Lerp(new Color(.64f,.77f,.88f),new Color(.99f,.97f,.94f),lamp);
            var fabric=pursuit==0?light:light*(pursuit<0?new Color(.8f,.9f,.69f):new Color(1.19f,.58f,.49f));
            Set(back,lumbar,tilt,1.47f-.07f*Abs(turn),1.47f-bend*.61f,fabric);
            if(pursuit==0)Set(nape,neck,-turn*4+weight*1.77f,.76f,.75f-.046f*effort,light);
            else Set(nape,neck+new Vector3(-pursuit*.041f,-.071f,0),pursuit*17+weight*5,.7f,.74f,light);
            for(int i=0;i<2;i++)
            {
                float side=i*2-1;
                float phase=Repeat(stride+i*.5f,1);
                float stance=.79f/r.CycleLength;
                float swing=Clamp01((phase-stance)/(1-stance));
                float arc=Sin(swing*PI);
                float z=phase<stance?.312f-phase*r.CycleLength:
                    Lerp(-.478f,.312f,SmoothStep(0,1,swing))-.46f*Sin(PI*swing)*Cos(PI*swing);
                // Fold the trailing heel rapidly, drive the knee through and extend to land.
                float fold=arc*(1.52f-1.08f*swing);
                float lift=.097f+.485f*fold;
                float plant=phase<stance?1-2*phase/stance:-Cos(swing*PI);
                var ankle=new Vector3(side*(.108f+.043f*arc)+turn*(.23f*plant-.058f),lift,z);
                ankle=Vector3.Lerp(ankle,new Vector3(side*.217f,.097f,side*.27f),close);
                var hip=hips+new Vector3(side*.091f,0,-side*.048f*weight);
                var line=ankle-hip;
                float height=Sqrt(Max(.001f,.514f*.514f-line.sqrMagnitude*.25f));
                var forward=new Vector3(.054f*side,line.z,-line.y).normalized;
                var knee=hip+line*.5f+forward*height;
                var trousers=light*(.9f-.16f*line.z);trousers.a=1;
                Bone(legs[i],hip,knee,-side*1.18f,.322f,trousers);
                Bone(calves[i],knee,ankle,-side*1.02f,.347f,trousers);
                Set(heels[i],ankle,side*(-5+fold*18)-turn*9,side*.55f,.48f+fold*.19f,trousers);

                // The source leads with the left foot. Retarget its swing to the
                // narrower body and upright chest of the rear-view artwork.
                Vector3 s=Sample(phase,0),e=Sample(phase,1),w=Sample(phase,2);
                var shoulder=neck+new Vector3(side*(.183f+.22f*(s.x-.17f)),
                    -.145f+.14f*s.y,-.036f+.67f*(s.z+.085f));
                float drive=InverseLerp(-.40f,-.045f,e.z);
                // Open the backswing in projection, keeping the forward elbow close to the ribs.
                Vector3 upper=Quaternion.Euler(Lerp(5,-45,drive),0,0)*(e-s);
                upper.x=side*(.098f-.078f*drive)-turn*.036f;
                var elbow=shoulder+upper.normalized*.326f;
                Vector3 lower=Quaternion.Euler(Lerp(-17,-56,drive),0,0)*(w-e);
                lower.x=side*(.14f*lower.x-.092f);
                var wrist=elbow+lower.normalized*.287f;
                elbow=Vector3.Lerp(elbow,shoulder+new Vector3(side*.113f,-.18f+.09f*kick,.24f),close);
                wrist=Vector3.Lerp(wrist,elbow+new Vector3(-side*.117f,.22f,.188f+.084f*kick),close);
                if(pursuit!=0 && side==-pursuit)
                {
                    elbow=shoulder+new Vector3(side*.17f,.08f+.09f*drive,.23f);
                    wrist=elbow+new Vector3(side*.16f,.1f+.08f*drive,.18f);
                }
                // From behind the cuffs occlude the wrists. Never flip the
                // forearm in front of the torso halfway through the swing.
                Bone(sleeves[i],shoulder,elbow,side*.98f,.303f,fabric,-3);
                Bone(hands[i],elbow,wrist,-side*.81f,.314f,light,i==0?19:8);
            }
        }
    }
}
