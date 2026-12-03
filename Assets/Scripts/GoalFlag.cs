using UnityEngine;

/// <summary>
/// Detecta cuando el jugador llega a la bandera de meta y termina el juego mostrando el mensaje de ganador.
/// </summary>
public class GoalFlag : MonoBehaviour
{
    public AudioClip winSound;
    [Range(0f, 1f)]
    public float soundVolume = 0.9f;

    private bool reached;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (reached) return;
        if (!other.CompareTag("Player")) return;

        reached = true;

        GameObject musicObj = GameObject.Find("MusicManager");
        if (musicObj != null)
        {
            AudioSource bgm = musicObj.GetComponent<AudioSource>();
            if (bgm != null) bgm.Stop();
        }

        if (winSound != null)
        {
            AudioSource.PlayClipAtPoint(winSound, transform.position, soundVolume);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.WinGame();
        }
    }

    void OnDrawGizmosSelected()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box == null) return;

        Gizmos.color = new Color(0.2f, 1f, 0.4f, 0.7f);
        Gizmos.DrawWireCube(transform.position + (Vector3)box.offset, box.size);
    }
}
