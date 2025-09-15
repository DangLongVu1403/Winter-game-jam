using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public int damage;
    public int health;

    private Transform player;

    public void Init(float speed, int damage, int health, Transform player)
    {
        this.speed = speed;
        this.damage = damage;
        this.health = health;
        this.player = player;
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
            Destroy(gameObject);
        }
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
