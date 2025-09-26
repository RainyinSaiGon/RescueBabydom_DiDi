// 25/09/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(CapsuleCollider2D))]
public class RobotSpriteController : MonoBehaviour
{
    // --- SPRITE ASSIGNMENTS ---
    [Header("Upward Sprites")]
    public Sprite[] upSprites;
    public Sprite upIdleSprite;

    [Header("Downward Sprites")]
    public Sprite[] downSprites;
    public Sprite downIdleSprite;

    [Header("Leftward Sprites")]
    public Sprite[] leftSprites;
    public Sprite leftIdleSprite;

    [Header("Rightward Sprites")]
    public Sprite[] rightSprites;
    public Sprite rightIdleSprite;

    [Header("Animation Settings")]
    public float animationSpeed = 0.2f;

    // --- PRIVATE COMPONENTS & STATE ---
    private SpriteRenderer spriteRenderer;
    private CapsuleCollider2D capsuleCollider;

    // Enum to track character's direction in a clean way
    private enum MovementDirection { Up, Down, Left, Right }
    private MovementDirection lastDirection = MovementDirection.Down; // Start by facing down

    private Coroutine animationCoroutine;
    private bool isMoving = false;

    void Start()
    {
        // Get the required components
        spriteRenderer = GetComponent<SpriteRenderer>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();

        // Set the initial sprite to the default idle state
        spriteRenderer.sprite = downIdleSprite;
        UpdateCollider();
    }

    void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
        {
            // --- PLAYER IS MOVING ---
            isMoving = true;
            MovementDirection currentDirection;

            // Determine current direction and start the correct animation
            if (Input.GetKey(KeyCode.UpArrow))
            {
                currentDirection = MovementDirection.Up;
                StartAnimation(upSprites, currentDirection);
            }
            else if (Input.GetKey(KeyCode.DownArrow))
            {
                currentDirection = MovementDirection.Down;
                StartAnimation(downSprites, currentDirection);
            }
            else if (Input.GetKey(KeyCode.LeftArrow))
            {
                currentDirection = MovementDirection.Left;
                StartAnimation(leftSprites, currentDirection);
            }
            else // Right Arrow
            {
                currentDirection = MovementDirection.Right;
                StartAnimation(rightSprites, currentDirection);
            }
        }
        else
        {
            // --- PLAYER IS IDLE ---
            if (isMoving) // This block runs only ONCE when keys are released
            {
                isMoving = false;
                StopAnimation(); // Stop the movement animation

                // Set the idle sprite based on the last direction faced
                switch (lastDirection)
                {
                    case MovementDirection.Up:
                        spriteRenderer.sprite = upIdleSprite;
                        break;
                    case MovementDirection.Down:
                        spriteRenderer.sprite = downIdleSprite;
                        break;
                    case MovementDirection.Left:
                        spriteRenderer.sprite = leftIdleSprite;
                        break;
                    case MovementDirection.Right:
                        spriteRenderer.sprite = rightIdleSprite;
                        break;
                }
                UpdateCollider();
            }
        }
    }

    private void StartAnimation(Sprite[] animationSprites, MovementDirection direction)
    {
        // Only restart the animation if the direction has changed
        if (lastDirection != direction)
        {
            lastDirection = direction;
            StopAnimation();
            animationCoroutine = StartCoroutine(PlayAnimation(animationSprites));
        }
    }

    private void StopAnimation()
    {
        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }
    }

    IEnumerator PlayAnimation(Sprite[] sprites)
    {
        // Don't try to animate if there are no sprites
        if (sprites == null || sprites.Length == 0)
        {
            yield break; // Exit the coroutine
        }

        int index = 0;
        int direction = 1; // 1 for forward, -1 for backward

        while (true)
        {
            // Set the sprite and update the collider
            spriteRenderer.sprite = sprites[index];
            UpdateCollider();

            yield return new WaitForSeconds(animationSpeed);

            // If there's only one sprite, no need to animate further
            if (sprites.Length <= 1) yield break;

            // Ping-pong logic
            if (index >= sprites.Length - 1) direction = -1; // Reverse
            if (index <= 0) direction = 1; // Go forward

            index += direction;
        }
    }

    void UpdateCollider()
    {
        if (spriteRenderer.sprite != null)
        {
            capsuleCollider.size = spriteRenderer.sprite.bounds.size;
            capsuleCollider.offset = spriteRenderer.sprite.bounds.center;
        }
    }
}