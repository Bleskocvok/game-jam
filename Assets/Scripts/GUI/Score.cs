using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements.Experimental;

public class Score : MonoBehaviour
{
    private int value = 0;
    private TextMeshProUGUI text;

    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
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
        text.text = "Score: " + value;
    }


}
