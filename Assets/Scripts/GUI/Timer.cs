using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public Image timerImage;
    public AudioClip timerAudio;
    public Animator animator;

    private int value;

   /* void Awake()
    {
        timerText = GetComponent<TextMeshProUGUI>();
    }*/

    public void ResetTimer()
    {
        value = GameManager.Instance.maxTime;
        UpdateTextAndImage();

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

            if (value < 5) AudioManager.Instance.PlayInLoop(timerAudio, 5f);

            yield return new WaitForSeconds(1f);
        }

        GameManager.Instance.StartEndGame();
    }

    public void ChangeTime(int amount)
    {
        value += amount;
        if (value > GameManager.Instance.maxTime) value = GameManager.Instance.maxTime;
        UpdateTextAndImage();
    }

    private void UpdateTextAndImage()
    {
        timerText.text = value + "";
        timerImage.fillAmount = value * 1.0f / GameManager.Instance.maxTime; 
    }

    public void PlayPopAnim()
    {
        animator.SetTrigger("pop");
    }
}
