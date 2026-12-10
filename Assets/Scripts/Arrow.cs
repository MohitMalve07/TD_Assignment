using UnityEngine;

public class Arrow : MonoBehaviour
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

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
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
            GameObject effect = Instantiate(impact_effect, transform.position, transform.rotation);
            Destroy(effect, 2f);
        }

        Destroy(gameObject);
    }
}
