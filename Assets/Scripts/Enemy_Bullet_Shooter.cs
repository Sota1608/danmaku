using UnityEngine;

public class Enemy_Bullet_Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float SpreadNum = 0.5f;

    public float interval = 1.0f;

    private float timer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= interval)
        {
            Shoot();
            timer = 0;
        }
    }

    void Shoot()
    {
        Vector2[] directions =
        {
            new Vector2(SpreadNum-0.5f, -1f),
            new Vector2(0,-1f),
            new Vector2(SpreadNum+0.5f, -1f)
        };

        foreach (Vector2 direction in directions)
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

        //Enemy_Bullet_Controller controller = bullet.GetComponent<Enemy_Bullet_Controller>();
        //controller.SetDirection(Vector2.down);
    //}
}