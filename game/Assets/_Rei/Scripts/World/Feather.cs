using UnityEngine;

namespace Rei
{
    /// <summary>The golden feather on the millstone. Whoever has it can glide.</summary>
    [RequireComponent(typeof(Collider))]
    public class Feather : MonoBehaviour
    {
        const float Swing = 0.12f; // metres up and down

        [SerializeField] HeroMove hero;
        [SerializeField] GameFlow flow;
        [Tooltip("The part that you see.")] [SerializeField] Transform look;

        Vector3 middle;

        void Awake() => middle = look.localPosition;

        void Update()
        {
            look.gameObject.SetActive(!hero.canGlide);
            look.localPosition = middle + Vector3.up * (Mathf.Sin(Time.time * 2f) * Swing);
            look.Rotate(0f, 70f * Time.deltaTime, 0f, Space.World);
        }

        void OnTriggerEnter(Collider other) { if (other.gameObject == hero.gameObject && !hero.canGlide) flow.TakeFeather(); }
    }
}
