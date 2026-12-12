
using UnityEngine;

public class InstructionsManager : MonoBehaviour
{
    [Header("Instructions")]
    public GameObject instructionsPanel;

    [Header("Game Components")]
    public TimerManager timerManager;
    public Behaviour playerMovement;

    private void Awake()
    {
        Time.timeScale = 0f;
        AudioListener.pause = true;

        // Disable player movement
        if (playerMovement != null)
        {
            playerMovement.enabled = false;
        }
    }

    private void Start()
    {
        instructionsPanel.SetActive(true);
    }

    public void StartGame()
    {
        Debug.Log("Let's Play button clicked!");

        instructionsPanel.SetActive(false);

        // Resume game and audio
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // Enable player movement
        if (playerMovement != null)
        {
            playerMovement.enabled = true;
        }
        else
        {
            Debug.LogError("Player Movement has not been assigned!");
        }

        // Start timer
        if (timerManager != null)
        {
            timerManager.StartTimer();
        }
        else
        {
            Debug.LogError("Timer Manager has not been assigned!");
        }
    }
}
