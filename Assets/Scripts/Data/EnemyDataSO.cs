using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Tower Defence/Enemy Data")]
public class EnemyDataSO : ScriptableObject
{
    public float health = 100f;
    public float speed = 10f;
    public int damage = 1;
    public int coins = 10;
}
