using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectionManager : MonoBehaviour
{
    [Header("Level Buttons")]
    public Button level1Button;
    public Button level2Button;
    public Button level3Button;

    [Header("Level Status Text")]
    public TMP_Text level1Status;
    public TMP_Text level2Status;
    public TMP_Text level3Status;

    void Start()
    {
        UpdateLevelSelection();

        level1Button.onClick.AddListener(() => LoadLevel("Level1"));
        level2Button.onClick.AddListener(() => LoadLevel("Level2"));
        level3Button.onClick.AddListener(() => LoadLevel("Level3"));
    }

    void UpdateLevelSelection()
    {
        UpdateButton(level1Button, level1Status, 1);
        UpdateButton(level2Button, level2Status, 2);
        UpdateButton(level3Button, level3Status, 3);
    }

    void UpdateButton(Button button, TMP_Text status, int level)
    {
        bool unlocked = LevelProgress.IsLevelUnlocked(level);
        bool completed = LevelProgress.IsLevelCompleted(level);

        button.interactable = unlocked;

        if (completed)
        {
            status.text = " COMPLETED";
        }
        else if (unlocked)
        {
            status.text = "NOT COMPLETED";
        }
        else
        {
            status.text = " LOCKED";
        }
    }

    void LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}