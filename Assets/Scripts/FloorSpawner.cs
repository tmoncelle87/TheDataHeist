using UnityEngine;

public class FloorSpawner : MonoBehaviour
{
    public LevelManager levelManager;

    public GameObject floorPrefab;
    public GameObject endFloorPrefab;

    public int startingFloorAmount = 3;

    public float spawnHeightOffset = 1f;
    public float startXOffset = -10f;
    public float gapSize = 3f;

    public float maxSpawnX = 30f;
    public float endFloorMaxSpawnX = 7f;

    private float floorWidth;

    public Transform lastSpawnedFloor;

    private bool endFloorSpawned = false;

    void Start()
    {
        //Gets the width of the normal floor
        floorWidth = floorPrefab.GetComponent<SpriteRenderer>().bounds.size.x;

        float startingX = transform.position.x + startXOffset;

        //Spawns the starting floor pieces
        for (int i = 0; i < startingFloorAmount; i++)
        {
            float spawnX = startingX + ((floorWidth + gapSize) * i);

            GameObject newFloor = Instantiate(
                floorPrefab,
                new Vector3(
                    spawnX,
                    transform.position.y + spawnHeightOffset,
                    0f
                ),
                Quaternion.identity
            );

            lastSpawnedFloor = newFloor.transform;
        }
    }

    void Update()
    {
        if (lastSpawnedFloor == null)
            return;

        if (levelManager.CanSpawnNormalFloors())
        {
            float nextSpawnX =
                lastSpawnedFloor.position.x + floorWidth + gapSize;

            if (nextSpawnX <= maxSpawnX)
            {
                SpawnNewFloor(nextSpawnX);
            }
        }

        if (levelManager.currentState == LevelManager.LevelState.Ending)
        {
            TrySpawnEndFloor();
        }
    }

    void SpawnNewFloor(float spawnX)
    {
        GameObject newFloor = Instantiate(
            floorPrefab,
            new Vector3(
                spawnX,
                transform.position.y + spawnHeightOffset,
                0f
            ),
            Quaternion.identity
        );

        lastSpawnedFloor = newFloor.transform;
    }

    void TrySpawnEndFloor()
    {
        if (endFloorSpawned)
            return;

        float endFloorWidth =
            endFloorPrefab.GetComponent<SpriteRenderer>().bounds.size.x;

        float nextSpawnX =
            lastSpawnedFloor.position.x
            + (floorWidth / 2f)
            + gapSize
            + (endFloorWidth / 2f);

        //Waits until the ending floor is close enough before spawning it
        if (nextSpawnX <= endFloorMaxSpawnX)
        {
            GameObject newEndFloor = Instantiate(
                endFloorPrefab,
                new Vector3(
                    nextSpawnX,
                    transform.position.y + spawnHeightOffset,
                    0f
                ),
                Quaternion.identity
            );

            lastSpawnedFloor = newEndFloor.transform;
            endFloorSpawned = true;
        }
    }
}