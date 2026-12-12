using UnityEngine;

public class Cannon : MonoBehaviour
{
    private Transform Target;
    [Header("Attributes")]
    public TowerDataSO towerData;
    public float damage = 25f;
    public float firerate = 1f;
    private float firecountdown = 0f;
    public float Range = 10f;
    [Header("Setup Fields")]
    public string enemytag = "Enemy";
    public Transform CannonHead;
    public GameObject Cannonball;
    public Transform firepoint;

    [SerializeField]
    private float turnspeed = 10f;

    void Start()
    {
        if (towerData != null)
        {
            damage = towerData.damage;
            Range = towerData.range;
            firerate = towerData.fireRate;
        }

        InvokeRepeating("UpdateTarget", 0f, 0.5f);
    }

    void UpdateTarget()
    {
        float shortestdistance = Mathf.Infinity;
        Enemy nearestEnemy = null;

        for (int i = 0; i < Enemy.activeEnemies.Count; i++)
        {
            Enemy enemy = Enemy.activeEnemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy)
            {
                continue;
            }

            float distancetoenemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distancetoenemy < shortestdistance)
            {
                shortestdistance = distancetoenemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestdistance <= Range)
        {
            Target = nearestEnemy.transform;
        }
        else
        {
            Target = null;
        }
    }

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.gameEnded)
        {
            return;
        }

        if (Target == null || !Target.gameObject.activeInHierarchy)
        {
            Target = null;
            return;
        }

        Vector3 dir = Target.position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(dir);
        Vector3 rotation = Quaternion.Lerp(CannonHead.rotation, lookRotation, turnspeed * Time.deltaTime).eulerAngles;
        CannonHead.rotation = Quaternion.Euler(0f, rotation.y, 0f);

        if (firecountdown <= 0)
        {
            Shoot();
            firecountdown = 1f / firerate;
        }

        firecountdown -= Time.deltaTime;
    }

    void Shoot()
    {
        if (Cannonball == null || firepoint == null)
        {
            return;
        }

        GameObject projectile = ObjectPool.Instance.Get(Cannonball, firepoint.position, firepoint.rotation);

        Cannonball _cannonball = projectile.GetComponent<Cannonball>();
        if (_cannonball != null)
        {
            _cannonball.Seek(Target, damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, Range);
    }
}
