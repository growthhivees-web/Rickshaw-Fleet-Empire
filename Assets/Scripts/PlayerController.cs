using UnityEngine;

namespace RickshawFleetEmpire
{
    /// <summary>Option A Arcade Idle Avatar: player walks with a virtual joystick (UI axes) or touch drag. Speed 5. Uses a CharacterController when present, else moves the transform.</summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float rotationSpeed = 10f;
        public float gravity = -9.81f;

        [Header("Touch Joystick")]
        public float touchSensitivity = 0.02f;
        public float touchDeadZone = 0.1f;

        public Vector2 MoveInput { get; private set; }
        public bool IsMoving => MoveInput.sqrMagnitude > 0.01f;

        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector2 touchDrag;
        private int dragTouchId = -1;
        private Vector2 dragStartPosition;

        private void Awake() { controller = GetComponent<CharacterController>(); }

        private void Update() { ReadInput(); Move(); }

        private void ReadInput()
        {
            Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            HandleTouchDrag(ref input);
            MoveInput = Vector2.ClampMagnitude(input, 1f);
        }

        private void HandleTouchDrag(ref Vector2 input)
        {
            foreach (Touch touch in Input.touches)
            {
                if (touch.phase == TouchPhase.Began && dragTouchId == -1 && touch.position.x < Screen.width * 0.5f)
                {
                    dragTouchId = touch.fingerId;
                    dragStartPosition = touch.position;
                    touchDrag = Vector2.zero;
                }
                else if (touch.fingerId == dragTouchId)
                {
                    if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                        touchDrag = (touch.position - dragStartPosition) * touchSensitivity;
                    else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        dragTouchId = -1;
                        touchDrag = Vector2.zero;
                    }
                }
            }
            if (touchDrag.sqrMagnitude > touchDeadZone * touchDeadZone) input = touchDrag;
        }

        private void Move()
        {
            Vector3 direction = new Vector3(MoveInput.x, 0f, MoveInput.y);
            if (direction.sqrMagnitude < 0.01f) { ApplyGravity(); return; }
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), rotationSpeed * Time.deltaTime);
            Vector3 motion = direction.normalized * moveSpeed * Time.deltaTime;
            if (controller != null) controller.Move(motion + verticalVelocity * Time.deltaTime);
            else transform.position += motion;
            ApplyGravity();
        }

        private void ApplyGravity()
        {
            if (controller == null) return;
            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            else verticalVelocity.y += gravity * Time.deltaTime;
        }
    }
}
