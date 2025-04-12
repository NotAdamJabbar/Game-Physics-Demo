using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public float startingTime = 120f; // 2 minutes
    private float currentTime;

    public TMP_Text timerText;


    void Update()
    {
        if (PlayerManager.Instance.state != PlayerManager.PlayerState.Playing) return;

        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            if (currentTime < 0f) 
            {
                currentTime = 0f;
            UpdateTimerDisplay();
            PlayerManager.Instance.KillPlayer();
            }
        }
    }

    void UpdateTimerDisplay()
    {
        if (timerText == null) return;

        int minutes = Mathf.FloorToInt(currentTime / 60f);
        int seconds = Mathf.FloorToInt(currentTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }
}
