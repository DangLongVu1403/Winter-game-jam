using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public int damage;
    public int health;

    private Transform player;
    private EnemySpawner spawner;

    [Header("Effect khi chết")]
    public GameObject deathEffectPrefab;

    [Header("Đồ rơi khi chết")]
    public GameObject objectMagazinePrefab;   // prefab đạn (magazine)
    public GameObject objectGunPrefab;        // prefab chứa SpriteRenderer để làm súng rơi
    public Sprite rifle;
    public Sprite shotgun;
    public Sprite pistol;

    public void Init(float speed, int damage, int health, Transform player, EnemySpawner spawner)
    {
        this.speed = speed;
        this.damage = damage;
        this.health = health;
        this.player = player;
        this.spawner = spawner;
    }

    private void Awake()
    {
        transform.localScale = new Vector3(0.3f, 0.3f, 1);
    }

    void Update()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0)
        {
            Vector3 position = transform.position;

            // Spawn effect khi enemy die
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, position, Quaternion.identity);
            }

            int i = Random.Range(0, 3);
            if(i==0)
            {
                DropBulletItem(position);
            }
            else if(i==1) 
            {
                DropGunItem(position);
            }

            spawner.ReturnToPool(gameObject);
        }
    }

    void DropGunItem(Vector3 position)
    {
        // 50% cơ hội rơi item
        if (Random.value < 0.35f)
        {
            GameObject gun = Instantiate(objectGunPrefab, position, Quaternion.identity);
            // Random loại súng
            int gunType = Random.Range(0, 3);
            SpriteRenderer sr = gun.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                switch (gunType)
                {
                    case 0: sr.sprite = pistol; break;
                    case 1: sr.sprite = rifle; break;
                    case 2: sr.sprite = shotgun; break;
                }
            }
        }
    }

    void DropBulletItem(Vector3 position)
    {
        // Luôn rơi đạn
        Instantiate(objectMagazinePrefab, position, Quaternion.identity);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            if (playerController != null)
            {
                playerController.Takedamage(damage);
            }
        }
    }
}
