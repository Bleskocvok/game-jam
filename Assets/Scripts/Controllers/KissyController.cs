using System;
using UnityEngine;

public class KissyController : MonoBehaviour
{
    [SerializeField] private float speed = 5;

    [SerializeField] private Animator animator;

    public AudioClip kissSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void Kiss()
    {
        AudioManager.Instance.PlayOneShotAudioClip(kissSound);
        animator.SetBool("kissed", true);
        Utility.Instance.DoActionAfter(0.6f, () => Destroy(gameObject));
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
}
