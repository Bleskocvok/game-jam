using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform gameArea;

    [Header("Prefabs")]
    public GameObject basketPref;

    public float speed;

    private BasketController basket;

    private int currentScore;

    public void Start()
    {
        currentScore = 0;

        basket = Utility.Instance.CreateObject(basketPref, gameArea,
            new Vector3(0f, -0f, 0f)).GetComponent<BasketController>();
    }

    void Update()
    {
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
}
