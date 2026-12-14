using UnityEngine;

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