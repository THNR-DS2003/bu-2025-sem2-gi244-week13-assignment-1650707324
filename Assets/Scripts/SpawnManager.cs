using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public ObstacleObjectPool obstaclePool;
    // public GameObject obstaclePrefab;

    private PlayerController playerController;

    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        if (playerController == null || playerController.gameOver) return;

        int randomType = Random.Range(0, 3);

        GameObject obstacle = obstaclePool.Acquire(randomType);

        if (obstacle == null) return;

        obstacle.transform.position = spawnPoint.position;
        obstacle.transform.rotation = Quaternion.identity;

        ObstacleReturn or = obstacle.GetComponent<ObstacleReturn>();
        if (or != null) or.Init(obstaclePool, randomType);

        //Instantiate(
        //    obstaclePrefab,
        //    spawnPoint.position,
        //    obstaclePrefab.transform.rotation
        //);
    }
}
