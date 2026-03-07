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

    private BasketController basket;

    private int currentScore;

    public void Start()
    {
        ResetGame();
    }

    public void ResetGame()
    {
        currentScore = 0;

        basket = Utility.Instance.CreateObject(basketPref, gameArea,
            new Vector3(0f, -0f, 0f)).GetComponent<BasketController>();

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

    void Update()
    {
        if (basket == null)
            return;

        Vector3 pos = Camera.main.WorldToViewportPoint(basket.transform.position);

        var currentSpeed = speed * Time.deltaTime;

        if (Input.GetKey(KeyCode.A))
        {
            basket.transform.position += pos.x < 0.0 ? Vector3.zero : Vector3.left * currentSpeed;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            basket.transform.position += 1.0 < pos.x ? Vector3.zero : Vector3.right * currentSpeed;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            basket.transform.position += 1.0 < pos.y ? Vector3.zero : Vector3.up * currentSpeed;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            basket.transform.position += pos.y < 0.0 ? Vector3.zero : Vector3.down * currentSpeed;
        }
    }

    public void StartEndGame()
    {
        Destroy(basket.gameObject);
        endGamePopUp.SetActive(true);
    }
}
