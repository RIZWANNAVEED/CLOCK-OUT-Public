using UnityEngine;
using UnityEngine.UI;

namespace ClockOut
{
    // Vector corners and hearts avoid dependence on device emoji fonts.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class MessageShape : MaskableGraphic
    {
        public float Radius { get; set; }
        public bool SoftShadow { get; set; }
        public bool Heart { get; set; }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r = rectTransform.rect;
            mesh.AddVert(r.center,color,Vector2.zero);
            const int Count = 48;
            for (int i=0;i<Count;i++)
            {
                Vector2 p;
                if (SoftShadow)
                {
                    float theta=i*(2*Mathf.PI/Count);
                    p=new Vector2(r.width*.5f*Mathf.Cos(theta),r.height*.5f*Mathf.Sin(theta));
                }
                else if (Heart)
                {
                    float a = i*(2*Mathf.PI/Count);
                    float s = Mathf.Sin(a);
                    p = new Vector2(r.width*.5f*s*s*s,r.height*(13*Mathf.Cos(a)-5*Mathf.Cos(2*a)
                        -2*Mathf.Cos(3*a)-Mathf.Cos(4*a)+2)/32);
                }
                else
                {
                    int corner = i/12;
                    float angle = (corner+(i%12)/11f)*Mathf.PI*.5f;
                    p = new Vector2((corner==0 || corner==3 ? 1 : -1)*(r.width*.5f-Radius),
                        (corner<2 ? 1 : -1)*(r.height*.5f-Radius));
                    p += new Vector2(Mathf.Cos(angle),Mathf.Sin(angle))*Radius;
                }
                mesh.AddVert(r.center+p,SoftShadow?Color.clear:color,Vector2.zero);
            }
            for (int i=0;i<Count;i++) mesh.AddTriangle(0,i+1,(i+1)%Count+1);
        }
    }
}
