using UnityEngine;

public class ObjectDestroyer : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        // Find the GameManager script in the scene.
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the game manager exists to avoid errors.
        if (gameManager != null)
        {
            // Call the public IncreaseScore method from the GameManager script.
            gameManager.IncreaseScore();
        }

        // Destroy the object that entered the trigger.
        Destroy(collision.gameObject);
    }
}
