using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Snack Prefabs")]
    public GameObject[] goodSnackPrefabs;
    public GameObject[] badSnackPrefabs;

    [Header("Spawn Area & Timing")]
    public float xRange = 6f;
    public float zRange = 3f;
    public float spawnHeight = 8f;
    public float spawnInterval = 1.5f;
    public float minSpawnInterval = 0.45f;
    public float difficultyRampRate = 0.015f;
    [Range(0f, 1f)] public float hazardChance = 0.25f;

    [Header("Player Stats")]
    public int score = 0;
    public int lives = 3;

    public bool IsGameOver { get; private set; }

    private float spawnTimer;
    private float elapsedTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (IsGameOver) return;

        elapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        float currentInterval = Mathf.Max(
            minSpawnInterval,
            spawnInterval - (elapsedTime * difficultyRampRate)
        );

        if (spawnTimer >= currentInterval)
        {
            SpawnSnack();
            spawnTimer = 0f;
        }
    }

    private void SpawnSnack()
    {
        float randomX = Random.Range(-xRange, xRange);
        float randomZ = Random.Range(-zRange, zRange);
        Vector3 spawnPos = new Vector3(randomX, spawnHeight, randomZ);

        bool spawnHazard = Random.value < hazardChance;
        GameObject prefabToSpawn;

        if (spawnHazard && badSnackPrefabs != null && badSnackPrefabs.Length > 0)
        {
            prefabToSpawn = badSnackPrefabs[Random.Range(0, badSnackPrefabs.Length)];
        }
        else if (goodSnackPrefabs != null && goodSnackPrefabs.Length > 0)
        {
            prefabToSpawn = goodSnackPrefabs[Random.Range(0, goodSnackPrefabs.Length)];
        }
        else
        {
            return;
        }

        GameObject spawned = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        Snack3D snack = spawned.GetComponent<Snack3D>();
        if (snack != null)
        {
            float speedBoost = 1f + Mathf.Min(elapsedTime * 0.02f, 1.2f);
            snack.fallSpeed *= speedBoost;
        }
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;

        score += amount;
        Debug.Log("Score: " + score);
    }

    public void LoseLife()
    {
        if (IsGameOver) return;

        lives--;
        Debug.Log("Lives remaining: " + lives);

        if (lives <= 0)
        {
            lives = 0;
            GameOver();
        }
    }

    private void GameOver()
{
    IsGameOver = true;
    Debug.Log("Game Over!");
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
}

