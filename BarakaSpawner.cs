using UnityEngine;

public class BarakaSpawner : MonoBehaviour
{
    public GameObject orbPrefab; // Drag your Orb Prefab here
    public float spawnInterval = 3.0f; // New orb every 3 seconds

    private bool isNight = false;
    private float timer;

    void Update()
    {
        if (!isNight) return;

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SpawnOrb();
            timer = spawnInterval;
        }
    }

    void SpawnOrb()
    {
        if (orbPrefab == null) return;

        // Spawn it just OUTSIDE the screen (random side)
        Vector3 spawnPos = GetOffScreenPosition();
        Instantiate(orbPrefab, spawnPos, Quaternion.identity);
    }

    // These are the functions DayNightController calls
    public void StartNight()
    {
        isNight = true;
    }

    public void EndNight()
    {
        isNight = false;
    }

    // Helper logic to find a start point off-screen
    Vector3 GetOffScreenPosition()
    {
        Camera cam = Camera.main;
        float x = Random.value > 0.5f ? 1.2f : -0.2f; // Left or Right edge
        float y = Random.Range(0.1f, 0.9f);           // Random height
        Vector3 pos = cam.ViewportToWorldPoint(new Vector3(x, y, 10));
        pos.z = 0;
        return pos;
    }
}