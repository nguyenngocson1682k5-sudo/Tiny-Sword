using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputAction MoveAction;
    public InputAction AttackAction;
    public InputAction ShootAction;
    public InputAction StatsAction;

    public Animator animator;
    public StatsUI statsUI;

    public GameObject statsPanel;

    private Rigidbody2D rb;
    private Vector2 move;

    public Player_Combat playerCombat;
    public Player_Bow bow;

    private bool isKnockedBack;

    void Start()
    {
        MoveAction.Enable();
        AttackAction.Enable();
        StatsAction.Enable();
        ShootAction.Enable();

        rb = GetComponent<Rigidbody2D>();

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    void Update()
    {
        if (!isKnockedBack)
        {
            move = MoveAction.ReadValue<Vector2>();

            if ((move.x > 0 && transform.localScale.x < 0) ||
                (move.x < 0 && transform.localScale.x > 0))
            {
                Flip();
            }
        }

        if (animator != null)
        {
            animator.SetBool("IsTrue", move != Vector2.zero);
        }

        if (!isKnockedBack &&
            AttackAction.WasPressedThisFrame() &&
            playerCombat != null)
        {
            playerCombat.Attack();
        }

        if (StatsAction.WasPressedThisFrame() && statsUI != null)
        {
            statsUI.ToggleStats();
        }

        if (!isKnockedBack &&
            ShootAction.WasPressedThisFrame() &&
            bow != null)
        {
            if (move != Vector2.zero)
            {
                bow.SetDirection(move);
            }

            bow.Shoot();
        }
    }

    void FixedUpdate()
    {
        if (!isKnockedBack)
        {
            rb.linearVelocity = move * StatsManager.Instance.speed;
        }
    }

    void Flip()
    {
        transform.localScale = new Vector3(
            -transform.localScale.x,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    public void Knockback(Transform enemy, float force, float stunTime)
    {
        if (!gameObject.activeInHierarchy)
            return;

        StopAllCoroutines();

        isKnockedBack = true;

        Vector2 direction =
            ((Vector2)transform.position - (Vector2)enemy.position).normalized;

        rb.linearVelocity = direction * force;

        StartCoroutine(KnockbackCounter(stunTime));
    }

    IEnumerator KnockbackCounter(float stunTime)
    {
        yield return new WaitForSeconds(stunTime);

        rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    private void OnDisable()
    {
        MoveAction.Disable();
        AttackAction.Disable();
        StatsAction.Disable();
        ShootAction.Disable();
    }
}