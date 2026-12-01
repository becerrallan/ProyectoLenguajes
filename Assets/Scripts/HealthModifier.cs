using UnityEngine;

/// <summary>
/// Prefab reutilizable que suma o resta corazones al tocar al jugador.
/// </summary>
public class HealthModifier : MonoBehaviour
{
    [Header("Efecto en Vida")]
    [Tooltip("Positivo para curar (+1 corazón), negativo para dañar (-1 corazón).")]
    public int heartChange = 1;
    public bool destroyOnTouch = true;
    public bool onlyHealIfBelowMax = false;

    [Header("Sonido")]
    public AudioClip touchSound;
    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private bool consumed;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryApply(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!destroyOnTouch)
        {
            TryApply(other);
        }
    }

    private void TryApply(Collider2D other)
    {
        if (consumed) return;
        if (!other.CompareTag("Player")) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null) playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth == null) return;

        bool applied = playerHealth.ChangeHearts(heartChange, onlyHealIfBelowMax);
        if (!applied) return;

        if (touchSound != null)
        {
            AudioSource.PlayClipAtPoint(touchSound, transform.position, soundVolume);
        }

        if (destroyOnTouch)
        {
            consumed = true;
            Destroy(gameObject);
        }
    }
}
