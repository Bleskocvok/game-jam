using UnityEngine;

public class CreditScroll : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 50f;
    [SerializeField] private Vector3 startPosition;

    private bool hasStartPosition = false;

    void Awake()
    {
        // Capture the initial position set in the Inspector
        if (!hasStartPosition)
        {
            startPosition = transform.localPosition;
            hasStartPosition = true;
        }
    }

    // This runs every time the GameObject is set to Active(true)
    void OnEnable()
    {
        if (hasStartPosition)
        {
            transform.localPosition = startPosition;
        }
    }

    void Update()
    {
        transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);
    }
}