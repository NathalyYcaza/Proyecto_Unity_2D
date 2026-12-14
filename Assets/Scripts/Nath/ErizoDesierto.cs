using System.Collections;
using UnityEngine;

// Alterna el descanso, el aviso y el movimiento. Autor: Codex.
public abstract class ErizoDesierto : MonoBehaviour
{
    private enum Estado { Descanso, Aviso, Movimiento }

    [SerializeField, Min(0)] private float recorrido = 1f;
    [SerializeField, Min(0.1f)] private float duracion = 1f;
    [SerializeField, Min(0)] private float pausa = 1f;

    protected float Recorrido => Mathf.Max(0f, recorrido);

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
                    yield return new WaitForSeconds(pausa);
                    estado = Estado.Aviso;
                    break;
                case Estado.Aviso:
                    sprite.color = new Color(1f, 0.55f, 0.3f);
                    yield return new WaitForSeconds(0.4f);
                    sprite.color = Color.white;
                    estado = Estado.Movimiento;
                    break;
                case Estado.Movimiento:
                    for (float tiempo = 0; tiempo < duracion; tiempo += Time.deltaTime)
                    {
                        transform.position = origen + Desplazamiento(tiempo / duracion);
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
