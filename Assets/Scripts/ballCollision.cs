using UnityEngine;

public class ballCollision : MonoBehaviour
{
    GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);
            if (gameManager != null)
            {
                gameManager.DecreaseBlock();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "loseTrigger" && gameManager != null)
        {
            gameManager.GameOver();
        }
    }
}
