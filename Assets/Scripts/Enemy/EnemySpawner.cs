using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;
    public float spawnInterval = 2f;
    public float spawnOffset = 2f; // spawn ngoài màn hình một chút

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        if (player == null) return;

        Camera cam = Camera.main;
        Vector3 spawnPos = Vector3.zero;

        int side = Random.Range(0, 4); // 0=trái,1=phải,2=dưới,3=trên
        switch (side)
        {
            case 0: // trái
                spawnPos = cam.ViewportToWorldPoint(new Vector3(0, Random.value, cam.nearClipPlane));
                spawnPos.x -= spawnOffset;
                break;
            case 1: // phải
                spawnPos = cam.ViewportToWorldPoint(new Vector3(1, Random.value, cam.nearClipPlane));
                spawnPos.x += spawnOffset;
                break;
            case 2: // dưới
                spawnPos = cam.ViewportToWorldPoint(new Vector3(Random.value, 0, cam.nearClipPlane));
                spawnPos.y -= spawnOffset;
                break;
            case 3: // trên
                spawnPos = cam.ViewportToWorldPoint(new Vector3(Random.value, 1, cam.nearClipPlane));
                spawnPos.y += spawnOffset;
                break;
        }
        spawnPos.z = 0f;

        GameObject enemyObj = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        // chọn loại enemy
        int type = Random.Range(0, 3);
        Enemy enemy = enemyObj.GetComponent<Enemy>();

        switch (type)
        {
            case 0: // nhỏ
                enemy.Init(speed: 4f, damage: 5, health: 30, player: player);
                break;
            case 1: // vừa
                enemy.Init(speed: 2.5f, damage: 10, health: 60, player: player);
                break;
            case 2: // lớn
                enemy.Init(speed: 1.5f, damage: 20, health: 120, player: player);
                break;
        }
    }
}
