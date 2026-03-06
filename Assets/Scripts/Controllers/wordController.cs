using UnityEngine;

public class wordController : MonoBehaviour
{
    public float speed = 5f;
    void Start()
    {
        
    }
    void Update()
    {        
        transform.Translate(Vector2.down * speed * Time.deltaTime);
    }
}
