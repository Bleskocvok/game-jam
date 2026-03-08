using System;
using UnityEngine;

public class KissyController : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    public float destroyYLimit = -6;


    [SerializeField] private Animator animator;
    [SerializeField] private Animator topAnimator;

    public AudioClip kissSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void Kiss()
    {
        AudioManager.Instance.PlayOneShotAudioClip(kissSound);
        animator.SetBool("kissed", true);
        Disappear();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //transform.Translate(Vector2.up * speed * Time.deltaTime);
        animator.SetBool("plopped", false);
        animator.SetBool("kissed", false);
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
            animator.SetBool("plopped", true);
    }

    void Update()
    {
        if (transform.position.y < destroyYLimit)
        {
            Destroy(gameObject);
        }
    }

    public void Disappear()
    {
        Utility.Instance.DoActionAfter(0.6f, delegate
        {
            topAnimator.SetTrigger("disappear");

            Utility.Instance.DoActionAfter(0.3f, delegate {
                Destroy(gameObject);
            });
        });
    }
}
