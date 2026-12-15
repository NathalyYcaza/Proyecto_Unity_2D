using UnityEngine;

// Sigue al jugador en horizontal con movimiento suavizado. Autora: Nathaly Ycaza.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Min(0)] private float speed = 5f;

    void LateUpdate()
    {
        if (player == null)
            return;

        float x = player.position.x + 2f;

        Vector3 target = new Vector3(
            x,
            transform.position.y,
            transform.position.z
        );

        transform.position = Vector3.Lerp(
            transform.position,
            target,
            speed * Time.deltaTime
        );
    }
}