using UnityEngine;

namespace Rei
{
    /// <summary>Somebody behind a lit window. They watch the hero, and they duck when the giant's light comes near. When the house goes dark, nobody is there any more.</summary>
    public class Dweller : MonoBehaviour
    {
        const float Near = 15f;                          // metres from the light where they get scared
        const float Seen = 45f;                          // metres from the hero. Farther away nobody could tell
        const float DuckTime = 0.07f, RiseTime = 0.35f;  // seconds, about
        const float Peek = 0.42f;                        // first only the eyes come up
        const float Lean = 7f;                           // degrees towards the hero

        [SerializeField] HeroMove hero;
        [SerializeField] LightBrain giantsLight;

        Vector3 size;
        Quaternion straight;
        float up, speed, lean, leanSpeed;
        float wait; // seconds until it dares to look again

        void Awake()
        {
            size = transform.localScale;
            straight = transform.localRotation;
            wait = Random.Range(0f, 2f);
            Hide();
        }

        void Hide()
        {
            up = speed = 0f;
            transform.localScale = new Vector3(size.x, 0.001f, size.z);
        }

        void Update()
        {
            Vector3 toHero = hero.transform.position - transform.position;
            if (!hero.gameObject.activeInHierarchy || toHero.sqrMagnitude > Seen * Seen)
            {
                if (up > 0f) Hide(); // nobody is left when the last picture shows the village again
                return;
            }
            bool isScared = giantsLight.State != LightState.Off && (giantsLight.Mind.Aim - transform.position).sqrMagnitude < Near * Near;
            wait = isScared ? Random.Range(1.2f, 3f) : wait - Time.deltaTime;
            float goal = isScared ? 0f : wait > 0.9f ? 0f : wait > 0f ? Peek : 1f;
            up = Mathf.SmoothDamp(up, goal, ref speed, isScared ? DuckTime : RiseTime);
            float side = Vector3.Dot(toHero.normalized, transform.right);
            lean = Mathf.SmoothDamp(lean, side * Lean + Mathf.Sin(Time.time * 1.1f + size.x * 40f) * 1.5f, ref leanSpeed, 0.4f);
            transform.localScale = new Vector3(size.x, size.y * Mathf.Max(up, 0.001f), size.z);
            transform.localRotation = straight * Quaternion.Euler(0f, 0f, -lean);
        }
    }
}
