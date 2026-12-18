using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 60f;
    [SerializeField] private float lifeTime = 3f;

    private float damage;
    private GameObject owner;

    public void Init(float weaponDamage, GameObject bulletOwner)
    {
        damage = weaponDamage;
        owner = bulletOwner;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (owner != null && other.transform.IsChildOf(owner.transform))
            return;

        if (other.TryGetComponent(out Health health))
            health.TakeDamage(damage);
        else if (other.GetComponentInParent<Health>() is Health parentHealth)
            parentHealth.TakeDamage(damage);

        Destroy(gameObject);
    }
}