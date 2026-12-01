using UnityEngine;

public class Item_Spawner : MonoBehaviour
{
    public GameObject[] itemPrefab;
    private float minSpawnInterval = 15f;
    private float maxSpawnInterval = 30f;
    private float timer = 0f;
    private float spawnInterval;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        if(timer >= spawnInterval)
        {
            SpawnItem();
            timer = 0f;
            spawnInterval = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    void SpawnItem()
    {
        float randomX = Random.Range(-7f, 7f);
        Vector3 spawnPosition = new Vector3(randomX, 6f, 0f);

        int randomIndex = Random.Range(0, itemPrefab.Length);
        Instantiate(itemPrefab[randomIndex], spawnPosition, Quaternion.identity);
    }
}
