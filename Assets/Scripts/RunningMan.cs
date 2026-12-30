using UnityEngine;
using static UnityEngine.Mathf;
using Piece=ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    sealed partial class RunningMan
    {
        readonly Transform root;
        Transform hips,spine,head;
        readonly Transform[] thigh=new Transform[2],shin=new Transform[2],shoe=new Transform[2],
            upper=new Transform[2],arm=new Transform[2],hand=new Transform[2];
        readonly Mesh mesh;
        readonly Material material;
        readonly int pursuit;
        public void Visible(bool show)
        {
            if(root.gameObject.activeSelf!=show)root.gameObject.SetActive(show);
        }
        static readonly int Lamp=Shader.PropertyToID("_Lamp");
        public RunningMan(Transform parent,int layer,CharacterMotion source,Shader shader,int pursuer=0)
        {
            pursuit=pursuer;
            root=new GameObject(pursuit==0?"Ayaan • road sprint":"Infected • pursuit "+pursuit){layer=layer}.transform;
            root.SetParent(parent,false);
            var skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            skin.receiveShadows=false;skin.sortingOrder=38;
            material=new Material(shader);
            material.SetTexture("_Rig",source.RunningPart(Piece.Thigh).texture);
            material.SetTexture("_Back",source.RunningPart(Piece.Back).texture);
            var face=pursuit==0?source.RunningPart(Piece.HeadFront):WalkerCast.Wardrobe(
                pursuit<0?WalkerRole.Service:WalkerRole.Executive)[(int)Piece.HeadFront];
            material.SetTexture("_Face",face.texture);
            skin.sharedMaterial=material;
            if(pursuit!=0)
            {
                root.localScale=Vector3.one*(pursuit<0?1.04f:.96f);
            }
            mesh=new Mesh{name=pursuit==0?"Ayaan • office clothes":"Infected • torn uniform"};
            var t=new Tailor(root,source,pursuit);
            Clothes(t);Limbs(t,0);Limbs(t,1);
            t.Finish(skin,mesh);
            head.localScale=new Vector3(1.115f,1.085f,1.08f);
        }
        public Vector3 Foot(int index)=>shoe[index].position;
        public void Dispose()
        {
            Object.Destroy(mesh);Object.Destroy(material);
        }
        static void Segment(Transform bone,Vector3 start,Vector3 end)
        {
            bone.SetLocalPositionAndRotation(start,Quaternion.FromToRotation(Vector3.down,end-start));
        }
        public void Pose(HomeRun run,Vector3 origin,float yaw,float close,float push)
        {
            float bank=run.Bank*(1-close),pace=1-close;
            float stride=run.Stride;
            float stumble=pursuit==0?run.Stumble:0;
            if(pursuit!=0)
            {
                bank*=.22f;
                stride=stride*(1+.039f*pursuit)+.28f*pursuit;
            }
            float cycle=stride*2*PI,weight=Cos(cycle-.57f)*pace;
            float drive=run.Pace;
            float compression=Cos(2*cycle-1.43f)*pace;
            float fatigue=run.Fatigue,breath=Sin(run.Clock*7);
            root.SetPositionAndRotation(origin,Quaternion.Euler(0,yaw+bank*17,0));
            material.SetFloat(Lamp,.5f+.5f*Cos((run.Metres-16)*PI/12));
            // Load the supporting leg, then extend off the ball of the foot.
            // Limit vertical bounce and keep the gaze steady as the torso turns.
            var pelvis=new Vector3(-.026f*weight,.921f-(.028f+.007f*drive)*compression
                -.024f*fatigue-.084f*stumble-.077f*close-.038f*Abs(bank),0);
            var hipRotation=Quaternion.Euler(0,7*weight,-2.2f*weight);
            hips.SetLocalPositionAndRotation(pelvis,hipRotation);
            float launch=1-SmoothStep(0,1,run.Metres/14);
            float strain=pace*(4.8f*launch+3.2f*drive+2*fatigue);
            float tilt=-bank*12+weight*2.6f+pace*(.75f+fatigue)*Sin(cycle+.71f);
            float pitch=16+strain+fatigue*4+stumble*14+close*(8*push-4)+breath*.8f-compression*1.3f;
            if(pursuit!=0)
            {
                pitch=30+5*weight+4*pursuit;
                tilt+=6*pursuit+3*Sin(cycle);
            }
            var chest=Quaternion.Euler(pitch,-(11+2*drive)*weight,tilt);
            spine.SetLocalPositionAndRotation(pelvis,chest);
            head.SetLocalPositionAndRotation(pelvis+chest*new Vector3(0,.542f,.016f),
                Quaternion.Euler(4+strain*.46f+fatigue*7-4*close,-2*weight+bank*9,tilt*.34f));
            if(pursuit!=0)
                head.localRotation=Quaternion.Euler(17+8*weight,-pursuit*(23+9*Sin(cycle*.5f)),pursuit*14+tilt);
            for(int i=0;i<2;i++)
            {
                float side=i*2-1;
                float phase=Repeat(stride+i*.5f,1);
                Leg(i,phase,side,bank,close,run.CycleLength,pelvis+hipRotation*new Vector3(side*.091f,0,0));
                Swing(i,phase,side,bank,close,push,pelvis,chest,drive,fatigue);
            }
        }
        void Leg(int i,float phase,float side,float bank,float close,float cycleLength,Vector3 hip)
        {
            // During stance the shoe travels back by the distance the runner covers.
            // After toe-off the heel folds behind the knee before the next reach.
            const float length=.444f;
            float stance=.79f/cycleLength;
            float swing=Clamp01((phase-stance)/(1-stance));
            float arc=Sin(swing*PI);
            float z=phase<stance?.312f-phase*cycleLength:
                Lerp(-.478f,.312f,SmoothStep(0,1,swing))-.383f*arc*Cos(PI*swing);
            float toe=SmoothStep(0,1,InverseLerp(stance-.077f,stance+.147f,phase))*
                (1-SmoothStep(0,1,InverseLerp(.52f,.91f,phase)));
            float toeAngle=68*toe*(1-close);
            float lift=.091f+.342f*arc*(1.39f-1.06f*swing)+.117f*toe;
            float plant=phase<stance?1-2*phase/stance:-Cos(swing*PI);
            var ankle=new Vector3(side*(.083f+.019f*arc)+bank*(.207f*plant-.038f),lift,z);
            ankle=Vector3.Lerp(ankle,new Vector3(side*.19f,.091f,side*.234f),close);
            ankle.y=Max(ankle.y,.091f*Cos(toeAngle*Deg2Rad)+.212f*Sin(toeAngle*Deg2Rad));
            var line=ankle-hip;
            var pole=Vector3.ProjectOnPlane(new Vector3(.11f*side,0,1),line).normalized;
            var knee=hip+.5f*line+pole*Sqrt(Max(.0004f,length*length-.25f*line.sqrMagnitude));
            Segment(thigh[i],hip,knee);Segment(shin[i],knee,ankle);
            // Match the actual IK lengths at full extension, without pulling a foot off the road.
            thigh[i].localScale=new Vector3(1,(knee-hip).magnitude/length,1);
            shin[i].localScale=new Vector3(1,(ankle-knee).magnitude/length,1);
            shoe[i].SetLocalPositionAndRotation(ankle,Quaternion.Euler(toeAngle,side*5,side*arc*5));
        }
        void Swing(int i,float phase,float side,float bank,float close,float push,Vector3 pelvis,Quaternion chest,float drive,float fatigue)
        {
            // The elbow trails the opposing leg. Keep the wrists close to the ribs
            // through mid-swing and relax the elbow on the backswing.
            float pump=Cos(2*PI*(phase-.063f));
            float forward=.5f-.5f*pump;
            float follow=Sin(2*PI*(phase-.063f));
            float armAngle=Lerp(-52-drive*5,31+drive*6,forward)+fatigue*(3-4*side);
            float bend=Lerp(75,105,forward)+6*follow;
            var shoulder=pelvis+chest*new Vector3(side*.206f,.428f-.012f*follow,.013f);
            Vector3 humerus=Quaternion.AngleAxis(-armAngle,Vector3.right)*Vector3.down;
            Vector3 fore=Quaternion.AngleAxis(-armAngle-bend,Vector3.right)*Vector3.down;
            humerus.x=side*(.127f-.041f*forward)-bank*.076f;
            fore.x=side*(.037f-.284f*forward);
            humerus=Vector3.Slerp(humerus.normalized,new Vector3(side*.31f,-.83f+.69f*push,.58f+.40f*push).normalized,close);
            fore=Vector3.Slerp(fore.normalized,new Vector3(-side*.4f,.83f-.68f*push,.44f+.55f*push).normalized,close);
            if(pursuit!=0)
            {
                // Reach with the inside arm. The outer arm still drives the stride.
                float reach=side==-pursuit?.86f+.12f*follow:.48f+.25f*pump;
                humerus=Vector3.Slerp(humerus,new Vector3(side*.41f,.04f+.44f*pump,1).normalized,reach);
                fore=Vector3.Slerp(fore,new Vector3(-pursuit*.45f,.41f+.38f*follow,1).normalized,reach);
            }
            Vector3 elbow=shoulder+humerus*.314f;
            Vector3 wrist=elbow+fore*.272f;
            Segment(upper[i],shoulder,elbow);Segment(arm[i],elbow,wrist);
            hand[i].SetLocalPositionAndRotation(wrist,arm[i].localRotation*Quaternion.Euler(pursuit==0?-6:19+12*pump,side*24,side*(pursuit==0?4:31)));
        }
    }
}
