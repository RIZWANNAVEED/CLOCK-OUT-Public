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
        static readonly int Lamp=Shader.PropertyToID("_Lamp");
        public RunningMan(Transform parent,int layer,CharacterMotion source,Shader shader)
        {
            root=new GameObject("Ayaan • road sprint"){layer=layer}.transform;
            root.SetParent(parent,false);
            var skin=root.gameObject.AddComponent<SkinnedMeshRenderer>();
            skin.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            skin.receiveShadows=false;skin.sortingOrder=38;
            material=new Material(shader);
            material.SetTexture("_Rig",source.RunningPart(Piece.Thigh).texture);
            material.SetTexture("_Back",source.RunningPart(Piece.Back).texture);
            material.SetTexture("_Face",source.RunningPart(Piece.HeadFront).texture);
            skin.sharedMaterial=material;
            mesh=new Mesh{name="Ayaan • office clothes"};
            var t=new Tailor(root,source);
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
            float cycle=run.Stride*2*PI,weight=Cos(cycle-.8f)*pace;
            float fatigue=run.Fatigue,breath=Sin(run.Clock*7);
            root.SetPositionAndRotation(origin,Quaternion.Euler(0,yaw+bank*17,0));
            material.SetFloat(Lamp,.5f+.5f*Cos((run.Metres-16)*PI/12));
            var pelvis=new Vector3(-.024f*weight,.942f-.037f*Cos(2*cycle-1.68f)*pace
                -.042f*fatigue-.084f*run.Stumble-.077f*close-.04f*Abs(bank),0);
            var hipRotation=Quaternion.Euler(0,9*weight,-3*weight);
            hips.SetLocalPositionAndRotation(pelvis,hipRotation);
            float tilt=-bank*15+weight*(3+fatigue*2);
            float pitch=13+fatigue*8+run.Stumble*14+close*(8*push-4)+breath*.85f;
            var chest=Quaternion.Euler(pitch,-12*weight,tilt);
            spine.SetLocalPositionAndRotation(pelvis,chest);
            head.SetLocalPositionAndRotation(pelvis+chest*new Vector3(0,.542f,.016f),
                Quaternion.Euler(4+fatigue*9-4*close,-5*weight+bank*7,tilt*.44f));
            for(int i=0;i<2;i++)
            {
                float side=i*2-1;
                float phase=Repeat(run.Stride+i*.5f,1);
                Leg(i,phase,side,bank,close,pelvis+hipRotation*new Vector3(side*.091f,0,0));
                Swing(i,phase,side,bank,close,push,pelvis,chest);
            }
        }
        void Leg(int i,float phase,float side,float bank,float close,Vector3 hip)
        {
            const float stance=.28f,length=.444f;
            float swing=Clamp01((phase-stance)/(1-stance));
            float arc=Sin(swing*PI);
            float z=phase<stance?.405f-phase*3.04f:
                Lerp(-.4462f,.405f,SmoothStep(0,1,swing))-.48f*arc*Cos(PI*swing);
            float toe=SmoothStep(0,1,(phase-.17f)/.19f)*(1-SmoothStep(0,1,(phase-.58f)/.35f));
            float toeAngle=76*toe*(1-close);
            float lift=.091f+.40f*arc*(1.55f-1.12f*swing)+.13f*toe;
            float plant=phase<stance?1-2*phase/stance:-Cos(swing*PI);
            var ankle=new Vector3(side*(.093f+.028f*arc)+bank*(.176f*plant-.044f),lift,z);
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
        void Swing(int i,float phase,float side,float bank,float close,float push,Vector3 pelvis,Quaternion chest)
        {
            Vector3 s=RearStride.Sample(phase,0),e=RearStride.Sample(phase,1),w=RearStride.Sample(phase,2);
            float drive=InverseLerp(-.40f,-.045f,e.z);
            var shoulder=pelvis+chest*new Vector3(side*.201f,.427f+s.y*.075f,.013f);
            Vector3 humerus=Quaternion.Euler(Lerp(2,-50,drive),0,0)*(e-s);
            humerus.x=side*(.071f-.052f*drive)-.026f*bank;
            Vector3 fore=Quaternion.Euler(Lerp(-39,-61,drive),0,0)*(w-e);
            fore.x=side*(-.045f-.036f*drive);
            humerus=Vector3.Slerp(humerus.normalized,new Vector3(side*.31f,-.83f+.69f*push,.58f+.40f*push).normalized,close);
            fore=Vector3.Slerp(fore.normalized,new Vector3(-side*.4f,.83f-.68f*push,.44f+.55f*push).normalized,close);
            Vector3 elbow=shoulder+humerus*.314f;
            Vector3 wrist=elbow+fore*.272f;
            Segment(upper[i],shoulder,elbow);Segment(arm[i],elbow,wrist);
            hand[i].SetLocalPositionAndRotation(wrist,arm[i].localRotation*Quaternion.Euler(-6,side*24,side*4));
        }
    }
}
