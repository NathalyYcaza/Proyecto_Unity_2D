using System;
using UnityEngine;

// Gestiona la vida, el daño y la inmunidad temporal del jugador. Autores: Nathaly Ycaza y Juan Araujo.
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerHealth : MonoBehaviour, IDanable
{
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField] private AudioClip damageSound;
    [SerializeField, Min(0.1f)] private float invulnerabilityTime = 1f;
    [SerializeField] private int currentHealth;

    private Rigidbody2D rb;
    
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private float invulnerableUntil;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public event Action HealthChanged;

    public void RestaurarVida(int vida)
    {
        currentHealth = Mathf.Clamp(vida, 1, maxHealth);
        HealthChanged?.Invoke();
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Los triggers deben seguir activos aunque el jugador este quieto.
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    private void Update()
    {
        if (spriteRenderer == null)
            return;

        // El parpadeo indica el segundo de proteccion tras recibir un golpe.
        Color color = originalColor;
        if (currentHealth > 0 && Time.time < invulnerableUntil && Mathf.FloorToInt(Time.time * 12f) % 2 == 0)
            color.a *= 0.35f;
        spriteRenderer.color = color;
    }

    public bool TakeDamage(int amount)
    {
        if (!isActiveAndEnabled || amount <= 0 || currentHealth <= 0 || Time.time < invulnerableUntil)
            return false;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        invulnerableUntil = Time.time + invulnerabilityTime;

        AudioSource source = GetComponent<AudioSource>();
        if (damageSound != null && source != null)
            source.PlayOneShot(damageSound, 3f);
        HealthChanged?.Invoke();

        if (currentHealth == 0)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            if (ControlNivel.Instance != null)
            {
                ControlNivel.Instance.GameOver();
            }
            else
            {
                Debug.LogError("Falta un ControlNivel activo en la escena.", this);
            }
        }

        return true;
    }

    public void RecibirDanio(int cantidad)
    {
        TakeDamage(cantidad);
    }

    public bool Heal(int amount)
    {
        if (!isActiveAndEnabled || amount <= 0 || currentHealth <= 0 || currentHealth >= maxHealth)
            return false;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        HealthChanged?.Invoke();
        return true;
    }

    private void OnDisable()
    {
        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;
    }
}
