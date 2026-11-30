using UnityEngine;

public class ThirdPersonCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private float distance = 5f;
    [SerializeField] private float followSpeed = 12f;
    [SerializeField] private float mouseSensitivity = 3f;
    [SerializeField] private float minPitch = -25f;
    [SerializeField] private float maxPitch = 65f;
    [SerializeField] private bool holdRightMouseButton = true;
    private float yaw;
    private float pitch = 15f;
    private Vector3 currentLookPoint;

    private void Start()
    {
        if (target != null)
        {
            currentLookPoint = target.position + pivotOffset;
        }

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        bool canRotate = !holdRightMouseButton || Input.GetMouseButton(1);
        if (canRotate)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Vector3 desiredLookPoint = target.position + pivotOffset;
        currentLookPoint = Vector3.Lerp(currentLookPoint, desiredLookPoint, followSpeed * Time.deltaTime);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPosition = currentLookPoint - (rotation * Vector3.forward * distance);

        transform.position = desiredPosition;
        transform.LookAt(currentLookPoint);
    }
}