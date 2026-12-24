using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// One small picture of a key at the lower edge: hold it in the air to glide. It comes when the glide is given and
    /// goes when the player has done it once. Walking, jumping and looking around need no card.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Hints : MonoBehaviour
    {
        const float GlideFor = 0.5f; // seconds until we believe that you know it
        const float ShowFor = 12f; // seconds the hint stays on the ground
        const long FadeTime = 550; // milliseconds, a little longer than in Screens.uss

        [SerializeField] GameFlow flow;
        [SerializeField] HeroMove hero;
        [SerializeField] Follower follower; // not used any more: the card for looking back is gone
        [SerializeField] InputActionAsset input;
        
        static bool knowsGlide, knowsLookBack;
        const float LookBackFor = 8f; // seconds the card for the key that looks behind stays

        VisualElement row, glide, lookBack;
        float glided, glideShown, lookedBack, lookBackUntil = -1f;
        MouseLook view;
        bool sawIt; // the moment in which the rabbit sees what follows it has begun

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => knowsGlide = knowsLookBack = false;

        void OnEnable()
        {
            row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("hints");
            Layers.Put(GetComponent<UIDocument>().rootVisualElement, row, Layers.Hints);
            Texts.Changed += Write;
            view = FindAnyObjectByType<MouseLook>(FindObjectsInactive.Include);
            flow.Noticing += Noticed;
            Write();
        }

        void OnDisable()
        {
            Texts.Changed -= Write;
            flow.Noticing -= Noticed;
            row.RemoveFromHierarchy();
        }

        void Write()
        {
            row.Clear();
            glide = Hint(row, Texts.Glide, Texts.Space);
            lookBack = Hint(row, Texts.LookBack, "Q");
        }

        // The game has just shown you what follows you. Now, once, the key that looks over your shoulder without turning the rabbit around.
        void Noticed(bool on)
        {
            // Only after the moment itself. The game also says "it is over" at every start, and then the card came up every time you began.
            if (on) { sawIt = true; return; }
            if (sawIt && !knowsLookBack) lookBackUntil = Time.time + LookBackFor;
            sawIt = false;
        }

        static VisualElement Hint(VisualElement row, string what, params string[] keys)
        {
            var hint = new VisualElement { pickingMode = PickingMode.Ignore };
            hint.AddToClassList("hint");
            var caps = new VisualElement { pickingMode = PickingMode.Ignore }; // always W A S D, also in Arabic
            caps.AddToClassList("keys");
            hint.Add(caps);
            foreach (string key in keys)
            {
                var cap = new Label(key) { pickingMode = PickingMode.Ignore };
                cap.AddToClassList("key");
                if (key.Length > 1) cap.AddToClassList("key--wide");
                caps.Add(cap);
            }
            var text = new Label(what) { pickingMode = PickingMode.Ignore };
            text.AddToClassList("hint-text");
            hint.Add(text);
            row.Add(hint);
            return hint;
        }

        void Update()
        {
            // Khaled after a full run: everyone knows how to walk, jump and look around, the cards only took room. One card is left,
            // for the one thing nobody can guess: hold the key in the air and the ears carry you. It comes when the glide is given.
            bool plays = !flow.IsPaused && (flow.Now == GameFlow.State.Opening || flow.Now == GameFlow.State.Playing);
            if (plays && hero.IsGliding) glided += Time.deltaTime;
            knowsGlide |= glided > GlideFor;
            if (plays && hero.canGlide && hero.IsGrounded) glideShown += Time.deltaTime;
            Show(glide, plays && hero.canGlide && !knowsGlide && (!hero.IsGrounded || glideShown < ShowFor));
            if (plays && view && view.LooksBack) lookedBack += Time.deltaTime;
            knowsLookBack |= lookedBack > 0.4f;
            Show(lookBack, plays && !knowsLookBack && Time.time < lookBackUntil);
        }

        // A hint that is off takes no room, so the others stay together.
        static void Show(VisualElement hint, bool on)
        {
            if (hint.userData is bool was && was == on) return;
            bool first = hint.userData == null;
            hint.userData = on;
            if (on) hint.style.display = DisplayStyle.Flex;
            else if (first) { hint.style.display = DisplayStyle.None; return; }
            hint.schedule.Execute(() => hint.EnableInClassList("hint--on", hint.userData is true));
            if (!on) hint.schedule.Execute(() => { if (hint.userData is false) hint.style.display = DisplayStyle.None; }).ExecuteLater(FadeTime);
        }
    }
}
