using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject mainMenuUI, gameUI, deadUI, winUI;
    public TMP_Text countdownText;

    public float countdownTime = 3f;

    private void Awake()
    {
        Instance = this;
    }

    public void StartGame()
    {
        mainMenuUI.SetActive(false);
        PlayerManager.Instance.anim.SetTrigger("Start");
        StartCoroutine(CountdownAndStart());
    }

    private IEnumerator CountdownAndStart()
{
    float timeLeft = countdownTime;

    while (timeLeft > 0f)
    {
        if (countdownText != null)
            countdownText.text = Mathf.Ceil(timeLeft).ToString();

        timeLeft -= Time.deltaTime;
        yield return null;
    }

    if (countdownText != null)
        countdownText.text = "";
    if(timeLeft<=0)
    PlayerManager.Instance.StartGame();
    gameUI.SetActive(true);
}

    public void RestartGame(float delay)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        //StartCoroutine(RestartAfterDelay(delay));
    }

    private IEnumerator RestartAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void FadeInDeadUI(float duration = 1f)
{
    StartCoroutine(FadeInUI(deadUI, duration));
}

private IEnumerator FadeInUI(GameObject uiObject, float duration)
{
    CanvasGroup canvasGroup = uiObject.GetComponent<CanvasGroup>();
    if (canvasGroup == null)
    {
        canvasGroup = uiObject.AddComponent<CanvasGroup>();
    }

    uiObject.SetActive(true);
    canvasGroup.alpha = 0f;
    canvasGroup.interactable = false;
    canvasGroup.blocksRaycasts = false;

    float elapsed = 0f;

    while (elapsed < duration)
    {
        elapsed += Time.deltaTime;
        canvasGroup.alpha = Mathf.Clamp01(elapsed / duration);
        yield return null;
    }

    canvasGroup.alpha = 1f;
    canvasGroup.interactable = true;
    canvasGroup.blocksRaycasts = true;
}
}
