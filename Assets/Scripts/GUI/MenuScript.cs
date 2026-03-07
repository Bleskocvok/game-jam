using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    private const int MENU_SCENE_NO = 0;
    private const int GAME_SCENE_NO = 1;

    public void StartGame()
    {
        SceneManager.LoadScene(GAME_SCENE_NO);
    }

    public void QuitGame()
    {
        /*if (Application.isEditor)
            UnityEditor.EditorApplication.isPlaying = false;
        else*/
            Application.Quit(); 
    }

    public void ReStartGame()
    {
        GameManager.Instance.ResetGame();

    }

    public void GoBackToMainMenu()
    {
        SceneManager.LoadScene(MENU_SCENE_NO);

    }
}
