using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Everything you see on the hero. For now the cube turns where it goes, flies head first in a throw,
    /// lies on its belly after it, and opens flat while it glides.
    /// </summary>
    public class HeroLook : MonoBehaviour
    {
        const float Lying = 90f; // degrees from standing to the belly

        [SerializeField] HeroMove hero;
        [SerializeField] Vector3 gliding = new Vector3(1.6f, 0.45f, 0.7f);
        [Tooltip("Longer and thinner while it flies.")]
        [SerializeField] Vector3 thrown = new Vector3(0.6f, 1.25f, 0.6f);
        [Tooltip("Degrees the head can point down at the end of a throw. 90 is level.")]
        [SerializeField] float steepest = 115f;
        [Tooltip("Seconds until the cube has turned or opened.")]
        [SerializeField, Min(0.01f)] float softness = 0.12f;

        static readonly int HeroId = Shader.PropertyToID("_ReiHero");
        const float Middle = 0.55f; // metres above the feet

        Vector3 standing, place;

        void Awake()
        {
            standing = transform.localScale;
            place = transform.localPosition;
        }

        void OnDisable() => Shader.SetGlobalVector(HeroId, Vector4.zero);

        void LateUpdate()
        {
            // World.shader makes things see-through that stand in front of this point.
            Vector3 middle = hero.transform.position + Vector3.up * Middle;
            Shader.SetGlobalVector(HeroId, new Vector4(middle.x, middle.y, middle.z, 1f));

            float t = 1f - Mathf.Exp(-3f * Time.deltaTime / softness);
            Vector3 size = hero.IsGliding ? gliding : hero.IsThrown ? thrown : standing;
            transform.localScale = Vector3.Lerp(transform.localScale, size, t);

            float lean = Lean();
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hero.Facing) * Quaternion.Euler(lean, 0f, 0f), t);
            // Lying down it is less high, so it has to come down to the ground.
            float down = (standing.y - standing.z) / 2f * hero.GettingUp;
            transform.localPosition = Vector3.Lerp(transform.localPosition, place + Vector3.down * down, t);
        }

        // In the air the head points where the hero flies: up at first, level at the top, then down.
        float Lean()
        {
            if (!hero.IsThrown) return Lying * hero.GettingUp;
            Vector3 way = hero.Velocity;
            float climb = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
            return Mathf.Min(Lying - climb, steepest);
        }
    }
}
