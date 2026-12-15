using UnityEngine;

// Clase base de las criaturas del nivel de agua: cada una se mueve a su manera y daña al jugador al tocarlo. Autor: Juan Araujo.
public abstract class CriaturaMarina : MonoBehaviour
{
    [SerializeField] private float velocidad = 2f;
    [SerializeField] private int danio = 1;

    public float Velocidad
    {
        get => velocidad;
        set => velocidad = Mathf.Clamp(value, 0f, 10f);
    }

    public int Danio
    {
        get => danio;
        set => danio = Mathf.Max(1, value);
    }

    private void Update()
    {
        Mover();
    }

    // Cada criatura define su propio movimiento.
    protected abstract void Mover();

    // Sirve a las criaturas que rebotan: dice si a esa distancia hay roca.
    protected bool HayRocaDelante(Vector2 direccion, float distancia)
    {
        return Physics2D.Raycast(transform.position, direccion, distancia, LayerMask.GetMask("Ground"));
    }

    protected virtual void AlTocarJugador(IDanable objetivo)
    {
        objetivo.RecibirDanio(Danio);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        IDanable objetivo = otro.GetComponentInParent<IDanable>();
        if (objetivo != null)
            AlTocarJugador(objetivo);
    }
}
