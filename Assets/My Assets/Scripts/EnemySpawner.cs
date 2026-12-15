using UnityEngine;
using UnityEngine.Events;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;

    [SerializeField] Transform[] spawnPoints;

    [SerializeField] int maxEnemies = 3;

    [SerializeField] float spawnWait = 3f;

    [SerializeField] float increaseDiff = 10f;

    [SerializeField] GameObject player;

    int currentEnemyCount = 0;

    float ticker = 0;
    float diffTicker = 0;

    private PauseManager pauseManager;

    public UnityEvent enemyDie;

    private void OnEnable()
    {
        enemyDie.AddListener(HandleEnemyDie);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseManager = FindAnyObjectByType<PauseManager>();
    }

    private void FixedUpdate()
    {
        if (pauseManager.IsPaused) return;

        ticker += Time.deltaTime;

        if (ticker >= spawnWait)
        {
            if (currentEnemyCount < maxEnemies)
            {
                SpawnEnemy();
            }

            ticker = 0;
        }

        diffTicker += Time.deltaTime;

        if (diffTicker >= increaseDiff)
        {
            maxEnemies++;

            diffTicker = 0;
        }


    }

    private void SpawnEnemy()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        Enemy enemy = Instantiate(enemyPrefab, spawnPoint.transform.position, Quaternion.identity).GetComponent<Enemy>();

        enemy.target = player.transform;

        currentEnemyCount++;
    }

    private void HandleEnemyDie()
    {
        currentEnemyCount--;
    }
}
