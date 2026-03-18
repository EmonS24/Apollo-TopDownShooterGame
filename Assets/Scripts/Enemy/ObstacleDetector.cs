using UnityEngine;

public class ObstacleDetector : MonoBehaviour
{
    private EnemyFollow enemyFollow;

    void Awake()
    {
        enemyFollow = GetComponentInParent<EnemyFollow>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Props"))
        {
            enemyFollow.ObstacleDetected();
        }
    }
}