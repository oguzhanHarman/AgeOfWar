using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawning Settings")]
    public Transform spawnPoint;
    
    // Zorluğa göre bekleme süreleri
    private float minSpawnDelay = 3f;
    private float maxSpawnDelay = 7f;

    private float nextSpawnTime;

    void Start()
    {
        SetNextSpawnTime();
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            SetNextSpawnTime();
        }
    }

    // Yapay Zeka Mantığı: Seçilen zorluk seviyesine göre asker üretim bekleme süreleri dinamik olarak değişir
    void SetNextSpawnTime()
    {
        if (GameManager.Instance != null)
        {
            switch (GameManager.Instance.botDifficulty)
            {
                case Difficulty.Easy:
                    minSpawnDelay = 4.5f; maxSpawnDelay = 8f;
                    break;
                case Difficulty.Normal:
                    minSpawnDelay = 2.8f; maxSpawnDelay = 5.5f;
                    break;
                case Difficulty.Hard:
                    minSpawnDelay = 1.6f; maxSpawnDelay = 3.4f;
                    break;
            }
        }
        
        float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
        nextSpawnTime = Time.time + delay;
    }

    void SpawnEnemy()
    {
        if (GameManager.Instance != null && spawnPoint != null)
        {
            GameObject prefabToSpawn = GameManager.Instance.cavemanPrefab;
            bool spawnCavalry = false;
            
            float archerChance = 0.2f;
            float cavalryChance = 0f;

            switch (GameManager.Instance.botDifficulty)
            {
                case Difficulty.Easy:
                    archerChance = 0.25f;
                    cavalryChance = 0.25f;
                    break;
                case Difficulty.Normal:
                    archerChance = 0.35f;
                    cavalryChance = 0.35f;
                    break;
                case Difficulty.Hard:
                    archerChance = 0.4f;
                    cavalryChance = 0.5f;
                    break;
            }

            float rand = Random.value;
            if (rand < cavalryChance)
            {
                spawnCavalry = true;
            }
            else if (rand < cavalryChance + archerChance && GameManager.Instance.archerPrefab != null)
            {
                prefabToSpawn = GameManager.Instance.archerPrefab;
            }

            if (prefabToSpawn != null)
            {
                Vector3 spawnPos = GameManager.Instance.enemyBase != null ? GameManager.Instance.enemyBase.transform.position + new Vector3(-2.2f, -0.5f, -1f) : spawnPoint.position;

                GameObject newUnit = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
                if (spawnCavalry)
                {
                    newUnit.name = "EnemyCavalryUnit";
                }
                Unit unitScript = newUnit.GetComponent<Unit>();
                if (unitScript != null)
                {
                    unitScript.isPlayerUnit = false;
                }
            }
        }
    }
}
