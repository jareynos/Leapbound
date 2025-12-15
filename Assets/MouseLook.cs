using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("References")]
    public Transform playerBody;
    public Transform cameraPivot;

    [Header("Settings")]
    public float sensitivity = 2.5f;
    public float minY = -40f;
    public float maxY = 60f;

    float xRotation;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        // DEADZONE — stops drift
        if (Mathf.Abs(mouseX) < 0.01f) mouseX = 0f;
        if (Mathf.Abs(mouseY) < 0.01f) mouseY = 0f;

        mouseX *= sensitivity;
        mouseY *= sensitivity;

        // YAW (player rotation)
        playerBody.Rotate(Vector3.up * mouseX);

        // PITCH (camera up/down)
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minY, maxY);

        cameraPivot.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
