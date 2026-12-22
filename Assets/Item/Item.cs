using UnityEngine;

public class Item : MonoBehaviour
{
    private float fallSpeed = 1.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0f, -fallSpeed*Time.deltaTime, 0f, Space.World);

        if(transform.position.y < Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0)).y -1f)
        {
            Destroy(gameObject);
        }
    }
}
