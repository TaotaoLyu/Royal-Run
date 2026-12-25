using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] float[] lanes = { -2.5f, 0, 2.5f };
    [SerializeField] float appleSpawnChance = 0.3f;
    [SerializeField] float coinSpawnChance = 0.5f;
    [SerializeField] float coinSeperationLength = 2f;
    List<int> availableLanes = new List<int> { 0, 1, 2 };
    ScoreManager scoreManager;

    public void Init(ScoreManager scoreManager)
    {
        this.scoreManager=scoreManager;
    }
    void Start()
    {
        SpawnFences();
        SpawnApple();
        SpawnCoins();
    }

    void SpawnFences()
    {

        int fenceToSpawn = Random.Range(0, lanes.Length);

        for (int i = 0; i < fenceToSpawn; ++i)
        {
            if (availableLanes.Count <= 0) break;
            int selectLane = SelectLane(availableLanes);
            Vector3 spawnPosition = new Vector3(lanes[selectLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
        }
    }
    void SpawnApple()
    {
        if (Random.value > appleSpawnChance || availableLanes.Count <= 0) return;
        int selectLane = SelectLane(availableLanes);
        Vector3 spawnPosition = new Vector3(lanes[selectLane], transform.position.y, transform.position.z);
        Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform);
    }

    void SpawnCoins()
    {
        if (Random.value > coinSpawnChance || availableLanes.Count <= 0) return;
        int selectLane = SelectLane(availableLanes);
        int maxCoinToSpawn = 5;
        int coinToSpawn = Random.Range(0, maxCoinToSpawn + 1);
        float topOfChunkPosZ=transform.position.z+coinSeperationLength*2;

        for (int i = 0; i < coinToSpawn; ++i)
        {
            float spawnPositionZ=topOfChunkPosZ-i*coinSeperationLength;

            Vector3 spawnPosition = new Vector3(lanes[selectLane], transform.position.y, spawnPositionZ);
            Coin newCoin=Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();
            newCoin.Init(scoreManager);
        }
    }



    static int SelectLane(List<int> availableLanes)
    {
        int randomLaneIndex = Random.Range(0, availableLanes.Count);
        int selectLane = availableLanes[randomLaneIndex];
        availableLanes.RemoveAt(randomLaneIndex);
        return selectLane;
    }
}
