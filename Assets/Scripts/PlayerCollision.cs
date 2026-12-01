using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    [SerializeField] private string obstacleTag = "Obstacle";

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (string.IsNullOrEmpty(obstacleTag)) return;

        if (collision.gameObject.tag == obstacleTag)
        {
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
