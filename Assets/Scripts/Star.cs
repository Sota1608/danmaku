using UnityEngine;

public class Star : MonoBehaviour
{
    public float fallSpeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0f, -fallSpeed*Time.deltaTime, 0f, Space.World);

        float bottomY = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
        float topY = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0)).y;

        if(transform.position.y < bottomY)
        {
            transform.position = new Vector3(transform.position.x, topY, transform.position.z);
        }
    }
}
