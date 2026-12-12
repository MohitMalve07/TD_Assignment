using UnityEngine;

public class Cannonball : MonoBehaviour
{
    private Transform target;
    public float speed = 25f;
    public float damage = 25f;
    public GameObject impact_effect;

    public void Seek(Transform _target, float _damage = 25f)
    {
        target = _target;
        damage = _damage;
    }

    void OnDisable()
    {
        target = null;
    }

    void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            ObjectPool.Instance.Return(gameObject);
            return;
        }

        Vector3 dir = target.position - transform.position;
        float distanceframe = speed * Time.deltaTime;

        if (dir.magnitude <= distanceframe)
        {
            HitTarget();
            return;
        }

        transform.Translate(dir.normalized * distanceframe, Space.World);
    }

    void HitTarget()
    {
        Enemy enemy = target.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }

        if (impact_effect != null)
        {
            GameObject effect = ObjectPool.Instance.Get(impact_effect, transform.position, transform.rotation);
            ParticleSystem ps = effect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Clear();
                ps.Play();
            }
            ObjectPool.Instance.ReturnAfter(effect, 2f);
        }

        ObjectPool.Instance.Return(gameObject);
    }
}
