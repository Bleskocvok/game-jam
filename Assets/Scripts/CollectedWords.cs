using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class CollectedWords : MonoBehaviour
{
    public Color doneColor;
    public Color nextColor;
    public Color inactiveColor;

    public Word[] order;
    public List<Word> current = new List<Word>();

    void Start()
    {
        Reset();
    }

    void Update()
    {
    }

    List<Highlight> HighlightsOfChildren()
    {
        var list = new List<Highlight>();
        foreach (Transform child in transform)
        {
            GameObject obj = child.gameObject;
            var highlight = obj.GetComponent<Highlight>();
            list.Add(highlight);
        }
        return list;
    }

    public void Reset()
    {
        current.Clear();
        var list = HighlightsOfChildren();
        list[0].MarkNext();
        for (int i = 1; i < list.Count; i++)
            list[i].MarkInactive();
    }

    public void Collect(Word word, System.Action afterAction)
    {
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

        if (current.Count == order.Length - 1)
            combo.Add(1);

        score.Add(combo.Value());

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
    }
}
