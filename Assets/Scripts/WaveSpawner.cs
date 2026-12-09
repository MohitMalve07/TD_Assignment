using UnityEngine;
using System.Collections;

public class WaveSpawner : MonoBehaviour
{
    public Transform EnemyPrefab;
    public Transform Startnode;
    public float Wavetime = 5f;
    private float countdown = 2f;
    private int WaveNumber = 0;

    void Update(){
        if (countdown <= 0){
            StartCoroutine(SpawnWave());
            countdown = Wavetime;
        }
        countdown -= Time.deltaTime;
    }

    IEnumerator SpawnWave(){
        WaveNumber++;
        
        for (int i = 0; i < WaveNumber; i++){
            SpawnEnemy();
            yield return new WaitForSeconds(0.5f);
        }
        
    }

    void SpawnEnemy(){
        Instantiate(EnemyPrefab, Startnode.position, Startnode.rotation);
    }
}
