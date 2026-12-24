using Unity.Cinemachine;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The one answer of the camera to what happens: when the light has you, the picture slowly comes a little closer.
    /// A jump, a glide or a landing never change the lens: Khaled found that it pumps. The camera itself never shakes.
    /// </summary>
    [DefaultExecutionOrder(50)] // after CameraRig has set the lens
    public class CameraFeel : MonoBehaviour
    {
        const float Seen = 2.5f;                   // degrees
        const float SeenTime = 0.35f, Back = 0.6f; // seconds, about

        [SerializeField] HeroMove hero;
        [SerializeField] HeroLook look;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] CinemachineCamera cam;

        float close, closeSpeed;

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return; // paused
            bool seen = hero.enabled && giantsLight.State == LightState.Seen;
            close = Mathf.SmoothDamp(close, seen ? Seen : 0f, ref closeSpeed, seen ? SeenTime : Back);
            cam.Lens.FieldOfView -= close;
        }
    }
}
