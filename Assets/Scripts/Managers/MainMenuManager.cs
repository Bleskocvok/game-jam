using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels to Manage")]
    [SerializeField] private GameObject playButton;
    [SerializeField] private GameObject creditsPanel;
    [SerializeField] private GameObject closeButton;
    [SerializeField] private GameObject backButton;
    [SerializeField] private GameObject creditsButton;
    [SerializeField] private GameObject takBujujNeText;
    void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        creditsPanel.SetActive(false);
        playButton.SetActive(true);
        closeButton.SetActive(true);
        backButton.SetActive(false);
        creditsButton.SetActive(true);
        takBujujNeText.SetActive(true);
    }

    public void ShowCredits()
    {
        creditsPanel.SetActive(true);
        playButton.SetActive(false);
        closeButton.SetActive(false);
        backButton.SetActive(true);
        creditsButton.SetActive(false);
        takBujujNeText.SetActive(false);
    }
}
