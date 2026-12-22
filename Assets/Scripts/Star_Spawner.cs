using UnityEngine;

public class Star_Spawner : MonoBehaviour
{
    public GameObject starPrefab;
    public int starCount = 25;
    public float minSpeed = 0.3f;
    public float maxSpeed = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //星を生成
        for(int i=0; i<starCount; i++)
        {
            float randomX = Random.Range(-8f, 8f);
            float randomY = Random.Range(-5f, 5f);

            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

            GameObject star = Instantiate(starPrefab, spawnPosition, Quaternion.identity);

            float randomRate =Random.Range(0f, 1f);

            float randomSize = Mathf.Lerp(0.03f, 0.08f, randomRate);
            star.transform.localScale = new Vector3(randomSize, randomSize, 1f);

            float brightness = Mathf.Lerp(0.3f, 1f, randomRate);
            SpriteRenderer sr = star.GetComponent<SpriteRenderer>();
            sr.color = new Color(brightness, brightness, 1f);

            star.GetComponent<Star>().fallSpeed = Mathf.Lerp(minSpeed, maxSpeed, randomRate);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
