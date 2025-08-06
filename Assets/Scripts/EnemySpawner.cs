using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    [SerializeField] private GameObject[] enemyPrefabs;

    public bool isPlaying = true;

    private BoxCollider spawnArea;
    GameObject enemy;

    void Start()
    {
        spawnArea = GetComponent<BoxCollider>();
    }

    public void StartSpawning()
    {
        isPlaying = true;
        StartCoroutine(Spawner());
    }

    private IEnumerator Spawner()
    {
        yield return new WaitForSeconds(3);
        while (isPlaying)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(Random.Range(2, 3));
        }
    }

    void SpawnEnemy()
    {
        // Pick a random prefab
        GameObject randomPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];

        enemy = Instantiate(randomPrefab, GetRandomPosition(), transform.rotation);
        enemy.GetComponent<EnemyMovement>().SetSpeed(Random.Range(1f, 6f));
    }

    private Vector3 GetRandomPosition()
    {
        return new Vector3(
            Random.Range(spawnArea.bounds.min.x, spawnArea.bounds.max.x),
            Random.Range(spawnArea.bounds.min.y, spawnArea.bounds.max.y),
            Random.Range(spawnArea.bounds.min.z, spawnArea.bounds.max.z));
    }
}
