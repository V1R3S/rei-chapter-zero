using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A figure in the cave that looks exactly like what follows you. It never moves, makes no sound and cannot catch anybody.
    /// What follows you stands still while you look at it, so a figure that always stands still looks just the same: you stop
    /// trusting your eyes. It is put into its pose once, and then it is one fixed shape that costs nothing.
    /// </summary>
    public class Likeness : MonoBehaviour
    {
        [SerializeField] ToyRig rig;
        [SerializeField] SkinnedMeshRenderer skin;
        [Tooltip("TwinStance: 0 straight, 1 head on its shoulder, 2 one arm a little raised, 3 leans on a wall.")] [Range(0, 3)] [SerializeField] int stance;
        [SerializeField] bool toItsLeft;

        const float AtLens = 1.7f, Tall = 2.2f; // metres. Like the real one it is never right in front of the camera: when the camera comes to it, it is not there
        Renderer still;
        Transform eye;

        void Start()
        {
            var pose = new ToyPose();
            float side = toItsLeft ? 1f : -1f;
            Quaternion whole = TwinStance.Set(pose, stance, side);
            // Its long ear hangs another way on every one of them, but always the same way on this one.
            float a = Mathf.Repeat(transform.position.x * 3.7f + transform.position.z * 1.3f, 1f), b = Mathf.Repeat(transform.position.x * 1.9f - transform.position.z * 2.3f, 1f);
            pose.Turn(Bone.EarL1, Mathf.Lerp(-10f, 14f, a), 0f, Mathf.Lerp(-6f, 22f, b)); pose.Turn(Bone.EarL2, 0f, 0f, Mathf.Lerp(-8f, 20f, a)); pose.Turn(Bone.EarR1, Mathf.Lerp(-8f, 8f, b), 0f, Mathf.Lerp(-14f, 8f, a));
            rig.transform.localRotation = whole;
            rig.Stand();
            pose.Onto(rig);

            // From now on it is one shape that never changes: no bones are moved for it in any later picture.
            var shape = new Mesh { name = "Likeness" };
            skin.BakeMesh(shape, true);
            shape.RecalculateBounds();
            var body = new GameObject("Still") { layer = skin.gameObject.layer };
            body.transform.SetParent(skin.transform, false);
            body.AddComponent<MeshFilter>().sharedMesh = shape;
            var shown = body.AddComponent<MeshRenderer>();
            still = shown;
            shown.sharedMaterials = skin.sharedMaterials;
            shown.shadowCastingMode = skin.shadowCastingMode;
            shown.receiveShadows = skin.receiveShadows;
            skin.enabled = false;
            rig.enabled = false;
        }

        void LateUpdate()
        {
            if (!still) return;
            if (!eye) { if (!Camera.main) return; eye = Camera.main.transform; }
            Vector3 lens = eye.position, feet = transform.position;
            lens.y -= Mathf.Clamp(lens.y - feet.y, 0f, Tall * transform.localScale.y);
            still.forceRenderingOff = (lens - feet).sqrMagnitude < AtLens * AtLens;
        }

        /// <summary>As tall as the real one is in this game: it grows with every house that went dark.</summary>
        public void BeAsTallAs(float size) => transform.localScale = Vector3.one * size;
    }
}
