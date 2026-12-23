using UnityEngine;

namespace Rei
{
    /// <summary>
    /// Holds the ground, rocks and walls of one place that Map.Craft() has made out of the plain blocks.
    /// It is stored as bytes instead of text, so the scene file stays small.
    /// </summary>
    [PreferBinarySerialization]
    public class MeshShelf : ScriptableObject
    {
        public Mesh[] shapes;
    }
}
