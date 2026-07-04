using UnityEngine;

public class BolaBolera : MonoBehaviour
{
    public float fuerzaDelante = 80f;
    public float fuerzaArriba = 5f;

    private Rigidbody rb;
    private bool lanzada = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Debug.Log("Script iniciado en la bola");
    }

    void Update()
    {
        if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && lanzada == false)
        {
            Debug.Log("Bola lanzada");

            Vector3 fuerza = new Vector3(0, fuerzaArriba, fuerzaDelante);
            rb.AddForce(fuerza, ForceMode.Impulse);

            lanzada = true;
        }
    }
}