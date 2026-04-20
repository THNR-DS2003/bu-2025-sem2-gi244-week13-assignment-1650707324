using UnityEngine;

public class ObstacleReturn : MonoBehaviour
{
    private ObstacleObjectPool pool;
    private int obstacleType;

    public void Init(ObstacleObjectPool pool, int type)
    {
        this.pool = pool;
        this.obstacleType = type;
    }

    void Update()
    {
        if (transform.position.x < -20f)
        {
            pool.Release(gameObject, obstacleType);
        }
    }
}
