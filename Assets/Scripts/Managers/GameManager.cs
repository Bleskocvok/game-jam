using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Transform gameArea;
    public Timer timer;
    public GameObject endGamePopUp;

    [Header("Prefabs")]
    public GameObject basketPref;
    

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
        timer.ResetTimer();
        endGamePopUp.SetActive(false);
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
        endGamePopUp.SetActive(true);
    }
}
