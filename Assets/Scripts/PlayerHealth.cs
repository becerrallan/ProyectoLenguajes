using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Administra la vida del jugador en corazones (máximo 4).
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    [Header("Vida (Corazones)")]
    public int maxHearts = 4;
    public int currentHearts = 4;

    [Header("Daño y Respawn")]
    public float invulnerabilityDuration = 0.8f;
    public bool respawnOnDeath = true;
    public float fallYThreshold = -9f;

    public event Action<int, int> OnHealthChanged;

    private float invulnerableUntil;
    private Vector3 startPosition;
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Rigidbody2D rb;
    private Coroutine flashRoutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        startPosition = transform.position;
        currentHearts = Mathf.Clamp(currentHearts, 1, maxHearts);
        OnHealthChanged?.Invoke(currentHearts, maxHearts);
    }

    void Update()
    {
        if (transform.position.y < fallYThreshold)
        {
            ChangeHearts(-1);
            if (currentHearts > 0)
            {
                ResetPosition();
            }
        }
    }

    /// <summary>
    /// Modifica la vida en corazones (+1 para curar, -1 para dañar).
    /// Devuelve true si el efecto se aplicó.
    /// </summary>
    public bool ChangeHearts(int delta, bool onlyHealIfBelowMax = false)
    {
        if (delta == 0) return false;

        if (delta < 0)
        {
            if (Time.time < invulnerableUntil) return false;

            currentHearts = Mathf.Clamp(currentHearts + delta, 0, maxHearts);
            invulnerableUntil = Time.time + invulnerabilityDuration;

            if (spriteRenderer != null)
            {
                if (flashRoutine != null)
                {
                    StopCoroutine(flashRoutine);
                    spriteRenderer.color = originalColor;
                }
                flashRoutine = StartCoroutine(DamageFlash());
            }

            OnHealthChanged?.Invoke(currentHearts, maxHearts);

            if (currentHearts <= 0)
            {
                if (respawnOnDeath)
                {
                    Respawn();
                }
                else if (GameManager.Instance != null)
                {
                    GameManager.Instance.GameOver();
                }
            }

            return true;
        }

        if (onlyHealIfBelowMax && currentHearts >= maxHearts)
        {
            return false;
        }

        currentHearts = Mathf.Clamp(currentHearts + delta, 0, maxHearts);
        OnHealthChanged?.Invoke(currentHearts, maxHearts);
        return true;
    }

    private void ResetPosition()
    {
        transform.position = startPosition;
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void Respawn()
    {
        ResetPosition();
        if (spriteRenderer != null)
        {
            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
                flashRoutine = null;
            }
            spriteRenderer.color = originalColor;
        }
        currentHearts = maxHearts;
        invulnerableUntil = Time.time + invulnerabilityDuration;
        OnHealthChanged?.Invoke(currentHearts, maxHearts);
    }

    private IEnumerator DamageFlash()
    {
        float elapsed = 0f;
        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.color = new Color(1f, 0.45f, 0.45f, 0.65f);
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.2f;
        }
        spriteRenderer.color = originalColor;
        flashRoutine = null;
    }
}
