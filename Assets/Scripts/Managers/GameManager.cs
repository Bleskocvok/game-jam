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

    [Header("Tuning")]
    public float speed;
    public int maxTime;
    public int bonusTime;

    public AudioClip[] youLostSounds;
   // private BasketController basket;

    public void Start()
    {
        // ResetGame();
        gameState = GameState.Playing;

        timer.ResetTimer();
        endGamePopUp.SetActive(false);
        basketController.ReSet();

        var combo = FindFirstObjectByType<Combo>();
        combo.Reset();
        var wordcombo= FindFirstObjectByType<CollectedWords>();
        wordcombo.Reset();
    }

    public void ResetGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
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
        AudioManager.Instance.PlayOneShotAudioClip(youLostSounds[Random.Range(0, youLostSounds.Length)]);
        gameState = GameState.Paused; 

        endGamePopUp.SetActive(true);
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
