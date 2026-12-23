using UnityEngine;

namespace Rei
{
    /// <summary>Moves slowly to one side and back, for a cloud in the gorge.</summary>
    public class Drift : MonoBehaviour
    {
        [Tooltip("Metres from the middle to each end.")] [SerializeField] Vector3 way = new Vector3(6f, 0f, 0f);
        [Tooltip("Metres per second in the middle of the way.")] [SerializeField] float speed = 2.4f;
        [Tooltip("0 to 1: where on its way it starts.")] [SerializeField] float start;

        Vector3 middle;
        float time;

        void Awake() => middle = transform.position;

        void Update()
        {
            time += Time.deltaTime;
            transform.position = middle + way * Mathf.Sin(time * speed / way.magnitude + start * Mathf.PI * 2f);
        }
    }
}
