using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{ 
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private bool destroyOnDeath = true;
    public UnityEvent OnDeath;
    private float currentHealth;
    private bool isDead;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead;
    void Awake()
    {
        currentHealth = maxHealth;
    }
    public void TakeDamage(float amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
    }
    private void Die()
    {
        isDead = true;
        OnDeath?.Invoke();
        if (destroyOnDeath)
            Destroy(gameObject);
    }
}