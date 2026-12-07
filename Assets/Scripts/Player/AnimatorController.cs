using UnityEngine;

public class AnimatorController : MonoBehaviour
{
    private Animator animator;
    private int blendHash;

    void Awake()
    {
        animator = GetComponent<Animator>();
        blendHash = Animator.StringToHash("Blend");
    }

    public void SetMovement(bool isMoving, bool isRunning)
    {
        float animValue = 0f;

        if (isMoving)
            animValue = isRunning ? 1f : 0.5f;

        animator.SetFloat(blendHash, animValue, 0.1f, Time.deltaTime);
    }
}