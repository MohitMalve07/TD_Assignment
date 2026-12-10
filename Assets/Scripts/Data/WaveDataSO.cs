using UnityEngine;

/// <summary>
/// Configuration data for a single enemy wave.
/// </summary>
[CreateAssetMenu(fileName = "WaveData", menuName = "Tower Defence/Wave Data")]
public class WaveDataSO : ScriptableObject
{
    public GameObject enemyPrefab;
    public int enemyCount = 5;
    public float spawnInterval = 0.5f;
}
