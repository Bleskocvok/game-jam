using UnityEngine;

public class CollectedWords : MonoBehaviour
{
    public Color doneColor;
    public Color nextColor;
    public Color inactiveColor;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void Collect(Word word)
    {
        foreach (Transform child in transform)
        {
            GameObject obj = child.gameObject;
            var highlight = obj.GetComponent<Highlight>();

            if (highlight.word == word)
                highlight.MarkDone();
        }
    }
}
