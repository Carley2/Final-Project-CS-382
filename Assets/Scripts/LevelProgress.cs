
using UnityEngine;

public static class LevelProgress
{
    public static int totalLevels = 8;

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
        for (int i = 1; i <= totalLevels; i++)
        {
            PlayerPrefs.DeleteKey("Level" + i + "Completed");
        }

        PlayerPrefs.Save();
    }
}
