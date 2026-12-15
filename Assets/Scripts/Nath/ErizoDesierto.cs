using System.Collections;
using UnityEngine;

// Alterna el descanso, el aviso y el movimiento de los erizos. Responsable de integración: Nathaly Ycaza.
public abstract class ErizoDesierto : MonoBehaviour
{
    private enum Estado { Descanso, Aviso, Movimiento }

    [SerializeField, Min(0)] private float recorrido = 1f;
    [SerializeField, Min(0.1f)] private float duracion = 1f;
    [SerializeField, Min(0)] private float pausa = 1f;

    public float Recorrido
    {
        get => recorrido;
        set => recorrido = Mathf.Max(0f, value);
    }

    public float Duracion
    {
        get => duracion;
        set => duracion = Mathf.Max(0.1f, value);
    }

    public float Pausa
    {
        get => pausa;
        set => pausa = Mathf.Max(0f, value);
    }

    // Unity escribe directamente en los campos al cargar la escena o editar el Inspector.
    protected void OnValidate() => ValidarMovimiento();
    protected void Awake() => ValidarMovimiento();

    private void ValidarMovimiento()
    {
        Recorrido = recorrido;
        Duracion = duracion;
        Pausa = pausa;
    }

    protected IEnumerator Start()
    {
        Vector3 origen = transform.position;
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Estado estado = Estado.Descanso;

        while (true)
        {
            switch (estado)
            {
                case Estado.Descanso:
                    yield return new WaitForSeconds(Pausa);
                    estado = Estado.Aviso;
                    break;
                case Estado.Aviso:
                    sprite.color = new Color(1f, 0.55f, 0.3f);
                    yield return new WaitForSeconds(0.4f);
                    sprite.color = Color.white;
                    estado = Estado.Movimiento;
                    break;
                case Estado.Movimiento:
                    for (float tiempo = 0; tiempo < Duracion; tiempo += Time.deltaTime)
                    {
                        transform.position = origen + Desplazamiento(tiempo / Duracion);
                        yield return null;
                    }
                    transform.position = origen;
                    estado = Estado.Descanso;
                    break;
            }
        }
    }

    protected abstract Vector3 Desplazamiento(float progreso);
}
