using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public static WaveSpawner instance;

    public WaveDataSO[] waves;
    public Transform EnemyPrefab;
    public Transform Startnode;
    public float Wavetime = 5f;
    private float countdown = 2f;
    private int waveIndex = 0;
    private bool isSpawning;

    public int TotalWaves => waves != null ? waves.Length : 0;

    void Awake()
    {
        instance = this;
        Enemy.activeEnemies.Clear();
    }

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded)
        {
            return;
        }

        if (waves != null && waves.Length > 0 && waveIndex >= waves.Length)
        {
            if (!isSpawning && Enemy.activeEnemies.Count == 0 && GameManager.instance != null)
            {
                GameManager.instance.Victory();
            }
            return;
        }

        if (isSpawning)
        {
            return;
        }

        if (countdown <= 0f)
        {
            StartCoroutine(SpawnWave());
            countdown = Wavetime;
            return;
        }

        countdown -= Time.deltaTime;
    }

    IEnumerator SpawnWave()
    {
        isSpawning = true;

        if (waves != null && waves.Length > 0)
        {
            WaveDataSO wave = waves[waveIndex];
            waveIndex++;

            if (PlayerStats.instance != null)
            {
                PlayerStats.instance.wavesSurvived = waveIndex;
            }

            if (wave != null && wave.enemyPrefab != null)
            {
                for (int i = 0; i < wave.enemyCount; i++)
                {
                    SpawnEnemy(wave.enemyPrefab);
                    yield return new WaitForSeconds(wave.spawnInterval);
                }
            }
        }
        else
        {
            waveIndex++;

            if (PlayerStats.instance != null)
            {
                PlayerStats.instance.wavesSurvived = waveIndex;
            }

            if (EnemyPrefab != null)
            {
                for (int i = 0; i < waveIndex; i++)
                {
                    SpawnEnemy(EnemyPrefab.gameObject);
                    yield return new WaitForSeconds(0.5f);
                }
            }
        }

        isSpawning = false;
    }

    void SpawnEnemy(GameObject prefab)
    {
        ObjectPool.Instance.Get(prefab, Startnode.position, Startnode.rotation);
    }
}
