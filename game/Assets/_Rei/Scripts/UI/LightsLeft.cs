using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>Eight small windows in the corner. They go dark together with the houses.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class LightsLeft : MonoBehaviour
    {
        const float Wide = 32f, High = 41f, Gap = 9f, FromEdge = 28f, Frame = 5f, Round = 11f, Bar = 4f; // for a picture 1080 pixels high
        const float DieTime = 0.5f, Swell = 1.4f; // seconds, and how big a window gets for a moment before it dies
        const float BackAfter = 0.35f, BackEvery = 0.22f, BackTime = 0.3f; // seconds: after a lost night they burn again one by one

        [SerializeField] RunState run;
        [SerializeField] GameFlow flow;
        [SerializeField] Color burning = new Color32(0xff, 0xb0, 0x2e, 0xff), dark = new Color32(0x3f, 0x2f, 0x78, 0xff), frame = new Color32(0x2c, 0x1c, 0x4e, 0xff);

        readonly VisualElement[] windows = new VisualElement[RunState.AllLights];
        VisualElement row;
        int dying = -1, shown = RunState.AllLights;
        float dyingFor, backFor = -1f;
        int firstBack; // the windows from here on come back

        void OnEnable()
        {
            row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.style.position = Position.Absolute;
            row.style.left = row.style.top = FromEdge;
            row.style.flexDirection = FlexDirection.Row;
            for (int i = 0; i < windows.Length; i++)
            {
                VisualElement w = windows[i] = new VisualElement { pickingMode = PickingMode.Ignore };
                w.style.width = Wide;
                w.style.height = High;
                w.style.marginRight = Gap;
                w.style.borderTopWidth = w.style.borderBottomWidth = w.style.borderLeftWidth = w.style.borderRightWidth = Frame;
                w.style.borderTopColor = w.style.borderBottomColor = w.style.borderLeftColor = w.style.borderRightColor = frame;
                w.style.borderTopLeftRadius = w.style.borderTopRightRadius = Round;
                w.style.alignItems = Align.Center;
                var bar = new VisualElement { pickingMode = PickingMode.Ignore };
                bar.style.width = Bar;
                bar.style.height = Length.Percent(100f);
                bar.style.backgroundColor = frame;
                w.Add(bar);
                row.Add(w);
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

        // After a lost night, but not when a new game begins with all of them
        void ComeBack(int lights)
        {
            bool oneByOne = shown == 0 && lights < RunState.AllLights;
            Paint(oneByOne ? 0 : lights);
            firstBack = windows.Length - lights;
            backFor = oneByOne ? 0f : -1f;
            shown = lights;
        }

        void Paint(int lights)
        {
            shown = lights;
            backFor = -1f;
            dying = -1;
            for (int i = 0; i < windows.Length; i++)
            {
                windows[i].style.backgroundColor = i >= windows.Length - lights ? burning : dark;
                windows[i].style.scale = new Scale(Vector2.one);
            }
        }

        void Die(int house, int left)
        {
            Paint(left + 1);
            shown = left;
            dying = house;
            dyingFor = 0f;
        }

        void Update()
        {
            if (backFor >= 0f)
            {
                if (flow.Now != GameFlow.State.NightWon) backFor += Time.deltaTime;
                for (int i = firstBack; i < windows.Length; i++)
                {
                    float on = Mathf.Clamp01((backFor - BackAfter - (i - firstBack) * BackEvery) / BackTime);
                    windows[i].style.backgroundColor = on > 0f ? burning : dark;
                    windows[i].style.scale = new Scale(Vector2.one * (on > 0f ? Mathf.Lerp(Swell, 1f, on) : 1f));
                    if (i == windows.Length - 1 && on >= 1f) backFor = -1f;
                }
            }
            if (dying < 0) return;
            dyingFor += Time.deltaTime;
            float t = Mathf.Clamp01(dyingFor / DieTime);
            windows[dying].style.scale = new Scale(Vector2.one * Mathf.Lerp(Swell, 1f, t));
            windows[dying].style.backgroundColor = Color.Lerp(burning, dark, t);
            if (t >= 1f) dying = -1;
        }
    }
}
