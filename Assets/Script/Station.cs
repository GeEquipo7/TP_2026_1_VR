using UnityEngine;

public class Station : MonoBehaviour
{
    bool activated;

    Renderer rend;

    private void Start()
    {
        rend = GetComponent<Renderer>();

        rend.material.color = Color.red;
    }

    public void Activate()
    {
        if (activated)
            return;

        activated = true;

        rend.material.color = Color.green;

        GameManager.Instance.AddStation();
    }
}
