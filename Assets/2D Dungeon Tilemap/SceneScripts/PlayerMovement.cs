using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        movement = Vector2.zero;

        if (Keyboard.current.upArrowKey.isPressed)
            movement.y = 1;
        if (Keyboard.current.downArrowKey.isPressed)
            movement.y = -1;
        if (Keyboard.current.leftArrowKey.isPressed)
            movement.x = -1;
        if (Keyboard.current.rightArrowKey.isPressed)
            movement.x = 1;

        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}