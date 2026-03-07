using UnityEngine;

public class BasketController : MonoBehaviour
{
    private bool collectedKiss = false;
    public void Initialize()
    {
        
    }

    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Kiss")
        {
            collectedKiss = true;
            Debug.Log("collected kiss");
        }        
        Debug.Log("collided from basket regular enter");

    }
}
