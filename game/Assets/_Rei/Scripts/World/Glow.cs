using System.Collections.Generic;
using UnityEngine;

namespace Rei
{
    /// <summary>A small light without a shadow: a mushroom, a crystal, a lantern. Glows sends the nearest ones to the shader.</summary>
    public class Glow : MonoBehaviour
    {
        public static readonly List<Glow> All = new List<Glow>();

        [ColorUsage(false, true)] public Color color = Color.white;
        [Tooltip("Metres.")] public float reach = 7f;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);
    }
}
