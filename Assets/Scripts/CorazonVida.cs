using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class CorazonVida : MonoBehaviour
{
    [SerializeField, Min(1)] private int healing = 1;
    private bool collected;
    public AudioClip collectSound;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryCollect(other);
    }

    private void TryCollect(Collider2D other)
    {
        if (!isActiveAndEnabled || collected)
            return;

        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health == null || !health.Heal(healing))
            return;

        // Con vida completa el corazon permanece disponible.
        collected = true;
        GetComponent<BoxCollider2D>().enabled = false;
        AudioSource source = health.GetComponent<AudioSource>();
        if (collectSound != null && source != null)
            source.PlayOneShot(collectSound, 2f);
        Destroy(gameObject);
    }
}
