using UnityEngine;
using UnityEngine.InputSystem;

namespace Rei
{
    /// <summary>
    /// Turns the view with the mouse, all the way around, a little behind the hand like a heavy film camera.
    /// It only says how far. CameraRig does the turning, and HeroMove runs where the view looks.
    /// Without a mouse the view always looks towards the giant.
    /// </summary>
    public class MouseLook : MonoBehaviour
    {
        [SerializeField] HeroMove hero;
        [SerializeField] InputActionAsset input;
        [SerializeField] CameraSettings settings;

        /// <summary>Degrees: x to the right, y down. 0 looks towards the giant.</summary>
        public Vector2 Turn => turn;

        InputAction look;
        Vector2 goal;            // where the mouse wants the view
        Vector2 turn, turnSpeed; // where the view is

        void Awake() => look = input.FindAction("Hero/Look", true);
        void OnEnable() => hero.Teleported += LookAtGiant;

        void OnDisable()
        {
            hero.Teleported -= LookAtGiant;
            Cursor.lockState = CursorLockMode.None;
        }

        void LookAtGiant() => Face(0f);

        /// <summary>Looks there at once. Degrees to the right of the giant.</summary>
        public void Face(float yaw)
        {
            goal = turn = new Vector2(Mathf.DeltaAngle(0f, yaw), 0f);
            turnSpeed = Vector2.zero;
            hero.ViewAngle = turn.x;
        }

        void Update()
        {
            if (Time.timeScale == 0f) Cursor.lockState = CursorLockMode.None; // paused
            if (Time.deltaTime <= 0f) return; // also the first moment after the pause
            // A click catches the mouse, or it would hit the edge of the screen before you have turned around.
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;

            // Measured against the height of the picture, so a big screen turns as far as a small one.
            Vector2 mouse = look.ReadValue<Vector2>() * (settings.lookSpeed * Options.MouseSpeed / Screen.height);
            goal.x += mouse.x;
            goal.y = Mathf.Clamp(goal.y - mouse.y, -settings.lookUp, settings.lookDown);
            turn = Vector2.SmoothDamp(turn, goal, ref turnSpeed, settings.lookSoftness);
            hero.ViewAngle = turn.x;
        }
    }
}
