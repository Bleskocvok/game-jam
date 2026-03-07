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

        if (wordHighlights.Count == 0) return;

        // Visual Reset
        wordHighlights[0].MarkNext();
        for (int i = 1; i < wordHighlights.Count; i++)
        {
            wordHighlights[i].MarkInactive();
        }
    }

<<<<<<< Updated upstream
    public void Collect(Word word, System.Action afterAction)
    {
=======
    public void Collect(Word word)
    {        
>>>>>>> Stashed changes
        if (current.Count >= order.Length)
            current.Clear();

        bool ok = order[current.Count] == word;

        var score = FindFirstObjectByType<Score>();
        var combo = FindFirstObjectByType<Combo>();

        if (!ok)
        {
            score.Add(1);
            combo.Reset();
            Reset();
            return;
        }

        // Add word to our collected list
        current.Add(word);

        // Update Score/Combo
        if (current.Count == order.Length)
        {
            combo.Add(1);
        }
        score.Add(combo.Value());

<<<<<<< Updated upstream
        var list = HighlightsOfChildren();
        for (int i = 0; i < current.Count + 1; i++)
        {
            list[i].MarkDone();
        }

        if (current.Count + 1 < list.Count)
        {
            list[current.Count + 1].MarkNext();
        }

        for (int i = current.Count + 2; i < list.Count; i++)
        {
            list[i].MarkInactive();
        }

        current.Add(word);

        afterAction();
=======
        // Update the visuals for all frames
        UpdateAllVisuals();
>>>>>>> Stashed changes
    }

    private void UpdateAllVisuals()
    {
        for (int i = 0; i < wordHighlights.Count; i++)
        {
            // Already collected
            if (i < current.Count)
            {
                wordHighlights[i].MarkDone();
            }
            // The one to get next
            else if (i == current.Count)
            {
                wordHighlights[i].MarkNext();
            }
            // Future words
            else
            {
                wordHighlights[i].MarkInactive();
            }
        }
    }
}