using UnityEngine;

namespace Rei
{
    /// <summary>
    /// A toy on a seat of the bus, on the same skeleton as outside (ToyRig). The rabbit kneels on the last bench with its paws
    /// at the window and looks back. Its twin sits like everybody else, and slowly turns its head to you.
    /// Only bones are turned here. Ears and scarf hang on their springs and swing with the bus.
    /// </summary>
    [RequireComponent(typeof(ToyRig))]
    public class ToySits : MonoBehaviour
    {
        public enum How { KneelsAtTheWindow, SitsAndTurnsToYou }

        [SerializeField] How how;
        [Tooltip("Seconds until its head has turned to you.")] [SerializeField] float turnTime = 1.6f;
        [Tooltip("Degrees its head turns to the camera in the aisle.")] [SerializeField] float turnFar = 62f;

        readonly ToyPose pose = new ToyPose();
        ToyRig rig;
        float since;
        bool isFresh;
        Vector3 was; // where it was in the last frame

        void Awake() => rig = GetComponent<ToyRig>();

        void OnEnable() { since = 0f; isFresh = true; }

        void LateUpdate()
        {
            since += Time.deltaTime;
            Pose();
            // It sits in a bus that drives: its ears ride along. A jump (the film cuts to another place) is no ride: then they settle.
            Vector3 moved = transform.position - was;
            was = transform.position;
            rig.IsInside = true;
            if (isFresh || moved.sqrMagnitude > 4f) { rig.Settle(); isFresh = false; } // it was put here this moment: nothing swings yet
            else rig.RideAlong(moved);
            rig.Posed();
            rig.Sway(Time.deltaTime);
        }

        void Pose()
        {
            float t = Time.time, size = transform.lossyScale.y;
            pose.Clear();
            if (how == How.KneelsAtTheWindow)
            {
                // It breathes, and now and then it stretches to see a little more of what stays behind.
                float breath = Mathf.Sin(t * 1.7f), stretch = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(t * 0.23f, 1f) * 3f - 2f);
                pose.Move(Bone.Hips, new Vector3(0f, -0.105f + 0.012f * stretch, 0f) * size);
                pose.Turn(Bone.Hips, 4f, 0f, 0f);
                pose.Turn(Bone.Chest, 5f + breath * 1.2f, 0f, 0f);
                pose.Turn(Bone.Head, -9f - 5f * stretch, Mathf.Sin(t * 0.6f) * 5f, Mathf.Sin(t * 0.43f) * 3f);
                pose.Turn(Bone.LegL, 84f, 0f, -5f); pose.Turn(Bone.LegR, 84f, 0f, 5f);
                pose.Turn(Bone.FootL, 40f, 0f, 0f); pose.Turn(Bone.FootR, 40f, 0f, 0f);
                pose.Turn(Bone.ArmL, -108f - breath, 0f, -8f); pose.Turn(Bone.ArmR, -104f - breath, 0f, 8f);
                pose.Turn(Bone.HandL, -18f, 0f, 0f); pose.Turn(Bone.HandR, -18f, 0f, 0f);
            }
            else
            {
                // Knees too high, hands in its lap. Then the head comes round, further than a head should.
                float turned = Mathf.SmoothStep(0f, 1f, since / turnTime);
                pose.Move(Bone.Hips, new Vector3(0f, -0.10f, 0f) * size);
                pose.Turn(Bone.Hips, -6f, 0f, 0f);
                pose.Turn(Bone.Chest, 9f, turnFar * 0.12f * turned, 0f);
                pose.Turn(Bone.Head, 6f - 10f * turned, turnFar * turned, 14f * turned + Mathf.Sin(t * 0.9f) * 1.5f);
                pose.Turn(Bone.LegL, -92f, 0f, -9f); pose.Turn(Bone.LegR, -96f, 0f, 9f);
                pose.Turn(Bone.FootL, 62f, 0f, 0f); pose.Turn(Bone.FootR, 70f, 0f, 0f);
                pose.Turn(Bone.ArmL, -34f, 0f, -10f); pose.Turn(Bone.ArmR, -30f, 0f, 10f);
                pose.Turn(Bone.HandL, -40f, 0f, 20f); pose.Turn(Bone.HandR, -44f, 0f, -20f);
                pose.Turn(Bone.EarL1, 6f, 0f, 14f); pose.Turn(Bone.EarL2, 0f, 0f, 12f);
            }
            rig.Stand();
            pose.Onto(rig);
        }
    }
}
