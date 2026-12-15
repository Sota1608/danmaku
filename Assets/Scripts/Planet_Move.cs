
using UnityEngine;
using System.Collections;

public class Planet_Move : MonoBehaviour
{
    public float moveSpeed = 0.08f;
    public float respawnDelay = 3f;

    private bool isWaiting = false;

    void Start()
    {
        SpawnPlanet();
    }

    void Update()
    {
        if (isWaiting) return;

        transform.Translate(
            0f,
            -moveSpeed * Time.deltaTime,
            0f,
            Space.World
        );

        float bottomY = Camera.main.ViewportToWorldPoint(
            new Vector3(0f, 0f, 10f)
        ).y;

        if (transform.position.y < bottomY - 3f)
        {
            StartCoroutine(Respawn());
        }
    }

    void SpawnPlanet()
    {
        float randomX = Random.Range(-7f, 7f);

        float topY = Camera.main.ViewportToWorldPoint(new Vector3(0f, 1f, 10f)).y;

        float planetHeight = GetComponentInChildren<Renderer>().bounds.extents.y;

        transform.position = new Vector3(randomX, topY + planetHeight, 0f);

        float randomAngle = Random.Range(0f, 360f);

        while (
            Mathf.Abs(Mathf.DeltaAngle(randomAngle, 0f)) < 5f ||
            Mathf.Abs(Mathf.DeltaAngle(randomAngle, 90f)) < 5f ||
            Mathf.Abs(Mathf.DeltaAngle(randomAngle, 180f)) < 5f ||
            Mathf.Abs(Mathf.DeltaAngle(randomAngle, 270f)) < 5f
        )
        {
            randomAngle = Random.Range(0f, 360f);
        }

        transform.rotation = Quaternion.Euler(0f, 0f, randomAngle);
    }

    IEnumerator Respawn()
    {
        isWaiting = true;

        yield return new WaitForSeconds(respawnDelay);

        SpawnPlanet();
        isWaiting = false;
    }
}
