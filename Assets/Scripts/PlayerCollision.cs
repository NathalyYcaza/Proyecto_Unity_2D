using UnityEngine;

// Define la derrota por contacto con objetos etiquetados como Obstacle. Autora: Nathaly Ycaza.
public class PlayerCollision : MonoBehaviour
{
    void OlisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            ControlNivel.Instance.GameOver();
        }
    }
}