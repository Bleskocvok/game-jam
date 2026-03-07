using UnityEngine;

public enum Word
{
    TAK, BOJUJ, NE
};

public class wordController : MonoBehaviour
{
    public float speed = 5f;
    public float destroyYLimit = -6;
    private float bottomScreenY;

    public Word word;

    void Start()
    {
        // Calculate the bottom of the screen in World Units
        // (0,0) is the bottom-left of the screen in Pixel space
        //Vector3 bottomEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        //Debug.Log(bottomEdge);

    }
    void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log(other.gameObject.name);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);
    }

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);
        if (transform.position.y < destroyYLimit)
        {
            Destroy(gameObject);
        }
    }

    public Word getWord() { return word; }
}
