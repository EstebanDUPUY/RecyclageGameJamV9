using UnityEngine;
using UnityEngine.SceneManagement;

public class ToTheNextLevel : MonoBehaviour
{
    private LevelManager levelManager;

    void Start()
    {
        // Find the LevelManager instance in the scene.
        levelManager = FindObjectOfType<LevelManager>();

        // You can also get it from another GameObject if you prefer
        // GameObject levelManagerObject = GameObject.Find("LevelManager");
        // if (levelManagerObject != null)
        // {
        //     levelManager = levelManagerObject.GetComponent<LevelManager>();
        // }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Destroy the object that entered the trigger.
        Destroy(collision.gameObject);

        // Load the next level if a LevelManager exists.
        if (levelManager != null)
        {
            levelManager.LoadNextLevel();
        }
    }
}
