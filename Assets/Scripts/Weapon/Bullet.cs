using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private int damage = 35;

    private Vector2 direction;
    private Rigidbody2D rb;
    private Vector2 lastPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; 
    }

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifeTime);
    }

    void Start()
    {
        lastPos = rb.position;
        rb.velocity = direction * speed;
    }

    void FixedUpdate()
    {
        Vector2 currentPos = rb.position;

        // Backup chống xuyên
        RaycastHit2D hit = Physics2D.Linecast(lastPos, currentPos, LayerMask.GetMask("Enemy"));
        if (hit.collider != null)
        {
            Debug.Log("Enemy hit (Raycast)!");
            Destroy(gameObject);
        }

        lastPos = currentPos;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Enemy enemy = collision.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
