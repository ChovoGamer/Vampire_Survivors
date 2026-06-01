using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    private Transform player;
    public float spawnTime = 2f;

    void Start()
    {
        player = GameObject.Find("Player").transform;

        InvokeRepeating(
            nameof(SpawnEnemy),
            1f,
            spawnTime
        );
    }

    void SpawnEnemy()
    {
        Vector3 playerPos = player.position;

        float distance = 10f;

        Vector2 dir = Random.insideUnitCircle.normalized;

        Vector3 spawnPos = playerPos +
                           new Vector3(dir.x, dir.y, 0) * distance;



        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
