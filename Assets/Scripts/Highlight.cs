using TMPro;
using UnityEngine;

public class Highlight : MonoBehaviour
{
    private TextMeshProUGUI text;

    private CollectedWords collectedWords;

    public Word word;
    private void Awake()
    {
        if (text == null)
        {
            text = GetComponent<TextMeshProUGUI>();
        }
        if (collectedWords == null)
        {
            collectedWords = GetComponentInParent<CollectedWords>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MarkNext()
    {
        if (text != null && collectedWords != null)
        {
            text.color = collectedWords.nextColor;
        }
        else
        {
            Debug.LogError($"Highlight on {gameObject.name} is missing Text or CollectedWords ref!");
        }
    }

    public void MarkDone()
    {
        text.color = collectedWords.doneColor;
    }

    public void MarkInactive()
    {
        text.color = collectedWords.inactiveColor;
    }
}
