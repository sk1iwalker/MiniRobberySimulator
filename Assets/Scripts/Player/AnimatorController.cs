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
    public void SetWeaponType(WeaponType type)
    {
        int typeIndex = type == WeaponType.Pistol ? 1 : 2;
        animator.SetInteger("WeaponType", typeIndex);
    }

    public void TriggerShoot()
    {
        animator.SetTrigger("Shoot");
    }

    public void TriggerReload()
    {
        animator.SetTrigger("Reload");
    }
}