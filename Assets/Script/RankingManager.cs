using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class RankingManager : MonoBehaviour
{
    public static RankingManager Instance;

    Thread rankingThread;

    List<float> scores =
        new List<float>();

    private void Awake()
    {
        Instance = this;
    }

    public void LoadRanking()
    {
        rankingThread =
            new Thread(
                ProcessRanking
            );

        rankingThread.Start();
    }

    void ProcessRanking()
    {
        scores.Sort();

        Debug.Log(
            "Ranking procesado en hilo secundario"
        );
    }

    private void OnDestroy()
    {
        if (
            rankingThread != null
        )
        {
            rankingThread.Abort();
        }
    }
}