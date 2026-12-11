using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public LevelManager levelManager;
    public FloorSpawner floorSpawner;

    public GameObject jumpObstaclePrefab;
    public GameObject slideObstaclePrefab;

    public float spawnChance = 0.5f;
    public float spawnChanceIncrease = 0.1f;

    public float minXOffset = -2f;
    public float maxXOffset = 2f;

    public float jumpObstacleYOffset = 1f;
    public float slideObstacleYOffset = 3f;

    private Transform lastCheckedFloor;

    public void Start()
    {
        UpdateSpawnChance();
    }
    void Update()
    {
        if (levelManager.currentState != LevelManager.LevelState.Running)
            return;

        if (floorSpawner.lastSpawnedFloor == null)
            return;

        //Checks if a new floor has been spawned
        if (floorSpawner.lastSpawnedFloor != lastCheckedFloor)
        {
            lastCheckedFloor = floorSpawner.lastSpawnedFloor;

            if (levelManager.CanSpawnObstacles())
            {
                TrySpawnObstacle(lastCheckedFloor);
            }
        }
    }

    //Increases the obstacle spawn chance based on the current level.
    private void UpdateSpawnChance()
    {
        spawnChance = Mathf.Clamp01(
            spawnChance + (LevelTracker.CurrentLevel - 1) * spawnChanceIncrease
        );
    }

    void TrySpawnObstacle(Transform floor)
    {
        //Random chance for this floor to get an obstacle
        if (Random.value > spawnChance)
            return;

        float randomX = Random.Range(minXOffset, maxXOffset);

        //Randomly chooses jump or slide obstacle
        bool spawnJumpObstacle = Random.value < 0.5f;

        GameObject obstacleToSpawn;
        float yOffset;

        if (spawnJumpObstacle)
        {
            obstacleToSpawn = jumpObstaclePrefab;
            yOffset = jumpObstacleYOffset;
        }
        else
        {
            obstacleToSpawn = slideObstaclePrefab;
            yOffset = slideObstacleYOffset;
        }

        GameObject newObstacle = Instantiate(
            obstacleToSpawn,
            floor
        );

        newObstacle.transform.localPosition = new Vector3(
            randomX,
            yOffset,
            0f
        );
    }
}