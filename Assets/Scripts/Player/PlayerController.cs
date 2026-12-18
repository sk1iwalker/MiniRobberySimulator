using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 4.5f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float aimWalkSpeed = 3f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private AnimatorController animatorController ;
    [SerializeField] private Health health;
    private Rigidbody rb;
    private Vector3 moveDirection;
    private float currentSpeed;
    private bool isAiming;
    private bool isShooting;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (animatorController == null)
            animatorController = GetComponentInChildren<AnimatorController>();
        if (health == null)
            health = GetComponent<Health>();
    }
    void Update()
    {
        if (health != null && health.IsDead)
        {
            moveDirection = Vector3.zero;
            currentSpeed = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        isAiming = Input.GetMouseButton(1);
        isShooting = Input.GetMouseButton(0);
        Vector3 camForward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 camRight = cameraTransform != null ? cameraTransform.right : transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
        moveDirection = (camForward * z + camRight * x).normalized;
        bool isMoving = moveDirection.sqrMagnitude > 0.01f;
        bool isRunning = Input.GetKey(KeyCode.LeftShift) && isMoving && !isAiming && !isShooting;
        if (!isMoving)
            currentSpeed = 0f;
        else if (isAiming || isShooting)
            currentSpeed = aimWalkSpeed;
        else
            currentSpeed = isRunning ? runSpeed : walkSpeed;
        if (animatorController != null)
            animatorController.SetMovement(isMoving, isRunning);
    }
    void FixedUpdate()
    {
        if (health != null && health.IsDead) return;
        Vector3 targetPosition = rb.position + moveDirection * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(targetPosition);
        Vector3 lookDirection = Vector3.zero;
        if ((isAiming || isShooting) && cameraTransform != null)
        {
            lookDirection = cameraTransform.forward;
            lookDirection.y = 0f;
        }
        else if (moveDirection.sqrMagnitude > 0.01f)
        { 
            lookDirection = moveDirection;
        }
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }
    }
}