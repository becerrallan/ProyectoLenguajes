using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int points = 10;
    public AudioClip collectSound;
    [Range(0f, 1f)]
    public float soundVolume = 0.85f;

    private bool collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(points);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position, soundVolume);
        }

        Destroy(gameObject);
    }
}
