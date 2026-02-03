using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;

    [Header("Endless Wave Settings")]
    public int currentWave = 0;
    public bool waveInProgress = false;
    private int enemiesRemaining = 0;

    [Header("UI References")]
    public TMP_Text waveCompleteText;
    public GameObject waveCompletePanel;
    public TMP_Text nextWaveTimerText;
    public GameObject nextWaveTimerPanel;
    public TMP_Text currentWaveText;

    [Header("First Wave Countdown")]
    public TMP_Text firstWaveCountdownText;
    public GameObject firstWaveCountdownPanel;

    [Header("Shop Reference")]
    public ShopManager shopManager;

    [Header("Timing Settings")]
    public float waveCompleteDisplayTime = 2f;
    public float timeBetweenWaves = 5f;
    private float countdownTimer = 0f;
    private bool countdownActive = false;
    private bool firstWaveStarted = false;

    [Header("Enemy Spawner Reference")]
    public EnemySpawner enemySpawner;

    [Header("Endless Scaling")]
    public int baseEnemies = 5;
    public float enemyCountMultiplier = 1.2f;
    public float healthMultiplier = 1.1f;
    public float damageMultiplier = 1.05f;
    public int maxEnemiesIncrement = 2;

    [Header("Spawn Interval Scaling")]
    public float baseSpawnInterval = 3f;
    public float minSpawnInterval = 0.5f;
    public float spawnIntervalReduction = 0.1f;

    [Header("Boss Wave Settings")]
    public int bossWaveInterval = 5; // Boss every 5 waves
    public BossWaveVariant[] bossWaveVariants;
    public int[] bossWaveSequence; // Optional: predefined sequence
    private int bossWaveVariantIndex = 0;
    public bool showBossWarning = true;
    public float bossWarningDuration = 3f;
    public TMP_Text bossWarningText;
    public GameObject bossWarningPanel;

    private bool waitingForCutscene = true;
    private bool cutsceneSkipped = false;
    private Coroutine waitForCutsceneCoroutine;

    [Header("Player Reference")]
    public PlayerHealth playerHealth; 

    [System.Serializable]
    public class EnemySpawnData
    {
        public GameObject enemyPrefab;
        public int count;
        [Range(0f, 1f)] public float spawnWeight = 1f; // For random selection within variant
    }

    [System.Serializable]
    public class BossWaveVariant
    {
        public string variantName;
        public EnemySpawnData[] enemyComposition;
        public int totalEnemies
        {
            get
            {
                int total = 0;
                foreach (var enemy in enemyComposition) total += enemy.count;
                return total;
            }
        }
        [TextArea] public string description; // For design notes
        public Color uiColor = Color.red; // For UI theming
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {
        // Initialize boss wave sequence if not set
        if (bossWaveSequence == null || bossWaveSequence.Length == 0)
        {
            InitializeBossWaveSequence();
        }

        waitForCutsceneCoroutine = StartCoroutine(WaitForCutscene());
    }

    void InitializeBossWaveSequence()
    {
        // Create a repeating sequence of boss variants
        // Example: 0, 1, 2, 0, 1, 2... or random pattern
        int variantCount = bossWaveVariants.Length;
        bossWaveSequence = new int[10]; // Predefine 10 waves

        for (int i = 0; i < bossWaveSequence.Length; i++)
        {
            bossWaveSequence[i] = i % variantCount; // Simple repeating pattern
        }
    }

    IEnumerator WaitForCutscene()
    {
        Debug.Log("WaveManager: Waiting for cutscene to finish...");
        HideAllWaveUI();
        float waitTime = cutsceneSkipped ? 3f : 10f;
        yield return new WaitForSeconds(waitTime);
        waitingForCutscene = false;
        ShowWaveUI();
        StartFirstWaveCountdown();
        Debug.Log("WaveManager: Cutscene finished, starting waves!");
    }

    public void OnCutsceneSkipped()
    {
        cutsceneSkipped = true;
        if (waitForCutsceneCoroutine != null)
        {
            StopCoroutine(waitForCutsceneCoroutine);
        }
        waitForCutsceneCoroutine = StartCoroutine(WaitForCutscene());
    }

    void HideAllWaveUI()
    {
        if (firstWaveCountdownPanel != null) firstWaveCountdownPanel.SetActive(false);
        if (nextWaveTimerPanel != null) nextWaveTimerPanel.SetActive(false);
        if (waveCompletePanel != null) waveCompletePanel.SetActive(false);
        if (currentWaveText != null) currentWaveText.gameObject.SetActive(false);
        if (bossWarningPanel != null) bossWarningPanel.SetActive(false);
    }

    void ShowWaveUI()
    {
        if (currentWaveText != null) currentWaveText.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (waitingForCutscene) return;

        if (countdownActive)
        {
            countdownTimer -= Time.deltaTime;
            UpdateCountdownUI();

            if (countdownTimer <= 0f)
            {
                if (!firstWaveStarted)
                {
                    StartFirstWave();
                }
                else
                {
                    StartNextWave();
                }
            }
        }

        if (waveInProgress && enemiesRemaining <= 0 && !countdownActive)
        {
            CompleteWave();
        }
    }

    public void StartFirstWaveCountdown()
    {
        firstWaveStarted = false;
        countdownTimer = timeBetweenWaves;
        countdownActive = true;

        if (firstWaveCountdownPanel != null) firstWaveCountdownPanel.SetActive(true);
        if (firstWaveCountdownText != null) firstWaveCountdownText.text = $"First Wave In: {Mathf.CeilToInt(countdownTimer)}s";

        Debug.Log("Starting first wave countdown...");
    }

    private void StartFirstWave()
    {
        firstWaveStarted = true;
        countdownActive = false;
        if (firstWaveCountdownPanel != null) firstWaveCountdownPanel.SetActive(false);
        StartWave(0);
    }

    private void StartWave(int waveIndex)
    {
        currentWave = waveIndex;
        bool isBossWave = IsBossWave(currentWave);

        // Show boss warning if this is a boss wave
        if (isBossWave && showBossWarning)
        {
            StartCoroutine(ShowBossWarning());
        }

        int enemyCount, maxEnemies;
        float spawnInterval;

        if (isBossWave)
        {
            // Get boss wave composition
            BossWaveVariant bossVariant = GetBossWaveVariant(currentWave);
            enemyCount = bossVariant.totalEnemies;
            maxEnemies = CalculateMaxEnemiesForBossWave(currentWave);
            spawnInterval = CalculateSpawnIntervalForBossWave(currentWave);

            // Pass boss wave composition to spawner
            if (enemySpawner != null)
            {
                enemySpawner.SetBossWaveComposition(bossVariant.enemyComposition);
            }

            Debug.Log($"BOSS WAVE {currentWave + 1}: {bossVariant.variantName} - Enemies: {enemyCount}");
        }
        else
        {
            // Regular wave calculations
            enemyCount = CalculateEnemiesForWave(waveIndex);
            maxEnemies = CalculateMaxEnemiesForWave(waveIndex);
            spawnInterval = CalculateSpawnIntervalForWave(waveIndex);

            // Tell spawner to use regular spawning
            if (enemySpawner != null)
            {
                enemySpawner.SetRegularSpawning();
            }
        }

        // Configure enemy spawner
        if (enemySpawner != null)
        {
            enemySpawner.spawnInterval = spawnInterval;
            enemySpawner.maxEnemies = maxEnemies;
            enemySpawner.StartWave(enemyCount);
        }

        enemiesRemaining = enemyCount;
        waveInProgress = true;
        countdownActive = false;

        // Hide UI panels
        if (waveCompletePanel != null) waveCompletePanel.SetActive(false);
        if (nextWaveTimerPanel != null) nextWaveTimerPanel.SetActive(false);
        if (firstWaveCountdownPanel != null) firstWaveCountdownPanel.SetActive(false);

        UpdateWaveUI();

        string waveType = isBossWave ? "BOSS WAVE" : "Wave";
        Debug.Log($"{waveType} {currentWave + 1} started! Enemies: {enemiesRemaining}");
    }

    IEnumerator ShowBossWarning()
    {
        if (bossWarningPanel != null && bossWarningText != null)
        {
            BossWaveVariant variant = GetBossWaveVariant(currentWave);
            bossWarningText.text = $"BOSS WAVE INCOMING!\n{variant.variantName}";
            bossWarningText.color = variant.uiColor;
            bossWarningPanel.SetActive(true);

            yield return new WaitForSeconds(bossWarningDuration);

            bossWarningPanel.SetActive(false);
        }
    }

    bool IsBossWave(int wave)
    {
        // Boss every N waves, starting from wave 4 (so waves 5, 10, 15...)
        return (wave + 1) % bossWaveInterval == 0 && wave >= 4;
    }

    BossWaveVariant GetBossWaveVariant(int wave)
    {
        if (bossWaveVariants.Length == 0)
        {
            Debug.LogError("No boss wave variants defined!");
            return null;
        }

        // Calculate which variant to use
        int bossWaveNumber = (wave + 1) / bossWaveInterval;
        int variantIndex;

        if (bossWaveSequence != null && bossWaveSequence.Length > 0)
        {
            // Use predefined sequence
            variantIndex = bossWaveSequence[bossWaveNumber - 1] % bossWaveVariants.Length;
        }
        else
        {
            // Cycle through variants
            variantIndex = (bossWaveNumber - 1) % bossWaveVariants.Length;
        }

        return bossWaveVariants[variantIndex];
    }

    int CalculateMaxEnemiesForBossWave(int wave)
    {
        // Boss waves allow more enemies on screen
        int baseMax = CalculateMaxEnemiesForWave(wave);
        return Mathf.RoundToInt(baseMax * 1.5f); // 50% more enemies allowed
    }

    float CalculateSpawnIntervalForBossWave(int wave)
    {
        // Boss waves spawn enemies faster
        float baseInterval = CalculateSpawnIntervalForWave(wave);
        return baseInterval * 0.7f; // 30% faster spawning
    }

    private int CalculateEnemiesForWave(int wave)
    {
        return Mathf.RoundToInt(baseEnemies * Mathf.Pow(enemyCountMultiplier, wave));
    }

    private int CalculateMaxEnemiesForWave(int wave)
    {
        return 10 + (wave * maxEnemiesIncrement);
    }

    private float CalculateSpawnIntervalForWave(int wave)
    {
        float interval = baseSpawnInterval - (wave * spawnIntervalReduction);
        return Mathf.Max(minSpawnInterval, interval);
    }

    public float GetHealthMultiplierForWave(int wave)
    {
        return Mathf.Pow(healthMultiplier, wave);
    }

    public float GetDamageMultiplierForWave(int wave)
    {
        return Mathf.Pow(damageMultiplier, wave);
    }

    public void OnEnemyKilled()
    {
        if (waveInProgress)
        {
            enemiesRemaining--;
        }
    }

    private void CompleteWave()
    {
        waveInProgress = false;
        ScoreManager.instance?.AddWaveCompletionBonus(currentWave + 1);

        if (playerHealth != null)
        {
            playerHealth.HealToMax();
        }
        else
        {
            // Auto-find if you forgot to assign it in Inspector
            playerHealth = FindFirstObjectByType<PlayerHealth>();
            if (playerHealth != null) playerHealth.HealToMax();
        }

        if (waveCompletePanel != null)
        {
            waveCompletePanel.SetActive(true);
            string waveText = IsBossWave(currentWave) ?
                $"BOSS WAVE {currentWave + 1} defated!" :
                $"Wave {currentWave + 1} Completed!";
            waveCompleteText.text = waveText;
        }

        StartCoroutine(WaveCompleteSequence());
    }

    private IEnumerator WaveCompleteSequence()
    {
        yield return new WaitForSeconds(waveCompleteDisplayTime);

        if (waveCompletePanel != null) waveCompletePanel.SetActive(false);

        if (shopManager != null)
        {
            shopManager.OpenMainShopAutomatically();
        }
    }

    public void StartNextWaveCountdown()
    {
        if (!waveInProgress)
        {
            if (shopManager != null) shopManager.CloseShopCompletely();

            countdownTimer = timeBetweenWaves;
            countdownActive = true;
            if (nextWaveTimerPanel != null) nextWaveTimerPanel.SetActive(true);
        }
    }

    private void StartNextWave()
    {
        if (nextWaveTimerPanel != null) nextWaveTimerPanel.SetActive(false);
        countdownActive = false;
        StartWave(currentWave + 1);
    }

    private void UpdateCountdownUI()
    {
        int seconds = Mathf.CeilToInt(countdownTimer);
        bool isNextWaveBoss = IsBossWave(currentWave + 1);

        if (!firstWaveStarted && firstWaveCountdownText != null)
        {
            firstWaveCountdownText.text = $"First Wave In: {seconds}s";
        }
        else if (nextWaveTimerText != null)
        {
            int nextWaveNumber = currentWave + 2;
            string waveType = isNextWaveBoss ? "BOSS WAVE" : "Wave";
            nextWaveTimerText.text = $"{waveType} {nextWaveNumber} In: {seconds}s";

            // Color code for boss waves
            nextWaveTimerText.color = isNextWaveBoss ? Color.red : Color.white;
        }
    }

    private void UpdateWaveUI()
    {
        if (currentWaveText != null)
        {
            int displayWaveNumber = currentWave + 1;
            bool isBossWave = IsBossWave(currentWave);

            string waveText = isBossWave ?
                $"BOSS WAVE: {displayWaveNumber}" :
                $"Wave: {displayWaveNumber}";

            currentWaveText.text = waveText;
            currentWaveText.color = isBossWave ? Color.red : Color.white;
        }
    }

    public void OnStartNextWaveButton()
    {
        StartNextWaveCountdown();
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }
}