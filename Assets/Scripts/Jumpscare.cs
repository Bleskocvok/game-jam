using UnityEngine;

public class Jumpscare : MonoBehaviour
{
    public float growSpeed = 5f;
    public float fadeSpeed = 2f;

    public float movementDown = 0;

    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        transform.localScale = Vector3.one * 0.5f;

        Color c = sr.color;
        c.a = 1f;
        sr.color = c;
    }

    void Update()
    {
        var growth = Vector3.one * growSpeed * Time.deltaTime;
        transform.localScale += growth;
        transform.position = new Vector3(transform.position.x, transform.position.y - growth.y * movementDown, transform.position.z);

        Color c = sr.color;
        c.a -= fadeSpeed * Time.deltaTime;
        sr.color = c;

        if (c.a <= 0)
        {
            Destroy(gameObject);
        }
    }
}
