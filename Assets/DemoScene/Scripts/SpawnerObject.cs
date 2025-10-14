using UnityEngine;

public class SpawnerObject : MonoBehaviour
{
    public GameObject spawnPrefab;
    public float intervalValue = 2f; // Time in seconds between spawns

    void Start()
    {
        // Call the SpawnObject method every 'intervalValue' seconds,
        // starting 'intervalValue' seconds after the game starts.
        InvokeRepeating("SpawnObject", intervalValue, intervalValue);
    }

    public void SpawnObject()
    {
        if (spawnPrefab == null) return;

        Instantiate(spawnPrefab, transform.position, transform.rotation);
    }
}
