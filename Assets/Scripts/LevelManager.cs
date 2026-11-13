using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public GameObject gameLevelUI;
    public GameObject gameOverUI;

    public GameObject gameLevelCompleteUI;

    public enum LevelState
    {
        Running,
        Ending,
        Complete,
        GameOver
    }

    public LevelState currentState = LevelState.Running;
    public PlayerStateMachine playerStateMachine;

    //This is how much distance you travel
    public float distanceTraveled = 0f;

    public float obstacleStartDistance = 30f;
    public float levelEndDistance = 200f;

    //This is how fast distance increases
    public float distanceSpeed = 10f;
    public void Start()
    {
        Time.timeScale = 1f;

        Debug.Log("Level Started: " + SceneManager.GetActiveScene().name);
        Debug.Log("Time Scale: " + Time.timeScale);
        Debug.Log("Level State: " + currentState);

        //Properly sets the scenes UI
        gameLevelCompleteUI.SetActive(false);
        gameOverUI.SetActive(false);
        gameLevelUI.SetActive(true);
    }


    void Update()
    {
        if (currentState != LevelState.Running)
            return;

        distanceTraveled += distanceSpeed * Time.deltaTime;

        //Starts the ending when the end distance is reached
        if (distanceTraveled >= levelEndDistance)
        {
            currentState = LevelState.Ending;
        }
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
}