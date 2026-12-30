using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    sealed partial class RoadCity
    {
        // Road, glass contact and release all sample the same face and clothing.
        internal static Rect ContactUV(int look)=>new((look%2)*.5f+.002f,look<2?.511f:.003f,.496f,look<2?.488f:.496f);

        void StreetRunner(float x,float z,int look,float phase,float direction,bool fast)
        {
            // Same travel and hit test. Let each build carry its own cadence and shoulder drop.
            float rhythm=look switch {1=>.91f,2=>1.105f,3=>.965f,_=>1f};
            float cycle=phase*rhythm*2*PI;
            float step=Sin(cycle),rock=Cos(cycle);
            float push=fast?1:.16f;
            float scale=look==2?.94f:look==1?1.035f:1;
            float hip=(.891f-.063f*Abs(rock)*push)*scale;
            float drift=.032f*step+.035f*direction;
            Ground(light,x,z-.6f,1.53f,1.46f,Whole,new Color(0,0,0,.91f));

            // The original Pursuit frontal leg supplies cloth, knee and shoe.
            // Opposite feet plant on the asphalt as the pelvis travels over them.
            var trousers=look==1?new Color(.38f,.45f,.56f):Gray(.53f);
            void Segment(Vector3 low,Vector3 high,float lower,float upper,Rect slice)
            {
                Vector3 a=Vector3.right*lower,b=Vector3.right*upper;
                infected.Face(low-a,low+a,high+b,high-b,slice,trousers);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float stride=step*side*push;
                float lift=Max(0,-rock*side)*push;
                float across=direction*stride;
                float footX=x+.103f*side+across*.111f-direction*.116f*lift;
                float footZ=z+stride*.32f+.076f*lift;
                float toe=.012f+lift*lift*.269f;
                var foot=P(footX,toe,footZ);
                var knee=P(x+.102f*side+across*.08f+direction*(.068f+.121f*lift),.454f*scale+.103f*lift,
                    z-.12f+.15f*stride-.21f*lift);
                var thigh=P(x+drift+.097f*side,hip+.06f,z);
                var ankle=foot+new Vector3(-direction*.029f,.15f,.036f);
                Segment(foot,ankle,.089f,.063f,new Rect(.107f,.012f,.044f,.117f));
                Segment(ankle-Vector3.up*.025f,knee,.064f,.092f,new Rect(.115f,.118f,.052f,.264f));
                Segment(knee-Vector3.up*.028f,thigh,.09f,.115f,new Rect(.13f,.384f,.055f,.146f));
            }

            Rect uv=ContactUV(look);
            float width=scale*(look==2?.92f:.99f);
            float lean=.108f*direction+.028f*step;
            float chest=hip+.215f*scale;
            // Continue the shirt down to the belt with the lower centre of its own cell.
            var hem=new Rect(uv.x+uv.width*.332f,uv.y+.001f,uv.width*.336f,.077f);
            Board(people,x+drift,hip-.05f,z-.046f,.395f*scale,chest-hip+.09f,hem,Gray(.75f),lean*.42f);
            var origin=P(x+drift+lean*.42f,chest,z-.08f);
            float reach=width*.667f;
            Vector3 At(int col,int top)
            {
                float side=(col-2)*.25f;
                float sway=side*(rock*.04f+(look==1?-.085f:look==3?.069f:0));
                float arms=Abs(side)>.42f?step*side*(look==2?.21f:look==1?.11f:.16f)*push:0;
                return origin+new Vector3(width*side+lean*.58f*top,reach*top+sway+arms,0);
            }
            for(int n=0;n<4;n++)
            {
                var strip=new Rect(uv.x+uv.width*n*.25f,uv.y,uv.width*.25f,uv.height);
                people.Face(At(n,0),At(n+1,0),At(n+1,1),At(n,1),strip,Gray(.94f));
            }
        }
    }
}
