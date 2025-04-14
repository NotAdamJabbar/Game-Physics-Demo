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

    [SerializeField] float countdownTime = 3f;

    [SerializeField] private TMP_Text messageText;
    [SerializeField] private float fadeDuration = 2f;

    private Coroutine messageCoroutine;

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
    }
    
    public void FadeInDeadUI(float duration = 1f)
{
    StartCoroutine(FadeInUI(deadUI, duration));
}

    public void FadeInWinUI(float duration = 1f)
{
    StartCoroutine(FadeInUI(winUI, duration));
}

    public void QuitGame()
    {
        Application.Quit();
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
public void ShowMessage(string message)
    {
        if (messageCoroutine != null) StopCoroutine(messageCoroutine);
        messageCoroutine = StartCoroutine(FadeMessage(message));
    }

    private IEnumerator FadeMessage(string message)
    {
        messageText.text = message;
        Color originalColor = messageText.color;
        originalColor.a = 1f;
        messageText.color = originalColor;

        yield return new WaitForSeconds(1f);

        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            messageText.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            yield return null;
        }

        messageText.text = "";
    }
}
