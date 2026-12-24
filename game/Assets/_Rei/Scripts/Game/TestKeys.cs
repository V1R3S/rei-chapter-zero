using UnityEngine;
using UnityEngine.InputSystem;

namespace Rei
{
    /// <summary>
    /// Keys and one line of text for testing. Not in the final build.
    /// In the test room 1 and 2: back to the start, without and with the glide. In the game 1 to 5: the start of that place, 6: the last metres before the bus.
    /// 9: show the light, its rays, the last safe place and the way of the follower. 0: nothing can catch you.
    /// </summary>
    public class TestKeys : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] InputActionAsset input;
        [Header("Only in the game, not in the test room")]
        [SerializeField] GameFlow flow;
        [SerializeField] RunState run;
        [SerializeField] LightBrain giantsLight;
        [SerializeField] SafePlace safePlace;
        [SerializeField] Follower follower;
        [SerializeField] Transform lastMetres;

#if DEBUG
        InputAction pause;
        Vector3 start, leftGround;
        bool wasGrounded, show;
        float highest, jumpHigh, jumpFar, frame = 1f / 60f;

        void Start()
        {
            pause = input.FindAction("Hero/Pause", true);
            start = hero.transform.position;
            show = !flow; // the test room is all about the numbers
            hero.Teleported += ForgetJump;
        }

        void OnDestroy()
        {
            hero.Teleported -= ForgetJump;
            Time.timeScale = 1f;
        }

        // Being put somewhere else is not a jump.
        void ForgetJump()
        {
            leftGround = hero.transform.position;
            highest = leftGround.y;
        }

        void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                for (int i = 1; i <= 6; i++)
                    if (keys[Key.Digit1 + (i - 1)].wasPressedThisFrame) GoTo(i);
                if (keys.digit9Key.wasPressedThisFrame) show = !show;
                if (keys.digit0Key.wasPressedThisFrame && flow) giantsLight.IsBlind = follower.IsHarmless = !follower.IsHarmless;
            }
            if (!flow && pause.WasPressedThisFrame()) Time.timeScale = Time.timeScale > 0f ? 0f : 1f;
            frame = Mathf.Lerp(frame, Time.unscaledDeltaTime, 0.05f);
            MeasureJump();
        }

        void GoTo(int number)
        {
            if (flow)
            {
                if (number == 1) flow.StartAgain();
                else if (number == 6)
                {
                    flow.StartAt(flow.PlaceNumber(5));
                    hero.Teleport(lastMetres.position);
                }
                else if (flow.PlaceNumber(number)) flow.StartAt(flow.PlaceNumber(number));
                return;
            }
            if (number > 2) return;
            hero.canGlide = number == 2;
            hero.Teleport(start);
        }

        void MeasureJump()
        {
            Vector3 now = hero.transform.position;
            if (hero.IsGrounded)
            {
                if (!wasGrounded)
                {
                    jumpHigh = highest - leftGround.y;
                    jumpFar = Vector2.Distance(new Vector2(now.x, now.z), new Vector2(leftGround.x, leftGround.z));
                }
                leftGround = now;
                highest = now.y;
            }
            highest = Mathf.Max(highest, now.y);
            wasGrounded = hero.IsGrounded;
        }

        void OnGUI()
        {
            if (!show && (flow || Time.timeScale > 0f)) return; // the game has its own pause screen
            float big = Screen.height / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(big, big, 1f));
            string text = Time.timeScale > 0f ? "" : "PAUSED\n";
            text += $"Last jump {jumpHigh:0.0} m high, {jumpFar:0.0} m far.   {1f / Mathf.Max(frame, 0.0001f):0} frames per second";
            if (giantsLight)
                text += $"\nLight: {giantsLight.State} for {giantsLight.Mind.Since:0.0} s, danger {giantsLight.Mind.Danger * 100f:0}%{(giantsLight.IsBlind ? ", cannot see you (key 0)" : "")}"
                    + $"\nPlace {run.Place}, {run.Lights} lights, {run.Seconds:0.0} s.   Hero {hero.transform.position}, last safe place {safePlace.Point}"
                    + (follower.Mind.State == FollowerState.Off ? "" : $"\nFollower: {follower.Mind.State}, {follower.Mind.Behind:0.0} m of way behind you");
            GUI.Label(new Rect(16, 40, 900, 90), text);
        }

        void OnDrawGizmos()
        {
            if (!show || !giantsLight || giantsLight.Mind == null) return;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(giantsLight.Lamp, giantsLight.Mind.Aim);
            foreach (float up in new[] { 0.15f }) // only the feet count
            {
                Vector3 point = hero.transform.position + Vector3.up * up;
                bool open = !Physics.Linecast(giantsLight.Lamp, point, LayerMask.GetMask("Cover"));
                Gizmos.color = open ? Color.red : Color.blue;
                Gizmos.DrawLine(giantsLight.Lamp, point);
            }
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(safePlace.Point, 0.5f);
            for (float m = 0f; m < follower.Trail.Length; m += 1f) Gizmos.DrawLine(follower.Trail.At(m), follower.Trail.At(m + 1f));
        }
#endif
    }
}
