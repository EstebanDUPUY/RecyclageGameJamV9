using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    // The public variables will be visible in the Unity Inspector.
    public float gameDuration = 60f; // The total time for the game in seconds
    public int score = 0; // The player's score

    // Reference to the UI Text component to display the score.
    public TextMeshProUGUI scoreText;
    // Reference to the UI Text component to display the timer.
    public TextMeshProUGUI timerText;

    private bool gameEnded = false;
    private float timeRemaining;

    void Awake()
    {
        // Prevents this GameObject from being destroyed when a new scene is loaded.
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        // Ensure the game starts at a normal speed (1 is the normal speed).
        Time.timeScale = 1;

        // Set the timer to the specified duration at the start of the game.
        timeRemaining = gameDuration;
        UpdateScoreDisplay();
        UpdateTimerDisplay();
    }

    void Update()
    {
        // Only update the timer if the game has not ended.
        if (!gameEnded)
        {
            // Decrease the time remaining.
            timeRemaining -= Time.deltaTime;

            // Check if the timer has run out.
            if (timeRemaining <= 0)
            {
                // Ensure the time displayed is exactly 0.
                timeRemaining = 0;
                gameEnded = true;
                EndGame();
            }

            // Always update the display, even when the timer is at 0.
            UpdateTimerDisplay();
        }
    }

    // This public method can be called from other scripts to increase the score.
    public void IncreaseScore()
    {
        score++;
        UpdateScoreDisplay();
    }

    // A private method to update the UI Text component.
    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    // A new private method to update the timer display.
    private void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            // Format the time to show minutes and seconds.
            float minutes = Mathf.FloorToInt(timeRemaining / 60);
            float seconds = Mathf.FloorToInt(timeRemaining % 60);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    private void EndGame()
    {
        Debug.Log("Game Over! Your final score is: " + score);
        // Freeze the game by setting the time scale to 0.
        Time.timeScale = 0;
    }
}