using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Muestra los 4 corazones en pantalla y se actualiza con PlayerHealth.
/// </summary>
public class HeartsHUD : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;
    public Image[] heartImages;

    void OnEnable()
    {
        if (playerHealth == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerHealth = player.GetComponent<PlayerHealth>();
        }

        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged += UpdateHearts;
            UpdateHearts(playerHealth.currentHearts, playerHealth.maxHearts);
        }
    }

    void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHearts;
        }
    }

    public void UpdateHearts(int current, int max)
    {
        if (heartImages == null) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null) continue;
            heartImages[i].enabled = i < max;
            heartImages[i].sprite = (i < current) ? fullHeartSprite : emptyHeartSprite;
        }
    }
}
