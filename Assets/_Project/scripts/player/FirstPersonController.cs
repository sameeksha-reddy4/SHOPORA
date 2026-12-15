using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float gravity = -9.81f;

    [Header("Look (Mouse + Arrow Keys)")]
    public Transform cameraTransform;
    public float mouseSensitivity = 0.15f;
    public float keyTurnSpeed = 120f;
    public float maxLookAngle = 80f;

    private CharacterController controller;
    private float verticalVelocity;
    private float pitch;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        HandleCursorToggle();
        HandleLook();
        HandleMove();
    }

    private void HandleCursorToggle()
    {
        if (Cursor.lockState != CursorLockMode.Locked && Application.isFocused &&
            Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            return;
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    private void HandleLook()
    {
        if (cameraTransform == null)
        {
            return;
        }

        float yawInput = 0f;
        float pitchInput = 0f;

        if (Cursor.lockState == CursorLockMode.Locked && Mouse.current != null &&
            !Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();
            yawInput += mouseDelta.x * mouseSensitivity;
            pitchInput -= mouseDelta.y * mouseSensitivity;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed) yawInput -= keyTurnSpeed * Time.deltaTime;
            if (Keyboard.current.rightArrowKey.isPressed) yawInput += keyTurnSpeed * Time.deltaTime;
            if (Keyboard.current.upArrowKey.isPressed) pitchInput -= keyTurnSpeed * Time.deltaTime;
            if (Keyboard.current.downArrowKey.isPressed) pitchInput += keyTurnSpeed * Time.deltaTime;
        }

        pitch = Mathf.Clamp(pitch + pitchInput, -maxLookAngle, maxLookAngle);

        transform.Rotate(Vector3.up * yawInput);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void HandleMove()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.aKey.isPressed) moveX -= 1f;
        if (Keyboard.current.dKey.isPressed) moveX += 1f;
        if (Keyboard.current.wKey.isPressed) moveZ += 1f;
        if (Keyboard.current.sKey.isPressed) moveZ -= 1f;

        Vector3 moveDirection = (transform.right * moveX + transform.forward * moveZ).normalized;
        Vector3 horizontalVelocity = moveDirection * moveSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMotion = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(finalMotion * Time.deltaTime);
    }
}
