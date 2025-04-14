using TMPro;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    public float startingTime = 120f; // 2 minutes
    private float currentTime;

    public TMP_Text timerText;

    void Start()
    {
        currentTime = startingTime;
    }

    void Update()
    {
        if (PlayerManager.Instance.state == PlayerManager.PlayerState.Playing){
            
        if (currentTime > 0f)
        {
            currentTime -= Time.deltaTime;
            UpdateTimerDisplay();
            if (currentTime < 0f) 
            {
                currentTime = 0f;
            PlayerManager.Instance.KillPlayer();
            }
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
