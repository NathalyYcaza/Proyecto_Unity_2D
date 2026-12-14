using UnityEngine;

// Recorre la plataforma de ida y vuelta. Autor: Codex.
public class ErizoPatrulla : ErizoDesierto
{
    protected override Vector3 Desplazamiento(float progreso)
    {
        return Vector3.right * Recorrido * Mathf.PingPong(progreso * 2f, 1f);
    }
}
