using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManagerScript : MonoBehaviour
{

    //stores scene name so we can load previous scene. This is used when pressing on the back button on multiple screens
    private static string lastSceneName;

    //This function loads whichever scene the user sets as the parameter could be later turned  into a dropdown
    public void LoadGameScene(string SceneName)
    {
        lastSceneName = SceneManager.GetActiveScene().name;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneName);
        Debug.Log("Scene is being loaded: " + SceneName);
    }

    public void LoadPreviousScene()
    {
        //We check if the previous scene string is empty or null. if it is not null or empty we then load that scene, otherwise we load the mainmenu screen scene as a fallback.
        if (!string.IsNullOrEmpty(lastSceneName))
        {
            SceneManager.LoadScene(lastSceneName);
        }
        else
        {
            Debug.Log("No previous scene recorded, loading Main Menu instead.");
            SceneManager.LoadScene("MainMenuScreenScene");
        }
        Time.timeScale = 1f;

    }

    public void ReloadCurrentScene() 
        {
            //Reloads time
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    
    public void QuitGame()
    {
        //Quits application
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
        //Checks if the level is unlocked
        if (levelNumber < 1 ||
            levelNumber > LevelTracker.HighestUnlockedLevel)
        {
            Debug.Log("Level " + levelNumber + " is locked!");
            return;
        }

        //Stores previous scene
        lastSceneName = SceneManager.GetActiveScene().name;

        //Sets current level
        LevelTracker.CurrentLevel = levelNumber;

        //Loads the level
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

        //Updates the current level
        LevelTracker.CurrentLevel = nextLevel;

        //Resumes time
        Time.timeScale = 1f;

        //Loads the next level
        SceneManager.LoadScene("Level" + nextLevel);
    }

}
