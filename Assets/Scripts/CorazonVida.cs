using UnityEngine;

// Recupera vida y conserva el corazón si el jugador ya tiene la vida completa. Autora: Nathaly Ycaza.
[RequireComponent(typeof(BoxCollider2D))]
public class CorazonVida : MonoBehaviour, IRecolectable
{
    [SerializeField, Min(1)] private int healing = 1;
    private bool collected;
    [SerializeField] private AudioClip collectSound;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    public void Recoger(PlayerHealth jugador)
    {
        if (!isActiveAndEnabled || collected)
            return;

        // Con vida completa el corazon permanece disponible.
        if (jugador == null || !jugador.Heal(healing))
            return;

        collected = true;
        GetComponent<BoxCollider2D>().enabled = false;
        AudioSource source = jugador.GetComponent<AudioSource>();
        if (collectSound != null && source != null)
            source.PlayOneShot(collectSound, 2f);
        Destroy(gameObject);
    }
}
