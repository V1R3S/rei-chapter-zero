using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>A star on the end card, cut like a brass badge: gold when you earned it, a dark outline when not.</summary>
    public class Star : VisualElement
    {
        bool isLit;

        public bool IsLit
        {
            get => isLit;
            set { isLit = value; MarkDirtyRepaint(); }
        }

        public Star()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        void Draw(MeshGenerationContext context)
        {
            Painter2D paint = context.painter2D;
            Rect box = contentRect;
            float big = Mathf.Min(box.width, box.height) * 0.48f, small = big * 0.44f;
            paint.fillColor = isLit ? new Color(1f, 0.76f, 0.29f) : new Color(0.05f, 0.14f, 0.18f, 0.85f);
            paint.strokeColor = isLit ? new Color(0.62f, 0.42f, 0.12f) : new Color(0.37f, 0.57f, 0.6f, 0.8f);
            paint.lineWidth = 3f;
            paint.lineJoin = LineJoin.Round;
            paint.BeginPath();
            for (int i = 0; i < 10; i++)
            {
                float angle = (-90f + i * 36f) * Mathf.Deg2Rad, far = i % 2 == 0 ? big : small;
                Vector2 point = box.center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * far;
                if (i == 0) paint.MoveTo(point);
                else paint.LineTo(point);
            }
            paint.ClosePath();
            paint.Fill();
            paint.Stroke();
        }
    }
}
