using Unity.Cinemachine;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The answer of the camera to what happens: a throw opens the picture for a moment, a hard landing closes it a little,
    /// and when the light has you the picture comes closer. Only the lens moves. The camera itself never shakes.
    /// </summary>
    [DefaultExecutionOrder(50)] // after CameraRig has set the lens
    public class CameraFeel : MonoBehaviour
    {
        const float Throw = 3f, Hit = 1.6f, Seen = 4.5f;               // degrees
        const float ThrowTime = 0.09f, SeenTime = 0.16f, Back = 0.3f;  // seconds, about

        [SerializeField] HeroMove hero;
        [SerializeField] HeroLook look;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] CinemachineCamera cam;

        float wide, wideSpeed, close, closeSpeed;

        void OnEnable() => look.Landed += Land;
        void OnDisable() => look.Landed -= Land;

        void Land(Vector3 at, float strength, bool onBelly) => wideSpeed -= Hit * strength / ThrowTime;

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return; // paused
            bool flies = hero.enabled && hero.IsThrown && !hero.IsGrounded, seen = hero.enabled && giantsLight.State == LightState.Seen;
            wide = Mathf.SmoothDamp(wide, flies ? Throw : 0f, ref wideSpeed, flies ? ThrowTime : Back);
            close = Mathf.SmoothDamp(close, seen ? Seen : 0f, ref closeSpeed, seen ? SeenTime : Back);
            cam.Lens.FieldOfView += wide - close;
        }
    }
}
