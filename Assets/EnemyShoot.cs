using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public GameObject bulletPrefab;

    public float fireInterval = 1.5f;
    public float bulletOffsetY = 0.5f;

    private float timer = 0f;

    void Update()
    {
        if (bulletPrefab == null) return;

        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            // Enemyの位置から少し下に生成
            Vector3 spawnPosition = transform.position
                + Vector3.down * bulletOffsetY;

            Instantiate(
                bulletPrefab,
                spawnPosition,
                Quaternion.identity
            );

            timer = 0f;
        }
    }
}