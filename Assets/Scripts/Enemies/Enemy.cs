using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> activeEnemies = new List<Enemy>();

    public EnemyDataSO enemyData;
    public float speed = 10f;
    public float health = 100f;
    public int damage = 1;
    public int coins = 10;

    private Transform target;
    private int index;
    private bool isDead;
    private float defaultHealth;

    void Awake()
    {
        defaultHealth = health;
    }

    void OnEnable()
    {
        isDead = false;
        index = 0;

        if (enemyData != null)
        {
            health = enemyData.health;
            speed = enemyData.speed;
            damage = enemyData.damage;
            coins = enemyData.coins;
        }
        else
        {
            health = defaultHealth;
        }

        if (Directions.points != null && Directions.points.Length > 0)
        {
            target = Directions.points[0];
        }

        if (!activeEnemies.Contains(this))
        {
            activeEnemies.Add(this);
        }
    }

    void OnDisable()
    {
        activeEnemies.Remove(this);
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

        ObjectPool.Instance.Return(gameObject);
    }

    void GetNextDirection()
    {
        if (index >= Directions.points.Length - 1)
        {
            if (PlayerStats.instance != null)
            {
                PlayerStats.instance.TakeDamage(damage);
            }

            ObjectPool.Instance.Return(gameObject);
            return;
        }

        index++;
        target = Directions.points[index];
    }
}
