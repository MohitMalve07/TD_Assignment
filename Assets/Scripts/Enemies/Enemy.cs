using UnityEngine;

public class Enemy : MonoBehaviour
{
    public EnemyDataSO enemyData;
    public float speed = 10f;
    public float health = 100f;
    public int damage = 1;
    public int coins = 10;

    private Transform target;
    private int index;
    private bool isDead;

    void Start()
    {
        if (enemyData != null)
        {
            health = enemyData.health;
            speed = enemyData.speed;
            damage = enemyData.damage;
            coins = enemyData.coins;
        }

        if (Directions.points != null && Directions.points.Length > 0)
        {
            target = Directions.points[0];
        }
    }

    void Update()
    {
        if (target == null)
        {
            return;
        }

        if (GameManager.instance != null && GameManager.instance.gameEnded)
        {
            return;
        }

        Vector3 dir = target.position - transform.position;
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);

        if (Vector3.Distance(transform.position, target.position) <= 0.2f)
        {
            GetNextDirection();
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead)
        {
            return;
        }

        health -= amount;
        if (health <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (PlayerStats.instance != null)
        {
            PlayerStats.instance.AddCoins(coins);
            PlayerStats.instance.enemiesDefeated++;
        }

        Destroy(gameObject);
    }

    void GetNextDirection()
    {
        if (index >= Directions.points.Length - 1)
        {
            if (PlayerStats.instance != null)
            {
                PlayerStats.instance.TakeDamage(damage);
            }

            Destroy(gameObject);
            return;
        }

        index++;
        target = Directions.points[index];
    }

    void OnDestroy()
    {
        WaveSpawner.enemiesAlive = Mathf.Max(0, WaveSpawner.enemiesAlive - 1);
    }
}
