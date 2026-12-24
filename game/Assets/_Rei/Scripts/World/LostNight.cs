using System;
using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// All eight lights are gone. We see the last window of the village: somebody sits behind it, the light dies,
    /// and then somebody else looks out.
    /// </summary>
    public class LostNight : MonoBehaviour
    {
        const float Open = 0.35f, Burns = 0.55f, Dies = 0.48f, Empty = 0.6f, Pop = 0.09f, Looks = 1.7f, Close = 0.3f; // seconds

        [SerializeField] Veil veil;
        [SerializeField] Houses houses;
        [Tooltip("The camera and everything that is only there for this scene.")] [SerializeField] GameObject stage;
        [SerializeField] Transform lives, looksOut;

        /// <summary>The last light went out.</summary>
        public event Action LastWindowDied;

        /// <summary>The picture is dark when this begins, and it is dark again at the end.</summary>
        public IEnumerator Play(Func<bool> skip)
        {
            int last = RunState.AllLights - 1;
            stage.SetActive(true);
            lives.gameObject.SetActive(true);
            looksOut.gameObject.SetActive(false);
            houses.LightUp(last);
            yield return null; // the camera needs one frame to get there
            yield return veil.Fade(0f, Open);
            yield return Wait(Burns, skip);
            houses.GoOut(last);
            LastWindowDied?.Invoke();
            yield return Wait(Dies, skip);
            lives.gameObject.SetActive(false);
            yield return Wait(Empty, skip);
            looksOut.gameObject.SetActive(true);
            Vector3 size = looksOut.localScale;
            for (float t = 0f; t < Pop; t += Time.deltaTime)
            {
                looksOut.localScale = new Vector3(size.x, size.y * Mathf.SmoothStep(0.05f, 1f, t / Pop), size.z);
                yield return null;
            }
            looksOut.localScale = size;
            yield return Wait(Looks, skip);
            yield return veil.Fade(1f, Close);
        }

        /// <summary>Also when it was stopped in the middle.</summary>
        public void Clear() => stage.SetActive(false);

        static IEnumerator Wait(float seconds, Func<bool> skip)
        {
            for (float t = 0f; t < seconds && !skip(); t += Time.deltaTime) yield return null;
        }
    }
}
