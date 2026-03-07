using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Highlight : MonoBehaviour
{
    private TextMeshProUGUI text;
    private Image frameImage;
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

        if (frameImage == null)
        {
            frameImage = GetComponentInParent<Image>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MarkNext()
    {
        text.color = collectedWords.nextColor;
        if (frameImage != null) frameImage.enabled = true; 
    }

    public void MarkDone()
    {
        text.color = collectedWords.doneColor;
        if (frameImage != null) frameImage.enabled = false; 
    }

    public void MarkInactive()
    {
        text.color = collectedWords.inactiveColor;
        if (frameImage != null) frameImage.enabled = false; 
    }
}
