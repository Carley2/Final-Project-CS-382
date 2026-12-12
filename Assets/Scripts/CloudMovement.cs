using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    public float speed = 0.5f;
    public float resetPosition = -15f;
    public float startPosition = 15f;

    void Update()
    {
        transform.position += Vector3.left * speed * Time.deltaTime;

        if (transform.position.x <= resetPosition)
        {
            transform.position = new Vector3(
                startPosition,
                transform.position.y,
                transform.position.z
            );
        }
    }
}
