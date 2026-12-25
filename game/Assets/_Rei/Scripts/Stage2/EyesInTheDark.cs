using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Two small eyes in a dark place. From far away they look at the rabbit. Come closer and they shut, and when you get there,
    /// nobody is there. Now and then they blink. No rule of the game knows about them: they are only there to be seen.
    /// </summary>
    public class EyesInTheDark : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] Transform left, right;
        [Tooltip("Nearer than this they shut, in metres.")] [SerializeField] float shy = 9f;
        [Tooltip("Farther than this they are not there.")] [SerializeField] float far = 36f;

        float open, blinkAt;
        Vector3 size;

        void Awake()
        {
            size = left.localScale;
            blinkAt = Time.time + Random.Range(2f, 6f);
            Show(0f);
        }

        void Update()
        {
            if (!hero) return;
            Vector3 to = hero.transform.position + Vector3.up * 0.6f - transform.position;
            float away = to.magnitude, want = away > shy && away < far ? 1f : 0f;
            if (Time.time > blinkAt)
            {
                if (Time.time > blinkAt + 0.14f) blinkAt = Time.time + Random.Range(2.5f, 7f);
                else want = 0f;
            }
            open = Mathf.MoveTowards(open, want, Time.deltaTime * (want > open ? 0.7f : 9f)); // they open slowly and shut at once
            Show(open);
            if (open > 0.01f && away > 0.1f) transform.rotation = Quaternion.LookRotation(to);
        }

        void Show(float much)
        {
            bool there = much > 0.01f;
            if (left.gameObject.activeSelf != there) { left.gameObject.SetActive(there); right.gameObject.SetActive(there); }
            left.localScale = right.localScale = new Vector3(size.x, size.y * much, size.z);
        }
    }
}
