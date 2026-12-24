using UnityEngine;
using UnityEngine.Rendering;

namespace Rei
{
    /// <summary>
    /// The world behind the title is soft, so the letters are the sharpest thing. The camera stands still (Khaled: a swaying view
    /// made the ground restless): what moves is the giant's green light searching the village, and the rain.
    /// With the first click the blur clears and the view is the player's.
    /// </summary>
    public class TitleView : MonoBehaviour
    {
        [SerializeField] GameFlow flow;
        [Tooltip("Makes everything soft. Its weight is 1 on the title and 0 in the game.")] [SerializeField] Volume blur;
        [Tooltip("Seconds until the picture is sharp after the start.")] [SerializeField] float clearTime = 0.9f;

        void Update()
        {
            bool onTitle = flow.Now == GameFlow.State.Title;
            blur.weight = Mathf.MoveTowards(blur.weight, onTitle ? 1f : 0f, Time.unscaledDeltaTime / clearTime);
            blur.enabled = blur.weight > 0.001f;
        }
    }
}
