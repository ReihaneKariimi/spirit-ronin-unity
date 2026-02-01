using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy_Maker : MonoBehaviour
{
    public List<GameObject> EnemyPrefabs = new List<GameObject>();

    public float spawnInterval = 2f;

    public List<Transform> spawnPoints = new List<Transform>();

    [Header("Target")]
    public Transform defaultTarget; 

    public int maxEnemiesToSpawn = 0; 
    private int enemiesSpawned = 0;

    public game_maneger game_Maneger;

    void Start()
    {
        if (defaultTarget == null)
        {
            GameObject door = GameObject.FindGameObjectWithTag("Door");
            if (door != null)
                defaultTarget = door.transform;
        }

        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        while (maxEnemiesToSpawn == 0 || enemiesSpawned < maxEnemiesToSpawn)
        {
            if (EnemyPrefabs.Count == 0 || spawnPoints.Count == 0)
                yield break;

            int randomEnemyIndex = Random.Range(0, EnemyPrefabs.Count);
            GameObject enemyPrefab = EnemyPrefabs[randomEnemyIndex];

            int randomPointIndex = Random.Range(0, spawnPoints.Count);
            Transform spawnPoint = spawnPoints[randomPointIndex];

            GameObject enemyObj = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

            EnemyScript enemy = enemyObj.GetComponent<EnemyScript>();
            enemy.game_Maneger = game_Maneger;

            if (enemy.target == null)
                enemy.target = defaultTarget;

            enemiesSpawned++;

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
