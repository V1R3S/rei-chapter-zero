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
        public Vector2 Turn => new Vector2(turn.x + 180f * Mathf.SmoothStep(0f, 1f, back), turn.y);

        /// <summary>The game turns the view itself for a moment (it shows what follows you, or what has caught you): the mouse is not read,
        /// but it stays caught. Switching this script off instead would set the mouse free, and the game takes a free mouse for "pause".</summary>
        public bool IsHeld { get; set; }

        /// <summary>True while the player holds the key that looks behind.</summary>
        public bool LooksBack => back > 0.5f;

        const float BackTime = 0.16f; // seconds until the view has swung round, and back again

        InputAction look;
        Vector2 goal;            // where the mouse wants the view
        Vector2 turn, turnSpeed; // where the view is
        float back;              // 0 to 1: how far the view has swung round to look behind

        void Awake() => look = input.FindAction("Hero/Look", true);
        void OnEnable() => hero.Teleported += LookAtGiant;

        void OnDisable()
        {
            hero.Teleported -= LookAtGiant;
            back = 0f;
            Cursor.lockState = CursorLockMode.None;
        }

        void LookAtGiant() => Face(0f);

        /// <summary>Looks there at once. Degrees to the right of the giant.</summary>
        public void Face(float yaw)
        {
            goal = turn = new Vector2(Mathf.DeltaAngle(0f, yaw), 0f);
            back = 0f;
            turnSpeed = Vector2.zero;
            hero.ViewAngle = turn.x;
        }

        void Update()
        {
            if (Time.timeScale == 0f) Cursor.lockState = CursorLockMode.None; // paused
            if (Time.deltaTime <= 0f) return; // also the first moment after the pause
            // A click catches the mouse, or it would hit the edge of the screen before you have turned around.
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;

            if (IsHeld) { back = 0f; hero.LooksBack = false; return; }
            // Measured against the height of the picture, so a big screen turns as far as a small one.
            Vector2 mouse = look.ReadValue<Vector2>() * (settings.lookSpeed * Options.MouseSpeed / Screen.height);
            goal.x += mouse.x;
            goal.y = Mathf.Clamp(goal.y - mouse.y, -settings.lookUp, settings.lookDown);
            turn = Vector2.SmoothDamp(turn, goal, ref turnSpeed, settings.lookSoftness);
            // One look over the shoulder (Khaled: a key to look back). Hold it and the view swings round; let go and it swings back.
            // The rabbit keeps running where it ran: only the view turns, so you never run back into what follows you.
            bool held = (Keyboard.current?.qKey.isPressed ?? false) || (Mouse.current?.rightButton.isPressed ?? false) || (Gamepad.current?.leftShoulder.isPressed ?? false);
            back = Mathf.MoveTowards(back, held ? 1f : 0f, Time.deltaTime / BackTime);
            hero.LooksBack = back > 0.15f; // then the rabbit does not run over an edge (HeroMove)
            hero.ViewAngle = turn.x;
        }
    }
}
