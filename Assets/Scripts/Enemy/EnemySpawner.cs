using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class EnemyType
    {
        public GameObject prefab;
        public float spawnWeight = 1f;
    }

    [Header("Regular Spawning Settings")]
    public EnemyType[] regularEnemies;
    public Transform[] spawnPoints;
    [HideInInspector] public float spawnInterval = 3f;
    [HideInInspector] public int maxEnemies = 10;

    [Header("Object Pooling")]
    public int poolSizePerEnemyType = 20;
    public bool expandPoolIfNeeded = true;

    // Boss wave composition (set by WaveManager)
    private WaveManager.EnemySpawnData[] currentBossWaveComposition;
    private List<GameObject> bossWaveSpawnQueue;
    private int bossWaveSpawnIndex = 0;
    private bool isBossWave = false;

    private float timer;
    private int currentEnemyCount;
    private bool shouldSpawn = false;
    private int totalEnemiesToSpawn = 0;
    private int enemiesSpawned = 0;

    // Object pooling
    private Dictionary<GameObject, Queue<GameObject>> enemyPools;
    private Dictionary<GameObject, List<GameObject>> activeEnemies;

    void Start()
    {
        InitializePools();
    }

    void InitializePools()
    {
        enemyPools = new Dictionary<GameObject, Queue<GameObject>>();
        activeEnemies = new Dictionary<GameObject, List<GameObject>>();

        // Initialize pools for all regular enemies
        foreach (EnemyType enemyType in regularEnemies)
        {
            CreatePoolForPrefab(enemyType.prefab);
        }

        Debug.Log($"Initialized object pools for {regularEnemies.Length} enemy types");
    }

    void CreatePoolForPrefab(GameObject prefab)
    {
        Queue<GameObject> objectPool = new Queue<GameObject>();
        List<GameObject> activeList = new List<GameObject>();

        for (int i = 0; i < poolSizePerEnemyType; i++)
        {
            GameObject enemy = CreatePooledEnemy(prefab);
            objectPool.Enqueue(enemy);
        }

        enemyPools.Add(prefab, objectPool);
        activeEnemies.Add(prefab, activeList);
    }

    GameObject CreatePooledEnemy(GameObject enemyPrefab)
    {
        GameObject enemy = Instantiate(enemyPrefab);
        enemy.SetActive(false);

        PooledEnemy pooledEnemy = enemy.GetComponent<PooledEnemy>();
        if (pooledEnemy == null) pooledEnemy = enemy.AddComponent<PooledEnemy>();
        pooledEnemy.SetSpawner(this);

        return enemy;
    }

    void Update()
    {
        if (!shouldSpawn) return;

        timer -= Time.deltaTime;

        if (timer <= 0f && currentEnemyCount < maxEnemies && enemiesSpawned < totalEnemiesToSpawn)
        {
            SpawnEnemy();
            timer = spawnInterval;
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        GameObject enemyPrefab;

        if (isBossWave && bossWaveSpawnQueue != null && bossWaveSpawnIndex < bossWaveSpawnQueue.Count)
        {
            // Boss wave: spawn from predefined queue
            enemyPrefab = bossWaveSpawnQueue[bossWaveSpawnIndex];
            bossWaveSpawnIndex++;
        }
        else
        {
            // Regular wave: weighted random
            enemyPrefab = GetWeightedRandomEnemy();
        }

        if (enemyPrefab == null) return;

        GameObject enemy = GetPooledEnemy(enemyPrefab);
        if (enemy != null)
        {
            enemy.transform.position = spawnPoint.position;
            enemy.transform.rotation = spawnPoint.rotation;
            enemy.SetActive(true);

            EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();
            if (enemyAI != null)
            {
                enemyAI.spawner = this;
                enemyAI.ResetEnemy();
            }

            currentEnemyCount++;
            enemiesSpawned++;
        }
    }

    GameObject GetWeightedRandomEnemy()
    {
        if (regularEnemies.Length == 0) return null;

        float totalWeight = 0f;
        foreach (EnemyType enemyType in regularEnemies)
        {
            totalWeight += enemyType.spawnWeight;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        foreach (EnemyType enemyType in regularEnemies)
        {
            cumulativeWeight += enemyType.spawnWeight;
            if (randomValue <= cumulativeWeight)
                return enemyType.prefab;
        }

        return regularEnemies[regularEnemies.Length - 1].prefab;
    }

    // Called by WaveManager for boss waves
    public void SetBossWaveComposition(WaveManager.EnemySpawnData[] composition)
    {
        isBossWave = true;
        currentBossWaveComposition = composition;
        BuildBossWaveSpawnQueue();
    }

    void BuildBossWaveSpawnQueue()
    {
        bossWaveSpawnQueue = new List<GameObject>();
        bossWaveSpawnIndex = 0;

        if (currentBossWaveComposition == null) return;

        foreach (var enemyData in currentBossWaveComposition)
        {
            // Make sure prefab has a pool
            if (!enemyPools.ContainsKey(enemyData.enemyPrefab))
            {
                CreatePoolForPrefab(enemyData.enemyPrefab);
            }

            // Add enemies to queue based on count
            for (int i = 0; i < enemyData.count; i++)
            {
                bossWaveSpawnQueue.Add(enemyData.enemyPrefab);
            }
        }

        // Shuffle the queue for variety
        ShuffleQueue(bossWaveSpawnQueue);

        Debug.Log($"Boss wave queue built: {bossWaveSpawnQueue.Count} enemies");
    }

    void ShuffleQueue(List<GameObject> queue)
    {
        for (int i = 0; i < queue.Count; i++)
        {
            int randomIndex = Random.Range(i, queue.Count);
            GameObject temp = queue[i];
            queue[i] = queue[randomIndex];
            queue[randomIndex] = temp;
        }
    }

    // Called by WaveManager for regular waves
    public void SetRegularSpawning()
    {
        isBossWave = false;
        bossWaveSpawnQueue = null;
        bossWaveSpawnIndex = 0;
    }

    GameObject GetPooledEnemy(GameObject enemyPrefab)
    {
        if (enemyPools.ContainsKey(enemyPrefab))
        {
            Queue<GameObject> pool = enemyPools[enemyPrefab];

            if (pool.Count == 0)
            {
                if (expandPoolIfNeeded)
                {
                    GameObject newEnemy = CreatePooledEnemy(enemyPrefab);
                    pool.Enqueue(newEnemy);
                }
                else
                {
                    return null;
                }
            }

            GameObject enemy = pool.Dequeue();
            activeEnemies[enemyPrefab].Add(enemy);
            return enemy;
        }

        return null;
    }

    public void ReturnEnemyToPool(GameObject enemy)
    {
        foreach (var kvp in enemyPools)
        {
            if (activeEnemies[kvp.Key].Contains(enemy))
            {
                enemy.SetActive(false);
                enemy.transform.position = Vector3.zero;
                activeEnemies[kvp.Key].Remove(enemy);
                enemyPools[kvp.Key].Enqueue(enemy);
                return;
            }
        }

        Destroy(enemy);
    }

    public void DecrementEnemyCount()
    {
        currentEnemyCount--;
    }

    public void StartWave(int enemyCount)
    {
        totalEnemiesToSpawn = enemyCount;
        enemiesSpawned = 0;
        currentEnemyCount = 0;
        shouldSpawn = true;
        timer = 0f;

        if (isBossWave && bossWaveSpawnQueue != null)
        {
            // For boss waves, total enemies should match queue size
            totalEnemiesToSpawn = Mathf.Min(enemyCount, bossWaveSpawnQueue.Count);
        }
    }

    public void StopSpawning()
    {
        shouldSpawn = false;
    }

    public void ResetSpawner()
    {
        currentEnemyCount = 0;
        timer = 0f;
        shouldSpawn = false;
        isBossWave = false;
        bossWaveSpawnQueue = null;
        bossWaveSpawnIndex = 0;
    }

    public void CleanupAllEnemies()
    {
        foreach (var kvp in activeEnemies)
        {
            foreach (GameObject enemy in kvp.Value)
            {
                if (enemy != null)
                {
                    enemy.SetActive(false);
                    enemyPools[kvp.Key].Enqueue(enemy);
                }
            }
            kvp.Value.Clear();
        }
        currentEnemyCount = 0;
    }
}