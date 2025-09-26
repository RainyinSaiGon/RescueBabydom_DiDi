using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // You can change this value in the Inspector to make the square move faster or slower.
    public float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;

    // This function is called once when the game starts.
    void Start()
    {
        // Get the Rigidbody2D component that is attached to the same GameObject as this script.
        rb = GetComponent<Rigidbody2D>();
    }

    // This function is called every single frame. It's best for checking inputs.
    void Update()
    {
        // Get input from the keyboard's horizontal axis (A/D keys or Left/Right arrow keys).
        float moveX = Input.GetAxisRaw("Horizontal");

        // Get input from the keyboard's vertical axis (W/S keys or Up/Down arrow keys).
        float moveY = Input.GetAxisRaw("Vertical");

        // Store the input in our vector. We normalize it to prevent faster diagonal movement.
        moveInput = new Vector2(moveX, moveY).normalized;
    }

    // This function is called on a fixed time interval and is best for physics calculations.
    void FixedUpdate()
    {
        // Apply the movement to the Rigidbody by changing its velocity.
        rb.linearVelocity = moveInput * moveSpeed;
    }
}