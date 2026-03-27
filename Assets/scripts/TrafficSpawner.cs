using UnityEngine;
using System.Collections;

public class TrafficSpawner : MonoBehaviour
{
    [Header("Spawning")]
    public GameObject[] trafficCarPrefabs;
    public float minSpawnInterval = 1.5f;
    public float maxSpawnInterval = 3.5f;

    [Header("Lanes")]
    public float[] laneXPositions = new float[] { -3f, -1f, 1f, 3f };
    public float spawnYPosition = 12f;

    [Header("Speed Variation")]
    public float minSpeed = 12f;
    public float maxSpeed = 18f;

    [Header("Safety")]
    public float minDistanceBetweenCars = 5f;
    public LayerMask trafficLayer;

    void Start()
    {
        StartCoroutine(SpawnTraffic());
    }

    IEnumerator SpawnTraffic()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            if (trafficCarPrefabs.Length > 0)
            {
                SpawnCar();
            }
        }
    }

    void SpawnCar()
    {
        int laneIndex = Random.Range(0, laneXPositions.Length);
        float xPos = laneXPositions[laneIndex];
        Vector2 spawnPosition = new Vector2(xPos, spawnYPosition);

        if (IsLaneClear(spawnPosition))
        {
            int prefabIndex = Random.Range(0, trafficCarPrefabs.Length);
            GameObject car = Instantiate(trafficCarPrefabs[prefabIndex], spawnPosition, Quaternion.identity);

            TrafficCar trafficCar = car.GetComponent<TrafficCar>();
            if (trafficCar != null)
            {
                trafficCar.speed = Random.Range(minSpeed, maxSpeed);
            }
        }
    }

    bool IsLaneClear(Vector2 position)
    {
        Collider2D[] nearbyCars = Physics2D.OverlapCircleAll(position, minDistanceBetweenCars, trafficLayer);
        return nearbyCars.Length == 0;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        foreach (float x in laneXPositions)
        {
            Vector2 start = new Vector2(x, spawnYPosition);
            Vector2 end = new Vector2(x, -10f);
            Gizmos.DrawLine(start, end);
        }
    }
}
