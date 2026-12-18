using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private float mouseSensitivity = 200f;
    [SerializeField] private float minVerticalAngle = -35f;
    [SerializeField] private float maxVerticalAngle = 65f;

    [SerializeField] private Vector3 normalOffset = new Vector3(0.6f, 1.7f, -3.2f);
    [SerializeField] private float normalFOV = 60f;

    [SerializeField] private Vector3 aimOffset = new Vector3(0.85f, 1.65f, -1.6f);
    [SerializeField] private float aimFOV = 42f;
    [SerializeField] private float aimSensitivityMultiplier = 0.6f;
    [SerializeField] private float zoomSpeed = 10f;

    [SerializeField] private LayerMask collisionLayers = ~0;
    [SerializeField] private float cameraRadius = 0.2f;

    private float yaw;
    private float pitch;
    private bool isAiming;
    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (target != null)
            yaw = target.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            isAiming = !isAiming;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        float currentSensitivity = isAiming
            ? mouseSensitivity * aimSensitivityMultiplier
            : mouseSensitivity;

        yaw += Input.GetAxis("Mouse X") * currentSensitivity * Time.deltaTime;
        pitch -= Input.GetAxis("Mouse Y") * currentSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minVerticalAngle, maxVerticalAngle);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 targetOffset = isAiming ? aimOffset : normalOffset;
        float targetFOV = isAiming ? aimFOV : normalFOV;

        if (cam != null)
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, targetFOV, zoomSpeed * Time.deltaTime);

        Vector3 pivotPoint = target.position + Vector3.up * targetOffset.y;
        Vector3 desiredPosition = target.position + rotation * targetOffset;

        Vector3 direction = desiredPosition - pivotPoint;
        float distance = direction.magnitude;

        if (Physics.SphereCast(pivotPoint, cameraRadius, direction.normalized, out RaycastHit hit, distance, collisionLayers))
        {
            desiredPosition = pivotPoint + direction.normalized * Mathf.Max(hit.distance - 0.1f, 0.3f);
        }

        transform.position = desiredPosition;
        transform.rotation = rotation;
    }
}