using TMPro;
using UnityEngine;


public class Combo : MonoBehaviour
{
    private int value = 0;
    private TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        UpdateText("");
    }

    public int Value() => value;

    public void Add(int add)
    {
        value += add;
        UpdateText();
    }

    private void UpdateText()
    {
        text.text = "x " + value;
    }

    private void UpdateText(string str)
    {
        text.text = str;
    }

}
