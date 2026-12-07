using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CountdownTimer : MonoBehaviour
{
    [Header("Timer Settings")]
    public float defaultTime = 60f;
    private float timeRemaining;
    public bool timerIsRunning = false;

    public float shakeStrength = 5f;
    private Vector2 originalTextPos;

    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public GameObject GameOverPanel;

    private GuardBehaviour[] guards;

    private void Start()
    {
        guards = FindObjectsByType<GuardBehaviour>();

       

        timeRemaining = defaultTime + UpgradeData.BonusTime;
        timerIsRunning = true;
        DisplayTime(timeRemaining);
    }

    private void Update()
    {
        LowTime();
        if (timeRemaining >= 30f)
        {
            timerText.color = Color.white;
        }
        if (timerIsRunning)
        {
            if (timeRemaining > 0)
            {
                timeRemaining -= Time.deltaTime;
                timeRemaining = Mathf.Max(0f, timeRemaining);
                DisplayTime(timeRemaining);
            }
            else
            {
                Debug.Log("You Got Caught");
                timeRemaining = 0;
                timerIsRunning = false;
                AlertAllGuards();
            }
        }

        
    }
    void DisplayTime(float timeToDisplay)
    {
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);

        timerText.text = string.Format("{0:00} : {1:00}", minutes, seconds);
    }

    public void AddTime(float extraTime)
    {
        timeRemaining += extraTime;
        DisplayTime(timeRemaining);
    }

    public void LowTime()
    {
        if (timeRemaining < 30)
        {
            timerText.color = Color.red;
           float offsetX = Random.Range(-shakeStrength, shakeStrength);
            float offsetY = Random.Range(-shakeStrength,shakeStrength);
            timerText.rectTransform.anchoredPosition = originalTextPos + new Vector2(offsetX, offsetY);
        }
    }

    void AlertAllGuards()
    {
        foreach (GuardBehaviour guard in guards)
        {
			guard.finalChase = PlayerShift.Instance.transform;
            // Debug.Log("Booty");
        }
            
    }
   /* void TriggerGameOver()
    {
        GameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
   */
   public void ResetTimer()
    {
        defaultTime = 60f + ((Exit_Level.currentLevel - 1) / 5) * 30f;
        timeRemaining = defaultTime + UpgradeData.BonusTime;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}