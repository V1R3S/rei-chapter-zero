using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Five scarecrows. When you look back there are six. The sixth comes when you are far enough away and do not look.
    /// It never moves and does nothing. Nobody says a word about it.
    /// </summary>
    public class OneMore : MonoBehaviour
    {
        const float Beside = 1.5f; // metres around it that must be outside the picture too

        [SerializeField] HeroMove hero;
        [Tooltip("The part that you see. Off until it comes.")] [SerializeField] GameObject look;
        [Tooltip("It comes when the hero is this many metres further down.")] [SerializeField] float after = 14f;

        Camera cam;

        void Awake() => cam = Camera.main;

        // A new night: it is gone again.
        void OnEnable() => look.SetActive(false);

        void Update()
        {
            if (look.activeSelf || hero.transform.position.z < transform.position.z + after) return;
            Plane[] picture = GeometryUtility.CalculateFrustumPlanes(cam);
            var body = new Bounds(transform.position + Vector3.up, Vector3.one * (2f + 2f * Beside));
            if (!GeometryUtility.TestPlanesAABB(picture, body)) look.SetActive(true);
        }
    }
}
