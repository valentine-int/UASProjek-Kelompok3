using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4.5f;
    public float crouchSpeed = 2.2f;
    public float mouseSensitivity = 0.7f;
    public Transform playerCamera;

    [Header("Crouch Settings")]
    public float standingHeight = 1.8f;
    public float crouchHeight = 1.0f;
    public float standingCamY = 1.6f;
    public float crouchCamY = 0.85f;

    private CharacterController controller;
    private float xRotation = 0f;
    private Vector3 velocity;
    private bool isCrouching = false;

    public static bool canMove = true;

    public GameObject mainMenuPanel;
    public GameObject levelPanel;
    public GameObject introStoryPanel;
    private bool wasMenu = false;

    bool MenuOpen()
    {
        return (mainMenuPanel != null && mainMenuPanel.activeInHierarchy)
            || (levelPanel != null && levelPanel.activeInHierarchy)
            || (introStoryPanel != null && introStoryPanel.activeInHierarchy);
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        wasMenu = MenuOpen();
        SetCursorState(!wasMenu);
    }

    void Update()
    {
        if (MenuOpen())
        {
            wasMenu = true;
            if (canMove) SetCursorState(false);
            return;
        }
        if (wasMenu)
        {
            wasMenu = false;
            SetCursorState(true);
        }
        if (!canMove) return;

        // 1. Rotasi Kamera (Mouse Look)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 2. Fitur Jongkok (Tombol C atau Left Ctrl)
        if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl))
        {
            isCrouching = !isCrouching;
        }

        float targetHeight = isCrouching ? crouchHeight : standingHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * 10f);
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);

        if (playerCamera != null)
        {
            float targetCamY = isCrouching ? crouchCamY : standingCamY;
            Vector3 camPos = playerCamera.localPosition;
            camPos.y = Mathf.Lerp(camPos.y, targetCamY, Time.deltaTime * 10f);
            playerCamera.localPosition = camPos;
        }

        // 3. Pergerakan Jalan (WASD)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        float currentSpeed = isCrouching ? crouchSpeed : moveSpeed;
        controller.Move(move * currentSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0) velocity.y = -2f;
        velocity.y += -9.81f * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // Fungsi pembantu untuk mengunci/memunculkan kursor saat UI terbuka
    public static void SetCursorState(bool lockCursor)
    {
        canMove = lockCursor;
        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;
    }
}