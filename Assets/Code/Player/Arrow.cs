using UnityEngine;

public class Arrow : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Movement")]
    public Vector2 direction = Vector2.right;
    public float speed = 10f;
    public float lifeSpawn = 2f;

    [Header("Damage")]
    public int damage;
    public float stunTime;
    public float knockbackTime;
    public float knockbackForce;

    [Header("Layers")]
    public LayerMask enemyLayer;
    public LayerMask obstacleLayer;

    [Header("Visual")]
    public SpriteRenderer sr;
    public Sprite buriedSprite;

    private Collider2D col;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    void Start()
    {
        direction = direction.normalized;

        rb.linearVelocity = direction * speed;

        RotateArrow();

        Destroy(gameObject, lifeSpawn);
    }

    private void RotateArrow()
    {
        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((enemyLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            Enemy_Health health =
                collision.gameObject.GetComponent<Enemy_Health>();

            if (health != null)
            {
                health.ChangeHealth(-damage);
            }

            Enemy_KnockBack knockback =
                collision.gameObject.GetComponent<Enemy_KnockBack>();

            if (knockback != null)
            {
                knockback.Knockback(
                    transform,
                    knockbackForce,
                    knockbackTime,
                    stunTime
                );
            }

            AttachToTarget(collision.transform);
        }
        else if ((obstacleLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            AttachToTarget(collision.transform);
        }
    }

    private void AttachToTarget(Transform target)
    {
        if (buriedSprite != null)
        {
            sr.sprite = buriedSprite;
        }

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (col != null)
        {
            col.enabled = false;
        }

        transform.SetParent(target);
    }
}