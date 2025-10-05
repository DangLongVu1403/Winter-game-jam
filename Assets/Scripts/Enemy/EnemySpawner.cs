using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class EnemyWave
{
    public int enemyCount = 5;       
    public float spawnInterval = 1f;
    public float waveDelay = 3f;     
}

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnOffset = 2f;

    [Header("Wave Settings")]
    public EnemyWave[] waves;
    private int currentWave = 0;

    [Header("Pooling Settings")]
    public int poolSize = 30;
    private Queue<GameObject> enemyPool = new Queue<GameObject>();

    void Start()
    {
        // Tạo sẵn enemy pool
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(enemyPrefab);
            obj.SetActive(false);
            enemyPool.Enqueue(obj);
        }

        StartCoroutine(SpawnWaves());
    }

    IEnumerator SpawnWaves()
    {
        while (currentWave < waves.Length)
        {
            EnemyWave wave = waves[currentWave];

            for (int i = 0; i < wave.enemyCount; i++)
            {
                SpawnEnemyFromPool();
                yield return new WaitForSeconds(wave.spawnInterval);
            }

            currentWave++;
            yield return new WaitForSeconds(wave.waveDelay);
        }
    }

    void SpawnEnemyFromPool()
    {
        if (player == null) return;
        if (enemyPool.Count == 0) return; // hết pool thì thôi

        GameObject enemyObj = enemyPool.Dequeue();
        enemyObj.SetActive(true);

        // chọn vị trí spawn
        Camera cam = Camera.main;
        Vector3 spawnPos = Vector3.zero;

        int side = Random.Range(0, 4);
        switch (side)
        {
            case 0: spawnPos = cam.ViewportToWorldPoint(new Vector3(0, Random.value, cam.nearClipPlane)); spawnPos.x -= spawnOffset; break;
            case 1: spawnPos = cam.ViewportToWorldPoint(new Vector3(1, Random.value, cam.nearClipPlane)); spawnPos.x += spawnOffset; break;
            case 2: spawnPos = cam.ViewportToWorldPoint(new Vector3(Random.value, 0, cam.nearClipPlane)); spawnPos.y -= spawnOffset; break;
            case 3: spawnPos = cam.ViewportToWorldPoint(new Vector3(Random.value, 1, cam.nearClipPlane)); spawnPos.y += spawnOffset; break;
        }
        spawnPos.z = 0f;
        enemyObj.transform.position = spawnPos;

        // chọn loại enemy
        int type = Random.Range(0, 3);
        Enemy enemy = enemyObj.GetComponent<Enemy>();

        switch (type)
        {
            case 0: enemy.Init(speed: 2f, damage: 2, health: 30, player: player, spawner: this); break;
            case 1: enemy.Init(speed: 1f, damage: 4, health: 60, player: player, spawner: this); break;
            case 2: enemy.Init(speed: 0.5f, damage: 6, health: 90, player: player, spawner: this); break;
        }
    }

    // Hàm trả enemy về pool
    public void ReturnToPool(GameObject enemyObj)
    {
        enemyObj.SetActive(false);
        enemyPool.Enqueue(enemyObj);
    }
}
