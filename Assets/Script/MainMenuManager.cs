using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void StartGame()
    {
        GameSession.Instance.StartGame();

        SceneManager.LoadScene(
            "VRRoom"
        );
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}