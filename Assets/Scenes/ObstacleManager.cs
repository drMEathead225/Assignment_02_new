using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public GameObject obstaclePrefab;   // Assign in Inspector
    public Transform spawnPoint;        // Where obstacles appear
    public float spawnInterval = 2f;    // Time between spawns
    public float obstacleSpeed = 5f;    // Speed obstacles move left

    void Start()
    {
        InvokeRepeating("SpawnObstacle", 1f, spawnInterval);
    }

    void SpawnObstacle()
    {
        GameObject obstacle = Instantiate(obstaclePrefab, spawnPoint.position, Quaternion.identity);
        Rigidbody2D rb = obstacle.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0;  // Prevent falling
        rb.linearVelocity = new Vector2(-obstacleSpeed, 0);  // Move left
    }
}
