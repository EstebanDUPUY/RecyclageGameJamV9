using UnityEngine;

public class DontDestroyOnLoadManager : MonoBehaviour
{
    void Awake()
    {
        // This line ensures the GameObject this script is attached to will persist
        // across different scenes.
        DontDestroyOnLoad(gameObject);
    }
}
