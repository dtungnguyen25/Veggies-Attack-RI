using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startPanel;
    public GameObject gamePanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public EnemySpawner enemySpawner;

    [Header("UI Elements")]
    public TMP_Text timerText;
    public float surviveTime = 90f; // 1 minute 30 seconds

    [Header("Player")]
    public PlayerHealth playerHealth;

    private float currentTime;
    private bool isGameActive = false;

    void Start()
    {
        ShowStartMenu();
        CursorLocker.UnlockCursor(); // 🟢 Make sure mouse is free at start
    }

    void Update()
    {
        if (isGameActive)
        {
            HandleTimer();
            CheckVictory();
        }
    }

    public void StartGame()
    {
        Debug.Log("Play button pressed!");
        // Reset everything
        currentTime = surviveTime;
        isGameActive = true;

        startPanel.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        gamePanel.SetActive(true);

        CursorLocker.LockCursor(); // 🟢 Lock when game starts

        if (enemySpawner != null)
            enemySpawner.StartSpawning();

        // Reset player health
        if (playerHealth != null)
        {
            playerHealth.currentHealth = playerHealth.maxHealth;
        }
    }

    private void HandleTimer()
    {
        currentTime -= Time.deltaTime;
        currentTime = Mathf.Max(currentTime, 0);

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    private void CheckVictory()
    {
        if (currentTime <= 0)
        {
            WinGame();
        }
    }

    public void LoseGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        gamePanel.SetActive(false);
        losePanel.SetActive(true);

        CursorLocker.UnlockCursor(); // 🟢 Unlock when game ends

        if (enemySpawner != null)
            enemySpawner.StopSpawning();
    }

    private void WinGame()
    {
        isGameActive = false;
        gamePanel.SetActive(false);
        winPanel.SetActive(true);

        CursorLocker.UnlockCursor(); // 🟢 Unlock when game ends

        if (enemySpawner != null)
            enemySpawner.StopSpawning();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void ShowStartMenu()
    {
        startPanel.SetActive(true);
        gamePanel.SetActive(false);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }
}
