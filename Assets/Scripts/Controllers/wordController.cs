using UnityEngine;

public enum Word
{
    TAK, BOJUJ, NE
};

public class wordController : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    public static float BEGIN_GRAVITY = 0.5f;

    public static float globalGravityMultiplier = BEGIN_GRAVITY;
    public float destroyYLimit = -6;
    private float bottomScreenY;

    public AudioClip[] soundEffects;

    public Word word;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        // Calculate the bottom of the screen in World Units
        // (0,0) is the bottom-left of the screen in Pixel space
        //Vector3 bottomEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        //Debug.Log(bottomEdge);

    }

    void Update()
    {
        // transform.Translate(Vector2.down * speed * Time.deltaTime);
        if (rb != null)
        {
            rb.gravityScale = globalGravityMultiplier;
        }
        if (transform.position.y < destroyYLimit)
        {
            Destroy(gameObject);
        }
    }

    public Word getWord() { return word; }
}
