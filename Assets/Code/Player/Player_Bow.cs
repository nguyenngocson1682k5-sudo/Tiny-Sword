using UnityEngine;

public class Player_Bow : MonoBehaviour
{
    [Header("Bow Settings")]
    public Transform launchPoint;
    public GameObject arrowPrefab;

    [Header("Cooldown")]
    public float shootCooldown = 0.5f;
    private float shootTimer;

    [Header("Animation")]
    public Animator anim;

    private Vector2 aimDirection = Vector2.right;

    private void Update()
    {
        if (shootTimer > 0)
        {
            shootTimer -= Time.deltaTime;
        }

        if (anim != null)
        {
            anim.SetFloat("aimX", aimDirection.x);
            anim.SetFloat("aimY", aimDirection.y);
        }
    }

    public void SetDirection(Vector2 dir)
    {
        if (dir != Vector2.zero)
        {
            aimDirection = dir.normalized;
        }
    }

    public void Shoot()
    {
        if (shootTimer > 0)
            return;

        shootTimer = shootCooldown;

        if (anim != null)
        {
            anim.SetTrigger("isShooting");
        }

        if (arrowPrefab == null || launchPoint == null)
            return;

        GameObject arrow = Instantiate(
            arrowPrefab,
            launchPoint.position,
            Quaternion.identity
        );

        Arrow a = arrow.GetComponent<Arrow>();

        if (a != null)
        {
            a.direction = aimDirection;
        }
    }

    private void OnEnable()
    {
        if (anim != null)
        {
            anim.SetLayerWeight(0, 0);
            anim.SetLayerWeight(1, 1);
        }
    }

    private void OnDisable()
    {
        if (anim != null)
        {
            anim.SetLayerWeight(0, 1);
            anim.SetLayerWeight(1, 0);
        }
    }
}