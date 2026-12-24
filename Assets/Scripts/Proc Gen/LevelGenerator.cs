using System.Collections.Generic;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] float chunkLength = 10f;
    [SerializeField] float moveSpeed = 8f;
    [SerializeField] float minmoveSpeed = 4f;
    [SerializeField] CameraController cameraController;

    // GameObject[] chunks=new GameObject[12];
    List<GameObject> chunks = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GlobalManager.Instance.levelGenerator=this;
        SpawnChunks();
    }

    void Update()
    {
        MoveChunks();
    }

    public void changMoveSpeedAmount(float speedAmount)
    {
        float tmp=moveSpeed;
        moveSpeed+=speedAmount;
        if(moveSpeed<minmoveSpeed)
            moveSpeed=minmoveSpeed;

        Physics.gravity=new Vector3(Physics.gravity.x, Physics.gravity.y, Physics.gravity.z-(moveSpeed-tmp));
        cameraController.ChangeCameraFov(speedAmount);

    }
    private void SpawnChunks()
    {
        for (int i = 0; i < startingChunksAmount; ++i)
            SpawnChunk();
    }


    private void SpawnChunk()
    {
        Vector3 chunkPos = transform.position;
        if(chunks.Count!=0)
        {
            chunkPos=chunks[chunks.Count-1].transform.position;
            chunkPos.z += chunkLength;
        }
        chunks.Add(Instantiate(chunkPrefab, chunkPos, Quaternion.identity, chunkParent));
    }

    private void MoveChunks()
    {
        for (int i=chunks.Count-1;i>=0;--i)
        {
            GameObject chunk=chunks[i];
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
