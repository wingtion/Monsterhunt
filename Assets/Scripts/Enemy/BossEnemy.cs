using UnityEngine;
using System.Collections;

// BossEnemy inherits from EnemyAI
public class BossEnemy : EnemyAI
{
    [Header("Boss Specific Settings - Regular Projectiles")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    public float projectileSpeed = 15f;
    public float projectileDamage = 30f;
    public float projectileCooldown = 3f;
    public float minProjectileRange = 5f;
    public float maxProjectileRange = 20f;

    [Header("Animation Timing - Regular Projectiles")]
    public string projectileTriggerName = "ProjectileAttack";
    public float projectileSpawnDelay = 0.8f;
    public float animationTotalLength = 1.5f;

    [Header("Tornado Attack Settings")]
    public GameObject tornadoPrefab;
    public Transform tornadoSpawnPoint;
    public float tornadoSpeed = 10f;
    public float tornadoDamage = 25f;
    public float tornadoCooldown = 5f;
    public float minTornadoRange = 8f;
    public float maxTornadoRange = 25f;

    [Header("Tornado Animation Timing")]
    public string tornadoTriggerName = "TornadoAttack";
    public float tornadoSpawnDelay = 1.0f;
    public float tornadoAnimationLength = 2.0f;

    private float projectileTimer = 0f;
    private float tornadoTimer = 0f;
    private bool isInMeleeRange = false;
    private bool isFiringProjectile = false;
    private bool isFiringTornado = false;

    protected override void Start()
    {
        base.Start(); // Call base Start() first
    }

    protected override void Update()
    {
        if (player == null || isDead) return;

        base.Update();

        // Only handle attacks if not currently performing any
        if (!isFiringProjectile && !isFiringTornado)
        {
            HandleProjectileAttack();
            HandleTornadoAttack();
        }
    }

    void HandleProjectileAttack()
    {
        if (player == null || isFiringProjectile) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        isInMeleeRange = distanceToPlayer <= attackRange;

        if (!isInMeleeRange &&
            distanceToPlayer >= minProjectileRange &&
            distanceToPlayer <= maxProjectileRange)
        {
            projectileTimer -= Time.deltaTime;
            if (projectileTimer <= 0f)
            {
                StartProjectileAttack();
                projectileTimer = projectileCooldown;
            }
        }
    }

    void HandleTornadoAttack()
    {
        if (player == null || isFiringTornado) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        bool inTornadoRange = distanceToPlayer >= minTornadoRange && distanceToPlayer <= maxTornadoRange;

        if (inTornadoRange)
        {
            tornadoTimer -= Time.deltaTime;
            if (tornadoTimer <= 0f)
            {
                StartTornadoAttack();
                tornadoTimer = tornadoCooldown;
            }
        }
    }

    void StartProjectileAttack()
    {
        if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger(projectileTriggerName);
            StartCoroutine(ProjectileAttackSequence());
        }
        else
        {
            FireProjectile();
        }
    }

    IEnumerator ProjectileAttackSequence()
    {
        isFiringProjectile = true;

        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", false);

        yield return new WaitForSeconds(projectileSpawnDelay);

        FireProjectile();

        float remainingAnimationTime = animationTotalLength - projectileSpawnDelay;
        yield return new WaitForSeconds(Mathf.Max(remainingAnimationTime, 0.5f));

        isFiringProjectile = false;
        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", true);
    }

    void FireProjectile()
    {
        if (projectilePrefab == null || projectileSpawnPoint == null || player == null)
            return;

        Vector3[] offsets = {
            new Vector3(-0.75f, 0, 0),
            new Vector3(0.75f, 0, 0)
        };

        foreach (Vector3 offset in offsets)
        {
            Vector3 spawnPosition = projectileSpawnPoint.position +
                                    projectileSpawnPoint.right * offset.x +
                                    projectileSpawnPoint.up * offset.y;

            GameObject projectile = Instantiate(projectilePrefab, spawnPosition, projectileSpawnPoint.rotation);

            EnemyProjectile projScript = projectile.GetComponent<EnemyProjectile>();
            if (projScript != null)
            {
                projScript.damage = projectileDamage;
                projScript.speed = projectileSpeed;
                projScript.target = player.gameObject;
            }
            else
            {
                Rigidbody rb = projectile.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Vector3 direction = (player.position - spawnPosition).normalized;
                    rb.AddForce(direction * projectileSpeed, ForceMode.Impulse);
                }
            }
        }

        if (audioSource != null)
        {
            // Play regular projectile sound
        }
    }

    void StartTornadoAttack()
    {
        if (enemyAnimator != null)
        {
            enemyAnimator.SetTrigger(tornadoTriggerName);
            StartCoroutine(TornadoAttackSequence());
        }
        else
        {
            FireTornado();
        }
    }

    IEnumerator TornadoAttackSequence()
    {
        isFiringTornado = true;

        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", false);

        yield return new WaitForSeconds(tornadoSpawnDelay);

        FireTornado();

        float remainingAnimationTime = tornadoAnimationLength - tornadoSpawnDelay;
        yield return new WaitForSeconds(Mathf.Max(remainingAnimationTime, 0.5f));

        isFiringTornado = false;
        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", true);
    }

    void FireTornado()
    {
        if (tornadoPrefab == null || tornadoSpawnPoint == null || player == null)
            return;

        // Fire a single tornado (modify if you want multiple)
        Vector3 spawnPosition = tornadoSpawnPoint.position;
        GameObject tornado = Instantiate(tornadoPrefab, spawnPosition, tornadoSpawnPoint.rotation);

        EnemyProjectile tornadoScript = tornado.GetComponent<EnemyProjectile>();
        if (tornadoScript != null)
        {
            tornadoScript.damage = tornadoDamage;
            tornadoScript.speed = tornadoSpeed;
            tornadoScript.target = player.gameObject;
        }
        else
        {
            Rigidbody rb = tornado.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 direction = (player.position - spawnPosition).normalized;
                rb.AddForce(direction * tornadoSpeed, ForceMode.Impulse);
            }
        }

        if (audioSource != null)
        {
            // Play tornado sound
        }
    }

    protected override void Die()
    {
        isFiringProjectile = false;
        isFiringTornado = false;
        StopAllCoroutines();
        base.Die();
    }
}