using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// The picture for "The night won": the eight houses. The last window goes dark, and then somebody looks out of it.
    /// </summary>
    public class NightPicture : VisualElement
    {
        const float GoesDark = 0.6f, Fades = 0.25f, Looks = 1.25f, Opens = 0.12f, Lasts = 3f; // seconds
        const int Last = 5; // the house whose window burns longest

        static readonly Color Back = Hex(0x3f, 0x2f, 0x78), Front = Hex(0x49, 0x34, 0x7f), Roof = Hex(0x64, 0x40, 0x7c), Dark = Hex(0x2c, 0x1c, 0x4e), Lit = Hex(0xff, 0xb0, 0x2e), Eye = Hex(0xf8, 0xe9, 0xdd), Thread = Hex(0x64, 0x40, 0x7c);

        // The middle of its foot, half its width, the height of its wall and of its roof, how far the roof leans. The ones behind come first.
        static readonly (float x, float foot, float half, float wall, float roof, float lean)[] houses =
        {
            (150f, 262f, 52f, 96f, 58f, -10f), (418f, 238f, 46f, 104f, 66f, 8f), (690f, 236f, 54f, 88f, 56f, -7f), (905f, 258f, 47f, 108f, 60f, 12f),
            (268f, 304f, 64f, 100f, 72f, 9f), (560f, 300f, 70f, 112f, 80f, -9f), (800f, 306f, 60f, 92f, 64f, 6f), (54f, 312f, 50f, 84f, 56f, 7f)
        };

        float time;
        IVisualElementScheduledItem clock;

        public NightPicture()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        static Color Hex(byte r, byte g, byte b) => new Color32(r, g, b, 255);

        /// <summary>From the beginning: the last light still burns.</summary>
        public void Play()
        {
            clock?.Pause();
            time = 0f;
            clock = schedule.Execute(state => { time += state.deltaTime / 1000f; MarkDirtyRepaint(); }).Every(16).Until(() => time > Lasts);
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            Painter2D pen = context.painter2D;
            for (int i = 0; i < houses.Length; i++)
            {
                if (i == 4) Hill(pen, Roof, 268f, 0.4f);
                var h = houses[i];
                float top = h.foot - h.wall;
                Shape(pen, i < 4 ? Back : Front, new Vector2(h.x - h.half, 340f), new Vector2(h.x - h.half * 0.94f, top), new Vector2(h.x + h.half * 0.96f, top - 3f), new Vector2(h.x + h.half, 340f));
                if (i % 3 != 1) Shape(pen, Roof, new Vector2(h.x + h.half * 0.34f, top - h.roof * 0.9f), new Vector2(h.x + h.half * 0.62f, top - h.roof * 0.92f), new Vector2(h.x + h.half * 0.62f, top), new Vector2(h.x + h.half * 0.34f, top)); // a chimney without smoke
                Shape(pen, Roof, new Vector2(h.x - h.half * 1.24f, top + 8f), new Vector2(h.x + h.lean - 9f, top - h.roof), new Vector2(h.x + h.lean + 7f, top - h.roof - 3f), new Vector2(h.x + h.half * 1.22f, top + 5f));
                Window(pen, new Vector2(h.x, top + h.wall * 0.42f), i);
            }
            Hill(pen, Hex(0x35, 0x25, 0x64), 300f, 1f);
        }

        // The mountain they stand on. It hides their feet.
        static void Hill(Painter2D pen, Color color, float top, float strength)
        {
            pen.fillColor = Color.Lerp(Back, color, strength);
            pen.BeginPath();
            pen.MoveTo(new Vector2(-70f, 344f));
            pen.BezierCurveTo(new Vector2(120f, top - 12f), new Vector2(300f, top + 8f), new Vector2(480f, top - 4f));
            pen.BezierCurveTo(new Vector2(690f, top - 18f), new Vector2(860f, top + 6f), new Vector2(1030f, 344f));
            pen.ClosePath();
            pen.Fill();
        }

        void Window(Painter2D pen, Vector2 at, int house)
        {
            float W = house == Last ? 21f : 15f, H = house == Last ? 27f : 20f;
            float burns = house == Last ? 1f - Mathf.Clamp01((time - GoesDark) / Fades) : 0f;
            Shape(pen, Roof, at + new Vector2(-W - 5f, H + 5f), at + new Vector2(-W - 4f, -H - 4f), at + new Vector2(W + 5f, -H - 6f), at + new Vector2(W + 4f, H + 5f));
            Shape(pen, Color.Lerp(Dark, Lit, burns), at + new Vector2(-W, H), at + new Vector2(-W + 1f, -H + 1f), at + new Vector2(W, -H), at + new Vector2(W, H));
            float open = house == Last ? Mathf.Clamp01((time - Looks) / Opens) : 0f;
            if (open <= 0f)
            {
                Shape(pen, Roof, at + new Vector2(-1.5f, H), at + new Vector2(-1.5f, -H), at + new Vector2(1.5f, -H), at + new Vector2(1.5f, H));
                return;
            }
            // One of its eyes hangs on a thread
            Vector2 left = at + new Vector2(-8.5f, -8f), right = at + new Vector2(8f, 8f);
            Shape(pen, Thread, right + new Vector2(-0.8f, 0f), right + new Vector2(-0.8f, -20f), right + new Vector2(0.8f, -20f), right + new Vector2(0.8f, 0f));
            Round(pen, Eye, left, 6.4f, open);
            Round(pen, Eye, right, 7.2f, open);
            Round(pen, Dark, left + new Vector2(0.8f, 1f), 2.4f, open);
            Round(pen, Dark, right + new Vector2(0f, 1.6f), 2.7f, open);
        }

        static void Shape(Painter2D pen, Color color, params Vector2[] points)
        {
            pen.fillColor = color;
            pen.BeginPath();
            pen.MoveTo(points[0]);
            for (int i = 1; i < points.Length; i++) pen.LineTo(points[i]);
            pen.ClosePath();
            pen.Fill();
        }

        static void Round(Painter2D pen, Color color, Vector2 middle, float size, float open)
        {
            const int Corners = 14;
            pen.fillColor = color;
            pen.BeginPath();
            for (int i = 0; i < Corners; i++)
            {
                float a = i * Mathf.PI * 2f / Corners;
                Vector2 point = middle + new Vector2(Mathf.Cos(a) * size, Mathf.Sin(a) * size * open);
                if (i == 0) pen.MoveTo(point);
                else pen.LineTo(point);
            }
            pen.ClosePath();
            pen.Fill();
        }
    }
}
