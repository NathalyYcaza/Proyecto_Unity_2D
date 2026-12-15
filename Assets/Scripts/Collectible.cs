using UnityEngine;

// Suma puntos y reproduce el sonido al recoger una moneda. Autora: Nathaly Ycaza.
public class Collectible : MonoBehaviour, IRecolectable
{
    [SerializeField, Min(0)] private int points = 10;
    [SerializeField] private AudioClip collectSound;
    private bool collected;

    public void Recoger(PlayerHealth jugador)
    {
        if (!isActiveAndEnabled || collected || jugador == null || jugador.CurrentHealth <= 0)
            return;

        collected = true;
        GameManager.Instance.AddScore(points);
        AudioSource source = jugador.GetComponent<AudioSource>();
        if (source != null && collectSound != null) source.PlayOneShot(collectSound);
        Destroy(gameObject);
    }
}
