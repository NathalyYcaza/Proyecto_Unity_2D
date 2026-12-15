using UnityEngine;

// Desplaza al erizo de un extremo al otro de la patrulla. Responsable de integración: Nathaly Ycaza.
public class ErizoPatrulla : ErizoDesierto
{
    protected override Vector3 Desplazamiento(float progreso)
    {
        return Vector3.right * Recorrido * Mathf.PingPong(progreso * 2f, 1f);
    }
}
