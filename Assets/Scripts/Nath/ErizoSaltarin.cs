using UnityEngine;

// Salta y aterriza en el mismo punto. Autor: Codex.
public class ErizoSaltarin : ErizoDesierto
{
    protected override Vector3 Desplazamiento(float progreso)
    {
        return Vector3.up * Recorrido * 4f * progreso * (1f - progreso);
    }
}
