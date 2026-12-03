using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public AudioClip crashSound;
    [Range(0f, 1f)]
    public float crashVolume = 0.9f;

    private bool crashed;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (crashed) return;

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            crashed = true;

            if (crashSound != null)
            {
                AudioSource.PlayClipAtPoint(crashSound, transform.position, crashVolume);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
            else
            {
                Debug.LogWarning("[PlayerCollision] No hay GameManager.Instance en la escena.");
            }
        }
    }
}
