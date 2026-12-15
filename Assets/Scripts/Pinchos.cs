using UnityEngine;

// Aplica daño mientras el jugador toca los pinchos. Autora: Nathaly Ycaza.
[RequireComponent(typeof(BoxCollider2D))]
public class Pinchos : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 1;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DamagePlayer(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // PlayerHealth limita el dano a un golpe por segundo.
        DamagePlayer(other);
    }

    private void DamagePlayer(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (isActiveAndEnabled && health != null)
            health.TakeDamage(damage);
    }
}
