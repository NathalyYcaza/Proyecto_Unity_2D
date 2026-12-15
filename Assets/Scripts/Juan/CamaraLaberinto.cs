using UnityEngine;

// Cámara del laberinto de agua: sigue al jugador en ambos ejes sin mostrar nada fuera del mapa. Autor: Juan Araujo.
[RequireComponent(typeof(Camera))]
public class CamaraLaberinto : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private float suavizado = 5f;
    [SerializeField] private Vector2 esquinaInferiorIzquierda;
    [SerializeField] private Vector2 esquinaSuperiorDerecha;

    private Camera camara;

    private void Awake()
    {
        camara = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        float altoMedio = camara.orthographicSize;
        float anchoMedio = altoMedio * camara.aspect;

        // La cámara se queda dentro de los bordes del mapa aunque el jugador esté cerca de ellos.
        float x = Mathf.Clamp(jugador.position.x, esquinaInferiorIzquierda.x + anchoMedio, esquinaSuperiorDerecha.x - anchoMedio);
        float y = Mathf.Clamp(jugador.position.y, esquinaInferiorIzquierda.y + altoMedio, esquinaSuperiorDerecha.y - altoMedio);

        Vector3 destino = new Vector3(x, y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, destino, suavizado * Time.deltaTime);
    }
}
