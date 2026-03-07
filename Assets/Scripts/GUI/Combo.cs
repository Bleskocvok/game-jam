using TMPro;
using UnityEngine;


public class Combo : MonoBehaviour
{
    private int value = 1;
    private TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        UpdateText("");
    }

    public void Reset()
    {
        value = 1;
    }

    void FixedUpdate()
    {
        UpdateText();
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
