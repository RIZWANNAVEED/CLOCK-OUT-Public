using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Joint=ClockOut.OfficeRig.Joint;
using Piece=ClockOut.OfficeRig.Piece;

namespace ClockOut
{
    internal struct StreetPose
    {
        public int side;
        public float recoil,cycle,runBlend;
        public float bow,drop,nod,grip,treads;
        public Vector2 nearGoal,farGoal;
        public bool house,settled;
        public float foothold,hang,gesture,wall;
        public Vector2 nearFoot,farFoot;
        public float stride,pace,effort,slide,slip,push,reach,climb,rung,relief,vault,crouch,crawl,stairs,kneel,embrace;
        public bool walking;
    }
    public sealed partial class CharacterMotion
    {
        SortingGroup laneOrder;
        internal CharacterMotion StreetCopy(Transform parent,int layer,Material mat,Color tint)
        {
            var go=new GameObject(walker?"Pursuer":"Ayaan • street");
            go.transform.SetParent(parent,false);
            var a=go.AddComponent<CharacterMotion>();
            a.walker=walker;a.openJaw=openJaw;a.clenched=clenched;
            a.pieces=pieces;a.turnArt=turnArt;
            a.laneOrder=go.AddComponent<SortingGroup>();
            SpriteRenderer Template(string name)
            {
                var part=new GameObject(name);part.transform.SetParent(go.transform,false);
                var r=part.AddComponent<SpriteRenderer>();r.sharedMaterial=mat;r.color=tint;
                return r;
            }
            a.body=Template("Actor");a.reflection=Template("Reflection");a.castShadow=Template("Cast");
            a.rig=new OfficeRig(walker,pieces,turnArt,a.body,a.reflection,a.castShadow);
            a.rig.SetPresentation(mat,layer);
            a.reflection.gameObject.SetActive(false);
            // No secondary image under the asphalt on this camera.
            foreach(var r in a.castShadow.GetComponentsInChildren<SpriteRenderer>())r.enabled=false;
            a.pivot.Advance(1,.21f,0,false);
            return a;
        }
        internal void Street(Vector2 position,int order,float dt,StreetPose p,OfficeEncounter capture=null,float age=0)
        {
            // Independent rooms have different origins. Never blend across a camera cut.
            bool cut=Abs(position.x-transform.localPosition.x)>1.5f;
            transform.localPosition=position;
            laneOrder.sortingOrder=order;
            if(walker)rig.Dress(Role);
            if(capture!=null){Grapple(capture,dt,age);return;}
            clock+=dt;
            pivot.Advance(p.side==0?1:p.side,.23f,cut?0:dt,p.pace>.05f);
            float front=pivot.Frontal;
            rig.Face(pivot.Side,false,front);
            rig.Resist(false);
            float rest=Sin(clock*(walker?4.4f:5.7f));
            float wobble=Sin(4*PI*(p.stride-.12f));
            bool tracking=walker && p.cycle>0;
            float running=tracking?p.runBlend*p.pace:p.walking?0:p.pace;
            float move=p.pace*(1-p.slide)*(1-p.climb);
            float bob=.017f*rest+.044f*wobble*move;
            if(tracking)bob=Lerp(bob,-.053f*Cos(4*PI*(p.stride-.085f)),running);
            float lean=(walker?23:7)+running*11+6*p.effort+rest*2*p.effort-6*p.relief;
            if(walker)lean+=WalkerCast.Posture(Role,p.stride,move)*(1-p.grip);
            if(tracking)lean-=running*(5+2.4f*Sin(2*PI*p.stride))*(1-p.grip);
            lean=Lerp(lean,14,p.climb);
            lean=Lerp(lean,-37,p.slide)+25*p.slip+5*p.push-54*p.recoil;
            lean=Lerp(lean,48,p.vault);
            float h=Lerp(1.072f-.051f*running+bob,.205f,p.slide)-.18f*p.slip;
            h=Lerp(h,.56f,p.vault);
            h=Lerp(h,.59f+bob,p.crouch);
            lean=Lerp(lean,34+wobble*2,p.crouch);
            h=Lerp(h,.43f+.019f*wobble,p.crawl);
            lean=Lerp(lean,81,p.crawl);
            h=Lerp(h,.57f,p.kneel);
            lean+=26*p.kneel+9*p.stairs;
            if(p.house)
            {
                lean+=p.bow;
                h-=p.drop+Lerp(-.034f,.041f,Max(move,Max(p.stairs,Max(p.grip,p.crouch))));
            }
            // Keep the pelvis still during the exchange. Breathing stays above the waist.
            if(p.settled){h=1.105f;lean=3+.55f*rest+p.gesture*2;}
            var hip=new Vector2(-.08f*p.push,h);
            var waist=hip+Rotate(0,walker?.065f:.119f,-lean*.52f*(1-front));
            float angle=-lean*(1-front);
            rig.Place(Joint.Spine,front>.7f?Piece.Front:front>.18f?Piece.Quarter:Piece.Chest,waist,angle);
            var neck=waist+Rotate(0,walker?.55f:.522f,angle);
            Piece face=walker?front>.7f?Piece.HeadFront:front>.18f?Piece.Turn:Piece.Profile:
                front>.7f?Piece.FearCentre:front>.18f?Piece.FearQuarter:p.relief>.54f?Piece.Profile:Piece.Fear;
            rig.Place(Joint.Head,face,neck,(-p.nod-22*p.crawl-5-9*p.slip-6*p.effort+17*p.climb+9*p.relief+14*p.slide+rest*1.5f)*(1-front));
            float bone=walker?.555f:.538f;
            var left=Foot(true);var right=Foot(false);
            if(p.crawl<=.01f)
            {
                // Resolve both supports together in stage space before mirroring the rig.
                // Keep authored wall, ladder and stair contacts on their exact targets.
                if(!pivot.Active || p.wall<=0 && p.climb<=0 && p.stairs<=0 && p.foothold<=0 && p.vault<=0)
                    pivot.Feet(position.x,ref left,ref right);
                Plant(ref left,true);
                Plant(ref right,false);
            }
            RememberImpact(hip,left,right);
            Arm(true);Arm(false);

            void Plant(ref (Vector2 ankle,float pitch) target,bool near)
            {
                Vector2 socket=hip+Vector2.right*((near?.09f:-.09f)*front*pivot.HipSide);
                target.ankle=socket+Vector2.ClampMagnitude(target.ankle-socket,2*bone);
                Leg(socket,target.ankle,target.pitch,bone,near,0);
            }
            (Vector2,float) Foot(bool near)
            {
                float phase=Repeat(p.stride+(near?0:.5f),1);
                float support=tracking?Lerp(.55f,.34f,p.runBlend):p.walking?.55f:.31f;
                float lift=Clamp01((phase-support)/(1-support));
                float span=tracking?p.cycle*support:(p.walking?1.48f:2.95f)*support*(walker?WalkerCast.Stride(Role):1);
                float sweep=phase<support?.5f-phase/support:SmoothStep(-.5f,.5f,lift);
                float rise=Sin(PI*lift);
                float sole=walker?.106f:.097f;
                float pitch=-(p.walking?19:52)*rise*(1-lift)*1.6f*move;
                var foot=new Vector2(Lerp(near?.22f:-.24f,sweep*span,move),
                    sole+move*rise*(p.walking?.135f:.445f));
                if(tracking)
                {
                    // Fold at toe-off, recover under the hip and flatten the sole before loading.
                    float roll=rise*(1-lift);
                    foot.x-=.19f*roll*running;
                    foot.y=sole+move*rise*rise*Lerp(.115f,.38f,p.runBlend);
                    pitch=-roll*Lerp(27,81,p.runBlend)*move+9*rise*lift*lift*running;
                }
                foot=Vector2.Lerp(foot,new Vector2(near?.99f:.69f,sole+.04f),p.slide);
                pitch=Lerp(pitch,near?49:21,p.slide);
                if(p.foothold>0)foot=Vector2.Lerp(foot,near?p.nearFoot:p.farFoot,p.foothold);
                if(p.house && p.stairs>0)
                {
                    // Plant on a tread. The other foot swings past it to the next riser.
                    int n=Min(FinaleRun.Steps-1,FloorToInt(p.treads));
                    float u=Clamp01(p.treads-n);
                    bool swing=(n%2==0)==near;
                    float tread=swing?Lerp(Max(0,n-1),n+1,SmoothStep(0,1,u)):n;
                    float delta=tread-p.treads;
                    foot.x=delta*(FinaleRun.Landing-FinaleRun.Stair)/FinaleRun.Steps+(near?.028f:-.028f);
                    foot.y=sole+delta*FinaleRun.Height/FinaleRun.Steps+(swing?.14f*Sin(PI*u):0);
                    pitch=swing?-12*Sin(PI*u):0;
                }
                else foot.y+=p.stairs*(.145f*rise+.55f*foot.x);
                foot=Vector2.Lerp(foot,new Vector2(near?-.32f:-.45f,.12f),p.kneel);
                pitch=Lerp(pitch,-62,p.kneel);
                float step=Cos(PI*p.rung)*(near?1:-1);
                foot=Vector2.Lerp(foot,new Vector2(.36f-.15f*Abs(Sin(PI*p.rung)),sole+.31f+.21f*step),p.climb);
                foot=Vector2.Lerp(foot,new Vector2(near?.54f:-.24f,near?.36f:.31f),p.vault);
                if(p.wall>0)
                {
                    foot=Vector2.Lerp(foot,near?p.nearFoot:p.farFoot,p.wall);
                    pitch=Lerp(pitch,0,p.wall);
                }
                if(p.crawl>.01f)
                {
                    foot=hip+Vector2.ClampMagnitude(foot-hip,2*bone);
                    // Support travels the same distance as the root in the opposite direction.
                    float drop=near?p.hang:0;
                    var knee=new Vector2(-.21f+.85f*support*sweep,.089f+.13f*rise);
                    knee=Vector2.Lerp(knee,new Vector2(-.20f,-.065f),drop);
                    var ankle=knee+Vector2.Lerp(new Vector2(-.51f,.072f-.04f*rise),new Vector2(-.075f,-.528f),drop);
                    pitch=Lerp(pitch,-19+drop*9,p.crawl);
                    var d=foot-hip;
                    var regular=hip+.5f*d+Vector2.Perpendicular(d).normalized*Sqrt(Max(0,bone*bone-.25f*d.sqrMagnitude));
                    knee=Vector2.Lerp(regular,knee,p.crawl);
                    foot=Vector2.Lerp(foot,ankle,p.crawl);
                    rig.Place(near?Joint.NearThigh:Joint.FarThigh,Piece.Thigh,hip,DownAngle(knee-hip),(knee-hip).magnitude/bone);
                    rig.Place(near?Joint.NearShin:Joint.FarShin,Piece.Calf,knee,DownAngle(foot-knee),(foot-knee).magnitude/bone);
                    rig.Place(near?Joint.NearShoe:Joint.FarShoe,Piece.Shoe,foot,pitch);
                }
                return (foot,pitch);
            }
            void Arm(bool near)
            {
                float s=near?1:-1;
                var shoulder=waist+Rotate(-s*.04f,walker?.431f:.408f,angle);
                float swing=-s*Cos(2*PI*(p.stride-.15f))*move;
                float upper=walker?42+21*swing:-6+Lerp(20,46,running)*swing;
                float lower=walker?81+19*swing:upper+Lerp(35,80,running);
                if(walker)WalkerCast.Arms(Role,near,swing,ref upper,ref lower);
                if(tracking)
                {
                    float drive=-s*Cos(2*PI*(p.stride-.035f));
                    float lag=-s*Cos(2*PI*(p.stride-.116f));
                    upper+=running*(35*drive-21*swing-14);
                    lower+=running*(25*lag-19*swing-6);
                }
                upper=Lerp(upper,near?-35:44,p.slide);
                lower=Lerp(lower,near?10:100,p.slide);
                upper=Lerp(upper,60+17*p.push,p.reach);
                lower=Lerp(lower,128-30*p.push,p.reach);
                float alternate=s*Cos(p.rung*PI);
                upper=Lerp(upper,94-32*alternate,p.climb);
                lower=Lerp(lower,157-11*alternate,p.climb);
                upper=Lerp(upper,-18f,p.vault);
                lower=Lerp(lower,22f,p.vault);
                float pull=Cos(2*PI*p.stride)*s*move;
                upper=Lerp(upper,15-27*pull,p.crawl);
                lower=Lerp(lower,67-15*pull,p.crawl);
                upper=Lerp(upper,near?91:66,p.embrace);
                lower=Lerp(lower,near?104:86,p.embrace);
                upper=Lerp(upper,22+rest*6,p.kneel);
                lower=Lerp(lower,147+rest*7,p.kneel);
                if(p.settled && near){upper+=9*p.gesture;lower+=44*p.gesture;}
                float length=walker?.435f:.419f;
                float grip=Max(p.grip,p.crawl);
                if(grip>0)
                {
                    Vector2 palm=near?p.nearGoal:p.farGoal;
                    if(p.crawl>0)
                    {
                        float phase=Repeat(p.stride+(near?.5f:0),1);
                        float lift=Clamp01((phase-.55f)/.45f);
                        float sweep=phase<.55f?.5f-phase/.55f:SmoothStep(-.5f,.5f,lift);
                        palm=Vector2.Lerp(palm,new Vector2(.78f+.85f*.55f*sweep,.063f+.125f*Sin(PI*lift)),p.crawl);
                    }
                    var aim=palm-shoulder;
                    float bend=Acos(Clamp(aim.magnitude/(2*length),.035f,1))*Rad2Deg;
                    float dir=DownAngle(aim);
                    upper=LerpAngle(upper,dir-bend,grip);
                    lower=LerpAngle(lower,dir+bend,grip);
                }
                // Open the shoulders into the front view. Keep reaching hands on their props.
                if(front>0 && grip<1)
                {
                    float square=front*(1-grip)*(1-p.climb)*(1-p.wall);
                    float side=-s*pivot.Side;
                    shoulder.x=Lerp(shoulder.x,waist.x+side*.19f,square);
                    upper=LerpAngle(upper,side*(walker?25:14),square);
                    lower=LerpAngle(lower,-side*(walker?12:24),square);
                }
                var elbow=shoulder+Rotate(0,-length,upper);
                rig.Place(near?Joint.NearElbow:Joint.FarElbow,Piece.Sleeve,shoulder,upper);
                rig.Place(near?Joint.NearWrist:Joint.FarWrist,near?Piece.NearArm:Piece.FarArm,elbow,lower);
            }
        }
    }
}
