using UnityEngine;

// Activa la victoria cuando el jugador toca la bandera. Autora: Nathaly Ycaza.
public class Bandera : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ControlNivel.Instance.Victoria();
        }
    }
}