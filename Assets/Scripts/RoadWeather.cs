using UnityEngine;
using static UnityEngine.Mathf;

namespace ClockOut
{
    sealed partial class RoadCity
    {
        void Frontage(float x,float z,float h,int side,int style,Rect tile)
        {
            if(z-eyeZ<84)Wall(reflections,x,z,20,-h,tile,Gray(.83f));
            if(style!=1 && style!=3)return;
            // A canopy with a soffit and a narrow return casts the shopfront
            // into shadow. Keep the pavement edge and roadway free.
            float edge=x-side*1.25f;
            float lintel=style==3?h*.295f:h*.325f;
            Ground(steel,(x+edge)*.5f,z+.14f,1.25f,19.72f,Whole,Gray(.018f),lintel);
            Wall(steel,edge,z+.14f,19.72f,.125f,Whole,Gray(.054f),lintel);
            for(int i=0;i<4;i++)
            {
                float at=z+2.7f+4.75f*i;
                if(FloorToInt(at)%3==1)continue;
                Wall(steel,edge+side*.15f,at,1.26f,.057f,Whole,new Color(.81f,.66f,.42f),lintel-.099f);
                Bloom(edge,lintel-.18f,at,2.85f,new Color(.91f,.46f,.16f,.37f));
                Ground(glints,side*7.74f,at-7,3.34f,9,Whole,new Color(.86f,.34f,.09f,.34f),.149f);
            }
        }

        void Cables(float z,int side)
        {
            // Follow the bend and hang slack between consecutive street lamps.
            for(int line=0;line<2;line++)
            {
                Vector3 a=P(side*6.85f,5.86f-line*.29f,z);
                for(int i=1;i<=6;i++)
                {
                    float u=i/6f;
                    var b=P(side*6.85f,5.86f-line*.29f-(.66f+.28f*line)*4*u*(1-u),z+u*24);
                    var edge=Vector3.up*.028f;
                    steel.Face(a,b,b+edge,a+edge,Whole,Gray(.009f));
                    a=b;
                }
            }
        }
    }
}
