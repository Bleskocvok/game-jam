using System.Net;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Transform gameArea;

    [Header("Prefabs")]
    public GameObject basketPref;

    private float speed = 1f;

    private BasketController basket;

    public void Start()
    {
        basket = Utility.Instance.CreateObject(basketPref, gameArea,
            new Vector3(0f, -100f, 0f)).GetComponent<BasketController>();
    }

    void Update()
    {
 

        if (Input.GetKey(KeyCode.A))
        {
            basket.transform.position += Vector3.left * speed;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            basket.transform.position += Vector3.right * speed;
        }
        else if (Input.GetKey(KeyCode.W))
        {
            basket.transform.position += Vector3.up * speed;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            basket.transform.position += Vector3.down * speed;
        }
    }
}
