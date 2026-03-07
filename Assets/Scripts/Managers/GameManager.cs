using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState gameState;

    public Timer timer;
    public GameObject endGamePopUp;
    public wordSpawnerScript wordSpawner;
    public BasketController basketController;

    [Header("Prefabs")]
    public GameObject basketPref;
    [SerializeField] private ScoreSync finalScoreDisplay;

    [Header("Tuning")]
    public float speed;
    public int maxTime;

   // private BasketController basket;

    public void Start()
    {
        ResetGame();
    }

    public void ResetGame()
    {
        gameState = GameState.Playing;

        timer.ResetTimer();
        endGamePopUp.SetActive(false);
        basketController.ReSet();

        var combo = FindFirstObjectByType<Combo>();
        combo.Reset();
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }
    }


    public void StartEndGame()
    {
        gameState = GameState.Paused; 

        endGamePopUp.SetActive(true);
        if (finalScoreDisplay != null)
        {
            finalScoreDisplay.UpdateFinalScore();
        }
        wordSpawner.ReSet();
    }

    public bool IsPlaying()
    {
        return gameState == GameState.Playing;
    }

    public enum GameState
    {
        Playing,
        Paused,
    }
}
