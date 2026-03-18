using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject smallMobPrefab;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Shooting Attack")]
    [SerializeField] private float fireRate;
    [SerializeField] private int bulletsPerShot;
    [SerializeField] private float bulletSpreadAngle;
    private float fireTimer;

    [Header("Spawning Attack")]
    [SerializeField] private float spawnInterval;
    private float spawnTimer;

    private void Awake()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0)
        {
            Shoot();
            fireTimer = fireRate;
        }
    
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0)
        {
            SpawnMobs();
            spawnTimer = spawnInterval;
        }
    }

    private void Shoot()
    {
        float angleStep = bulletSpreadAngle / (bulletsPerShot - 1);
        float startingAngle = -bulletSpreadAngle / 2;

        for (int i = 0; i < bulletsPerShot; i++)
        {
            float angle = startingAngle + (angleStep * i);
            Quaternion rotation = firePoint.rotation * Quaternion.Euler(0, 0, angle);
            Instantiate(bulletPrefab, firePoint.position, rotation);
        }
    }

    private void SpawnMobs()
    {
        foreach (Transform spawnPoint in spawnPoints)
        {
            Instantiate(smallMobPrefab, spawnPoint.position, Quaternion.identity);
        }
    }
}