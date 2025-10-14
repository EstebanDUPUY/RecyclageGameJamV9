using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    // Indice de la prochaine scène à charger. 
    // Vous pouvez le définir dans l'éditeur Unity.
    public int nextLevelIndex;

    public void LoadNextLevel()
    {
        // L'index de la scène est l'ordre des scènes dans vos paramètres de construction (Build Settings).
        SceneManager.LoadScene(nextLevelIndex);

        // Alternative : pour charger la scène suivante dans l'ordre de votre Build Settings
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}