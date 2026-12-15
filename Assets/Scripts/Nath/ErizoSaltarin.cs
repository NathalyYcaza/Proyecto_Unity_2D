using UnityEngine;

// Hace que el erizo salte y aterrice en el mismo punto. Responsable de integración: Nathaly Ycaza.
public class ErizoSaltarin : ErizoDesierto
{
    protected override Vector3 Desplazamiento(float progreso)
    {
        return Vector3.up * Recorrido * 4f * progreso * (1f - progreso);
    }
}
