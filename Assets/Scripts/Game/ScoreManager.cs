
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("Gameplay UI")]
    public TMP_Text scoreValue;

    [Header("Game Over UI")]
    public TMP_Text gameOverScoreValue;
    public TMP_Text gameOverBestScoreValue;

    public int Score { get; private set; }
    public int Eggs { get; private set; }
    public int Best { get; private set; }

    void Start()
    {
        Best = PlayerPrefs.GetInt("BestScore", 0);
        UpdateScore();
    }

    public void ResetScore()
    {
        Score = 0;
        Eggs = 0;
        UpdateScore();
    }

    public void AddEgg(int n = 1)
    {
        Eggs += n;
        Score += n;
        UpdateScore();
    }

    public void SaveBest()
    {
        if (Score > Best)
        {
            Best = Score;

            PlayerPrefs.SetInt("BestScore", Best);
            PlayerPrefs.Save();
        }

        UpdateGameOverUI();
    }

  void UpdateScore()
{
    if (scoreValue != null)
    {
        scoreValue.text = Score.ToString();
    }
}

    public void UpdateGameOverUI()
    {
        if (gameOverScoreValue != null)
        {
            gameOverScoreValue.text = Score.ToString();
        }

        if (gameOverBestScoreValue != null)
        {
            gameOverBestScoreValue.text = Best.ToString();
        }
    }
    
}
