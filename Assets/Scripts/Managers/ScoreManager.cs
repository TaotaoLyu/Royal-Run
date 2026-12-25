using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;

    int score=0;

    void Start()
    {
        scoreText.text=score.ToString();
    }
    public void IncreaseScore(int amount)
    {
        score+=amount;
        scoreText.text=score.ToString();
    }
}
