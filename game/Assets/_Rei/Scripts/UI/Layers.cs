using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>What lies over what on the screen. All parts share one document, and nobody knows which of them wakes up first.</summary>
    public static class Layers
    {
        public const int Hints = 0, Veil = 1, Lights = 2, Screens = 3;

        public static void Put(VisualElement root, VisualElement element, int layer)
        {
            element.userData = layer;
            int at = 0;
            while (at < root.childCount && (!(root[at].userData is int other) || other <= layer)) at++;
            root.Insert(at, element);
        }
    }
}
