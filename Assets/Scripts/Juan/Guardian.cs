using System.Collections;
using UnityEngine;

// Guardián de la guarida: al ver al jugador lo persigue sin parar hasta la meta, descansando un momento tras golpearlo. Autor: Juan Araujo.
public class Guardian : CriaturaMarina
{
    [SerializeField] private float radioVision = 4.5f;
    [SerializeField] private float tiempoDescanso = 1.5f;

    private EstadoGuardian estado = EstadoGuardian.Vigilar;
    private Transform jugador;
    private Vector3 casa;

    private void Start()
    {
        casa = transform.position;
        jugador = FindFirstObjectByType<PlayerHealth>().transform;
    }

    protected override void Mover()
    {
        switch (estado)
        {
            case EstadoGuardian.Vigilar:
                if (Vector2.Distance(jugador.position, casa) < radioVision)
                    estado = EstadoGuardian.Perseguir;
                break;

            case EstadoGuardian.Perseguir:
                transform.position = Vector3.MoveTowards(transform.position, jugador.position, Velocidad * Time.deltaTime);
                break;

            case EstadoGuardian.Descansar:
                break;
        }
    }

    protected override void AlTocarJugador(IDanable objetivo)
    {
        if (estado == EstadoGuardian.Descansar)
            return;

        base.AlTocarJugador(objetivo);
        StartCoroutine(Descansar());
    }

    // Tras golpear, el guardián se queda quieto un momento para que el jugador pueda escapar.
    private IEnumerator Descansar()
    {
        estado = EstadoGuardian.Descansar;
        yield return new WaitForSeconds(tiempoDescanso);
        estado = EstadoGuardian.Perseguir;
    }
}
