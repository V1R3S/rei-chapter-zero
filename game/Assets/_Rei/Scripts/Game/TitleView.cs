using UnityEngine;
using UnityEngine.Rendering;

namespace Rei
{
    /// <summary>
    /// The title is never a still picture: the view sways slowly around the rabbit, and the world behind the logo is soft,
    /// so the letters are the sharpest thing. With the first click the blur clears and the view is the player's.
    /// </summary>
    public class TitleView : MonoBehaviour
    {
        [SerializeField] GameFlow flow;
        [SerializeField] MouseLook view;
        [Tooltip("Makes everything soft. Its weight is 1 on the title and 0 in the game.")] [SerializeField] Volume blur;
        [Tooltip("Degrees to each side.")] [SerializeField] float sway = 9f;
        [Tooltip("Seconds for one sway there and back.")] [SerializeField] float swayTime = 28f;
        [Tooltip("Seconds until the picture is sharp after the start.")] [SerializeField] float clearTime = 0.9f;

        void Update()
        {
            bool onTitle = flow.Now == GameFlow.State.Title;
            blur.weight = Mathf.MoveTowards(blur.weight, onTitle ? 1f : 0f, Time.unscaledDeltaTime / clearTime);
            blur.enabled = blur.weight > 0.001f;
            if (onTitle) view.Face(Mathf.Sin(Time.unscaledTime * (Mathf.PI * 2f / swayTime)) * sway);
        }
    }
}
