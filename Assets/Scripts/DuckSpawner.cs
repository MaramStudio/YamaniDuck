using UnityEngine;

public class DuckSpawner : MonoBehaviour
{
    public GameObject duckPrefab; // البريفاب حق البطه
    public Transform[] spawnPoints; // النقاط اللي تتولد فيها البطه
    public float spawnInterval = 2f; // كل كم ثانية تتولد بطه

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnDuck();
            timer = 0f;
        }
    }

    void SpawnDuck()
    {
        if (duckPrefab == null || spawnPoints.Length == 0) return;

        // نختار نقطة عشوائية
        Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(duckPrefab, spawn.position, Quaternion.identity);
    }
}
