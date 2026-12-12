using UnityEngine;
using UnityEngine.XR;

public class Enemy_Movement : MonoBehaviour
{

    public float attackRange = 2;
    private int FacingDirection = -1;
    public float speed;
    public float attackCooldown = 2;
    public float playerDectectRange = 5 ;
    private float attackCooldownTimer;

    public LayerMask playerLayer;
    public Transform detectionPoint;
    private EnemyState enemyState, newState;


    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ChangeState(EnemyState.Idle);
    }

    // Update is called once per frame
    void Update()
    {
        if (enemyState != EnemyState.Knockback)
        {


            CheckForPlayer();

            if (attackCooldownTimer > 0)
            {
                attackCooldownTimer -= Time.deltaTime;
            }
            if (enemyState == EnemyState.Chasing)
            {
                Chase();
            }
            else if (enemyState == EnemyState.Attacking)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    void Chase()
    {
       

        if (player.position.x > transform.position.x && FacingDirection == -1 ||
            player.position.x < transform.position.x && FacingDirection == 1)
        {
            Flip();
        }
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }


    void Flip()
    {
        FacingDirection *= -1;

        transform.localScale = new Vector3(
            transform.localScale.x * -1,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            detectionPoint.position,
            playerDectectRange,
            playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform;


            if (Vector2.Distance(transform.position, player.transform.position) <= attackRange &&
                attackCooldownTimer <= 0)
            {
                attackCooldownTimer = attackCooldown;
                ChangeState(EnemyState.Attacking);
            }

            else if(Vector2.Distance(transform.position,player.position)> attackRange &&
                enemyState != EnemyState.Attacking )
            {
                ChangeState(EnemyState.Chasing);
            }
            
        }

        else
        {
            rb.linearVelocity = Vector2.zero;

            ChangeState(EnemyState.Idle);
        }
        
        
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if ((collision.gameObject.tag == "Player"))
        {

            ChangeState(EnemyState.Idle);
        }
    }

    public void ChangeState(EnemyState newState)
    {
        if (enemyState == EnemyState.Idle) anim.SetBool("isIdle", false);
        else if (enemyState == EnemyState.Chasing) anim.SetBool("isChasing", false);
        else if (enemyState == EnemyState.Attacking) anim.SetBool("isAttacking", false);

        enemyState = newState;

        if (enemyState == EnemyState.Idle) anim.SetBool("isIdle", true);
        else if (enemyState == EnemyState.Chasing) anim.SetBool("isChasing", true);
        else if (enemyState == EnemyState.Attacking) anim.SetBool("isAttacking", true);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(detectionPoint.position, playerDectectRange);
    }
}


public enum EnemyState
{
    Idle,      // Đứng yên
    Chasing,   // Đuổi theo người chơi
    Attacking,  // Đang tấn công
    Knockback
}