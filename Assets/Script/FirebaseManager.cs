using Firebase.Database;
using UnityEngine;
using System;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance;

    DatabaseReference dbRef;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        dbRef =
            FirebaseDatabase
            .DefaultInstance
            .RootReference;
    }

    public void SaveScore(
        float finalTime
    )
    {
        string key =
            dbRef
            .Child("scores")
            .Push()
            .Key;

        ScoreData data =
            new ScoreData
            {
                player = "Jugador",
                time = finalTime,
                date =
                DateTime.Now.ToString()
            };

        string json =
            JsonUtility.ToJson(data);

        dbRef
            .Child("scores")
            .Child(key)
            .SetRawJsonValueAsync(json);

        RankingManager.Instance
            .LoadRanking();
    }
}