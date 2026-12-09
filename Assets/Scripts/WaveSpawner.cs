using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int startingEnemies = 3;
    [SerializeField] private int enemiesIncreasePerWave = 3;
    [SerializeField] private float timeBetweenSpawns = 1.5f;
    [SerializeField] private float timeBetweenWaves = 3f;

    private int currentWave = 0;
    private int aliveEnemies = 0;
    private bool isSpawningWave = false;

    public int GetWave()
    {
        return currentWave;
    }

    private void Start()
    {
        StartCoroutine(StartNextWave());
    }

    private void Update()
    {
        // Quando não está spawnando e não sobrou nenhum inimigo vivo, inicia a próxima onda
        if (!isSpawningWave && aliveEnemies <= 0 && currentWave > 0)
        {
            StartCoroutine(StartNextWave());
        }
    }

    private IEnumerator StartNextWave()
    {
        isSpawningWave = true;

        if (currentWave > 0)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
        }

        currentWave++;
        int enemiesToSpawn = startingEnemies + (currentWave - 1) * enemiesIncreasePerWave;
        Debug.Log("Iniciando Onda " + currentWave + " (" + enemiesToSpawn + " inimigos)");

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnSingleEnemy();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        isSpawningWave = false;
    }

    private void SpawnSingleEnemy()
    {
        if (enemyPrefab == null || spawnPoints == null || spawnPoints.Length == 0) return;

        Transform chosenPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Enemy spawnedEnemy = Instantiate(enemyPrefab, chosenPoint.position, Quaternion.identity);
        aliveEnemies++;

        // Registra um aviso para quando este inimigo morrer
        spawnedEnemy.OnEnemyDied += HandleEnemyDied;
    }

    private void HandleEnemyDied(Enemy deadEnemy)
    {
        deadEnemy.OnEnemyDied -= HandleEnemyDied;
        aliveEnemies = Mathf.Max(0, aliveEnemies - 1);
    }
}