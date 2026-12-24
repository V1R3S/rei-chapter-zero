using System.Collections;
using UnityEngine;

namespace Rei
{
    /// <summary>The golden feather on the millstone. Whoever has it can glide. It bursts into sparks, and the ears open for the first time.</summary>
    [RequireComponent(typeof(Collider))]
    public class Feather : MonoBehaviour
    {
        const float Swing = 0.12f; // metres up and down
        const float Rise = 0.22f, Shine = 1.3f, SwellsFor = 0.2f, EarsOpen = 1.3f; // seconds
        const int Sparks = 54;

        [SerializeField] HeroMove hero;
        [SerializeField] HeroLook heroLook;
        [SerializeField] GameFlow flow;
        [Tooltip("The part that you see.")] [SerializeField] Transform look;
        [SerializeField] ParticleSystem burst;
        [Tooltip("A light that is only there while it bursts.")] [SerializeField] Glow flash;

        Vector3 middle;
        bool bursts;

        void Awake()
        {
            middle = look.localPosition;
            flash.gameObject.SetActive(false);
        }

        void OnDisable()
        {
            bursts = false;
            flash.gameObject.SetActive(false);
        }

        void Update()
        {
            look.gameObject.SetActive(!hero.canGlide || bursts);
            if (bursts) return;
            look.localScale = Vector3.one;
            look.localPosition = middle + Vector3.up * (Mathf.Sin(Time.time * 2f) * Swing);
            look.Rotate(0f, 70f * Time.deltaTime, 0f, Space.World);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject != hero.gameObject || hero.canGlide) return;
            flow.TakeFeather();
            StartCoroutine(Burst());
        }

        // It flies up to the ears and turns faster and faster, then it is light.
        IEnumerator Burst()
        {
            bursts = true;
            Vector3 from = look.position;
            for (float t = 0f; t < Rise; t += Time.deltaTime)
            {
                float part = t / Rise;
                look.position = Vector3.Lerp(from, hero.transform.position + Vector3.up * 1.6f, part * part);
                look.localScale = Vector3.one * Mathf.Lerp(1f, 0.35f, part * part);
                look.Rotate(0f, 1100f * Time.deltaTime, 0f, Space.World);
                yield return null;
            }
            bursts = false;
            heroLook.OpenEars(EarsOpen);
            burst.transform.position = hero.transform.position + Vector3.up * 1.4f;
            burst.Emit(Sparks);
            flash.gameObject.SetActive(true);
            float reach = flash.reach;
            for (float t = 0f; t < Shine; t += Time.deltaTime)
            {
                flash.transform.position = hero.transform.position + Vector3.up * 1.6f;
                flash.reach = reach * Mathf.SmoothStep(0f, 1f, t / SwellsFor) * Mathf.SmoothStep(1f, 0f, t / Shine); // it swells, it never flashes
                yield return null;
            }
            flash.reach = reach;
            flash.gameObject.SetActive(false);
        }
    }
}
