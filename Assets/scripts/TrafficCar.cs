using UnityEngine;

public class TrafficCar : MonoBehaviour
{
    public float speed = 15f;
    public float destroyYPosition = -15f;

    void Update()
    {
        transform.Translate(Vector2.down * speed * Time.deltaTime);

        if (transform.position.y < destroyYPosition)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player hit traffic! Game Over!");
            
        }
    }
}
