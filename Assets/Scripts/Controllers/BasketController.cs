using UnityEngine;

public class BasketController : MonoBehaviour
{
    private bool collectedKiss = false;

    public float speed = 10;

    [SerializeField] private GameObject kissPrefab;
    [SerializeField] private ParticleSystem heartEffect;
    //[SerializeField] private float turningSpeed = 5f;

    private Rigidbody2D rb;
    private float horizontalInput;

    [Header("Physics Tuning")]
    public float acceleration = 50f;
    public float maxSpeed = 10f;
    public void ReSet()
    {
        transform.position = new Vector3(-0.41f, -2.4f, 0f);
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void UpdateControls()
    {
        if (!GameManager.Instance.IsPlaying())
            return;
        Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);

        var currentSpeed = speed * Time.deltaTime;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += pos.x < 0.0 ? Vector3.zero : Vector3.left * currentSpeed;
            //transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, 10f), Time.deltaTime * turningSpeed);
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += 1.0 < pos.x ? Vector3.zero : Vector3.right * currentSpeed;
            //transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, -10f), Time.deltaTime * turningSpeed);
        }
        else
        {
            //transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * turningSpeed);
        }
        if (Input.GetKey(KeyCode.Space) && collectedKiss)
        {
            shootKiss();
            collectedKiss = false;
        }

        // else if (Input.GetKey(KeyCode.W))
        // {
        //     transform.position += 1.0 < pos.y ? Vector3.zero : Vector3.up * currentSpeed;
        // }
        // else if (Input.GetKey(KeyCode.S))
        // {
        //     transform.position += pos.y < 0.0 ? Vector3.zero : Vector3.down * currentSpeed;
        // }
    }

    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        //UpdateControls();

    }
    void FixedUpdate()
    {
        ApplyMovement();
    }

    void ApplyMovement()
    {        
        if (Mathf.Abs(horizontalInput) > 0.1f)
        {
            rb.AddForce(new Vector2(horizontalInput * acceleration, 0));
        }
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, maxSpeed);
        }
    }

    void CollectWord(GameObject obj)
    {
        var word = obj.GetComponent<wordController>();
        var collected = FindFirstObjectByType<CollectedWords>();

        collected.Collect(word.word);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Kiss"))
        {
            collectedKiss = true;
            Debug.Log("collected kiss");
        }
        if (other.gameObject.CompareTag("Word"))
        {
            CollectWord(other.gameObject);
            var score = FindFirstObjectByType<Score>().Value();
            wordController wcont = other.gameObject.GetComponent<wordController>();
            int maxLengthSound = wcont.soundEffects.Length;
            int clipNo = score < maxLengthSound ? score : maxLengthSound - 1; 
            //AudioManager.Instance.PlayOneShotAudioClip(wcont.soundEffects[clipNo]);

            if (heartEffect != null)
            {                
                heartEffect.Play();
            }
            Destroy(other.gameObject);
        }
    }
    void shootKiss()
    {
        Instantiate(kissPrefab, transform.position, Quaternion.identity);
    }
}
