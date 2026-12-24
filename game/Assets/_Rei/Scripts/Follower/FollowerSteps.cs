using UnityEngine;

namespace Rei
{
    /// <summary>
    /// While nobody looks at it, the thing that follows has no body. But its feet still come down: a dark print and a little dust
    /// at every step, left and right, on the way the hero has walked, and high grass lies down around it. They come closer. Then
    /// you know that you have to turn around.
    /// </summary>
    [DefaultExecutionOrder(205)] // after the follower
    public class FollowerSteps : MonoBehaviour
    {
        const float Aside = 0.27f;              // metres from the middle of the way to a foot
        const float Stays = 2.4f, Fades = 0.7f; // seconds
        const float Comes = 0.05f;              // seconds until a print is there
        const float Above = 0.6f, Below = 1.6f; // metres: here it looks for the ground
        const float OverGround = 0.075f, Thickness = 0.001f; // metres. The paving lies 5 cm above the ground that carries the hero
        const int Dust = 4;

        [SerializeField] Follower follower;
        [Tooltip("One dark disc. The others are copies of it.")] [SerializeField] Transform print;
        [Tooltip("Metres: across and along the foot.")] [SerializeField] Vector2 size = new Vector2(0.4f, 0.66f);
        [SerializeField] ParticleSystem dust;
        [SerializeField] Color puff = Color.white;
        [SerializeField] LayerMask ground;

        static readonly int Other = Shader.PropertyToID("_ReiOther");
        const float Soft = 0.12f;               // seconds: so far the grass is behind
        const float Middle = 1f;                // metres above its feet

        readonly Transform[] prints = new Transform[14]; // more than fit into the time a print stays
        readonly float[] since = new float[14];
        int next;
        bool isLeft;
        Vector3 before, inGrass, inGrassSpeed;

        void Awake()
        {
            for (int i = 0; i < prints.Length; i++)
            {
                prints[i] = i == 0 ? print : Instantiate(print, print.parent);
                prints[i].gameObject.SetActive(false);
            }
        }

        void OnEnable() => follower.Stepped += Step;

        void OnDisable()
        {
            follower.Stepped -= Step;
            Shader.SetGlobalVector(Other, Vector4.zero);
        }

        void Step()
        {
            Vector3 at = follower.Mind.Position, way = at - before;
            before = at;
            way.y = 0f;
            if (way.sqrMagnitude < 0.04f || way.sqrMagnitude > 16f) return; // the first step of a new way
            way.Normalize();
            isLeft = !isLeft;
            at += Vector3.Cross(Vector3.up, way) * (isLeft ? -Aside : Aside);
            if (!Physics.Raycast(at + Vector3.up * Above, Vector3.down, out RaycastHit hit, Above + Below, ground, QueryTriggerInteraction.Ignore)) return; // it is in the air, or over a hole

            Transform foot = prints[next];
            since[next] = 0f;
            next = (next + 1) % prints.Length;
            foot.SetPositionAndRotation(hit.point + hit.normal * OverGround, Quaternion.FromToRotation(Vector3.up, hit.normal) * Quaternion.LookRotation(way));
            foot.localScale = Vector3.zero;
            foot.gameObject.SetActive(true);
            for (int i = 0; i < Dust; i++)
            {
                Vector3 aside = Random.insideUnitSphere;
                aside.y = 0f;
                dust.Emit(new ParticleSystem.EmitParams { position = hit.point + aside * 0.2f + Vector3.up * 0.06f, velocity = aside * 1.1f + Vector3.up * Random.Range(0.5f, 1.2f), startSize = Random.Range(0.08f, 0.17f), startLifetime = Random.Range(0.35f, 0.6f), startColor = puff, rotation3D = Random.rotation.eulerAngles, applyShapeToPosition = false }, 1);
            }
        }

        void PressGrass()
        {
            bool isThere = follower.Mind.State >= FollowerState.Walks;
            Vector3 at = follower.HasBody ? follower.transform.position : follower.Mind.Position;
            inGrass = isThere && (at - inGrass).sqrMagnitude < 16f ? Vector3.SmoothDamp(inGrass, at, ref inGrassSpeed, Soft) : at;
            Shader.SetGlobalVector(Other, new Vector4(inGrass.x, inGrass.y + Middle, inGrass.z, isThere ? 1f : 0f));
        }

        void LateUpdate()
        {
            PressGrass();
            for (int i = 0; i < prints.Length; i++)
            {
                if (!prints[i].gameObject.activeSelf) continue;
                since[i] += Time.deltaTime;
                if (since[i] > Stays) { prints[i].gameObject.SetActive(false); continue; }
                float there = Mathf.Min(since[i] / Comes, (Stays - since[i]) / Fades, 1f);
                prints[i].localScale = new Vector3(size.x * there, Thickness, size.y * there);
            }
        }
    }
}
