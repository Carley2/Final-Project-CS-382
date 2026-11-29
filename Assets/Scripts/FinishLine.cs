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

            // SAVE LEVEL COMPLETION
            if (currentScene == "Level1")
            {
                LevelProgress.MarkLevelCompleted(1);
            }
            else if (currentScene == "Level2")
            {
                LevelProgress.MarkLevelCompleted(2);
            }
            else if (currentScene == "Level3")
            {
                LevelProgress.MarkLevelCompleted(3);
            }

            if (currentScene == "Level3")
            {
                // Final level completed!
                if (victoryPanel != null)
                    victoryPanel.SetActive(true);

                Debug.Log("YOU WIN! All levels completed!");
            }
            else
            {
                // Level 1 or Level 2 completed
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

    public void RestartGame()
    {
        Time.timeScale = 1f;
        LevelProgress.ResetProgress();
        SceneManager.LoadScene("CharacterSelection");
    }
}