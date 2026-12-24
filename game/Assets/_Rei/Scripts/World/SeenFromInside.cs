using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Something you may only see while the camera is inside it, like the dark skin around the cave. From the gorge you would
    /// look over the front of the mountain at the inside of its back.
    /// </summary>
    [DefaultExecutionOrder(1000)] // after the camera has moved
    [RequireComponent(typeof(Renderer))]
    public class SeenFromInside : MonoBehaviour
    {
        Renderer skin;
        Bounds room;
        Transform eye;

        void Awake()
        {
            skin = GetComponent<Renderer>();
            room = skin.bounds;
            eye = Camera.main.transform;
        }

        void LateUpdate() => skin.enabled = room.Contains(eye.position);
    }
}
