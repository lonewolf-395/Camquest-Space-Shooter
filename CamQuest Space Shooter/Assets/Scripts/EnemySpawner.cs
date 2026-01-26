using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] EnemyGO;
    //public GameObject EnemyGO_2;
    public float MaxSpawnRateInSeconds= 5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void SpawnEnemy()
    {
        //bottom-left of camera
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2 (0,0));
        //top-right of camera
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2 (1,1));
        int RandomIndex=UnityEngine.Random.Range(0,EnemyGO.Length);
        GameObject anEnemy = (GameObject)Instantiate(EnemyGO[RandomIndex]);

        anEnemy.transform.position = new Vector2(UnityEngine.Random.Range(min.x,max.x), max.y);

        ScheduleNextEnemySpawn();
    }
    void ScheduleNextEnemySpawn()
    {
        float SpawnInSeconds;
        if (MaxSpawnRateInSeconds > 1f)
        {
            SpawnInSeconds=UnityEngine.Random.Range(3f,10f);
        }
        else
            SpawnInSeconds=1f;

        Invoke("SpawnEnemy", SpawnInSeconds);    
    }
    void OnDisable()
    {
        CancelInvoke();
    }
    void OnEnable()
    {
        Invoke("SpawnEnemy", MaxSpawnRateInSeconds);
    }
}
