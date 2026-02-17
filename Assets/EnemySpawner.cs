using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPrefab;
    public float spawnInterval = 3f;
    public float spawnDistance = 10f;
    private float timer = 0f;
    private float difficultyTimer = 0f;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("SpawnEnemy", 1f, spawnInterval);
    }

    void SpawnEnemy()
    {
        Vector2 spawnPos = Random.insideUnitCircle.normalized * spawnDistance;
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        difficultyTimer += Time.deltaTime;

        if (timer > spawnInterval) 
        {
            SpawnEnemy(); //Spawn enemy whenever timer reaches designated interval
            timer = 0f;   //Reset timer
        }

        if (difficultyTimer >= 10f) //After 10 seconds
        {
            spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.2f); //incease spawn rate down to minimum of 1 every half second
            difficultyTimer = 0f; //reset difficulty Timer
        }
    }
}
