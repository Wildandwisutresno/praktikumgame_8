using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Bullet : MonoBehaviour
{
    public float speed = 15f;
    public int damage = 20;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
    }

    void Start()
    {
        // auto destroy setelah 3 detik
        Destroy(gameObject, 3f);
    }

    public void SetDirection(Vector2 dir)
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>() ?? gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }

        rb.velocity = dir.normalized * speed;

        // rotate bullet ngikut arah
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // kena musuh
        if (other.CompareTag("Enemy"))
        {
            mush enemy = other.GetComponent<mush>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
        }

        // kena obstacle
        if (other.CompareTag("obstacle"))
        {
            Destroy(gameObject);
        }
    }
}