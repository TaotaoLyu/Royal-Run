using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class LevelGenerator : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] GameObject[] chunkPrefabs;
    [SerializeField] GameObject checkpointChunkPrefab;
    [SerializeField] CameraController cameraController;
    [SerializeField] Transform chunkParent;
    [SerializeField] ScoreManager scoreManager;

    [Header("Level Settings")]
    [Tooltip("The amount of chunks we start with")]
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] int checkpointChunkInterval=8;
    [Tooltip("Do not change chunk length value unless chunk prefab size reflects change")]
    [SerializeField] float chunkLength = 10f;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minMoveSpeed = 4f;
    [SerializeField] float maxmoveSpeed = 20f;
    [SerializeField] float minGravityZ = -22f;
    [SerializeField] float maxGravityZ = -2f;
    // GameObject[] chunks=new GameObject[12];
    List<GameObject> chunks = new List<GameObject>();
    int chunkSpawned=0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GlobalManager.Instance.levelGenerator = this;
        SpawnChunks();
    }

    void Update()
    {
        MoveChunks();
    }

    public void changMoveSpeedAmount(float speedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxmoveSpeed);
        if (moveSpeed != newMoveSpeed)
        {
            moveSpeed = newMoveSpeed;
            float newGravityZ=Physics.gravity.z-speedAmount;
            newGravityZ=Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);
            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);
            cameraController.ChangeCameraFov(speedAmount);
        }
    }
    private void SpawnChunks()
    {
        for (int i = 0; i < startingChunksAmount; ++i)
            SpawnChunk();
    }


    private void SpawnChunk()
    {
        Vector3 chunkPos = transform.position;
        if (chunks.Count != 0)
        {
            chunkPos = chunks[chunks.Count - 1].transform.position;
            chunkPos.z += chunkLength;
        }
        GameObject chunkToSpawn = ChooseChunkToSpawn();
        GameObject chunk = Instantiate(chunkToSpawn, chunkPos, Quaternion.identity, chunkParent);
        chunks.Add(chunk);
        chunk.GetComponent<Chunk>().Init(scoreManager);
        chunkSpawned++;
    }

    private GameObject ChooseChunkToSpawn()
    {
        GameObject chunkToSpawn;
        if (chunkSpawned % checkpointChunkInterval == 0 && chunkSpawned != 0)
            chunkToSpawn = checkpointChunkPrefab;
        else
            chunkToSpawn = chunkPrefabs[Random.Range(0, chunkPrefabs.Length)];
        return chunkToSpawn;
    }

    private void MoveChunks()
    {
        for (int i = chunks.Count - 1; i >= 0; --i)
        {
            GameObject chunk = chunks[i];
            chunk.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));
            if (chunk.transform.position.z <= Camera.main.transform.position.z - chunkLength)
            {
                SpawnChunk();
                chunks.Remove(chunk);
                Destroy(chunk);

            }
        }
    }
}
