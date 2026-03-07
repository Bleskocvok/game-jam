using UnityEngine;

public class BasketController : MonoBehaviour
{
    private bool collectedKiss = false;

    public float speed = 10;

    [SerializeField] private GameObject kissPrefab;
    [SerializeField] private ParticleSystem heartEffect;
    public void ReSet()
    {
        transform.position = new Vector3(-0.41f, -2.4f, 0f);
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
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += 1.0 < pos.x ? Vector3.zero : Vector3.right * currentSpeed;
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
        UpdateControls();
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
