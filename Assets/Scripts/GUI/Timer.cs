using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    private TextMeshProUGUI timerText;

    private int value;

    void Awake()
    {
        timerText = GetComponent<TextMeshProUGUI>();
    }

    public void ResetTimer()
    {
        value = GameManager.Instance.maxTime;
        UpdateText();

        StartCountdown();
    }

    private void StartCountdown()
    {
       StartCoroutine(StartCountDownHelper());
    }

    private IEnumerator StartCountDownHelper()
    {
        while (value > 0)
        {
            ChangeTime(-1);
            yield return new WaitForSeconds(1f);
        }

        GameManager.Instance.StartEndGame();
    }

    public void ChangeTime(int amount)
    {
        value += amount;
        UpdateText();
    }

    private void UpdateText()
    {
        timerText.text = value + "";
    }
}
