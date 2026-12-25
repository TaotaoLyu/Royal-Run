using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] TMP_Text timeText;
    [SerializeField] GameObject gameOverText;
    [SerializeField] float startTime=5f;
    float timeLeft=5f;
    bool gameOver=false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeLeft=startTime;
        timeText.text=timeLeft.ToString("F1");
    }

    // Update is called once per frame
    void Update()
    {
        DecreaseTime();

    }

    void DecreaseTime()
    {
        if(gameOver) return;
        timeLeft -= Time.deltaTime;
        if(timeLeft<0) timeLeft=0f;
        timeText.text = timeLeft.ToString("F1");

        if (timeLeft <= 0)
            GameOver();
    }

    void GameOver()
    {
        gameOver=true;
        playerMovement.enabled=false;
        gameOverText.SetActive(true);
        Time.timeScale=0.1f;
    }
}
