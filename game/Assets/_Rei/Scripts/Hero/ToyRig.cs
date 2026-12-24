using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>The bones of a toy. The names are the contract with tools/blender/models/toys.py and with a model from Tripo.</summary>
    public enum Bone
    {
        Root, Hips, Chest, Head, Tail, Key, Scarf1, Scarf2, Scarf3,
        EarL1, EarL2, EarL3, EarR1, EarR2, EarR3, ArmL, HandL, ArmR, HandR, LegL, FootL, LegR, FootR, Count
    }

    /// <summary>
    /// The skeleton of a toy (the rabbit, its twin), and everything on it that moves by itself.
    /// Whoever animates it (HeroLook) says each frame how far every bone is turned away from standing still, in the toy's own
    /// directions: x to its right, y up, z where it looks. So the same code moves any model that brings bones with these names,
    /// however its bones are turned inside.
    /// Ears, scarf, key and tail hang on springs: they are late, swing on, and the wind and the rain never leave them alone.
    /// </summary>
    public class ToyRig : MonoBehaviour
    {
        static readonly string[] Names =
        {
            "Root", "Hips", "Chest", "Head", "Tail", "Key", "Scarf_1", "Scarf_2", "Scarf_3",
            "Ear_L_1", "Ear_L_2", "Ear_L_3", "Ear_R_1", "Ear_R_2", "Ear_R_3", "Arm_L", "Hand_L", "Arm_R", "Hand_R", "Leg_L", "Foot_L", "Leg_R", "Foot_R"
        };

        [System.Serializable]
        public class Hanging
        {
            public string name = "Ear";
            public Bone first = Bone.EarL1;
            [Min(1)] public int bones = 3;
            [Tooltip("How hard it wants back to where the body holds it. Bigger is stiffer.")] public float stiff = 40f;
            [Tooltip("How fast a swing dies. 0 swings for ever, 1 is like in honey.")] [Range(0f, 1f)] public float drag = 0.12f;
            [Tooltip("How much the wind takes it.")] public float wind = 1f;
            [Tooltip("How heavy it hangs.")] public float weight = 1f;
        }

        [Tooltip("Left ear, right ear, scarf, tail, key.")]
        [SerializeField] Hanging[] hanging =
        {
            new Hanging { name = "Left ear", first = Bone.EarL1, bones = 3, stiff = 150f, drag = 0.16f, wind = 0.55f, weight = 0.12f },
            new Hanging { name = "Right ear", first = Bone.EarR1, bones = 3, stiff = 150f, drag = 0.16f, wind = 0.55f, weight = 0.12f },
            new Hanging { name = "Scarf", first = Bone.Scarf1, bones = 3, stiff = 30f, drag = 0.09f, wind = 1.6f, weight = 0.35f },
            new Hanging { name = "Tail", first = Bone.Tail, bones = 1, stiff = 160f, drag = 0.14f, wind = 0.3f, weight = 0.1f },
            new Hanging { name = "Key", first = Bone.Key, bones = 1, stiff = 60f, drag = 0.06f, wind = 0.3f, weight = 0.8f },
        };

        readonly Transform[] bones = new Transform[(int)Bone.Count];
        readonly Quaternion[] restLocal = new Quaternion[(int)Bone.Count], restModel = new Quaternion[(int)Bone.Count], restParent = new Quaternion[(int)Bone.Count];
        readonly Vector3[] restPlace = new Vector3[(int)Bone.Count];

        // One point for every hanging bone: where its far end is. It is pulled along and swings.
        struct Point { public Bone bone; public int chain; public Vector3 axis; public float length; public Vector3 now, before; public float stiffer; }
        Point[] points;
        float left; // time that is not played yet

        static readonly int Gust = Shader.PropertyToID("_ReiGust");

        /// <summary>How the air moves past the toy, in metres per second: when it runs, everything that hangs streams behind it.</summary>
        public Vector3 Air { get; set; }
        /// <summary>How stiff the ears are held, 1 is normal. Gliding holds them like wings.</summary>
        public float EarsHeld { get; set; } = 1f;
        /// <summary>The model looks through this. The whole toy stands on its (0, 0, 0).</summary>
        public Transform this[Bone bone] => bones[(int)bone];

        void Awake()
        {
            var found = new Dictionary<string, Transform>();
            foreach (Transform t in GetComponentsInChildren<Transform>(true)) found[t.name] = t;
            for (int i = 0; i < bones.Length; i++)
            {
                if (!found.TryGetValue(Names[i], out bones[i])) { Debug.LogError($"{name} has no bone {Names[i]}. A model that replaces the rabbit must bring it.", this); enabled = false; return; }
                restLocal[i] = bones[i].localRotation;
                restPlace[i] = bones[i].localPosition;
                restModel[i] = Quaternion.Inverse(transform.rotation) * bones[i].rotation;
                restParent[i] = Quaternion.Inverse(transform.rotation) * bones[i].parent.rotation;
            }

            var list = new List<Point>();
            for (int c = 0; c < hanging.Length; c++)
                for (int k = 0; k < hanging[c].bones; k++)
                {
                    Bone bone = hanging[c].first + k;
                    Transform t = bones[(int)bone];
                    // Its far end: the next bone, or the small end mark that Blender adds to the last one.
                    Vector3 end = t.childCount > 0 ? t.GetChild(0).localPosition : Vector3.up * 0.1f;
                    list.Add(new Point { bone = bone, chain = c, axis = end.normalized, length = Mathf.Max(end.magnitude * t.lossyScale.x, 0.01f), stiffer = 1f + (hanging[c].bones - 1 - k) * 0.6f });
                }
            points = list.ToArray();
            Settle();
        }

        /// <summary>Back to standing still. Call it first in every frame, then turn and move what the pose needs.</summary>
        public void Stand()
        {
            for (int i = 0; i < bones.Length; i++) { bones[i].localRotation = restLocal[i]; bones[i].localPosition = restPlace[i]; bones[i].localScale = Vector3.one; }
        }

        /// <summary>Turns a bone away from standing still. The turn is meant in the toy's own directions, whatever the bone looks like inside.</summary>
        public void Turn(Bone bone, Quaternion by)
        {
            int i = (int)bone;
            bones[i].localRotation = restLocal[i] * Quaternion.Inverse(restModel[i]) * by * restModel[i];
        }

        public void Turn(Bone bone, float x, float y, float z) => Turn(bone, Quaternion.Euler(x, y, z));

        /// <summary>Moves a bone away from where it stands, in metres in the toy's own directions.</summary>
        public void Move(Bone bone, Vector3 by)
        {
            int i = (int)bone;
            bones[i].localPosition = restPlace[i] + Quaternion.Inverse(restParent[i]) * by / Mathf.Max(bones[i].parent.lossyScale.x / Mathf.Max(transform.lossyScale.x, 1e-4f), 1e-4f);
        }

        /// <summary>Turns a bone as if the whole toy were turned like this in the world, whatever its parents do. For a foot that must stay flat on the ground.</summary>
        public void Face(Bone bone, Quaternion toyInWorld)
        {
            int i = (int)bone;
            bones[i].rotation = toyInWorld * restModel[i];
        }

        /// <summary>Pushes a bone away from its parent or pulls it closer, 1 is as made. The skin between them stretches: it is cloth.</summary>
        public void Reach(Bone bone, float longer)
        {
            int i = (int)bone;
            bones[i].localPosition = restPlace[i] * longer;
        }

        /// <summary>Makes a bone longer or shorter along itself: cloth stretches.</summary>
        public void Stretch(Bone bone, float longer, float wider = 1f)
        {
            int i = (int)bone;
            Vector3 along = Abs(restLocalAxis(i));
            bones[i].localScale = Vector3.one * wider + along * (longer - wider);
        }

        Vector3 restLocalAxis(int i)
        {
            Transform t = bones[i];
            return t.childCount > 0 ? t.GetChild(0).localPosition.normalized : Vector3.up;
        }

        static Vector3 Abs(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));

        /// <summary>After a jump through space: nothing swings on.</summary>
        /// <summary>Under a roof: no wind and no rain reach what hangs on the toy. Only the restless air is left, and little of it.</summary>
        public bool IsInside { get; set; }

        /// <summary>The toy rides in something that moves, and moved this far since the last frame: what hangs on it goes along with it.
        /// Without this the ears of a toy in the bus were torn behind it and jumped at every cut. Call it before Sway.</summary>
        public void RideAlong(Vector3 moved)
        {
            if (points == null) return;
            for (int i = 0; i < points.Length; i++) { points[i].now += moved; points[i].before += moved; }
        }

        public void Settle()
        {
            if (points == null) return;
            for (int i = 0; i < points.Length; i++)
            {
                Transform t = bones[(int)points[i].bone];
                points[i].now = points[i].before = t.position + t.rotation * points[i].axis * points[i].length;
            }
            left = 0f;
        }

        /// <summary>A push on everything that hangs, in metres per second: shaking off the rain, a hard landing.</summary>
        public void Push(Vector3 push, float earsOnly = 0f)
        {
            for (int i = 0; i < points.Length; i++)
            {
                bool ear = points[i].chain < 2;
                if (earsOnly > 0f && !ear) continue;
                points[i].before -= push * (1f / 60f) * (0.6f + 0.4f * Mathf.Sin(i * 2.3f));
            }
        }

        /// <summary>Call it last in the frame, when the pose stands: ears, scarf, key and tail follow, late and soft.</summary>
        public void Sway(float time)
        {
            if (points == null || time <= 0f) return;
            // The same wind that bends the grass (Night.cs), and a restless air that never stops: even a toy that stands is alive.
            Vector4 gust = Shader.GetGlobalVector(Gust);
            float clock = Time.time;
            float blow = gust.z * (0.35f + 0.65f * Mathf.Pow(Mathf.Sin(clock * 0.7f) * 0.5f + 0.5f, 2f)) + 0.12f;
            Vector3 wind = new Vector3(gust.x, 0f, gust.y) * blow * 2.2f;
            wind += new Vector3(Mathf.Sin(clock * 2.3f), Mathf.Sin(clock * 3.1f + 1f) * 0.4f, Mathf.Cos(clock * 1.9f)) * 0.5f + Air * 0.55f;
            if (IsInside) wind = new Vector3(Mathf.Sin(clock * 2.3f), 0f, Mathf.Cos(clock * 1.9f)) * 0.15f;

            const float Step = 1f / 90f;
            left = Mathf.Min(left + time, Step * 5f);
            int steps = Mathf.FloorToInt(left / Step);
            left -= steps * Step;
            // The far ends live in the world. From the root of a row to its tip every bone is turned to its end at once,
            // so the next one already hangs on a bone that has swung: that is how a row of bones becomes a whip.
            for (int s = 0; s < steps; s++)
                for (int i = 0; i < points.Length; i++) Swing(ref points[i], wind, Step);
            if (steps == 0) for (int i = 0; i < points.Length; i++) Swing(ref points[i], wind, 0f);
        }

        void Swing(ref Point p, Vector3 wind, float step)
        {
            Hanging h = hanging[p.chain];
            Transform t = bones[(int)p.bone];
            Vector3 head = t.position;
            // Where the body holds it now.
            Quaternion held = t.parent.rotation * restOrPosed[(int)p.bone];
            Vector3 wanted = head + held * p.axis * p.length;
            if (step > 0f)
            {
                bool ear = p.chain < 2;
                float stiff = h.stiff * p.stiffer * (ear ? EarsHeld : 1f);
                Vector3 speed = (p.now - p.before) * Mathf.Pow(1f - h.drag, step * 90f);
                Vector3 next = p.now + speed + ((wanted - p.now) * stiff + wind * h.wind + Vector3.down * (h.weight * 3f)) * (step * step);
                Vector3 from = next - head;
                next = head + from.normalized * p.length;
                p.before = p.now; p.now = next;
            }
            Vector3 to = p.now - head;
            if (to.sqrMagnitude > 1e-8f) t.rotation = Quaternion.FromToRotation(held * p.axis, to) * held;
        }

        // The local turn every hanging bone was given by the pose this frame. Sway() needs it after it has turned the bones itself.
        readonly Quaternion[] restOrPosed = new Quaternion[(int)Bone.Count];

        /// <summary>The pose stands. Remember it before the hanging parts are turned away from it.</summary>
        public void Posed()
        {
            for (int i = 0; i < bones.Length; i++) restOrPosed[i] = bones[i].localRotation;
        }
    }
}
