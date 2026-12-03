using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;
    public AudioClip collectSound;
    private bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (!collected && player != null && player.CurrentHealth > 0 && GameManager.Instance != null)
        {
            collected = true;
            GameManager.Instance.AddScore(points);
            AudioSource source = player.GetComponent<AudioSource>();
            if (source != null && collectSound != null) source.PlayOneShot(collectSound);
            Destroy(gameObject);
        }
    }
}
