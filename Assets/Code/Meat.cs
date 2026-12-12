using UnityEngine;

public class Meat : MonoBehaviour
{
    public int healAmount = 2;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth =
                collision.GetComponent<PlayerHealth>();

            if (playerHealth != null)
            {
                playerHealth.ChangeHealth(healAmount);
            }

            Destroy(gameObject);
        }
    }
}