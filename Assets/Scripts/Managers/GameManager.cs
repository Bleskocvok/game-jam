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

    [Header("Difficulty settings")]
    [SerializeField] private float gameTime = 0f;
    [SerializeField] private wordSpawnerScript spawnerScript;
    [SerializeField] private wordController speedScript;
    [SerializeField] private float quicknessSpawningCoefficient = 0.01f;
    [SerializeField] private float gravityQuicknessCoefficient = 0.05f;
    [SerializeField] private float clampGravityNumber = 4f;
    [SerializeField] private float relaxationTime = 20f;
    private float difficultySetHelper;

    public AudioClip[] youLostSounds;
   // private BasketController basket;

    public void Start()
    {
        gameTime = 0f;
        wordController.globalGravityMultiplier = wordController.BEGIN_GRAVITY;
        // ResetGame();
        gameState = GameState.Playing;

        timer.ResetTimer();
        endGamePopUp.SetActive(false);
        basketController.ReSet();
        spawnerScript.ReSet();

        var combo = FindFirstObjectByType<Combo>();
        combo.Reset();
        var wordcombo= FindFirstObjectByType<CollectedWords>();
        wordcombo.Reset();
    }
    private void Update()
    {
        if (GameManager.Instance.IsPlaying())
        {
            gameTime += Time.deltaTime;
            if(gameTime > relaxationTime)
                ScaleDifficulty();
        }
    }

    public void ResetGame()
    {
        gameTime = 0f;
        wordController.globalGravityMultiplier = wordController.BEGIN_GRAVITY;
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

    void ScaleDifficulty()
    {
        difficultySetHelper = gameTime - relaxationTime;
        if (spawnerScript != null)
        {
            spawnerScript.wordSpawnRate = Mathf.Max(0.5f, 1.0f - (difficultySetHelper * quicknessSpawningCoefficient));
        }

        if (speedScript != null)
        {
            wordController.globalGravityMultiplier = wordController.BEGIN_GRAVITY + (difficultySetHelper * gravityQuicknessCoefficient);
            wordController.globalGravityMultiplier = Mathf.Min(wordController.globalGravityMultiplier, clampGravityNumber);
        }
    }
}
