using UnityEngine;

public class FaceController : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    public float destroyYLimit = -6;

    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.y < destroyYLimit)
        {
            Destroy(gameObject);
        }
    }

    public void Disappear()
    {
        animator.SetTrigger("disappear");

        Utility.Instance.DoActionAfter(0.3f, delegate {
            Destroy(gameObject);
        });
    }

}
