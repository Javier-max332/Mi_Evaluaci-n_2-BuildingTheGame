using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public Transform player;
    public float mouseSensitivity = 0.1f;
    public float distance = 10f;
    public float height = 3f;

    private float yRotation;
    private float xRotation = 20f;

    private Vector2 currentMouseDelta;
    public float smoothTime = 6f;
    private Vector2 currentVelocity;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Vector3 angles = transform.eulerAngles;
        xRotation = angles.x;
        yRotation = angles.y;
    }

void LateUpdate()
{
    Vector2 targetDelta = Mouse.current.delta.ReadValue() * mouseSensitivity * 0.001f;
    currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, targetDelta, ref currentVelocity, smoothTime);

    yRotation += currentMouseDelta.x;
    xRotation -= currentMouseDelta.y;

    xRotation = Mathf.Clamp(xRotation, -15f, 50f);

    Quaternion rotation = Quaternion.Euler(xRotation, yRotation, 0f);
    Vector3 offset = rotation * new Vector3(0, 0, -distance);

    transform.position = player.position + Vector3.up * height + offset;
    transform.LookAt(player.position + Vector3.up * height);

    player.rotation = Quaternion.Euler(0f, yRotation, 0f);
}
}