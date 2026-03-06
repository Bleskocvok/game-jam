using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    private int value = 0;
    private TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        UpdateText();
    }

    public void Add(int add)
    {
        value += add;
    }

    private void UpdateText()
    {
        text.text = "Score: " + value;
    }
}
