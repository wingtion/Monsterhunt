using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Stats")]
    public float health = 50f;
    public float damage = 10f;
    public float moveSpeed = 3f;
    public float attackRange = 1f;
    public float attackCooldown = 1f;

    [Header("References")]
    public Animator enemyAnimator;
    public AudioSource audioSource;

    [Header("Enemy Take Damage Sound")]
    public AudioClip damageSound;
    [Range(0f, 1f)] public float damageSoundVolume = 0.7f;

    [Header("Footstep Sound")]
    public AudioClip[] footstepClips;
    [Range(0f, 1f)] public float footstepVolume = 0.6f;
    public float walkStepRate = 0.6f;
    public float minFootstepDistance = 1.1f; // Must be > attackRange to avoid collision sounds
    private float stepTimer = 0f;

    [Header("Monster Laugh")]
    public AudioClip monsterLaughSound;
    [Range(0f, 1f)] public float laughVolume = 0.8f;
    public float baseLaughInterval = 5f;
    public float laughMaxDistance = 20f;
    private float laughTimer;
    private float currentLaughInterval;

    [Header("Bone Reward")]
    public int boneReward = 5;

    protected Transform player;
    private float attackTimer;
    public EnemySpawner spawner;
    protected bool isDead = false;
    public static int totalKills = 0;

    [Header("Special Death Physics")]
    public bool useDeathForce = false; // Set true only for crawling enemies
    public Rigidbody enemyRigidbody;   // Assign the Rigidbody of this enemy
    public float deathForceForward = 2f;
    public float deathForceUp = 1f;
    public float deathTorque = 1f;

    // Store the base health for this enemy type
    private float baseHealth;
    private bool isBaseHealthSet = false; // NEW: Track if baseHealth has been set

    void Awake()
    {
        // NEW: Initialize baseHealth in Awake to ensure it's set before any ResetEnemy calls
        if (!isBaseHealthSet)
        {
            baseHealth = health;
            isBaseHealthSet = true;
            Debug.Log($"Base health set to: {baseHealth} for {gameObject.name}");
        }
    }

    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        attackTimer = 0f; // Ready to attack immediately

        // Ensure baseHealth is set (in case Awake wasn't called)
        if (!isBaseHealthSet)
        {
            baseHealth = health;
            isBaseHealthSet = true;
            Debug.Log($"Base health set in Start: {baseHealth} for {gameObject.name}");
        }

        // Apply wave scaling to health and damage only
        if (WaveManager.instance != null)
        {
            int currentWave = WaveManager.instance.GetCurrentWave();
            health = baseHealth * WaveManager.instance.GetHealthMultiplierForWave(currentWave);
            damage *= WaveManager.instance.GetDamageMultiplierForWave(currentWave);
            // moveSpeed remains unchanged
            Debug.Log($"Enemy scaled - Base: {baseHealth}, Current: {health}, Wave: {currentWave + 1}");
        }

        // Randomize laugh timing per enemy
        currentLaughInterval = Mathf.Clamp(baseLaughInterval + Random.Range(-1.5f, 2.5f), 2f, 10f);
        laughTimer = Random.Range(0f, currentLaughInterval);

        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", true);
    }

    void OnEnable()
    {
        // NEW: Reset enemy when it becomes active (from pool)
        if (isBaseHealthSet)
        {
            ResetEnemy();
        }
    }

    protected virtual void Update()
    {
        if (player == null || isDead) return;

        MoveTowardsPlayer();
        HandleAttack();
        HandleClownLaugh();
    }

    void MoveTowardsPlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // FIX: Stop at attack range, not beyond it
        float stopDistance = attackRange;
        bool isMoving = distanceToPlayer > stopDistance;

        if (isMoving)
        {
            transform.position += direction * moveSpeed * Time.deltaTime;

            Vector3 lookDir = player.position - transform.position;
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDir), 5f * Time.deltaTime);
        }

        // Update animation
        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", isMoving);

        // Play footsteps ONLY if moving AND far enough from player
        if (isMoving && distanceToPlayer > minFootstepDistance && footstepClips != null && footstepClips.Length > 0)
        {
            stepTimer -= Time.deltaTime;
            if (stepTimer <= 0f)
            {
                AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
                if (audioSource != null)
                {
                    audioSource.pitch = Random.Range(0.9f, 1.1f);
                    audioSource.PlayOneShot(clip, footstepVolume);
                }
                stepTimer = walkStepRate;
            }
        }
        else
        {
            stepTimer = 0f;
        }
    }

    protected virtual void HandleAttack()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= attackRange)
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
            {
                PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
                if (playerHealth != null)
                    playerHealth.TakeDamage(damage);

                attackTimer = attackCooldown;

                if (enemyAnimator != null)
                    enemyAnimator.SetTrigger("Attack");
            }
        }
    }

    void HandleClownLaugh()
    {
        if (monsterLaughSound == null || audioSource == null || isDead || player == null) return;

        if (Vector3.Distance(transform.position, player.position) > laughMaxDistance) return;

        laughTimer -= Time.deltaTime;
        if (laughTimer <= 0f)
        {
            audioSource.PlayOneShot(monsterLaughSound, laughVolume);
            laughTimer = currentLaughInterval;
        }
    }

    void PlayDamageSound()
    {
        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound, damageSoundVolume);
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        health -= amount;
        PlayDamageSound();

        if (health <= 0f)
            Die();
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        totalKills++;
        WaveManager.instance?.OnEnemyKilled();
        spawner?.DecrementEnemyCount();
        BoneManager.instance?.AddBones(boneReward);

        // Score for kill
        ScoreManager.instance?.AddKillPoints();

        // Use pooling system instead of Destroy
        PooledEnemy pooledEnemy = GetComponent<PooledEnemy>();
        if (pooledEnemy != null)
        {
            // Use pooling death
            if (useDeathForce && enemyRigidbody != null)
            {
                // Disable animator
                if (enemyAnimator != null)
                    enemyAnimator.enabled = false;

                // Unfreeze rotations so physics can take over
                enemyRigidbody.constraints = RigidbodyConstraints.None;

                // Apply forward + up force
                Vector3 force = transform.forward * deathForceForward + Vector3.up * deathForceUp;
                enemyRigidbody.AddForce(force, ForceMode.Impulse);

                // Apply some torque for flop
                enemyRigidbody.AddTorque(Vector3.up * deathTorque, ForceMode.Impulse);

                // Return to pool after delay
                StartCoroutine(ReturnToPoolAfterDelay(1.5f));
            }
            else
            {
                if (enemyAnimator != null)
                    enemyAnimator.SetTrigger("Die");

                // Return to pool after delay
                StartCoroutine(ReturnToPoolAfterDelay(2.5f));
            }
        }
        else
        {
            // Fallback to old system if no pooling
            if (useDeathForce && enemyRigidbody != null)
            {
                // ... your existing death force code ...
                Destroy(gameObject, 1.5f);
            }
            else
            {
                if (enemyAnimator != null)
                    enemyAnimator.SetTrigger("Die");
                Destroy(gameObject, 2.5f);
            }
        }
    }

    private IEnumerator ReturnToPoolAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        PooledEnemy pooledEnemy = GetComponent<PooledEnemy>();
        if (pooledEnemy != null)
        {
            pooledEnemy.OnEnemyDeath();
        }
    }

    // FIXED: Reset method that preserves the enemy's base health
    public void ResetEnemy()
    {
        isDead = false;

        // Ensure baseHealth is set
        if (!isBaseHealthSet)
        {
            baseHealth = health;
            isBaseHealthSet = true;
            Debug.LogWarning($"Base health set late in ResetEnemy: {baseHealth} for {gameObject.name}");
        }

        // Use the stored base health and apply wave scaling
        if (WaveManager.instance != null)
        {
            int currentWave = WaveManager.instance.GetCurrentWave();
            health = baseHealth * WaveManager.instance.GetHealthMultiplierForWave(currentWave);
            Debug.Log($"Enemy reset - Base: {baseHealth}, Current: {health}, Wave: {currentWave + 1}");
        }
        else
        {
            health = baseHealth; // Fallback if no WaveManager
        }

        // Re-enable components
        if (enemyAnimator != null)
        {
            enemyAnimator.enabled = true;
            enemyAnimator.SetBool("IsMoving", true);
        }

        if (enemyRigidbody != null)
        {
            enemyRigidbody.constraints = RigidbodyConstraints.FreezeRotation;
        }

        // Reset attack timer
        attackTimer = 0f;

        Debug.Log($"Enemy reset complete - Health: {health}, IsDead: {isDead}");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}