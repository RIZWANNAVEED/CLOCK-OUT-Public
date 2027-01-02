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
            internal float sit, lean, typing, knock, handle, pocket, back, pull, swivel;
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
            float turn=g.swivel;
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
            if(turn>0)
            {
                SeatedLeg(true,a.ankle);
                SeatedLeg(false,b.ankle);
            }
            void SeatedLeg(bool near,Vector2 ankle)
            {
                float side=near?1:-1;
                Vector2 thigh=hip+Vector2.right*(side*.092f*turn);
                Vector2 heel=Vector2.Lerp(ankle,new Vector2(side*.208f,.139f),turn);
                Vector2 knee=Vector2.Lerp(hip+new Vector2(.53f,-.04f),new Vector2(side*.17f,.598f),turn);
                rig.Place(near?Joint.NearThigh:Joint.FarThigh,Piece.Thigh,thigh,
                    DownAngle(knee-thigh),(knee-thigh).magnitude/.538f);
                rig.Place(near?Joint.NearShin:Joint.FarShin,Piece.Calf,knee,
                    DownAngle(heel-knee),(heel-knee).magnitude/.538f);
                rig.Place(near?Joint.NearShoe:Joint.FarShoe,turn>.74f?Piece.Heel:turn>.23f?Piece.HeelAngle:Piece.Shoe,heel,0);
            }
            rig.Face(pivot.Side,true,square);
            dayGroup.sortingOrder=dayOrder;
            rig.DayLayers(true,turn>.73f);
            float lean=(1.4f+2.5f*travel+31*g.lean+10*g.typing+12*g.pull+8*g.fatigue+50*g.sleep-13*g.stretch+9*g.panic)*(1-square);
            Vector2 waist=hip+Rotate(0,.119f+(.005f+.01f*g.panic)*Sin(time*(g.panic>0?5.1f:1.82f)),-.52f*lean);
            Piece chest=square>.72f?Piece.Front:square>.16f?Piece.Quarter:Piece.Chest;
            Piece head=g.panic>.05f?(g.glance>.55f?Piece.FearQuarter:Piece.Fear):Piece.Profile;
            if(g.back>.25f)
            {
                chest=g.back>.76f?Piece.Back:Piece.BackAngle;
                head=g.back>.76f?Piece.Nape:Piece.NapeAngle;
            }
            // Stage the fold in depth. Both forearms settle before the neck reaches them.
            float fold=SmoothStep(0,1,InverseLerp(.16f,1,g.sleep));
            float rest=SmoothStep(0,1,InverseLerp(0,.74f,g.sleep));
            float slump=.045f*g.fatigue+.048f*g.nod+.151f*fold;
            float breath=Sin(time*1.82f)*.006f;
            if(turn>.2f)
            {
                chest=turn>.73f?Piece.Back:Piece.BackAngle;
                head=turn>.73f && g.glance<.65f?Piece.Nape:Piece.NapeAngle;
            }
            waist=Vector2.Lerp(waist,new Vector2(.004f,.762f+breath),turn);
            lean=Lerp(lean,2.4f*fold-2*g.stretch+.42f*Sin(time*1.32f),turn);
            rig.Place(Joint.Spine,chest,waist,-lean,1-turn*slump/.524f);
            Vector2 neck=waist+Rotate(.001f,.524f-turn*slump,-lean);
            float gaze=-1-5*g.typing+.75f*Sin(2*time)-16*g.pocket-9*g.pull+9*g.glance-24*g.nod-62*g.sleep-19*g.phone;
            // The nape tucks behind the rounded back as the forehead comes to rest.
            neck.x+=turn*(.037f*g.glance+.023f*fold);
            neck.y-=turn*.107f*fold;
            gaze=Lerp(gaze,-7*g.glance-12*g.nod-8*fold+breath*80,turn);
            bool profile=turn<=.2f && g.back<=.25f && g.panic<=.05f;
            rig.Place(Joint.Head,head,neck,gaze,1-turn*(.14f*g.nod+.24f*fold),profile?dayFace:null);
            if(dayPortrait)rig.PortraitMaterial(profile?dayPortrait:dayClothing);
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
                // A changing frequency multiplied by absolute time caused rapid phase jumps.
                float beat=Sin(time*12+side*1.57f)*(1-.6f*g.fatigue);
                upper=Lerp(upper,Lerp(18,near?39:42,desk),seated);
                lower=Lerp(lower,Lerp(75,near?101:99,desk)+beat*.91f*g.typing,seated);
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
                Vector2 elbow=shoulder+Rotate(0,-.419f,upper);
                if(turn>0)
                {
                    // Project both forearms from separate planted elbows to key rows.
                    // The short lift between strikes never changes the target desk plane.
                    float tap=g.typing*(.5f+.5f*Sin(12*time+side*1.57f+.45f*Sin(3*time)));
                    float wipe=near?g.rub:0;
                    Vector2 socket=waist+Rotate(0,.408f-.79f*slump,-lean)+Vector2.right*(side*.182f);
                    shoulder=Vector2.Lerp(shoulder,socket,turn);
                    Vector2 bent=new(side*(.293f+.018f*rest),.866f+.018f*tap+.059f*rest);
                    bent.y+=.23f*wipe+.47f*g.stretch;
                    bent.x+=side*.17f*g.stretch;
                    elbow=Vector2.Lerp(elbow,bent,turn);
                    Vector2 keys=new((WorkdayFloor.Desk-x)/size-.027f+side*.164f+.012f*Sin(4*time+side),
                        1.18f/size+.017f*tap);
                    keys=Vector2.Lerp(keys,new Vector2(-side*.084f,.944f+side*.009f),rest);
                    keys=Vector2.Lerp(keys,neck+new Vector2(.09f,.12f),wipe);
                    keys=Vector2.Lerp(keys,new Vector2(side*.31f,1.79f),g.stretch);
                    if(near)keys=Vector2.Lerp(keys,new Vector2(.19f,.74f),g.pocket);
                    Vector2 tip=Vector2.Lerp(elbow+Rotate(0,-.466f,lower),keys,turn);
                    rig.Place(near?Joint.NearElbow:Joint.FarElbow,Piece.Sleeve,shoulder,
                        DownAngle(elbow-shoulder),(elbow-shoulder).magnitude/.419f);
                    rig.DeskReach(near,near?watchArm:plainArm,elbow,tip);
                    return;
                }
                rig.Place(near?Joint.NearElbow:Joint.FarElbow,Piece.Sleeve,shoulder,upper);
                bool handset=near && g.phone>.33f;
                var part=near?Joint.NearWrist:Joint.FarWrist;
                if(handset)rig.Place(part,Piece.Action,elbow,lower);
                else rig.DayArm(part,near?watchArm:plainArm,elbow,lower-90);
            }
            return step;
        }
    }
}
