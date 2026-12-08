using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float amplitude = 3.0f;  // 左右の移動幅
    public float frequency = 1.0f;  // 移動速度

    private Vector3 startPosition;

    void Start()
    {
        // 初期位置を保存
        startPosition = transform.position;
    }

    void Update()
    {
        // X座標だけを変化させる
        float x = startPosition.x
            + Mathf.Sin(Time.time * frequency) * amplitude;

        // Y座標とZ座標は固定
        transform.position = new Vector3(
            x,
            startPosition.y,
            startPosition.z
        );
    }
}