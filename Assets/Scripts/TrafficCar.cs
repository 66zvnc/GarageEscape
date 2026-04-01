using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    public float moveSpeed = 3f; 
    public float offScreenY = -6f; 

   
    void Update()
    {
        transform.Translate(Vector2.down * moveSpeed * Time.deltaTime);

        if (transform.position.y < offScreenY)
        {
            Destroy(gameObject);
        }
    }
}