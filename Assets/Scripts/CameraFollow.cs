using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public float mouseSensitivity = 4f;

    public float cameraDistance = 5f;
    public float cameraHeight = 3f;
    public float cameraRadius = 0.2f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotationY += mouseX;
        rotationX -= mouseY;

        rotationX = Mathf.Clamp(rotationX, -30f, 60f);

        Vector3 targetPosition = player.position + Vector3.up * cameraHeight;

        Quaternion rotation = Quaternion.Euler(rotationX, rotationY, 0f);

        Vector3 direction = rotation * Vector3.back;

        Vector3 desiredPosition = targetPosition + direction * cameraDistance;

        RaycastHit hit;

        if (Physics.SphereCast(targetPosition, cameraRadius, direction, out hit, cameraDistance))
        {
            desiredPosition = targetPosition + direction * (hit.distance - cameraRadius);
        }

        transform.position = desiredPosition;

        transform.LookAt(player.position + Vector3.up * 1.5f);
    }
}