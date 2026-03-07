using UnityEngine;

public class KissController : MonoBehaviour
{
    [SerializeField] private float speed = 5;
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
        if(other.gameObject.tag == "Face")
        {
            Debug.Log("Kiss collided with face");
        }
    }
}
