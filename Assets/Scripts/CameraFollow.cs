using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float speed = 5f;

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