using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>
    /// The way the hero has walked, as points on the ground. The follower walks on it. Metres are counted from its first point.
    /// </summary>
    public class Trail
    {
        const float Between = 0.5f; // metres from one point to the next
        const float Near = 3f;      // metres. Put back closer than this to the trail, the hero is still on it

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<float> metres = new List<float>();

        public float Length => metres.Count == 0 ? 0f : metres[metres.Count - 1];
        public int Count => points.Count;

        /// <summary>Starts new, with a way that leads to the hero.</summary>
        public void Begin(IEnumerable<Vector3> lead)
        {
            points.Clear();
            metres.Clear();
            foreach (Vector3 point in lead) AddPoint(point);
        }

        public void Add(Vector3 point)
        {
            if (points.Count == 0 || Vector3.Distance(points[points.Count - 1], point) >= Between) AddPoint(point);
        }

        void AddPoint(Vector3 point)
        {
            metres.Add(points.Count == 0 ? 0f : Length + Vector3.Distance(points[points.Count - 1], point));
            points.Add(point);
        }

        /// <summary>
        /// The hero was put back to this place: what came after it is forgotten. The way is cut at its point nearest to the place.
        /// A hiding place can lie some metres beside the way: then the way ends with a last piece to it. So what follows is always
        /// behind the hero on the way the hero came, never in front of it or beside it.
        /// </summary>
        public void CutBack(Vector3 place)
        {
            if (points.Count == 0) { AddPoint(place); return; }
            int best = 0;
            float near = float.MaxValue;
            for (int i = points.Count - 1; i >= 0; i--)
            {
                float far = Vector3.Distance(points[i], place);
                if (far < near) { near = far; best = i; }
            }
            points.RemoveRange(best + 1, points.Count - best - 1);
            metres.RemoveRange(best + 1, metres.Count - best - 1);
            if (near >= Near) AddPoint(place);
        }

        public Vector3 At(float metre)
        {
            if (points.Count == 0) return Vector3.zero;
            int i = metres.BinarySearch(metre);
            if (i >= 0) return points[i];
            i = ~i;
            if (i == 0) return points[0];
            if (i >= points.Count) return points[points.Count - 1];
            return Vector3.Lerp(points[i - 1], points[i], Mathf.InverseLerp(metres[i - 1], metres[i], metre));
        }

        /// <summary>When the way comes back to this place later, the metre of that later point. So nobody walks a loop you already left.</summary>
        public float ShortCut(float metre, float reach)
        {
            Vector3 here = At(metre);
            for (int i = points.Count - 1; i >= 0 && metres[i] > metre + reach * 2f; i--)
                if (Vector3.Distance(points[i], here) < reach) return metres[i];
            return metre;
        }
    }
}
