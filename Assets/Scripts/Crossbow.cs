using UnityEngine;

public class Crossbow : MonoBehaviour
{
    private Transform Target;
    public float Range = 10f;
    public string enemytag = "Enemy";
    public Transform Bow;

    [SerializeField]
    private float turnspeed = 10f;

    void Start(){
        InvokeRepeating("UpdateTarget", 0f, 0.5f);
    }
    
    void UpdateTarget(){
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemytag);
        float shortestdistance = Mathf.Infinity;
        GameObject nearestEnemy = null;

        foreach (GameObject enemy in enemies){
            float distancetoenemy = Vector3.Distance(transform.position, enemy.transform.position);
            if (distancetoenemy < shortestdistance){
                shortestdistance = distancetoenemy;
                nearestEnemy = enemy;
            }
        }

        if (nearestEnemy != null && shortestdistance <= Range){
                Target = nearestEnemy.transform;
            }
        else {
            Target = null;
        }
    }

    void Update(){
        if (Target == null){
            return;
        }

        Vector3 dir = Target.position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(dir);
        Vector3 rotation = Quaternion.Lerp(Bow.rotation, lookRotation, turnspeed * Time.deltaTime).eulerAngles;
        Bow.rotation = Quaternion.Euler(0f, rotation.y, 0f);
    }
    void OnDrawGizmosSelected(){
        Gizmos.DrawWireSphere(transform.position, Range);
    }
}
