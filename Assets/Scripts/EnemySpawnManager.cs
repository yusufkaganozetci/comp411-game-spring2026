using System.Collections;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    // Singleton instance to allow EnemyAI to find this manager easily
    public static EnemySpawnManager Instance;

    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints; // Assign 5 transforms in the Inspector

    private void Awake()
    {
        // Initialize Singleton
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Spawn the first enemy at the start
        SpawnNewEnemy();
    }

    // This method will be called when an enemy dies
    public void OnEnemyDeath()
    {
        StartCoroutine(RespawnTimer());
    }

    private IEnumerator RespawnTimer()
    {
        // Random delay between 0.5 and 1.0 seconds
        float waitTime = Random.Range(0.5f, 1.0f);
        yield return new WaitForSeconds(waitTime);

        SpawnNewEnemy();
    }

    private void SpawnNewEnemy()
    {
        if (spawnPoints.Length == 0) return;

        // Pick a random spawn point from the array
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        // Instantiate the enemy at the selected position
        Instantiate(enemyPrefab, selectedPoint.position, Quaternion.identity);
    }
}