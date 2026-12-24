using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// A picture that is never still: every point of it drifts on its own small circle, once in 3.6 seconds. That is how the
    /// logo moves in the README on GitHub (there the points of its outline drift), and here a wave runs through it as well,
    /// like cloth on a line. It is drawn as a grid of points, so nothing is cut and nothing is blurred.
    /// </summary>
    public class Wobbly : VisualElement
    {
        const int Across = 16, Down = 10;
        const float Round = 3.6f;      // seconds for one round, like in the README
        const float Far = 0.0075f;     // how far a point drifts, as a part of the height of the picture
        const float Wave = 0.009f;     // and how far the wave lifts it

        readonly Texture2D picture;

        public Wobbly(Texture2D picture)
        {
            this.picture = picture;
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            schedule.Execute(MarkDirtyRepaint).Every(33);
        }

        static float Chance(int x, int y, int seed) => Mathf.Abs(Mathf.Sin(x * 12.9898f + y * 78.233f + seed * 37.719f) * 43758.5453f) % 1f;

        void Draw(MeshGenerationContext context)
        {
            Rect box = contentRect;
            if (picture == null || box.width < 2f || box.height < 2f) return;
            MeshWriteData mesh = context.Allocate((Across + 1) * (Down + 1), Across * Down * 6, picture);
            Rect uv = mesh.uvRegion;
            float t = Time.unscaledTime * (Mathf.PI * 2f / Round);
            for (int y = 0; y <= Down; y++)
                for (int x = 0; x <= Across; x++)
                {
                    float u = (float)x / Across, v = (float)y / Down;
                    float own = Chance(x, y, 1) * Mathf.PI * 2f, far = box.height * Far * (0.5f + Chance(x, y, 2));
                    float wave = Mathf.Sin(t * 0.5f + u * 4.2f + v * 1.7f) * box.height * Wave;
                    var at = new Vector3(box.x + u * box.width + Mathf.Cos(t + own) * far, box.y + v * box.height + Mathf.Sin(t + own) * far + wave, Vertex.nearZ);
                    mesh.SetNextVertex(new Vertex { position = at, tint = Color.white, uv = new Vector2(uv.x + u * uv.width, uv.y + (1f - v) * uv.height) });
                }
            for (int y = 0; y < Down; y++)
                for (int x = 0; x < Across; x++)
                {
                    int a = y * (Across + 1) + x, b = a + 1, c = a + Across + 1, d = c + 1;
                    mesh.SetNextIndex((ushort)a); mesh.SetNextIndex((ushort)b); mesh.SetNextIndex((ushort)d);
                    mesh.SetNextIndex((ushort)a); mesh.SetNextIndex((ushort)d); mesh.SetNextIndex((ushort)c);
                }
        }
    }
}
