using UnityEngine;
using TMPro;

public class ScoreSync : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI myText;
    [SerializeField] private Score sourceScore;

    private void Start()
    {        

        if (sourceScore == null)
        {
            Debug.LogWarning("ScoreSync: No Score script found in the scene!");
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateFinalScore()
    {
        myText.text = "Final score " + sourceScore.Value();
    }
}
