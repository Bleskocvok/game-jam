using UnityEngine;

public class BasketRotation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private float turningSpeed = 5f;
    [SerializeField] private ParticleSystem moveParticlesRight;
    [SerializeField] private ParticleSystem moveParticlesLeft;

    private ParticleSystem.EmissionModule rightEmission;
    private ParticleSystem.EmissionModule leftEmission;
    void Start()
    {
        rightEmission = moveParticlesRight.emission;
        leftEmission = moveParticlesLeft.emission;        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, 10f), Time.deltaTime * turningSpeed);
            rightEmission.enabled = true; 
            leftEmission.enabled = false;

        }
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, -10f), Time.deltaTime * turningSpeed);
            leftEmission.enabled = true;
            rightEmission.enabled = false;
        }
        else
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.identity, Time.deltaTime * turningSpeed);
            leftEmission.enabled = false;
            rightEmission.enabled = false;
        }
    }
}
