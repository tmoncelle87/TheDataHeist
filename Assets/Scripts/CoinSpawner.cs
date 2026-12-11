using System.Collections.Generic;
using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public float minCoinSpacing = 1.5f;
    public int maxSpawnAttempts = 20;
    public float coinCheckRadius = 0.5f;
    public LayerMask blockingLayers;
    public GameObject coinPrefab;

    public int minCoins = 1;
    public int maxCoins = 4;

    public float minXOffset = -3f;
    public float maxXOffset = 3f;

    public float minYOffset = 0.5f;
    public float maxYOffset = 1.2f;

    public float spawnChance = 0.7f;

    void Start()
    {
        //Random chance that this platform gets coins
        if (Random.value <= spawnChance)
        {
            SpawnCoins();
        }
    }



    void SpawnCoins()
    {
        int coinAmount = Random.Range(minCoins, maxCoins + 1);

        //Tracks where coins have already spawned
        List<Vector3> spawnedPositions = new List<Vector3>();

        for (int i = 0; i < coinAmount; i++)
        {
            for (int attempt = 0; attempt < maxSpawnAttempts; attempt++)
            {
                float randomX = Random.Range(minXOffset, maxXOffset);
                float randomY = Random.Range(minYOffset, maxYOffset);

                Vector3 localPosition = new Vector3(
                    randomX,
                    randomY,
                    0f
                );

                bool tooClose = false;

                //Checks horizontal distance from previously spawned coins
                foreach (Vector3 position in spawnedPositions)
                {
                    if (Mathf.Abs(position.x - randomX) < minCoinSpacing)
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (tooClose)
                    continue;

                //Checks for existing obstacles
                Vector3 worldPosition =
                    transform.TransformPoint(localPosition);

                Collider2D existingObject = Physics2D.OverlapCircle(
                    worldPosition,
                    coinCheckRadius,
                    blockingLayers
                );

                if (existingObject != null)
                    continue;

                //Spawns the coin if all spacing(coins) and collision(objects) checks pass
                GameObject newCoin = Instantiate(
                    coinPrefab,
                    transform
                );

                newCoin.transform.localPosition = localPosition;

                spawnedPositions.Add(localPosition);

                break;
            }
        }
    }


}