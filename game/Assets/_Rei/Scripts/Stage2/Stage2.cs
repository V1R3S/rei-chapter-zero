using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>
    /// Stage 2, "Borrowed Shade": a test scene of its own, connected to nothing (docs/stage-2.md). It uses the game's own rabbit, light,
    /// follower, camera and menus, and only says where the places begin and where the stage ends.
    /// It starts playing at once, without title. F1 hands the rabbit over: to the pilot that plays it by itself, or to you. R starts again.
    /// </summary>
    public class Stage2 : MonoBehaviour
    {
        [SerializeField] GameFlow flow;
        [SerializeField] HeroMove hero;
        [SerializeField] Stage2Pilot pilot;
        [Tooltip("In the order of the way.")] [SerializeField] Place[] places;
        [Tooltip("Where each place begins, along z. The first number is not used.")] [SerializeField] float[] begins;
        [Tooltip("Behind this the stage is over.")] [SerializeField] float endZ = 250f;
        [Tooltip("Draws the long shadows of the low sun. The game itself needs none.")] [SerializeField] RenderPipelineAsset pipeline;

        RenderPipelineAsset was;
        VisualElement card;
        Label note;
        bool ended;

        void Awake()
        {
            was = QualitySettings.renderPipeline;
            if (pipeline) QualitySettings.renderPipeline = pipeline;
            PlaceSounds.IsDry = true; // no rain falls here
        }

        void OnDestroy() => QualitySettings.renderPipeline = was;
        void OnApplicationQuit() => QualitySettings.renderPipeline = was;

        IEnumerator Start()
        {
            yield return null;
            yield return null; // the menus have built themselves
            flow.StartAt(places[0]);
            VisualElement root = FindAnyObjectByType<UIDocument>().rootVisualElement;
            note = new Label { pickingMode = PickingMode.Ignore };
            note.style.position = Position.Absolute; note.style.right = 34; note.style.bottom = 26; note.style.fontSize = 21; // right: the hints of the game come in on the left
            note.style.color = new Color(0.9f, 0.85f, 0.74f, 0.85f);
            root.Add(note);
            card = new VisualElement { pickingMode = PickingMode.Ignore };
            card.AddToClassList("screen"); card.AddToClassList("end");
            var sheet = new VisualElement(); sheet.AddToClassList("card"); card.Add(sheet);
            Line(sheet, "Stage 2", "seats");
            Line(sheet, "Borrowed Shade", "headline");
            var seam = new VisualElement(); seam.AddToClassList("seam"); sheet.Add(seam);
            Line(sheet, "Every shadow hides you.", "seats");
            Line(sheet, "Except the one behind you.", "seats");
            Line(sheet, "To be continued.", "tease").style.marginTop = 10;
            Line(sheet, "R: once more", "best").style.marginTop = 14;
            card.style.display = DisplayStyle.None;
            root.Add(card);
            Write();
        }

        static Label Line(VisualElement on, string words, string look)
        {
            var line = new Label(words) { pickingMode = PickingMode.Ignore };
            line.AddToClassList(look);
            on.Add(line);
            return line;
        }

        void Write()
        {
            if (note != null) note.text = pilot && pilot.plays ? "It plays by itself.   F1: play it yourself" : "You play.   F1: let it play   Q: look behind you";
        }

        void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys != null && keys.f1Key.wasPressedThisFrame && pilot) { pilot.plays = !pilot.plays; Write(); }
            // F2: nothing on the screen but the game, for filming. Again: everything is back.
            if (keys != null && keys.f2Key.wasPressedThisFrame) Bare = !Bare;
            if (Bare != wasBare) { wasBare = Bare; UIDocument all = FindAnyObjectByType<UIDocument>(); if (all) all.rootVisualElement.style.opacity = Bare ? 0f : 1f; }
            if (keys != null && keys.rKey.wasPressedThisFrame && card != null)
            {
                ended = false; card.style.display = DisplayStyle.None; card.RemoveFromClassList("in");
                foreach (Follower one in FindObjectsByType<Follower>(FindObjectsInactive.Include)) one.IsHeld = false;
                flow.StartAt(places[0]);
            }
            if (flow.Now != GameFlow.State.Playing || ended) return;
            float z = hero.transform.position.z;
            for (int i = places.Length - 1; i > 0; i--)
                if (z > begins[i]) { if (flow.Here != places[i] && System.Array.IndexOf(places, flow.Here) < i) flow.Enter(places[i]); break; }
            if (z > endZ) StartCoroutine(End());
        }

        IEnumerator End()
        {
            ended = true;
            hero.enabled = false;
            // The stage is over: nothing may catch a rabbit that can no longer run. (Without this the twin walked up and caught it under the last sheet.)
            foreach (Follower one in FindObjectsByType<Follower>(FindObjectsInactive.Include)) one.IsHeld = true;
            foreach (LightBrain one in FindObjectsByType<LightBrain>(FindObjectsInactive.Include)) one.IsHeld = true;
            card.style.display = DisplayStyle.Flex;
            yield return null;
            card.AddToClassList("in"); // the mouse stays caught: a free mouse is "pause" to the game, and this sheet has nothing to click
        }

        /// <summary>True: the clock, the lives, the hints and every other writing are hidden. For films of the stage.</summary>
        public static bool Bare { get; set; }
        bool wasBare;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() => Bare = false;

        /// <summary>True when the stage is over and its last sheet is shown.</summary>
        public bool Ended => ended;
    }
}
