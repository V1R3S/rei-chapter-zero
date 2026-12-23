using UnityEngine;

namespace Rei
{
    /// <summary>The giant is not a rock: its body rises and sinks very slowly. Its lamp stays where it is, because the light counts from there.</summary>
    public class Breath : MonoBehaviour
    {
        [Tooltip("Seconds for one breath.")] [SerializeField, Min(0.5f)] float seconds = 7f;
        [Tooltip("0.01 is one metre at a hundred metres.")] [SerializeField] float deep = 0.012f;

        Vector3 calm;

        void Awake() => calm = transform.localScale;

        void Update()
        {
            float t = Mathf.Sin(Time.time * Mathf.PI * 2f / seconds);
            transform.localScale = new Vector3(calm.x * (1f + t * deep * 0.6f), calm.y * (1f + t * deep), calm.z * (1f + t * deep));
        }
    }
}
