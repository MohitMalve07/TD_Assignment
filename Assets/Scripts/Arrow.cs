using UnityEngine;

public class Arrow : MonoBehaviour
{
    private Transform target;
    public float speed = 25f;
    public GameObject impact_effect;

    public void Seek(Transform _target){
        target = _target;
    }

    void Update(){
        if (target == null){
            Destroy(gameObject);
            return;
        }

        Vector3 dir = target.position - transform.position;
        float distanceframe = speed * Time.deltaTime;

        if (dir.magnitude <= distanceframe){
            HitTarget();
            return;
        }

        transform.Translate(dir.normalized * distanceframe, Space.World);
    }

    void HitTarget(){
        Debug.Log("Hit!");
        Instantiate(impact_effect, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
