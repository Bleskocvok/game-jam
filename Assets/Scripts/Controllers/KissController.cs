using UnityEngine;

public class KissController : MonoBehaviour
{
    [SerializeField] private float speed = 8;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Face")
        {
            GameManager.Instance.timer.ChangeTime(GameManager.Instance.bonusTime);
            GameManager.Instance.timer.PlayPopAnim();

            other.gameObject.GetComponent<FaceController>().Disappear();
            Destroy(gameObject);
        }
    }
}
