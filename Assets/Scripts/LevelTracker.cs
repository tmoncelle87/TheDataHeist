
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelTracker
{
    private const string CURRENT_LEVEL_KEY = "CurrentLevel";
    private const string HIGHEST_LEVEL_KEY = "HighestUnlockedLevel";
    private const string COMPLETED_LEVEL_KEY = "CompletedLevel_";

    public static int CurrentLevel
    {
        get => PlayerPrefs.GetInt(CURRENT_LEVEL_KEY, 1);

        set
        {
            PlayerPrefs.SetInt(CURRENT_LEVEL_KEY, value);
            PlayerPrefs.Save();
        }
    }

    public static int HighestUnlockedLevel
    {
        get => PlayerPrefs.GetInt(HIGHEST_LEVEL_KEY, 1);

        set
        {
            PlayerPrefs.SetInt(HIGHEST_LEVEL_KEY, value);
            PlayerPrefs.Save();
        }
    }

    //Checks if a specific level has been completed by the player
    public static bool IsLevelCompleted(int levelNumber)
    {
        return PlayerPrefs.GetInt(
            COMPLETED_LEVEL_KEY + levelNumber, 0) == 1;
    }

    public static void CompleteCurrentLevel()
    {
        //Marrks the current level as completed
        PlayerPrefs.SetInt(
            COMPLETED_LEVEL_KEY + CurrentLevel, 1);

        //Unlocks the next level if it is not already unlocked
        int nextLevel = CurrentLevel + 1;

        if (nextLevel > HighestUnlockedLevel)
        {
            HighestUnlockedLevel = nextLevel;
        }

        PlayerPrefs.Save();

        Debug.Log("Completed Level: " + CurrentLevel);
        Debug.Log("Highest Unlocked Level: " + HighestUnlockedLevel);
    }
}
