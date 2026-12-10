using UnityEngine;

/// <summary>
/// Configuration data for a defensive tower.
/// </summary>
[CreateAssetMenu(fileName = "TowerData", menuName = "Tower Defence/Tower Data")]
public class TowerDataSO : ScriptableObject
{
    public GameObject prefab;
    public int cost = 50;
    public float damage = 25f;
    public float range = 10f;
    public float fireRate = 1f;
}
