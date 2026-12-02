
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(SpeedController), typeof(ScoreManager), typeof(FoxManager))]
public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public static event Action OnGameOver;

    public bool autoStart = false;
    public GameObject scoreBox;
    public GameObject gameOverPanel;

    public GameState State { get; private set; }

    public bool IsPlaying
    {
        get { return State == GameState.Playing; }
    }

    public float Speed { get { return speedCtl.Speed; } }
    public int Score { get { return scoreMgr.Score; } }
    public int Eggs { get { return scoreMgr.Eggs; } }
    public int Best { get { return scoreMgr.Best; } }
    public int Hits { get { return foxMgr.Hits; } }

    SpeedController speedCtl;
    ScoreManager scoreMgr;
    FoxManager foxMgr;

    void Awake()
    {
        I = this;

        speedCtl = GetComponent<SpeedController>();
        scoreMgr = GetComponent<ScoreManager>();
        foxMgr = GetComponent<FoxManager>();

        State = GameState.Menu;

        if (scoreBox != null)
            scoreBox.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Start()
    {
        if (autoStart)
            StartGame();
    }

    public void StartGame()
    {
        Time.timeScale = 1f;

        speedCtl.ResetSpeed();
        scoreMgr.ResetScore();
        foxMgr.ResetFox();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (scoreBox != null)
            scoreBox.SetActive(true);

        State = GameState.Playing;
    }

    public void Pause()
    {
        if (State != GameState.Playing) return;

        State = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (State != GameState.Paused) return;

        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddEgg(int n = 1)
    {
        if (IsPlaying)
            scoreMgr.AddEgg(n);
    }

    public void Hit()
    {
        if (IsPlaying)
            foxMgr.RegisterHit();
    }

    
public void GameOver()
{
    if (State != GameState.Playing) return;

    Debug.Log("GAME OVER METHOD CALLED!");

    State = GameState.GameOver;

    scoreMgr.SaveBest();

    if (scoreBox != null)
        scoreBox.SetActive(false);

    if (gameOverPanel != null)
    {
        gameOverPanel.SetActive(true);

        // Bring Game Over UI to the front
        gameOverPanel.transform.SetAsLastSibling();

        Debug.Log("GameOverPanel ACTIVATED!");
    }
    else
    {
        Debug.LogError("GameOverPanel is NOT ASSIGNED!");
    }

    Time.timeScale = 0f;

    OnGameOver?.Invoke();
}

}
