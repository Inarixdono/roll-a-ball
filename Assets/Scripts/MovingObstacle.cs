using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public Vector3 recorrido = new Vector3(6f, 0f, 0f);
    public float velocidad = 2f;

    private Rigidbody rb;
    private Vector3 inicio;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        inicio = transform.position;
    }

    void FixedUpdate()
    {
        float t = Mathf.PingPong(Time.time * velocidad, 1f);
        Vector3 destino = inicio + recorrido * t;
        if (rb != null) rb.MovePosition(destino);
        else transform.position = destino;
    }
}
