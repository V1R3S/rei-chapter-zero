using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// Eight small brass lanterns on a cord in the corner: your lives. They are hidden while you play (Khaled: "the lights on top are
    /// annoying"). When you lose one they come down, the lantern flickers, goes out and swings, and after a few seconds they are gone again.
    /// How they look is in Screens.uss (.lamps, .lamp).
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class LightsLeft : MonoBehaviour
    {
        const float DieTime = 0.7f, Swell = 1.35f; // seconds, and how big a lantern gets for a moment before it dies
        const float BackAfter = 0.35f, BackEvery = 0.22f, BackTime = 0.3f; // seconds: after a lost night they burn again one by one
        const float SwingTime = 2.6f, SwingFar = 26f; // seconds a dead lantern swings on, and degrees at first
        const float SeenFor = 4.5f, FadeTime = 0.6f; // seconds the row stays after a change, and seconds it takes to come and go

        [SerializeField] RunState run;
        [SerializeField] GameFlow flow;

        readonly VisualElement[] lamps = new VisualElement[RunState.AllLights];
        readonly float[] swings = new float[RunState.AllLights]; // seconds since it was pushed, or -1
        VisualElement row;
        int dying = -1, shown = RunState.AllLights;
        float dyingFor, backFor = -1f;
        int firstBack; // the lanterns from here on come back
        float seenUntil = -1f, seen; // unscaled seconds until the row hides again, and how much of it is there (0 to 1)

        void OnEnable()
        {
            row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("lamps");
            var cord = new VisualElement { pickingMode = PickingMode.Ignore };
            cord.AddToClassList("cord");
            row.Add(cord);
            for (int i = 0; i < lamps.Length; i++)
            {
                VisualElement lamp = lamps[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                lamp.AddToClassList("lamp");
                row.Add(lamp);
                swings[i] = -1f;
            }
            Layers.Put(GetComponent<UIDocument>().rootVisualElement, row, Layers.Lights); // over the veil: you see your light go out
            Paint(run.Lights);
            run.HouseWentDark += Die;
            run.LightsCameBack += ComeBack;
            flow.Changed += Show;
            Show(flow.Now);
        }

        void OnDisable()
        {
            run.HouseWentDark -= Die;
            run.LightsCameBack -= ComeBack;
            flow.Changed -= Show;
        }

        // Not over the title and not in the bus: there you see the lights themselves.
        void Show(GameFlow.State state) => row.style.display = state == GameFlow.State.Title || state == GameFlow.State.Bus || state == GameFlow.State.End ? DisplayStyle.None : DisplayStyle.Flex;

        void Light(int i, bool on) => lamps[i].EnableInClassList("lamp--dark", !on);

        // After a lost night, but not when a new game begins with all of them
        void ComeBack(int lights)
        {
            bool oneByOne = shown == 0 && lights < RunState.AllLights;
            if (oneByOne) seenUntil = Time.unscaledTime + SeenFor + 2f;
            Paint(oneByOne ? 0 : lights);
            firstBack = lamps.Length - lights;
            backFor = oneByOne ? 0f : -1f;
            shown = lights;
        }

        void Paint(int lights)
        {
            shown = lights;
            backFor = -1f;
            dying = -1;
            for (int i = 0; i < lamps.Length; i++)
            {
                Light(i, i >= lamps.Length - lights);
                lamps[i].style.scale = new Scale(Vector2.one);
            }
        }

        void Die(int house, int left)
        {
            Paint(left + 1);
            seenUntil = Time.unscaledTime + SeenFor;
            shown = left;
            dying = house;
            dyingFor = 0f;
            swings[house] = 0f;
        }

        void Update()
        {
            float t = Time.unscaledTime;
            seen = Mathf.MoveTowards(seen, t < seenUntil ? 1f : 0f, Time.unscaledDeltaTime / FadeTime);
            row.style.opacity = seen;
            row.style.translate = new Translate(0f, (1f - seen) * -40f);
            for (int i = 0; i < lamps.Length; i++)
            {
                // They all hang on one cord in the wind. One that has just died swings far, and comes to rest.
                float angle = Mathf.Sin(t * 1.3f + i * 0.9f) * 2.2f;
                if (swings[i] >= 0f)
                {
                    swings[i] += Time.deltaTime;
                    float left = 1f - swings[i] / SwingTime;
                    if (left <= 0f) swings[i] = -1f;
                    else angle += Mathf.Sin(swings[i] * 9f) * SwingFar * left * left;
                }
                lamps[i].style.rotate = new Rotate(angle);
            }
            if (backFor >= 0f)
            {
                if (flow.Now != GameFlow.State.NightWon) backFor += Time.deltaTime;
                for (int i = firstBack; i < lamps.Length; i++)
                {
                    float on = Mathf.Clamp01((backFor - BackAfter - (i - firstBack) * BackEvery) / BackTime);
                    Light(i, on > 0f);
                    lamps[i].style.scale = new Scale(Vector2.one * (on > 0f ? Mathf.Lerp(Swell, 1f, on) : 1f));
                    if (i == lamps.Length - 1 && on >= 1f) backFor = -1f;
                }
            }
            if (dying < 0) return;
            dyingFor += Time.deltaTime;
            float gone = Mathf.Clamp01(dyingFor / DieTime);
            // It fights: on, off, on, off. Then it is out.
            Light(dying, gone < 1f && Mathf.Sin(gone * gone * 38f) > 0f);
            lamps[dying].style.scale = new Scale(Vector2.one * Mathf.Lerp(Swell, 1f, gone));
            if (gone >= 1f) dying = -1;
        }
    }
}
