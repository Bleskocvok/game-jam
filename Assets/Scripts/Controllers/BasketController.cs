using System;
using UnityEngine;

public class BasketController : MonoBehaviour
{
    private bool collectedKiss = false;

    [SerializeField] private GameObject kissPrefab;
    [SerializeField] private ParticleSystem heartEffect;
    //[SerializeField] private float turningSpeed = 5f;

    private float horizontalInput;

    [Header("Physics Tuning")]
    public float acceleration = 50f;
    public float maxSpeed = 20;

    public Vector3 basePosition;
    private bool basePositionSet = false;

    public float minX = -1;
    public float maxX = 1;

    private int direction = 0;

    private float acceleratedSpeed = 0;

    public void ReSet()
    {
        // transform.position = new Vector3(-0.41f, -2.4f, 0f);
        if (!basePositionSet)
        {
            basePosition = transform.position;
            basePositionSet = true;
        }

        transform.position = basePosition;
    }
    private void Start()
    {
    }

    void UpdateControls()
    {
        if (!GameManager.Instance.IsPlaying())
            return;
        // Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);

        int sign = 0;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            sign--;
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            sign++;
        }

        if (direction != sign)
        {
            acceleratedSpeed = 0;
        }
        direction = sign;

        var currentSpeed = acceleratedSpeed * Time.deltaTime;
        transform.position += currentSpeed * Vector3.right;

        var x = transform.position.x;
        x = Math.Max(x, minX);
        x = Math.Min(x, maxX);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);

        if (Input.GetKey(KeyCode.Space) && collectedKiss)
        {
            shootKiss();
            collectedKiss = false;
        }
    }

    void Update()
    {
        UpdateControls();
    }

    void FixedUpdate()
    {
        acceleratedSpeed += direction * acceleration * Time.fixedDeltaTime;
        acceleratedSpeed = Math.Max(acceleratedSpeed, -maxSpeed);
        acceleratedSpeed = Math.Min(acceleratedSpeed, maxSpeed);
    }

    void CollectWord(GameObject obj)
    {
        var word = obj.GetComponent<wordController>();
        var collected = FindFirstObjectByType<CollectedWords>();

        collected.Collect(word.word, () => PlayHeartEffect(obj.transform));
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
            var combo = FindFirstObjectByType<Combo>().Value();
            wordController wcont = other.gameObject.GetComponent<wordController>();
            int maxLengthSound = wcont.soundEffects.Length;
            int clipNo = combo < maxLengthSound ? combo : maxLengthSound; 
            AudioManager.Instance.PlayOneShotAudioClip(wcont.soundEffects[clipNo - 1]);

            CollectWord(other.gameObject);

            Destroy(other.gameObject);
        }
    }

    public void PlayHeartEffect(Transform other)
    {
        if (heartEffect != null)
        {
            Vector3 spawnPosition = other.transform.position + new Vector3(0f, -2f, 0f);

            ParticleSystem effect = Instantiate(heartEffect, spawnPosition, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
        }
    }

    void shootKiss()
    {
        Instantiate(kissPrefab, transform.position, Quaternion.identity);
    }
}
