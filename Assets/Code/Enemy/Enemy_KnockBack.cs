using System.Collections;
using UnityEngine;

public class Enemy_KnockBack : MonoBehaviour
{
    private Rigidbody2D rb;
    private Enemy_Movement enemy_Movement;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemy_Movement = GetComponent<Enemy_Movement>();
    }

    public void Knockback(
        Transform forceTransform,
        float knockbackForce,
        float knockbackTime,
        float stunTime)
    {
        StopAllCoroutines();

        enemy_Movement.ChangeState(EnemyState.Knockback);

        Vector2 direction =
            ((Vector2)transform.position - (Vector2)forceTransform.position).normalized;

        rb.linearVelocity = direction * knockbackForce;

        StartCoroutine(StunTimer(knockbackTime, stunTime));

        Debug.Log("Knockback applied.");
    }

    IEnumerator StunTimer(float knockbackTime, float stunTime)
    {
        // Thời gian bị đẩy lùi
        yield return new WaitForSeconds(knockbackTime);

        // Dừng chuyển động
        rb.linearVelocity = Vector2.zero;

        // Thời gian choáng
        yield return new WaitForSeconds(stunTime);

        // Quay lại trạng thái bình thường
        enemy_Movement.ChangeState(EnemyState.Idle);
    }
}