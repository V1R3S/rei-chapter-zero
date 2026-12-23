using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// Small pictures of the keys at the lower edge. Each one is there until the player has used it, and never again
    /// in this visit. The one for gliding comes with the feather.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class Hints : MonoBehaviour
    {
        const float MoveFor = 0.6f, GlideFor = 0.5f; // seconds until we believe that you know it
        const float LookFor = 40f; // degrees

        [SerializeField] GameFlow flow;
        [SerializeField] HeroMove hero;
        [SerializeField] InputActionAsset input;

        static bool knowsMove, knowsJump, knowsLook, knowsGlide;

        VisualElement row, move, jump, look, glide;
        float moved, glided;
        InputAction jumpKey;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Forget() => knowsMove = knowsJump = knowsLook = knowsGlide = false;

        void OnEnable()
        {
            jumpKey = input.FindAction("Hero/Jump", true);
            row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("hints");
            Layers.Put(GetComponent<UIDocument>().rootVisualElement, row, Layers.Hints);
            Texts.Changed += Write;
            Write();
        }

        void OnDisable()
        {
            Texts.Changed -= Write;
            row.RemoveFromHierarchy();
        }

        void Write()
        {
            row.Clear();
            move = Hint(row, Texts.Move, "W", "A", "S", "D");
            jump = Hint(row, Texts.Jump, Texts.Space);
            look = Hint(row, Texts.Look, Texts.Mouse);
            glide = Hint(row, Texts.Glide, Texts.Space);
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
            bool plays = !flow.IsPaused && (flow.Now == GameFlow.State.Opening || flow.Now == GameFlow.State.Playing);
            if (plays)
            {
                if (hero.IsGrounded && hero.Velocity.sqrMagnitude > 4f) moved += Time.deltaTime;
                if (hero.IsGliding) glided += Time.deltaTime;
                knowsMove |= moved > MoveFor;
                knowsJump |= jumpKey.WasPressedThisFrame();
                knowsLook |= Mathf.Abs(hero.ViewAngle) > LookFor;
                knowsGlide |= glided > GlideFor;
            }
            Show(move, plays && !knowsMove);
            Show(jump, plays && !knowsJump);
            Show(look, plays && !knowsLook);
            Show(glide, plays && hero.canGlide && !hero.IsGrounded && !knowsGlide);
        }

        static void Show(VisualElement hint, bool on) => hint.EnableInClassList("hint--on", on);
    }
}
