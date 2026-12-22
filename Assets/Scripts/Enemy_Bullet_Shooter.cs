
using UnityEngine;

public class Enemy_Bullet_Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float SpreadNum = 0.5f;

    public float interval = 1.0f;

    private float timer = 0;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            Fragmental_Bullet_Shoot();
            Random_Bullet_Shoot();

            timer = 0;
        }
    }

    // 3方向に規則的に発射
    void Fragmental_Bullet_Shoot()
    {
        Vector2[] directions =
        {
            new Vector2(-SpreadNum, -1f),
            new Vector2(0, -1f),
            new Vector2(SpreadNum, -1f)
        };

        foreach (Vector2 direction in directions)
        {
            ShootBullet(direction);
        }
    }

    // 3方向にランダムに発射
    void Random_Bullet_Shoot()
    {
        for (int i = 0; i < 3; i++)
        {
            float randomX = Random.Range(-2f, 2f);

            Vector2 direction = new Vector2(randomX, -1f);

            ShootBullet(direction);
        }
    }

    // 弾を生成して方向を設定する共通処理
    void ShootBullet(Vector2 direction)
    {
        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.identity
        );

        Enemy_Bullet_Controller controller =
            bullet.GetComponent<Enemy_Bullet_Controller>();

        controller.SetDirection(direction);
    }
}
