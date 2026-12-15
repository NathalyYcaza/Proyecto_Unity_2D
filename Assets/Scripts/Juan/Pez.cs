using UnityEngine;

// Pez que nada de lado a lado, metiéndose un poco en la roca antes de dar la vuelta. Autor: Juan Araujo.
public class Pez : CriaturaMarina
{
    [SerializeField] private bool empiezaIzquierda;
    [SerializeField] private float recorrido = 3.5f;

    private Vector3 inicio;
    private int direccion = 1;

    private void Start()
    {
        inicio = transform.position;
        if (empiezaIzquierda)
            direccion = -1;
        Girar();
    }

    protected override void Mover()
    {
        transform.position += Vector3.right * direccion * Velocidad * Time.deltaTime;

        // Al pasarse del recorrido por el lado hacia el que nada, da la vuelta.
        float distancia = (transform.position.x - inicio.x) * direccion;
        if (distancia >= recorrido)
        {
            direccion = -direccion;
            Girar();
        }
    }

    // Apunta la cabeza hacia donde nada.
    private void Girar()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, direccion == 1 ? -90f : 90f);
    }
}
