
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinishLine : MonoBehaviour
{
    public TMP_Text levelCompleteText;
    public GameObject nextLevelButton;
    public GameObject victoryPanel;
    public TimerManager timerManager;

    private bool levelFinished = false;

    void Start()
    {
        if (levelCompleteText != null)
            levelCompleteText.gameObject.SetActive(false);

        if (nextLevelButton != null)
            nextLevelButton.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (levelFinished) return;

        if (collision.CompareTag("Player"))
        {
            levelFinished = true;

            if (timerManager != null)
                timerManager.StopTimer();

            string currentScene =
                SceneManager.GetActiveScene().name;

            // Get the current level number
            string levelString = currentScene.Replace("Level", "");

            int currentLevel;

            if (!int.TryParse(levelString, out currentLevel))
            {
                Debug.LogError("Could not determine current level!");
                return;
            }

            // Save level completion
            LevelProgress.MarkLevelCompleted(currentLevel);

            // Level 8 is the final level
            if (currentLevel == 8)
            {
                if (victoryPanel != null)
                    victoryPanel.SetActive(true);

                Debug.Log("YOU WIN! All 8 levels completed!");
            }
            else
            {
                if (levelCompleteText != null)
                    levelCompleteText.gameObject.SetActive(true);

                if (nextLevelButton != null)
                    nextLevelButton.SetActive(true);
            }

            // Stop the player
            Rigidbody2D playerRb =
                collision.GetComponent<Rigidbody2D>();

            if (playerRb != null)
            {
                playerRb.velocity = Vector2.zero;
                playerRb.simulated = false;
            }

            PlayerMovement movement =
                collision.GetComponent<PlayerMovement>();

            if (movement != null)
                movement.enabled = false;
        }
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        string currentScene =
            SceneManager.GetActiveScene().name;

        int currentLevel;

        if (int.TryParse(
            currentScene.Replace("Level", ""),
            out currentLevel))
        {
            if (currentLevel < 8)
            {
                SceneManager.LoadScene("Level" + (currentLevel + 1));
            }
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        LevelProgress.ResetProgress();

        SceneManager.LoadScene("CharacterSelection");
    }
}

