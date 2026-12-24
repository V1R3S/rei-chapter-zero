using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Rei
{
    /// <summary>
    /// Chooses by itself how fine the picture is. It watches how long a picture takes. When the game is too slow for a few seconds,
    /// it goes one step down: fewer points to paint (the picture is stretched to the window), on the last step also thinner rain.
    /// It never goes up again while you play, so nothing flickers. Shadows always stay: what looks like cover must be cover.
    /// </summary>
    public class Quality : MonoBehaviour
    {
        [Tooltip("Pictures per second. Slower than this for 'patience' seconds: one step down.")] [SerializeField] float slowest = 50f;
        [Tooltip("Seconds.")] [SerializeField] float patience = 2.5f;
        [Tooltip("How many points are painted on each step, as a part of the window. The first is the full picture.")] [SerializeField] float[] fine = { 1f, 0.82f, 0.66f };
        [Tooltip("How much of the rain falls on each step.")] [SerializeField] float[] rain = { 1f, 1f, 0.55f };

        /// <summary>0 is the full picture.</summary>
        public int Step { get; private set; }

        UniversalRenderPipelineAsset pipeline;
        float fullScale = 1f, usual, slowFor;

        void OnEnable()
        {
            pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (pipeline) fullScale = pipeline.renderScale;
            usual = 1f / 60f;
            Step = 0;
            Night.Detail = 1f;
        }

        // The Editor keeps what a game writes into the settings of the pipeline. Give it back.
        void OnDisable()
        {
            if (pipeline) pipeline.renderScale = fullScale;
            Night.Detail = 1f;
        }

        void Update()
        {
            // The player may choose in the settings: always fine, or always fast.
            int wish = Options.Picture;
            if (wish != 0)
            {
                int wanted = wish == 1 ? 0 : fine.Length - 1;
                if (wanted != Step) Set(wanted);
                return;
            }
            float took = Time.unscaledDeltaTime;
            // A pause, a window in the background or one long picture while something loads say nothing about speed.
            if (Time.timeScale <= 0f || !Application.isFocused || took > 0.25f || Step >= fine.Length - 1) { slowFor = 0f; return; }
            usual = Mathf.Lerp(usual, took, 0.06f);
            slowFor = usual > 1f / slowest ? slowFor + took : 0f;
            if (slowFor < patience) return;
            Set(Step + 1);
        }

        void Set(int step)
        {
            Step = step;
            slowFor = 0f;
            usual = 1f / 60f;
            if (pipeline) pipeline.renderScale = fullScale * fine[Step];
            Night.Detail = rain[Mathf.Min(Step, rain.Length - 1)];
        }
    }
}
