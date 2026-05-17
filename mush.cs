using UnityEngine;

public class mush : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    public float chaseRadius = 5f;
    public float leaveRadius = 9f;

    private Transform targetPatrol;
    private Transform player;
    private bool isChasing = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Rigidbody2D rb;

    private int rayCount = 16;
    private float rayLength = 1.2f;
    private float castRadius = 0.3f; // sesuaikan dengan ukuran collider mush
    private LayerMask obstacleLayer;

        [Header("Health")]
    public int maxHP = 100;
    private int currentHP;
    void Start()
    {

            currentHP = maxHP;

            rb = GetComponent<Rigidbody2D>();
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.drag = 8f;

        // PENTING: exclude layer "mush" dan "Player" dari raycast
        // Hanya detect layer "obstacle" saja
        obstacleLayer = LayerMask.GetMask("obstacle");

        if (obstacleLayer == 0)
            Debug.LogWarning("Layer 'obstacle' tidak ditemukan! Set layer tilemap obstacle ke 'obstacle'");

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) originalColor = spriteRenderer.color;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p == null) p = GameObject.Find("player");
        if (p != null) player = p.transform;
        else Debug.LogError("Player tidak ditemukan!");

        if (pointA != null && pointB != null) targetPatrol = pointB;
        else Debug.LogError("PointA/PointB belum di-assign!");
    }

    void FixedUpdate()
    {
        if (player == null || pointA == null || pointB == null) return;

        float jarak = Vector2.Distance(transform.position, player.position);
        if (!isChasing && jarak < chaseRadius) isChasing = true;
        else if (isChasing && jarak > leaveRadius) isChasing = false;

        if (spriteRenderer != null)
            spriteRenderer.color = isChasing ? Color.red : originalColor;

        Vector2 targetPos;
        if (isChasing)
        {
            targetPos = player.position;
        }
        else
        {
            if (Vector2.Distance(transform.position, targetPatrol.position) < 0.3f)
                targetPatrol = targetPatrol == pointA ? pointB : pointA;
            targetPos = targetPatrol.position;
        }

        Vector2 moveDir = GetContextSteeringDirection(targetPos);

        // Pakai velocity supaya physics collision tetap aktif
        rb.velocity = moveDir * speed;

        if (moveDir.x != 0 && spriteRenderer != null)
            spriteRenderer.flipX = moveDir.x < 0;
    }

    Vector2 GetContextSteeringDirection(Vector2 targetPos)
    {
        Vector2 origin = rb.position;
        Vector2 toTarget = (targetPos - origin).normalized;

        float[] interest = new float[rayCount];
        float[] danger   = new float[rayCount];

        for (int i = 0; i < rayCount; i++)
        {
            float angle = i * (360f / rayCount);
            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.right;

            interest[i] = Mathf.Max(0, Vector2.Dot(dir, toTarget));

            // CircleCast lebih akurat untuk body yang punya lebar
            RaycastHit2D hit = Physics2D.CircleCast(
                origin, castRadius, dir, rayLength, obstacleLayer
            );

            if (hit.collider != null)
                danger[i] = 1f - (hit.distance / rayLength);

            Debug.DrawRay(origin, dir * rayLength,
                danger[i] > 0.1f ? Color.red : Color.green);
        }

        Vector2 bestDir = Vector2.zero;
        float bestScore = float.MinValue;

        for (int i = 0; i < rayCount; i++)
        {
            float score = danger[i] > 0.3f ? -danger[i] : interest[i] - danger[i];
            if (score > bestScore)
            {
                bestScore = score;
                float angle = i * (360f / rayCount);
                bestDir = Quaternion.Euler(0, 0, angle) * Vector2.right;
            }
        }

        return bestDir == Vector2.zero ? toTarget : bestDir;
    }

    public void TakeDamage(int dmg)
    {
        currentHP -= dmg;

        Debug.Log("Mush kena damage: " + dmg);

        // efek kena hit
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.white;
        }

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}