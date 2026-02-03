using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{

    [HideInInspector] public float damage;
    [HideInInspector] public float speed;
    public float lifetime = 3f;
    public GameObject target;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Destroy(gameObject, lifetime);

        // If target exists, aim at it
        if (target != null)
        {
            Vector3 direction = (target.transform.position - transform.position).normalized; 
            rb.linearVelocity = direction * speed;

            // Optional: Make projectile rotate to face direction
            if (direction != Vector3.zero)
                transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wall") || other.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}