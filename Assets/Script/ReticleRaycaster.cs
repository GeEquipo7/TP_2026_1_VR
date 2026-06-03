using UnityEngine;

public class ReticleRaycaster : MonoBehaviour
{
    public float gazeTime = 2f;

    float timer;

    Station currentStation;

    void Update()
    {
        Ray ray =
            new Ray(
                transform.position,
                transform.forward
            );

        if (
            Physics.Raycast(
                ray,
                out RaycastHit hit
            )
        )
        {
            Station station =
                hit.collider.GetComponent<Station>();

            if (station != null)
            {
                if (currentStation != station)
                {
                    timer = 0;
                    currentStation = station;
                }

                timer += Time.deltaTime;

                if (timer >= gazeTime)
                {
                    station.Activate();

                    timer = 0;
                }
            }
        }
        else
        {
            timer = 0;
            currentStation = null;
        }
    }
}