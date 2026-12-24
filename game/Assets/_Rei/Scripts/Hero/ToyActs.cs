using UnityEngine;

namespace Rei
{
    /// <summary>
    /// One pose of a toy: how far every bone is turned away from standing still, in the toy's own directions
    /// (x to its right, y up, z where it looks). Several things write into it in one frame, and their turns add up.
    /// Signs: around x plus leans forward, and a hanging arm or leg swings back. Around y plus turns to its right.
    /// Around z plus tips the head to its left, lifts the right arm away from the body and lets the left ear sink.
    /// </summary>
    public class ToyPose
    {
        readonly Quaternion[] turns = new Quaternion[(int)Bone.Count];
        readonly Vector3[] moves = new Vector3[(int)Bone.Count];

        public void Clear() { for (int i = 0; i < turns.Length; i++) { turns[i] = Quaternion.identity; moves[i] = Vector3.zero; } }
        public void Turn(Bone bone, float x, float y, float z) => turns[(int)bone] = turns[(int)bone] * Quaternion.Euler(x, y, z);
        public void Move(Bone bone, Vector3 by) => moves[(int)bone] += by;

        public void Onto(ToyRig rig)
        {
            for (int i = 0; i < turns.Length; i++)
            {
                rig.Turn((Bone)i, turns[i]);
                if (moves[i] != Vector3.zero) rig.Move((Bone)i, moves[i]);
            }
        }
    }

    /// <summary>
    /// What the rabbit does when you leave it alone: it hugs its scarf, looks at its key, pulls its ear, shivers, shakes off the rain,
    /// looks behind itself, rubs a button eye, catches a drop. Never the same twice in a row.
    /// When it hides it has small, scared ones of its own. All of them only turn bones: they never move the hero and no rule knows about them.
    /// </summary>
    public class ToyActs
    {
        public const int HugsItsScarf = 0, LooksAtItsKey = 1, PullsItsEar = 2, Shivers = 3, ShakesOffTheRain = 4, LooksBehind = 5, RubsItsEye = 6, CatchesADrop = 7, Free = 8;
        public const int Peeks = 8, HidesItsEyes = 9, MakesItselfSmall = 10, Listens = 11, All = 12;
        static readonly float[] Seconds = { 3.0f, 3.2f, 3.0f, 2.1f, 1.5f, 3.2f, 2.5f, 3.3f, 2.3f, 2.6f, 2.8f, 2.2f };
        const float ComesIn = 0.22f, GoesOut = 0.09f; // seconds. A key ends it at once: nobody may wait for an animation

        readonly Vector2 calm; // seconds until the first one, and between two
        int now = -1, last = -1, lastHidden = -1, shown = -1;
        float clock, wait, weight, quiet;
        int wave;

        public ToyActs(Vector2 calm) { this.calm = calm; wait = calm.x; }

        /// <summary>The act that is playing, or -1.</summary>
        public int Now => now;
        public bool FeetFree => true;
        /// <summary>False while an act turns the head by itself.</summary>
        public bool HeadFree => weight < 0.3f || shown != LooksBehind && shown != LooksAtItsKey && shown != Peeks;

        public void Start(int act, bool hiding) { now = shown = act; clock = 0f; wave = 0; if (hiding) lastHidden = act; else last = act; }

        /// <summary>may: it stands and nothing happens to it. hides: it is hidden. Returns the act that began in this frame, or -1.
        /// shake: metres per second it throws everything that hangs to its right (minus: to its left), for shaking off the rain.</summary>
        public int Tick(float time, bool may, bool hides, ToyPose pose, out float shake)
        {
            shake = 0f;
            int began = -1;
            if (!may) { now = -1; quiet = 0f; wait = calm.x; }
            else
            {
                quiet += time;
                if (now < 0 && quiet > wait)
                {
                    int pick;
                    if (hides) { do pick = Random.Range(Peeks, All); while (pick == lastHidden); lastHidden = pick; }
                    else { do pick = Random.Range(0, Free); while (pick == last); last = pick; }
                    now = shown = began = pick; clock = 0f; wave = 0;
                }
                else if (now >= 0)
                {
                    bool wrongKind = hides != now >= Peeks;
                    clock += time;
                    if (clock >= Seconds[now] || wrongKind) { now = -1; quiet = 0f; wait = (hides ? 0.6f : 1f) * calm.y * Random.Range(0.7f, 1.5f); }
                }
            }
            weight = Mathf.MoveTowards(weight, now >= 0 ? 1f : 0f, time / (now >= 0 ? ComesIn : GoesOut));
            if (weight <= 0f || shown < 0) return began;
            float u = Mathf.Clamp01(clock / Seconds[shown]);
            // Every act begins and ends in standing still, so the next one never jumps.
            Play(shown, u, weight, pose, ref shake);
            return began;
        }

