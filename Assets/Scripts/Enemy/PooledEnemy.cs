using UnityEngine;

public class PooledEnemy : MonoBehaviour
{
    private EnemySpawner spawner;
    private EnemyAI enemyAI;
    private Rigidbody enemyRigidbody;

    public void SetSpawner(EnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();
        enemyRigidbody = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        // Enemy is being spawned - initialize if needed
    }

    void OnDisable()
    {
        // Enemy is being returned to pool - reset state
        ResetEnemyState();
    }

    public void ResetEnemyState()
    {
        if (enemyRigidbody != null)
        {
            enemyRigidbody.linearVelocity = Vector3.zero;
            enemyRigidbody.angularVelocity = Vector3.zero;
        }

        // Reset any other components as needed
    }

    // Called when enemy dies
    public void OnEnemyDeath()
    {
        if (spawner != null)
        {
            spawner.ReturnEnemyToPool(gameObject);
        }
        else
        {
            // Fallback - just deactivate
            gameObject.SetActive(false);
        }
    }
}