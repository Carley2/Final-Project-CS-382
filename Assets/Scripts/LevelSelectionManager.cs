
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectionManager : MonoBehaviour
{
    [Header("Level Buttons")]
    public Button[] levelButtons = new Button[8];

    [Header("Level Status Text")]
    public TMP_Text[] levelStatusTexts = new TMP_Text[8];

    void Start()
    {
        UpdateLevelSelection();

        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;

            if (levelButtons[i] != null)
            {
                levelButtons[i].onClick.AddListener(
                    () => LoadLevel(levelNumber)
                );
            }
        }
    }

    void UpdateLevelSelection()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelNumber = i + 1;

            if (levelButtons[i] != null)
            {
                UpdateButton(
                    levelButtons[i],
                    i < levelStatusTexts.Length
                        ? levelStatusTexts[i] : null,
                    levelNumber
                );
            }
        }
    }

    void UpdateButton(Button button, TMP_Text status, int level)
    {
        bool unlocked = LevelProgress.IsLevelUnlocked(level);
        bool completed = LevelProgress.IsLevelCompleted(level);

        button.interactable = unlocked;

        if (status != null)
        {
            if (completed)
                status.text = "COMPLETED";
            else if (unlocked)
                status.text = "NOT COMPLETED";
            else
                status.text = "LOCKED";
        }
    }

    void LoadLevel(int levelNumber)
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Level" + levelNumber);
    }

    public void GoBack()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("CharacterSelection");
    }
}