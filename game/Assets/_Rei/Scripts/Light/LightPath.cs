using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Where the light looks in one place. The place has parts. The light searches the part the hero is in.
    /// Move the points by hand in the scene: they are drawn when you select this object.
    /// </summary>
    public class LightPath : MonoBehaviour
    {
        // Metres you have to be past the border of a part before the light turns to the next one. In the dark a little, so it
        // does not jump to and fro. In the open a lot: nobody there could see the change coming.
        const float EdgeInTheDark = 0.5f, EdgeInTheOpen = 9f;

        [Serializable]
        public class Part
        {
            public string name;
            [Tooltip("Seen from above: x and z in metres.")] public Rect area;
            [Tooltip("Metres per second.")] public float speed = 12f;
            [Tooltip("In this order, then again from the start.")] public Transform[] points;
            [Tooltip("Seconds at each point.")] public float[] holds;
        }

        [Tooltip("Metres to each side that the light reaches.")] public float halfWidth = 4f;
        [Tooltip("Times longer than in the settings until you are caught. The further you are in the game, the less time you have.")] public float patience = 1f;
        public Part[] parts;
        [Tooltip("The light looks here when it has lost somebody near them.")] public Transform hidingPlaces;

        LookRound[] rounds;
        int now;

        public List<Vector3> HidingPlaces()
        {
            var list = new List<Vector3>();
            foreach (Transform place in hidingPlaces) list.Add(place.position);
            return list;
        }

        public void ReadPoints()
        {
            now = 0;
            rounds = new LookRound[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                rounds[i] = new LookRound { speed = parts[i].speed };
                for (int k = 0; k < parts[i].points.Length; k++)
                    rounds[i].looks.Add(new LookAt(parts[i].points[k].position, parts[i].holds[k]));
            }
        }

        /// <summary>The round for the part this point is in. Outside of all parts it stays what it was.</summary>
        public LookRound At(Vector3 point, bool isInTheOpen)
        {
            float edge = isInTheOpen ? EdgeInTheOpen : EdgeInTheDark;
            Vector2 flat = new Vector2(point.x, point.z);
            Rect here = parts[now].area;
            var wider = new Rect(here.x - edge, here.y - edge, here.width + 2f * edge, here.height + 2f * edge);
            if (!wider.Contains(flat))
                for (int i = 0; i < parts.Length; i++)
                    if (parts[i].area.Contains(flat)) { now = i; break; }
            return rounds[now];
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            if (parts == null) return;
            for (int i = 0; i < parts.Length; i++)
            {
                Part part = parts[i];
                Gizmos.color = Color.HSVToRGB(i * 0.17f % 1f, 0.6f, 1f);
                for (int k = 0; k < part.points.Length; k++)
                {
                    if (!part.points[k]) continue;
                    Vector3 at = part.points[k].position;
                    Gizmos.DrawWireSphere(at, 0.6f);
                    Gizmos.DrawLine(at, part.points[(k + 1) % part.points.Length].position);
                    UnityEditor.Handles.Label(at + Vector3.up, $"{part.name} {k + 1}");
                }
            }
        }
#endif
    }
}
