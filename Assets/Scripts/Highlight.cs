using TMPro;
using UnityEngine;

public class Highlight : MonoBehaviour
{
    private TextMeshProUGUI text;

    private CollectedWords collectedWords;

    public Word word;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        collectedWords = FindFirstObjectByType<CollectedWords>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MarkNext()
    {
        text.color = collectedWords.nextColor;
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
