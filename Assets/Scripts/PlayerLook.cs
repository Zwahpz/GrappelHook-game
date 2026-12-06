using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerLook : MonoBehaviour
{
    [SerializeField] float sensitivity = 0.1f;   // Turn up/down if the mouse feels too slow/fast
    [SerializeField] float maxLookAngle = 89f;   // How far you can look up and down

    float pitch; // up/down
    float yaw;   // left/right

    void Start()
    {
        LockCursor();
        Vector3 start = transform.localEulerAngles;
        yaw = start.y;
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;

        // Escape frees the mouse, clicking in the game locks it again
        if (Keyboard.current.escapeKey.wasPressedThisFrame) UnlockCursor();
        if (Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) LockCursor();

        if (Cursor.lockState != CursorLockMode.Locked) return;

        Vector2 delta = Mouse.current.delta.ReadValue() * sensitivity;
        yaw += delta.x;
        pitch -= delta.y;
        pitch = Mathf.Clamp(pitch, -maxLookAngle, maxLookAngle);

        transform.localRotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
