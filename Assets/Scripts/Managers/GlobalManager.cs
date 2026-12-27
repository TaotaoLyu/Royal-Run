using UnityEngine;

public class GlobalManager : MonoBehaviour
{
    public static GlobalManager Instance { get; private set; }
    public LevelGenerator levelGenerator { get; set; }
    public ObstacleSpawner obstacleSpawner { get; set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(Instance);
            return;
        }
        Instance = this;
        // DontDestroyOnLoad(gameObject);
    }





}
