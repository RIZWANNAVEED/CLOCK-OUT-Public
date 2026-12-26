using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Joint = ClockOut.OfficeRig.Joint;
using Piece = ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    public sealed partial class CharacterMotion
    {
        Sprite watchArm,plainArm;
        internal enum Presentation { Office, Survival }
        internal Presentation State {get;private set;}=Presentation.Survival;
        Material dayClothing,dayPortrait;
        internal void OfficePresentation(Material material,Sprite calm,int layer,Material portrait,Sprite watch,Sprite plain)
        {
            dayGroup=body.GetComponent<SortingGroup>();
            dayFace=calm;
            watchArm=watch;plainArm=plain;
            dayClothing=material;
            dayPortrait=portrait;
            dayOrder=4;
            rig.SetPresentation(material,layer);
            State=Presentation.Office;
            pivot=default;
            pivot.Advance(1,.28f,0,false);
            nearFoot=farFoot=default;
            travel=phase=0;
            wasMoving=false;
        }
        internal void SurvivalPresentation()
        {
            gameObject.SetActive(true);
            dayPortrait=dayClothing=null;
            State=Presentation.Survival;
            if(body && rig!=null)
            {
                body.gameObject.SetActive(true);
                rig.SetPresentation(body.sharedMaterial,body.gameObject.layer);
            }
            dayFace=watchArm=plainArm=null;
            transform.localScale=Vector3.one;
            rig.DayLayers(false);
        }
        SortingGroup dayGroup;
        int dayOrder;
        Sprite dayFace;
        internal struct Gesture
        {
            internal float sit, lean, typing, knock, handle, pocket, back, pull;
            internal float plant, rub, stretch, sleep, glance, nod, panic, phone, fatigue;
        }
        internal bool DayPose(float x,float y,float size,float dx,int facing,float dt,float time,Gesture g)
        {
            transform.localScale=Vector3.one*size;
            transform.position=new Vector3(x,y,0);
            bool moving=Abs(dx)>.00001f && g.plant<=.01f && g.sit<.05f;
            if(g.panic>.001f) State=Presentation.Survival;
            bool start=moving && (!wasMoving || facing!=oldFacing);
            float distance=moving?Abs(dx)/size:0;
            float root=x/size;
            pivot.Advance(facing,.28f,dt,moving);
            float daySeat=g.sit;
            travel=MoveTowards(travel,moving?1:0,dt*6);
            if(start)phase=.12f;
            float next=phase+distance/1.62f;
            bool step=phase<.5f&&next>=.5f || next>=1;
            phase=Repeat(next,1);
            if(moving)
            {
                nearFoot.Advance(phase,distance,1.62f,root*facing,.162f,0,start,false);
                farFoot.Advance(Repeat(phase+.5f,1),distance,1.62f,root*facing,-.162f,0,start,false);
            }
            wasMoving=moving;
            oldFacing=facing;
            (Vector2 ankle,float pitch) Shoe(bool front,OfficeFoot foot)
            {
                float stay=front?.162f:-.162f;
                float slide=moving?foot.Offset:Lerp(stay,foot.Offset,travel);
                float lift=.135f*Sin(PI*foot.Swing)*travel;
                float chairFoot=Lerp(front?.51f:.64f,front?.15f:.32f,g.plant);
                return (new Vector2(Lerp(slide,chairFoot,daySeat),.097f+lift),
                    foot.Pitch*travel);
            }
            var a=Shoe(true,nearFoot);
            var b=Shoe(false,farFoot);
            pivot.Feet(root,ref a,ref b);
            float square=pivot.Frontal;
            float walk=Cos(2*PI*(phase-.02f))*travel;
            float high=1.148f-.035f*travel+.024f*Cos(4*PI*(phase-.24f))*travel;
            high=Min(high,.097f+Sqrt(Max(0,1.14f-Max(a.ankle.x*a.ankle.x,b.ankle.x*b.ankle.x))));
            Vector2 hip=new(-.025f*(1-square),Lerp(high,.642f,daySeat));
            var spread=Vector2.right*(.102f*square*pivot.HipSide);
            Leg(hip+spread,a.ankle,a.pitch,.538f,true,0);
            Leg(hip-spread,b.ankle,b.pitch,.538f,false,0);
            rig.Face(pivot.Side,true,square);
            dayGroup.sortingOrder=dayOrder;
            rig.DayLayers(true);
            float lean=(1.4f+2.5f*travel+31*g.lean+6*g.typing+12*g.pull+8*g.fatigue+50*g.sleep-13*g.stretch+9*g.panic)*(1-square);
            Vector2 waist=hip+Rotate(0,.119f+(.005f+.01f*g.panic)*Sin(time*(g.panic>0?5.1f:1.82f)),-.52f*lean);
            Piece chest=square>.72f?Piece.Front:square>.16f?Piece.Quarter:Piece.Chest;
            Piece head=g.panic>.05f?(g.glance>.55f?Piece.FearQuarter:Piece.Fear):Piece.Profile;
            if(g.back>.25f)
            {
                chest=g.back>.76f?Piece.Back:Piece.BackAngle;
                head=g.back>.76f?Piece.Nape:Piece.NapeAngle;
            }
            rig.Place(Joint.Spine,chest,waist,-lean);
            Vector2 neck=waist+Rotate(.001f,.524f,-lean);
            float gaze=-1+.75f*Sin(2*time)-16*g.pocket-9*g.pull+9*g.glance-24*g.nod-62*g.sleep-19*g.phone;
            rig.Place(Joint.Head,head,neck,gaze,expression:g.back>.25f||g.panic>.05f?null:dayFace);
            if(dayPortrait)rig.PortraitMaterial(g.back>.25f||g.panic>.05f?dayClothing:dayPortrait);
            Arm(false);
            Arm(true);
            void Arm(bool near)
            {
                float side=near?1:-1;
                Vector2 shoulder=waist+Rotate(-side*.04f,.408f,-lean);
                shoulder.x=Lerp(shoulder.x,waist.x-side*.19f,square);
                float upper=-6+13*side*walk+.6f*Sin(time*2);
                float lower=8+12*side*walk+3*travel;
                upper=Lerp(upper,-side*14,square);
                lower=Lerp(lower,-side*7,square);
                // Keep each wrist over the keyboard or supported on the thigh.
                float seated=daySeat*(1-g.lean);
                float desk=near?g.typing:Max(g.typing,daySeat*(1-g.plant));
                float beat=Sin(time*(15-9*g.fatigue)+side*1.57f);
                upper=Lerp(upper,Lerp(18,near?33:37,desk),seated);
                lower=Lerp(lower,Lerp(75,near?105:101,desk)+beat*1.65f*g.typing,seated);
                upper=Lerp(upper,131+side*8,g.stretch);
                lower=Lerp(lower,170+side*9,g.stretch);
                upper=Lerp(upper,near?73:79,g.sleep);
                lower=Lerp(lower,near?85:90,g.sleep);
                if(near)
                {
                    upper=Lerp(upper,-27,g.pocket);
                    lower=Lerp(lower,57,g.pocket);
                    upper=Lerp(upper,39,g.pull);
                    lower=Lerp(lower,46,g.pull);
                    upper=Lerp(upper,72,g.knock);
                    lower=Lerp(lower,142,g.knock);
                    upper=Lerp(upper,50,g.handle);
                    lower=Lerp(lower,100,g.handle);
                    upper=Lerp(upper,66,g.rub);
                    lower=Lerp(lower,198+3*Sin(time*9),g.rub);
                    upper=Lerp(upper,36,g.phone);
                    lower=Lerp(lower,149,g.phone);
                }
                rig.Place(near?Joint.NearElbow:Joint.FarElbow,Piece.Sleeve,shoulder,upper);
                Vector2 elbow=shoulder+Rotate(0,-.419f,upper);
                bool handset=near && g.phone>.33f;
                var part=near?Joint.NearWrist:Joint.FarWrist;
                if(handset)rig.Place(part,Piece.Action,elbow,lower);
                else rig.DayArm(part,near?watchArm:plainArm,elbow,lower-90);
            }
            return step;
        }
    }
}
