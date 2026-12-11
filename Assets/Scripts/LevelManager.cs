using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class LevelManager : MonoBehaviour
{
    public GameObject storyUI;
    public PlayerSpawner playerSpawner;
    public PlayerController.PotionType selectedPotion =
    PlayerController.PotionType.None;
    public GameObject gameLevelUI;
    public GameObject[] dataShardImages;
    public GameObject gameOverUI;
    public GameObject potionSelectionUI;

    public GameObject gameLevelCompleteUI;

    public GameObject pausePopUpUI;

    public enum LevelState
    {
        SelectingPotion,
        Story,
        Running,
        Paused,
        Ending,
        Complete,
        GameOver
    }

    public LevelState currentState = LevelState.SelectingPotion;
    public PlayerStateMachine playerStateMachine;

    //Tracks the distance traveled during the level.
    public float distanceTraveled = 0f;

    public float obstacleStartDistance = 30f;
    public float levelEndDistance = 200f;

    //Controls how quickly the level progresses.
    public float distanceSpeed = 10f;
    public void Start()
    {
        Time.timeScale = 0f;
        currentState = LevelState.SelectingPotion;

        //Displays collected data shards in full color and uncollected shards in gray.
        for (int i = 0; i < dataShardImages.Length; i++)
        {
            if (LevelTracker.IsLevelCompleted(i + 1))
            {
                dataShardImages[i].GetComponent<Image>().color = Color.white;
            }
            else
            {
                dataShardImages[i].GetComponent<Image>().color = Color.gray;
            }
        }
        selectedPotion = PlayerController.PotionType.None;

        //Properly sets the scene's UI.
        pausePopUpUI.SetActive(false);
        gameLevelCompleteUI.SetActive(false);
        gameOverUI.SetActive(false);
        gameLevelUI.SetActive(false);
        storyUI.SetActive(false);
        potionSelectionUI.SetActive(true);
    }


    void Update()
    {
        //Starts the level when the player presses Enter while viewing the story
        if (currentState == LevelState.Story)
        {
            if (Keyboard.current != null &&
                Keyboard.current.enterKey.wasPressedThisFrame)
            {
                StartLevel();
            }

            return;
        }

        if (currentState != LevelState.Running)
            return;

        distanceTraveled += distanceSpeed * Time.deltaTime;

        //Starts the ending when the end distance is reached.
        if (distanceTraveled >= levelEndDistance)
        {
            currentState = LevelState.Ending;
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            PauseGame();
        }
    }
    public void ResumeGame()
    {
        if (currentState != LevelState.Paused)
            return;

        currentState = LevelState.Running;
        pausePopUpUI.SetActive(false);
        Time.timeScale = 1f;
    }

    public bool CanSpawnObstacles()
    {
        return currentState == LevelState.Running &&
               distanceTraveled >= obstacleStartDistance;
    }

    public bool CanSpawnNormalFloors()
    {
        return currentState == LevelState.Running;
    }

    public void GameOver()
    {
        if (currentState == LevelState.GameOver ||
            currentState == LevelState.Complete)
            return;

        currentState = LevelState.GameOver;

        Debug.Log("Game Over");

        gameOverUI.SetActive(true);
        gameLevelUI.SetActive(false);
        gameLevelCompleteUI.SetActive(false);

        Time.timeScale = 0f;
    }

    public void CompleteLevel()
    {
        if (currentState == LevelState.Complete ||
            currentState == LevelState.GameOver)
            return;

        currentState = LevelState.Complete;

        Debug.Log("Level Complete!");

        LevelTracker.CompleteCurrentLevel();

        if (playerStateMachine != null)
        {
            playerStateMachine.ChangeState(PlayerState.Completed);
        }
        gameOverUI.SetActive(false);
        gameLevelUI.SetActive(false);
        gameLevelCompleteUI.SetActive(true);

    }
    public void PauseGame()
    {
        if (currentState != LevelState.Running)
            return;

        currentState = LevelState.Paused;
        pausePopUpUI.SetActive(true);
        Time.timeScale = 0f;
    }
    public void SelectLevel(int levelNumber)
    {
        if (levelNumber > LevelTracker.HighestUnlockedLevel ||
            levelNumber < 1)
        {
            Debug.Log("Level is locked!");
            return;
        }

        LevelTracker.CurrentLevel = levelNumber;

        Time.timeScale = 1f;

        SceneManager.LoadScene("Level" + levelNumber);
    }

    public void StartLevel()
    {
        if (currentState != LevelState.Story)
            return;

        storyUI.SetActive(false);
        gameLevelUI.SetActive(true);
        playerSpawner.SpawnPlayer();

        //Starts gameplay.
        currentState = LevelState.Running;
        Time.timeScale = 1f;

        Debug.Log("Level Started!");
    }
    public void ShowStory()
    {
        if (currentState != LevelState.SelectingPotion)
            return;

        currentState = LevelState.Story;

        potionSelectionUI.SetActive(false);
        storyUI.SetActive(true);
    }
}