        // 0 before a, 1 after b, soft in between.
        static float Rise(float u, float a, float b) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a, b, u));
        // Goes up between a and b, stays, and goes down between c and d.
        static float Hold(float u, float a, float b, float c, float d) => Rise(u, a, b) * (1f - Rise(u, c, d));
        // One soft bump around the middle m, this wide.
        static float Bump(float u, float m, float wide) => Mathf.Pow(Mathf.Clamp01(1f - Mathf.Abs(u - m) / wide), 2f) * (3f - 2f * Mathf.Clamp01(1f - Mathf.Abs(u - m) / wide));

        void Play(int act, float u, float w, ToyPose p, ref float shake)
        {
            float t = Time.time;
            switch (act)
            {
                case HugsItsScarf:
                {
                    float e = Hold(u, 0f, 0.22f, 0.8f, 1f) * w, rock = Mathf.Sin(u * Mathf.PI * 3f) * e;
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -66f * e, 0f, side * -30f * e);
                        p.Turn(i == 0 ? Bone.HandL : Bone.HandR, -74f * e, 0f, side * -38f * e);
                        p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, 8f * e, 0f, -side * 8f * e);
                    }
                    p.Turn(Bone.Chest, 5f * e, rock * 5f, rock * 2f);
                    p.Turn(Bone.Head, 15f * e, rock * -3f, 9f * e + rock * 3f); // it lays its cheek on the wool
                    p.Turn(Bone.Hips, 0f, rock * -3f, 0f);
                    break;
                }
                case LooksAtItsKey:
                {
                    float e = Hold(u, 0f, 0.2f, 0.82f, 1f) * w, tap = (Bump(u, 0.46f, 0.06f) + Bump(u, 0.62f, 0.06f)) * w;
                    p.Turn(Bone.Hips, 0f, 12f * e, 0f);
                    p.Turn(Bone.Chest, 4f * e, 34f * e, -4f * e);
                    p.Turn(Bone.Head, 20f * e, 58f * e, -6f * e);
                    p.Turn(Bone.ArmR, 62f * e - tap * 10f, 0f, 30f * e);   // the right hand feels behind its back
                    p.Turn(Bone.HandR, 46f * e + tap * 16f, 0f, -20f * e);
                    p.Turn(Bone.ArmL, -24f * e, 0f, -12f * e);
                    p.Turn(Bone.Key, 0f, 0f, 26f * e + tap * 22f + Mathf.Sin(t * 26f) * 7f * tap); // and the key swings to the hand
                    break;
                }
                case PullsItsEar:
                {
                    float e = Hold(u, 0f, 0.2f, 0.78f, 0.95f) * w, pull = (Bump(u, 0.42f, 0.09f) + Bump(u, 0.6f, 0.09f)) * w;
                    p.Turn(Bone.ArmL, -30f * e, 0f, (-104f + pull * 22f) * e);
                    p.Turn(Bone.HandL, -36f * e, 0f, -46f * e);
                    p.Turn(Bone.EarL1, 6f * e, 0f, (16f + pull * 20f) * e);
                    p.Turn(Bone.EarL2, 0f, 0f, (14f + pull * 24f) * e);
                    p.Turn(Bone.EarL3, 0f, 0f, pull * 14f * e);
                    p.Turn(Bone.Head, 4f * e, -8f * e, (7f + pull * 7f) * e);
                    p.Turn(Bone.Chest, 0f, -6f * e, 3f * e);
                    p.Turn(Bone.ArmR, 0f, 0f, 6f * e);
                    break;
                }
                case Shivers:
                {
                    float e = Hold(u, 0f, 0.18f, 0.75f, 1f) * w, cold = (Bump(u, 0.35f, 0.25f) + Bump(u, 0.68f, 0.18f)) * w, shiver = Mathf.Sin(t * 58f) * cold;
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -52f * e, 0f, side * -32f * e);
                        p.Turn(i == 0 ? Bone.HandL : Bone.HandR, -84f * e, 0f, side * -30f * e);
                        p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, 14f * e, 0f, -side * 16f * e);
                    }
                    p.Move(Bone.Hips, new Vector3(shiver * 0.004f, -0.028f * e, 0f));
                    p.Turn(Bone.Chest, 11f * e, shiver * 2.6f, shiver * 1.4f);
                    p.Turn(Bone.Head, 9f * e, shiver * -2f, shiver * 2f);
                    break;
                }
                case ShakesOffTheRain:
                {
                    // Down, a quick shake from the hips to the ears like a wet dog, and up again.
                    float e = Hold(u, 0f, 0.14f, 0.8f, 1f) * w, hard = Hold(u, 0.12f, 0.3f, 0.6f, 0.85f) * w, swing = Mathf.Sin(u * Mathf.PI * 2f * 5.5f) * hard;
                    p.Move(Bone.Hips, new Vector3(0f, -0.03f * e + 0.02f * Bump(u, 0.9f, 0.1f) * w, 0f));
                    p.Turn(Bone.Hips, 0f, swing * -16f, swing * 5f);
                    p.Turn(Bone.Chest, 6f * e, swing * 36f, 0f);
                    p.Turn(Bone.Head, 0f, Mathf.Sin(u * Mathf.PI * 2f * 5.5f - 0.9f) * hard * 34f, swing * -8f);
                    p.Turn(Bone.Tail, 0f, swing * -40f, 0f);
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -10f * e, 0f, side * (26f * e + Mathf.Abs(swing) * 18f));
                    }
                    int at = Mathf.FloorToInt(u * 11f);
                    if (hard > 0.5f && at != wave) { wave = at; shake = (at % 2 == 0 ? 1f : -1f) * 4.5f; }
                    break;
                }
                case LooksBehind:
                {
                    // First over the left shoulder, long. Then a quick look over the right one. Was something there?
                    float left = Hold(u, 0.02f, 0.2f, 0.5f, 0.62f) * w, right = Hold(u, 0.6f, 0.72f, 0.86f, 1f) * w, e = Mathf.Max(left, right);
                    float turn = -left + right * 0.85f;
                    p.Turn(Bone.Hips, 0f, turn * 14f, 0f);
                    p.Turn(Bone.Chest, -3f * e, turn * 34f, turn * -3f);
                    p.Turn(Bone.Head, -4f * e, turn * 62f, turn * 5f);
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, -8f * e, 0f, side * 12f * e); // the ears come up: it listens
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -14f * e, 0f, side * 10f * e);
                    }
                    break;
                }
                case RubsItsEye:
                {
                    float e = Hold(u, 0f, 0.2f, 0.8f, 1f) * w, rub = Mathf.Sin(u * Mathf.PI * 2f * 5f) * Hold(u, 0.25f, 0.35f, 0.7f, 0.8f) * w;
                    p.Turn(Bone.ArmR, -112f * e, 0f, -16f * e + rub * 5f);
                    p.Turn(Bone.HandR, -78f * e + rub * 9f, 0f, -44f * e);
                    p.Turn(Bone.Head, 7f * e, 6f * e, -9f * e + rub * 1.5f);
                    p.Turn(Bone.Chest, 3f * e, 5f * e, -3f * e);
                    p.Turn(Bone.EarR1, 0f, 0f, -10f * e);
                    break;
                }
                case CatchesADrop:
                {
                    // It looks up into the rain and holds out a hand. A drop falls into it, and it looks at the drop.
                    float e = Hold(u, 0f, 0.18f, 0.84f, 1f) * w, up = Hold(u, 0.05f, 0.25f, 0.52f, 0.62f) * w, down = Hold(u, 0.56f, 0.66f, 0.84f, 1f) * w, drop = Bump(u, 0.55f, 0.04f) * w;
                    p.Turn(Bone.ArmL, -76f * e + drop * 9f, 0f, -8f * e);
                    p.Turn(Bone.HandL, -16f * e + drop * 12f, 0f, 14f * e);
                    p.Turn(Bone.Head, -27f * up + 16f * down, -10f * down, 5f * down);
                    p.Turn(Bone.Chest, -5f * up + 6f * down, -6f * down, 0f);
                    for (int i = 0; i < 2; i++) p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, 18f * up, 0f, 0f);
                    break;
                }
                case Peeks:
                {
                    // A quick look past its cover, and back down.
                    float e = Hold(u, 0.05f, 0.3f, 0.6f, 0.72f) * w, back = Hold(u, 0.7f, 0.8f, 0.92f, 1f) * w;
                    p.Move(Bone.Hips, new Vector3(0.03f * e, -0.02f * w * Hold(u, 0f, 0.1f, 0.9f, 1f) - 0.03f * back, 0f));
                    p.Turn(Bone.Hips, 0f, 0f, -7f * e);
                    p.Turn(Bone.Chest, 6f * w * Hold(u, 0f, 0.1f, 0.9f, 1f), 12f * e, -13f * e);
                    p.Turn(Bone.Head, -6f * e + 10f * back, 22f * e, 9f * e);
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, 12f * w, 0f, -side * 12f * w);
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -40f * e, 0f, side * -16f * e);
                    }
                    break;
                }
                case HidesItsEyes:
                {
                    // It pulls its ears down over its eyes: if it cannot see the light, the light cannot see it.
                    float e = Hold(u, 0f, 0.2f, 0.8f, 1f) * w, scared = Mathf.Sin(t * 41f) * 0.8f * e;
                    p.Move(Bone.Hips, new Vector3(0f, -0.035f * e, 0f));
                    p.Turn(Bone.Chest, 12f * e, scared, 0f);
                    p.Turn(Bone.Head, 14f * e, scared * -1.4f, 0f);
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -118f * e, 0f, side * 34f * e);
                        p.Turn(i == 0 ? Bone.HandL : Bone.HandR, -62f * e, 0f, side * -52f * e);
                        p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, -42f * e, 0f, -side * 30f * e);
                        p.Turn(i == 0 ? Bone.EarL2 : Bone.EarR2, -24f * e, 0f, -side * 26f * e);
                    }
                    break;
                }
                case MakesItselfSmall:
                {
                    float e = Hold(u, 0f, 0.22f, 0.82f, 1f) * w, scared = Mathf.Sin(t * 52f) * e;
                    p.Move(Bone.Hips, new Vector3(scared * 0.003f, -0.07f * e, 0f));
                    p.Turn(Bone.Chest, 26f * e, scared * 1.8f, 0f);
                    p.Turn(Bone.Head, 18f * e, scared * -1.2f, scared);
                    for (int i = 0; i < 2; i++)
                    {
                        float side = i == 0 ? -1f : 1f;
                        p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -74f * e, 0f, side * -22f * e);
                        p.Turn(i == 0 ? Bone.HandL : Bone.HandR, -50f * e, 0f, side * -26f * e);
                        p.Turn(i == 0 ? Bone.EarL1 : Bone.EarR1, 20f * e, 0f, -side * 20f * e);
                    }
                    break;
                }
                case Listens:
                {
                    // It holds still, one ear comes up, the head turns a little to the sound. Then the ear sinks again.
                    float e = Hold(u, 0f, 0.15f, 0.8f, 1f) * w, ear = Hold(u, 0.12f, 0.3f, 0.7f, 0.82f) * w;
                    p.Move(Bone.Hips, new Vector3(0f, -0.02f * e, 0f));
                    p.Turn(Bone.Head, -3f * ear, 15f * ear, -5f * ear);
                    p.Turn(Bone.EarR1, -10f * ear, 0f, 30f * ear);
                    p.Turn(Bone.EarR2, 0f, 0f, 14f * ear);
                    p.Turn(Bone.EarL1, 8f * e, 0f, 10f * e);
                    for (int i = 0; i < 2; i++) p.Turn(i == 0 ? Bone.ArmL : Bone.ArmR, -30f * e, 0f, (i == 0 ? -1f : 1f) * -14f * e);
                    break;
                }
            }
        }
    }
}
