using TMPro;
using UnityEngine;


public class Combo : MonoBehaviour
{
    public AudioClip[] comboLostSounds;
    public TextMeshProUGUI text;
    public Animator animator;

    private int value = 1;

    /*void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }*/

    public void Reset()
    {
        if (value > 1)
        {
            AudioManager.Instance.PlayOneShotAudioClip(comboLostSounds[Random.Range(0, comboLostSounds.Length)]);
            animator.SetTrigger("lost");
        }

        value = 1;
    }

   /* void FixedUpdate()
    {
        UpdateText();
    }*/

    public int Value() => value;

    public void Add(int add)
    {
        if (value >= 1 && add == 1) animator.SetTrigger("pop");

        value += add;

        Utility.Instance.DoActionAfter(add > 0 ? 0f : 1f, UpdateText);
    }

    private void UpdateText()
    {
        text.text = "x " + Mathf.Max(2, value);
    }
}
