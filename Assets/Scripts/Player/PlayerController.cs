using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 0f;
    [SerializeField] private float runSpeed = 0f;
    [SerializeField] private float mouseSensitivity = 0f;
    [SerializeField] private AnimatorController animatorController;
    private Rigidbody rb;
    private Vector3 moveDirection;
    private float currentSpeed;
    private float yaw;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;

        if (animatorController == null)
            animatorController = GetComponentInChildren<AnimatorController>();
    }

    void Update()
    {
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        moveDirection = (transform.forward * z + transform.right * x).normalized;
        bool isMoving = new Vector2(x, z).magnitude > 0.1f;
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving;

        currentSpeed = isMoving ? (isRunning ? runSpeed : walkSpeed) : 0f;

        if (animatorController != null)
            animatorController.SetMovement(isMoving, isRunning);
    }

    void FixedUpdate()
    {
        rb.MoveRotation(Quaternion.Euler(0f, yaw, 0f));
        Vector3 targetPosition = rb.position + moveDirection * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
    }
}