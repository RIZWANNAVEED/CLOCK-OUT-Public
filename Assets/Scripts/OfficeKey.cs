using UnityEngine;
using UnityEngine.UI;

namespace ClockOut
{
    // A lightweight face for the touch buttons. Hit testing still uses the full label rectangle.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class OfficeKey : Graphic
    {
        int direction;
        bool pressed;
        float charge;

        public void Configure(int arrow)
        {
            direction = arrow;
            raycastTarget = false;
        }

        public void Display(Color tint, bool down, float progress = 0)
        {
            if (pressed == down && color == tint && Mathf.Approximately(charge, progress)) return;
            color = tint;
            pressed = down;
            charge = progress;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            var rect = rectTransform.rect;
            var centre = rect.center;
            float w = rect.width / 2 - 3;
            float h = rect.height / 2 - 4;
            Color accent = color;
            Color frame = new Color(accent.r, accent.g, accent.b, pressed ? .92f : .43f);
            Color wash = new Color(accent.r, accent.g, accent.b, pressed ? .18f : .045f);
            void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint)
            {
                int n = mesh.currentVertCount;
                mesh.AddVert(centre + a, tint, Vector2.zero);
                mesh.AddVert(centre + b, tint, Vector2.zero);
                mesh.AddVert(centre + c, tint, Vector2.zero);
                mesh.AddVert(centre + d, tint, Vector2.zero);
                mesh.AddTriangle(n, n+1, n+2);
                mesh.AddTriangle(n, n+2, n+3);
            }
            void Line(float ax, float ay, float bx, float by, float weight, Color tint)
            {
                Vector2 a = new(ax, ay), b = new(bx, by);
                Vector2 offset = Vector2.Perpendicular(b - a).normalized * (weight * .5f);
                Quad(a - offset, a + offset, b + offset, b - offset, tint);
            }

            const float cut = 12;
            Quad(new(-w,h-cut), new(w,h-cut), new(w,-h+cut), new(-w,-h+cut), wash);
            Quad(new(-w,h-cut), new(-w+cut,h), new(w,h), new(w,h-cut), wash);
            Quad(new(-w,-h+cut), new(w,-h+cut), new(w-cut,-h), new(-w,-h), wash);
            Line(-w, h-cut, -w+cut, h, 2, frame);
            Line(-w+cut, h, w, h, 2, frame);
            Line(w, h, w, h-13, 2, frame);
            Line(w, -h+cut, w-cut, -h, 2, frame);
            Line(w-cut, -h, -w, -h, 2, frame);
            Line(-w, -h, -w, -h+13, 2, frame);
            if (charge > 0)
                Line(-w, -h, Mathf.Lerp(-w, w-cut, charge), -h, 4, accent);

            if (direction == 0) return;
            float tip = direction * (pressed ? 16 : 10);
            Line(tip - direction*19, 19, tip, 0, 5, accent);
            Line(tip, 0, tip - direction*19, -19, 5, accent);
        }
    }
}
