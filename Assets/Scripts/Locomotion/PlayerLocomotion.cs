using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Retiro
{
    /// <summary>
    /// Continuous first-person walking with a CharacterController.
    /// Comfort choices: walking speed close to a real stroll, smooth acceleration, no head bob,
    /// no camera roll, pitch limited, and keyboard turning as an alternative to the mouse.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerLocomotion : MonoBehaviour
    {
        public static PlayerLocomotion Instance { get; private set; }

        [Header("Referencias")]
        public Transform cameraPivot;

        [Header("Desplazamiento (m/s)")]
        public float walkSpeed = 4.2f;
        public float runSpeed = 8.5f;
        public float acceleration = 14f;
        public float gravity = -20f;

        [Header("Mirada")]
        public float mouseSensitivity = 0.11f;     // degrees per pixel
        public float keyTurnSpeed = 100f;          // degrees per second with the arrow keys
        public float pitchLimit = 80f;

        public event Action<Vector3> Teleported;
        public float Yaw => yaw;
        public bool IsRunning { get; private set; }
        public Vector3 Velocity => velocity;

        CharacterController cc;
        float yaw, pitch, vy;
        Vector3 velocity;
        Vector3 lastSafe;
        float safeTimer;

        void Awake()
        {
            Instance = this;
            cc = GetComponent<CharacterController>();
            yaw = transform.eulerAngles.y;
            lastSafe = transform.position;
        }

        void Update()
        {
            HandleCursor();
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            bool canMove = !UIState.BlocksMovement;
            Vector2 move = Vector2.zero;

            if (canMove && kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) move.y += 1;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) move.y -= 1;
                if (kb.dKey.isPressed) move.x += 1;
                if (kb.aKey.isPressed) move.x -= 1;
                float turn = (kb.rightArrowKey.isPressed ? 1 : 0) - (kb.leftArrowKey.isPressed ? 1 : 0);
                yaw += turn * keyTurnSpeed * Time.deltaTime;
            }
            if (canMove && mouse != null && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 d = mouse.delta.ReadValue();
                yaw += d.x * mouseSensitivity;
                pitch -= d.y * mouseSensitivity;
            }
            pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (cameraPivot && !UIState.Inspecting) cameraPivot.localRotation = Quaternion.Euler(pitch, 0, 0);

            IsRunning = canMove && kb != null && kb.leftShiftKey.isPressed && move.sqrMagnitude > 0;
            float speed = IsRunning ? runSpeed : walkSpeed;
            Vector3 desired = (transform.forward * move.y + transform.right * move.x);
            if (desired.sqrMagnitude > 1) desired.Normalize();
            velocity = Vector3.MoveTowards(velocity, desired * speed, acceleration * Time.deltaTime);

            if (cc.isGrounded && vy < 0) vy = -2f;
            vy += gravity * Time.deltaTime;
            cc.Move((velocity + Vector3.up * vy) * Time.deltaTime);

            TrackSafePosition();
        }

        /// <summary>Browsers only allow pointer lock after a click, so the cursor is captured on click.</summary>
        void HandleCursor()
        {
            var mouse = Mouse.current;
            if (UIState.MenuOpen)
            {
                if (Cursor.lockState != CursorLockMode.None) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
                return;
            }
            if (Cursor.lockState != CursorLockMode.Locked && mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        /// <summary>If the visitor ever falls into the water, they are brought back to the last safe spot.</summary>
        void TrackSafePosition()
        {
            safeTimer += Time.deltaTime;
            if (cc.isGrounded && transform.position.y > -0.3f && safeTimer > 0.5f)
            {
                lastSafe = transform.position;
                safeTimer = 0;
            }
            if (transform.position.y < -1.3f) Teleport(lastSafe + Vector3.up * 0.2f, yaw);
        }

        public void Teleport(Vector3 position, float newYaw)
        {
            cc.enabled = false;
            transform.position = position;
            cc.enabled = true;
            yaw = newYaw;
            pitch = 0;
            velocity = Vector3.zero;
            vy = 0;
            lastSafe = position;
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            if (cameraPivot) cameraPivot.localRotation = Quaternion.identity;
            Teleported?.Invoke(position);
        }
    }
}
