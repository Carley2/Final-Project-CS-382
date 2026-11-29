using UnityEngine;

public class VerticalMovingPlatform : MonoBehaviour
{
    public float moveDistance = 3f;
    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 startingPosition;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startingPosition = rb.position;
    }

    void FixedUpdate()
    {
        float movement = Mathf.PingPong(
            Time.time * moveSpeed,
            moveDistance * 2f
        ) - moveDistance;

        Vector2 newPosition = startingPosition +
                              Vector2.up * movement;

        rb.MovePosition(newPosition);
    }
}

