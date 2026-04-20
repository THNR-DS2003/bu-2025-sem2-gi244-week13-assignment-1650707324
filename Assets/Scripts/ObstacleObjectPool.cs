using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();
    }

    public GameObject Acquire(int obstacleType)
    {
        List<GameObject> pool;
        GameObject prefab;

        switch (obstacleType)
        {
            case 0: pool = obstacleBarrelPool; prefab = obstacleBarrelPrefab; break;
            case 1: pool = obstacleBarrierPool; prefab = obstacleBarrierPrefab; break;
            case 2: pool = obstacleStoneWallPool; prefab = obstacleStoneWallPrefab; break;
            default: return null;
        }

        foreach (GameObject obj in pool)
        {
            if (obj != null && !obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = Instantiate(prefab);
        pool.Add(newObj);
        return newObj;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        obstacle.SetActive(false);
    }
}
