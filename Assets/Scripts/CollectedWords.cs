using UnityEngine;
using System.Collections.Generic;

public class CollectedWords : MonoBehaviour
{
    [Header("Colors")]
    public Color doneColor;
    public Color nextColor;
    public Color inactiveColor;

    [Header("Game Logic")]
    public Word[] order;
    public List<Word> current = new List<Word>();

    [Header("References")]    
    [SerializeField] private List<Highlight> wordHighlights = new List<Highlight>();

    void Start()
    {
        Reset();
    }

    public void Reset()
    {
        current.Clear();
        UpdateAllVisuals();
    }

    public void Collect(Word word, System.Action afterAction)
    {
        if (current.Count >= order.Length) return;
                

        var score = FindFirstObjectByType<Score>();
        bool ok = order[current.Count] == word;
        
        var combo = FindFirstObjectByType<Combo>();        
        if (!ok)
        {
            score.Add(1);
            combo.Reset();
            Reset();
            if(word != Word.TAK)
                return;
        }

        current.Add(word);

        if (current.Count == order.Length)
        {
            combo.Add(1);
            score.Add(combo.Value());
            afterAction?.Invoke();
            Reset();
            return;
        }

        score.Add(combo.Value());
        afterAction?.Invoke();
        UpdateAllVisuals();
    }

    private void UpdateAllVisuals()
    {
        for (int i = 0; i < wordHighlights.Count; i++)
        {
            if (i < current.Count)
            {
                wordHighlights[i].MarkDone();
            }
            else if (i == current.Count)
            {
                wordHighlights[i].MarkNext();
            }
            else
            {
                wordHighlights[i].MarkInactive();
            }
        }
    }
}