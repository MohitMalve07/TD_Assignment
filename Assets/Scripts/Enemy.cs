using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 10f;
    private Transform target;
    private int index;

    void Start(){
        target = Directions.points[0];
    }

    void Update(){
        Vector3 dir = target.position - transform.position;
        transform.Translate(dir.normalized * speed * Time.deltaTime, Space.World);

        if (Vector3.Distance(transform.position, target.position) <= 0.2f){
            GetNextDirection();
        }
    }

    void GetNextDirection(){
        if (index >= Directions.points.Length - 1){
            Destroy(gameObject);
            return;
        }
        index++;
        target = Directions.points[index];
    }
}
