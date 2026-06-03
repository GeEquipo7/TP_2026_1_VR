using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI counterText;

    int stations;

    private void Awake()
    {
        Instance = this;
    }

    public void AddStation()
    {
        stations++;

        counterText.text =
            stations + "/3";

        if (stations >= 3)
        {
            FinishGame();
        }
    }

    void FinishGame()
    {
        float finalTime =
            GameSession.Instance
            .GetElapsedTime();

        FirebaseManager.Instance
            .SaveScore(finalTime);
    }
}