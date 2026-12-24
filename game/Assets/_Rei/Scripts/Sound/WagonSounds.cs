using UnityEngine;

namespace Rei
{
    /// <summary>Every wagon has its own rolling sound, where it really is and as fast as it really rolls. You hear it before you see it.</summary>
    public class WagonSounds : MonoBehaviour
    {
        const float Normal = 4f, Stands = 0.2f, Jump = 30f; // metres per second
        const float Height = 0.6f;                          // metres: the wheels

        [SerializeField] Voices voices;
        [SerializeField] Transform[] wagons;

        Loop[] loops;
        Vector3[] before;

        void Start()
        {
            loops = new Loop[wagons.Length];
            before = new Vector3[wagons.Length];
            for (int i = 0; i < wagons.Length; i++)
            {
                loops[i] = voices.Loop("wagon_roll");
                loops[i].FadeIn = loops[i].FadeOut = 0.2f;
                loops[i].Offset = i * 3.3f; // they never roll in step
            }
        }

        void OnDisable() { if (loops != null) foreach (Loop loop in loops) loop.Volume = 0f; }

        void LateUpdate()
        {
            if (Time.deltaTime <= 0f) return;
            for (int i = 0; i < wagons.Length; i++)
            {
                Vector3 now = wagons[i].position;
                float speed = Vector3.Distance(now, before[i]) / Time.deltaTime;
                before[i] = now;
                bool rolls = wagons[i].gameObject.activeInHierarchy && speed > Stands && speed < Jump;
                loops[i].Place = now + Vector3.up * Height;
                loops[i].Volume = rolls && Vector3.Distance(now, voices.Ears) < loops[i].Cue.far ? 1f : 0f;
                if (rolls) loops[i].Pitch = Mathf.Clamp(0.4f + 0.6f * speed / Normal, 0.7f, 1.3f);
            }
        }
    }
}
