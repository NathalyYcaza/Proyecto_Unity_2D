using UnityEngine;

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