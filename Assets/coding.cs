using UnityEngine;

public class coding : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject bulletPrefab;
    public float bulletOffsetY = 0.5f;
    public float minX = -5f;
    public float maxX = 5f;
    public float minY = -4f;
    public float maxY = 4f;

    public GameOverManager gameOverManager;
    private bool isDead = false;

    // プレイヤーの最大HP
    public int maxHP = 10;

    // 現在のHP
    private int currentHP;

    void Start()
    {
        // ゲーム開始時にHPを最大値にする
        currentHP = maxHP;
    }

    // Update is called once per frame
    void Update()
    {
        //キーボード入力を取得
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        //移動方向を作成
        Vector3 moveDirection = new Vector3(horizontal, vertical, 0f);

        //自機を移動させる
        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        // プレイヤーが枠の外に出ないようにする
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);

        // スペースキーを押したら弾を発射
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 spawnPosition = transform.position
                + Vector3.up * bulletOffsetY;

            Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
        }
    }

    // ダメージを受けたとき
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHP -= damage;

        Debug.Log("プレイヤーのHP：" + currentHP);

        if (currentHP <= 0)
        {
            isDead = true;

            Debug.Log("プレイヤーが撃破されました");

            // GAME OVERを表示
            if (gameOverManager != null)
            {
                gameOverManager.ShowGameOver();
            }

            // プレイヤーを非表示にする
            gameObject.SetActive(false);
        }
    }
}