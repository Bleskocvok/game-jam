using UnityEngine;

public class BasketRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float turningSpeed = 5f;
    [SerializeField] private ParticleSystem moveParticlesRight;
    [SerializeField] private ParticleSystem moveParticlesLeft;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, 10f), Time.deltaTime * turningSpeed);
            moveParticlesRight.Play();
        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, -10f), Time.deltaTime * turningSpeed);
            moveParticlesLeft.Play();
        }
        else
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * turningSpeed);
            moveParticlesLeft.Stop();
            moveParticlesRight.Stop();
        }
    }
}
