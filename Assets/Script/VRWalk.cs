using UnityEngine;

public class VRWalk : MonoBehaviour
{
    public Transform vrCamara;
    public float angulo = 20.0f;
    public float speed = 3.0f;
    public bool move;

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();

    }

    void Update()
    {
        if (vrCamara.eulerAngles.x >= angulo && vrCamara.eulerAngles.x < 60.0f)
        {
            move = true;
        }
        else
        {
            move = false;
        }
        if (move)
        {
            Vector3 direccion = vrCamara.TransformDirection(Vector3.forward);
            controller.SimpleMove(direccion * speed);
        }
    }
}


