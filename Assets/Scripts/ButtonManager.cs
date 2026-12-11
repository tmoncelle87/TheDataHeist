using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManagerScript : MonoBehaviour
{
    private static string lastSceneName;

    //This function loads whichever scene the user sets as the parameter
    public void LoadGameScene(string SceneName)
    {
        lastSceneName = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneName);
        Debug.Log("Scene is being loaded: " + SceneName);
    }

    public void LoadPreviousScene()
    {
        Time.timeScale = 1f;
        //Loads the previous scene or defaults to the main menu
        if (!string.IsNullOrEmpty(lastSceneName))
        {
            SceneManager.LoadScene(lastSceneName);
        }
        else
        {
            Debug.Log("No previous scene recorded, loading Main Menu instead.");
            SceneManager.LoadScene("MainMenuScreen");
        }


    }

    public void ReloadCurrentScene() 
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    
    public void QuitGame()
    {
        Debug.Log("Player is quitting.");
        Application.Quit();

        //Simulates closing game but in unity editor
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void PlayClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }

    public void LoadLevel(int levelNumber)
    {
        if (levelNumber < 1 || levelNumber > LevelTracker.HighestUnlockedLevel)
        {
            Debug.Log("Level " + levelNumber + " is locked!");
            return;
        }

        lastSceneName = SceneManager.GetActiveScene().name;
        LevelTracker.CurrentLevel = levelNumber;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level" + levelNumber);
    }

    public void NextLevel()
    {
        int nextLevel = LevelTracker.CurrentLevel + 1;

        //Makes sure the next level is unlocked
        if (nextLevel > LevelTracker.HighestUnlockedLevel)
        {
            Debug.Log("Next level is locked!");
            return;
        }

        LevelTracker.CurrentLevel = nextLevel;
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level" + nextLevel);
    }

}
