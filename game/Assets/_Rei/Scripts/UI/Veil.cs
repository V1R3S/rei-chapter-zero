using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// The night closes around the hero like an eye, so nobody sees how the hero is moved. After a catch the dark shows
    /// for a moment what it was: the lamp, or the two eyes, one of them on its thread.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Veil : MonoBehaviour
    {
        const float SignTime = 0.42f, PopIn = 0.1f, PopOut = 0.08f; // seconds
        const int Corners = 56;

        [SerializeField] HeroMove hero;
        [SerializeField] Color color = new Color32(0x2c, 0x1c, 0x4e, 0xff), seen = new Color32(0xff, 0x4d, 0x5e, 0xff), ring = new Color32(0x57, 0x50, 0x98, 0xff), eye = new Color32(0xf8, 0xe9, 0xdd, 0xff);

        VisualElement sheet;
        Vector2 middle = new Vector2(0.5f, 0.5f); // of the hole, in parts of the picture
        float closed;                             // 0 open, 1 nothing to see
        float signSize;
        CaughtBy sign;

        void OnEnable()
        {
            sheet = new VisualElement { pickingMode = PickingMode.Ignore };
            sheet.StretchToParentSize();
            sheet.generateVisualContent += Draw;
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            Layers.Put(root, sheet, Layers.Veil);
        }

        void OnDisable() => sheet.RemoveFromHierarchy();

        public IEnumerator Fade(float to, float seconds)
        {
            float from = closed;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                Set(Mathf.SmoothStep(from, to, t / seconds));
                yield return null;
            }
            Set(to);
        }

        /// <summary>Only while everything is dark: what has caught you.</summary>
        public IEnumerator ShowSign(CaughtBy by)
        {
            sign = by;
            for (float t = 0f; t < SignTime; t += Time.deltaTime)
            {
                signSize = Mathf.Min(Mathf.SmoothStep(0f, 1.12f, t / PopIn), Mathf.SmoothStep(0f, 1f, (SignTime - t) / PopOut), t > PopIn * 1.6f ? 1f : 1.12f);
                sheet.MarkDirtyRepaint();
                yield return null;
            }
            signSize = 0f;
            sheet.MarkDirtyRepaint();
        }

        void Set(float value)
        {
            closed = value;
            Camera view = Camera.main;
            if (view && hero && hero.gameObject.activeInHierarchy)
            {
                Vector3 at = view.WorldToViewportPoint(hero.transform.position + Vector3.up * 0.6f);
                middle = at.z > 0f ? new Vector2(Mathf.Clamp(at.x, 0.15f, 0.85f), 1f - Mathf.Clamp(at.y, 0.15f, 0.85f)) : new Vector2(0.5f, 0.5f);
            }
            else middle = new Vector2(0.5f, 0.5f);
            sheet.MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            if (closed <= 0f) return;
            Rect all = sheet.contentRect;
            Painter2D pen = context.painter2D;
            pen.fillColor = color;
            pen.BeginPath();
            pen.MoveTo(new Vector2(0f, 0f));
            pen.LineTo(new Vector2(all.width, 0f));
            pen.LineTo(new Vector2(all.width, all.height));
            pen.LineTo(new Vector2(0f, all.height));
            pen.ClosePath();
            if (closed < 1f)
            {
                var hole = new Vector2(middle.x * all.width, middle.y * all.height);
                float farthest = new Vector2(Mathf.Max(hole.x, all.width - hole.x), Mathf.Max(hole.y, all.height - hole.y)).magnitude;
                float size = farthest * (1f - closed) * 1.05f;
                for (int i = 0; i <= Corners; i++) // a little crooked, like everything here
                {
                    float angle = i * Mathf.PI * 2f / Corners;
                    float r = size * (1f + 0.035f * Mathf.Sin(angle * 3f + 1f) + 0.02f * Mathf.Sin(angle * 5f));
                    var at = hole + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
                    if (i == 0) pen.MoveTo(at); else pen.LineTo(at);
                }
                pen.ClosePath();
            }
            pen.Fill(FillRule.OddEven);
            if (signSize <= 0f || closed < 1f) return;

            var centre = new Vector2(all.width / 2f, all.height / 2f);
            float unit = all.height / 1080f * signSize;
            if (sign == CaughtBy.Light)
            {
                // The lamp of the giant as it looks at you: its heavy ring, and in it the red light
                Disc(pen, centre, 150f * unit, new Color(seen.r, seen.g, seen.b, 0.12f));
                Rough(pen, centre, 112f * unit, ring);
                Rough(pen, centre, 82f * unit, Color.Lerp(color, ring, 0.35f));
                Disc(pen, centre, 66f * unit, seen);
                Disc(pen, centre + new Vector2(-6f, -7f) * unit, 34f * unit, Color.Lerp(seen, eye, 0.55f));
                return;
            }
            Vector2 fast = centre + new Vector2(72f, -26f) * unit, loose = centre + new Vector2(-70f, 40f) * unit;
            pen.strokeColor = eye;
            pen.lineWidth = 5f * unit;
            pen.BeginPath();
            pen.MoveTo(centre + new Vector2(-62f, -52f) * unit);
            pen.LineTo(loose);
            pen.Stroke();
            foreach (Vector2 one in new[] { fast, loose })
            {
                Disc(pen, one, 36f * unit, eye);
                Disc(pen, one, 9f * unit, color);
            }
        }

        // Cut from stone, not from a circle
        static void Rough(Painter2D pen, Vector2 at, float radius, Color color)
        {
            const int Edges = 11;
            pen.fillColor = color;
            pen.BeginPath();
            for (int i = 0; i < Edges; i++)
            {
                float angle = i * Mathf.PI * 2f / Edges + 0.2f, r = radius * (1f + 0.045f * Mathf.Sin(i * 2.4f));
                var point = at + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * r;
                if (i == 0) pen.MoveTo(point); else pen.LineTo(point);
            }
            pen.ClosePath();
            pen.Fill();
        }

        static void Disc(Painter2D pen, Vector2 at, float radius, Color color)
        {
            pen.fillColor = color;
            pen.BeginPath();
            pen.Arc(at, radius, 0f, 360f);
            pen.Fill();
        }
    }
}
