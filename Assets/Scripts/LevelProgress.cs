using UnityEngine;

public static class LevelProgress
{
    public static void MarkLevelCompleted(int level)
    {
        PlayerPrefs.SetInt("Level" + level + "Completed", 1);
        PlayerPrefs.Save();
    }

    public static bool IsLevelCompleted(int level)
    {
        return PlayerPrefs.GetInt("Level" + level + "Completed", 0) == 1;
    }

    public static bool IsLevelUnlocked(int level)
    {
        if (level == 1)
            return true;

        return IsLevelCompleted(level - 1);
    }

    public static void ResetProgress()
    {
        PlayerPrefs.DeleteKey("Level1Completed");
        PlayerPrefs.DeleteKey("Level2Completed");
        PlayerPrefs.DeleteKey("Level3Completed");

        PlayerPrefs.Save();
    }
}