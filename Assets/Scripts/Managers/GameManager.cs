using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance{get; private set;}

    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startTime = 520f;
    float timeLeft;
    bool gameOver = false;

    // public bool GameOver
    // {
    //     get { return gameOver; }
    //     set { gameOver = value; }
    // }
    // public bool GameOver{get; set;}
    public bool GameOver=>gameOver;

    void Awake()
    {
        if(Instance!=null&&Instance!=this)
        {
            Destroy(gameObject);
            return;
        }
        Instance=this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeLeft = startTime;
        timeText.text = timeLeft.ToString("F1");
    }

    // Update is called once per frame
    void Update()
    {
        DecreaseTime();

    }
    public void IncreaseTime(float amount)
    {
        timeLeft+=amount;
    }

    void DecreaseTime()
    {
        if (gameOver) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft < 0) timeLeft = 0f;
        timeText.text = timeLeft.ToString("F1");

        if (timeLeft <= 0)
            PlayerGameOver();
    }

    void PlayerGameOver()
    {
        gameOver = true;
        playerMovement.enabled = false;
        gameOverText.SetActive(true);
        Time.timeScale = 0.1f;
    }
}
