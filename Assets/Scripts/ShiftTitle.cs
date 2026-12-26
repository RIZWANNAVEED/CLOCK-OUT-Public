using UnityEngine;
using UnityEngine.UI;

namespace ClockOut
{
    // Original condensed display lettering. Both the poster and the smaller menu use this outline.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class ShiftTitle : Graphic
    {
        public const float Aspect = 4.88f;
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var r = rectTransform.rect;
            Color32 ink = new Color32(240, 236, 219, 255);
            void Vertex(Vector2 p)
            {
                Vector2 uv = new(p.x / 488, p.y / 100);
                mesh.AddVert(r.min + r.size * uv, ink, uv);
            }
            void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
            {
                int n = mesh.currentVertCount;
                Vertex(a); Vertex(b); Vertex(c); Vertex(d);
                mesh.AddTriangle(n,n+1,n+2);
                mesh.AddTriangle(n,n+2,n+3);
            }
            void Bar(float x, float y, float w, float h) =>
                Quad(new(x,y), new(x,y+h), new(x+w,y+h), new(x+w,y));

            void Bowl(float x, bool closed, bool openTop = false)
            {
                Bar(x, 27, 19, openTop ? 73 : 46);
                if (closed) Bar(x+35, 27, 19, openTop ? 73 : 46);
                else { Bar(x+35, 27, 19, 10); Bar(x+35, 63, 19, 10); }
                for (int side = -1; side <= (openTop ? -1 : 1); side += 2)
                {
                    var centre = new Vector2(x+27, 50+23*side);
                    Vector2 dir = Vector2.right;
                    for (int j = 1; j <= 28; j++)
                    {
                        float angle = j * Mathf.PI / 28;
                        var next = new Vector2(Mathf.Cos(angle), side * Mathf.Sin(angle));
                        Quad(centre + 27*dir, centre + 27*next, centre + 8*next, centre + 8*dir);
                        dir = next;
                    }
                }
            }
            Bowl(0,false);
            Bar(61,0,19,100); Bar(80,0,26,17);
            Bowl(112,true);
            Bowl(173,false);
            Bar(234,0,19,100);
            Quad(new(253,30),new(253,62),new(270,100),new(290,100));
            Quad(new(251,51),new(269,60),new(291,0),new(270,0));
            ink = new Color32(230,55,42,255);
            Bowl(315,true);
            Bowl(376,true,true);
            Bar(436,83,52,17); Bar(452,0,20,83);
        }
    }
}
