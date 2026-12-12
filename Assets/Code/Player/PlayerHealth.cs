using System.Collections;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public TMP_Text healthText;
    public Animator healthTextAnim;

    private void Start()
    {
        UpdateUI();
    }

    public void ChangeHealth(int amount)
    {
        // Thay đổi máu
        StatsManager.Instance.currentHealth += amount;

        // Giới hạn máu trong khoảng từ 0 đến maxHealth
        StatsManager.Instance.currentHealth = Mathf.Clamp(
            StatsManager.Instance.currentHealth,
            0,
            StatsManager.Instance.maxHealth
        );

        UpdateUI();
        healthTextAnim.Play("TextUpdate");

        // Kiểm tra cái chết
        if (StatsManager.Instance.currentHealth <= 0)
        {
            gameObject.SetActive(false);
        }
    }

    // Hàm kiểm tra máu đã đầy chưa (dùng cho các script nhặt vật phẩm)
    public bool IsFullHealth()
    {
        return StatsManager.Instance.currentHealth >= StatsManager.Instance.maxHealth;
    }

    private void UpdateUI()
    {
        healthText.text = "HP : " +
            StatsManager.Instance.currentHealth + " / " +
            StatsManager.Instance.maxHealth;
    }
}