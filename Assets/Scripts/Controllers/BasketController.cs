using System;
using UnityEngine;

public class BasketController : MonoBehaviour
{
    private int collectedKissy = 0;

    [SerializeField] private GameObject kissPrefab;
    [SerializeField] private ParticleSystem heartEffect;
    [SerializeField] private ParticleSystem particleOnKiss;
    //[SerializeField] private float turningSpeed = 5f;

    [SerializeField] private GameObject jumpscarePrefab;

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

    public float startingSpeed = 0;

    private GameObject kissyGuy;

    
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
        if (collectedKissy > 0 && Input.GetKey(KeyCode.Space))
        {
            shootKiss();
            collectedKissy--;
        }

        if (direction != sign)
        {
            acceleratedSpeed = sign * startingSpeed;
        }
        direction = sign;

        var currentSpeed = acceleratedSpeed * Time.deltaTime;
        transform.position += currentSpeed * Vector3.right;

        var x = transform.position.x;
        x = Math.Max(x, minX);
        x = Math.Min(x, maxX);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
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
        var combo = FindFirstObjectByType<Combo>().Value();

        collected.Collect(word.word, delegate {
            PlayHeartEffect(obj.transform);
            int maxLengthSound = word.soundEffects.Length;
            int clipNo = combo < maxLengthSound ? combo : maxLengthSound;
            AudioManager.Instance.PlayOneShotAudioClip(word.soundEffects[clipNo - 1]);
        });
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Kiss"))
        {
            if (kissyGuy != null)
                Destroy(kissyGuy);

            collectedKissy++;
            kissyGuy = other.gameObject;
            kissyGuy.transform.SetParent(transform, true);
            kissyGuy.GetComponent<Rigidbody2D>().simulated = false;
        }
        if (other.gameObject.CompareTag("Face"))
        {
            Destroy(other.gameObject);
            if (jumpscarePrefab != null)
                Instantiate(jumpscarePrefab, Vector3.zero, Quaternion.identity);
            Debug.Log("collected face");
        }
        if (other.gameObject.CompareTag("Word"))
        {            
            /*var combo = FindFirstObjectByType<Combo>().Value();
            wordController wcont = other.gameObject.GetComponent<wordController>();
            int maxLengthSound = wcont.soundEffects.Length;
            int clipNo = combo < maxLengthSound ? combo : maxLengthSound; 
            AudioManager.Instance.PlayOneShotAudioClip(wcont.soundEffects[clipNo - 1]);*/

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
        if(particleOnKiss != null)
        {
            ParticleSystem effect = Instantiate(particleOnKiss, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration + effect.main.startLifetime.constantMax);
        }
        Utility.Instance.CreateObject(kissPrefab, transform.parent, kissyGuy.transform.position);
        var kissy_controller = kissyGuy.GetComponent<KissyController>();
        kissy_controller.Kiss();
    }
}
