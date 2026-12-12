using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public GameObject[] statsSlots;
    public CanvasGroup statsCanvas;

    private bool statsOpen = false;

    private void Start()
    {
        UpdateAllStats();

        statsCanvas.alpha = 0;
        statsCanvas.interactable = false;
        statsCanvas.blocksRaycasts = false;
    }

    public void ToggleStats()
    {
        statsOpen = !statsOpen;

        if (statsOpen)
        {
            Time.timeScale = 0f;   // ❗ PAUSE GAME
            statsCanvas.alpha = 1;
            UpdateAllStats();
        }
        else
        {
            Time.timeScale = 1f;   // ❗ RESUME GAME
            statsCanvas.alpha = 0;
            UpdateAllStats();
        }

        statsCanvas.interactable = statsOpen;
        statsCanvas.blocksRaycasts = statsOpen;

        if (statsOpen)
        {
            UpdateAllStats();
        }
    }

    public void UpdateDamage()
    {
        statsSlots[0].GetComponentInChildren<TMP_Text>().text =
            "Damage : " + StatsManager.Instance.damage;
    }

    public void UpdateSpeed()
    {
        statsSlots[1].GetComponentInChildren<TMP_Text>().text =
            "Speed : " + StatsManager.Instance.speed;
    }

    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
    }
}