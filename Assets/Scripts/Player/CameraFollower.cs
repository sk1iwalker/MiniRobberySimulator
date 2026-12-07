using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, 0f);
    [SerializeField] private float mouseSensitivity = 0f;
    [SerializeField] private float minPitch = -0f;
    [SerializeField] private float maxPitch = 0f;
    private float pitch;

    void Start()
    {
        pitch = transform.eulerAngles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        Quaternion rotation = Quaternion.Euler(pitch, target.eulerAngles.y, 0f);
        transform.position = target.position + rotation * offset;
        transform.rotation = rotation;
    }
}