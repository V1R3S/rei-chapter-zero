using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace Rei
{
    /// <summary>Night falls over the whole picture for a moment, so nobody sees how the hero is moved.</summary>
    [RequireComponent(typeof(UIDocument))]
    public class Veil : MonoBehaviour
    {
        [SerializeField] Color color = new Color32(0x2c, 0x21, 0x60, 0xff);

        VisualElement sheet;

        void OnEnable()
        {
            sheet = new VisualElement { pickingMode = PickingMode.Ignore };
            sheet.StretchToParentSize();
            sheet.style.backgroundColor = color;
            sheet.style.opacity = 0f;
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.Add(sheet);
        }

        public IEnumerator Fade(float to, float seconds)
        {
            float from = sheet.style.opacity.value;
            for (float t = 0f; t < seconds; t += Time.deltaTime)
            {
                sheet.style.opacity = Mathf.SmoothStep(from, to, t / seconds);
                yield return null;
            }
            sheet.style.opacity = to;
        }
    }
}
