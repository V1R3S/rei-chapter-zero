using UnityEngine;

namespace Rei
{
    /// <summary>Turns forever: the sails and the wheels of the mill.</summary>
    public class Turn : MonoBehaviour
    {
        [Tooltip("Degrees per second around each axis.")] [SerializeField] Vector3 speed = new Vector3(0f, 0f, 18f);

        void Update() => transform.Rotate(speed * Time.deltaTime, Space.Self);
    }
}
