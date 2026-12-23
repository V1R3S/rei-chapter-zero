using UnityEngine;

namespace Rei
{
    /// <summary>Swings around the point it hangs from: an empty swing, a sign, a lamp on a hook.</summary>
    public class Sway : MonoBehaviour
    {
        [Tooltip("Degrees to each side.")] [SerializeField] Vector3 angle = new Vector3(14f, 0f, 0f);
        [Tooltip("Seconds for one swing there and back.")] [SerializeField] float time = 3f;

        Quaternion middle;

        void Awake() => middle = transform.localRotation;

        void Update() => transform.localRotation = middle * Quaternion.Euler(angle * Mathf.Sin(Time.time * Mathf.PI * 2f / time));
    }
}
