using UnityEngine;

// Zona de agua: dentro de ella el jugador puede nadar hacia arriba sin límite y se hunde lentamente. Autor: Juan Araujo.
public class ZonaAgua : MonoBehaviour
{
    [SerializeField] private float impulsoNado = 2.5f;
    [SerializeField] private float gravedadEnAgua = 0.8f;
    [SerializeField] private float velocidadMaxHundimiento = 2.5f;
    [SerializeField] private AudioClip sonidoNado;

    private Rigidbody2D jugador;
    private AudioSource audioJugador;
    private float gravedadOriginal;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.GetComponentInParent<PlayerHealth>() == null)
            return;

        jugador = otro.attachedRigidbody;
        audioJugador = jugador.GetComponent<AudioSource>();
        gravedadOriginal = jugador.gravityScale;
        jugador.gravityScale = gravedadEnAgua;
    }

    private void OnTriggerExit2D(Collider2D otro)
    {
        if (jugador == null || otro.attachedRigidbody != jugador)
            return;

        jugador.gravityScale = gravedadOriginal;
        jugador = null;
    }

    private void Update()
    {
        if (jugador == null || Time.timeScale == 0f || !Input.GetButtonDown("Jump"))
            return;

        jugador.linearVelocity = new Vector2(jugador.linearVelocity.x, impulsoNado);
        if (audioJugador != null && sonidoNado != null)
            audioJugador.PlayOneShot(sonidoNado);
    }

    private void FixedUpdate()
    {
        if (jugador == null)
            return;

        // Limita la velocidad vertical: subida suave al nadar y caída lenta al hundirse.
        float velocidadY = Mathf.Clamp(jugador.linearVelocity.y, -velocidadMaxHundimiento, impulsoNado);
        jugador.linearVelocity = new Vector2(jugador.linearVelocity.x, velocidadY);
    }
}
