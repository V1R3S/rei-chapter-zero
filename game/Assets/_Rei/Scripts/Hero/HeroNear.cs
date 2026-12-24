using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering;

namespace Rei
{
    /// <summary>
    /// With its back to a wall the hero has the camera right behind its head. Then you would only see cloth from the inside.
    /// So it goes away until the camera has room again, and only its shadow stays: you look with its eyes.
    /// </summary>
    [DefaultExecutionOrder(210)] // after the camera has moved, and after CameraRig has pulled it out of a wall
    public class HeroNear : MonoBehaviour
    {
        const float Near = 1.45f, Far = 1.7f, Head = 0.95f; // metres from the camera to the head; metres above the feet

        [SerializeField] CinemachineCamera cam;
        [Tooltip("Everything you see on the hero, without the dark spot on the ground.")] [SerializeField] Transform look;

        /// <summary>You look with its eyes right now.</summary>
        public bool IsAway { get; private set; }

        Renderer[] parts;

        CinemachineBrain brain;

        void Awake()
        {
            parts = look.GetComponentsInChildren<MeshRenderer>(true);
            brain = Camera.main.GetComponent<CinemachineBrain>();
        }

        void LateUpdate()
        {
            float far = Vector3.Distance(brain.transform.position, transform.position + Vector3.up * Head);
            bool away = ReferenceEquals(brain.ActiveVirtualCamera, cam) && far < (IsAway ? Far : Near);
            if (away == IsAway) return;
            IsAway = away;
            foreach (Renderer part in parts) if (part) part.shadowCastingMode = away ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
        }
    }
}
