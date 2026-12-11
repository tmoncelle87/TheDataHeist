using UnityEngine;

public class ScrollingFloor : MonoBehaviour
{
    public float speed = 4f;

    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindFirstObjectByType<LevelManager>();
    }

    void Update()
    {
        //Stops floor movement after death or level completion.
        //During time timescale = 0f this stops moving but update still continues to run/execute
        if (levelManager != null &&
            (levelManager.currentState == LevelManager.LevelState.GameOver ||
             levelManager.currentState == LevelManager.LevelState.Complete))
        {
            return;
        }

        //Moves the floor to the left
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        //Destroys the floor once it is far offscreen
        if (transform.position.x < Camera.main.transform.position.x - 30f)
        {
            Destroy(gameObject);
        }
    }
}