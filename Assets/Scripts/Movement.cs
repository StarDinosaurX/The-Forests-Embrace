using UnityEngine;

public class player1 : MonoBehaviour
{
    private const float iFrameLength = 0.25f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public Transform flashlight;
    private float flashlightXOffset;
    private float flashlightYOffset;
    private Vector2 movementDirection;

    [Header("Keybinds")]
    private KeyCode left_move = KeyCode.A;
    private KeyCode right_move = KeyCode.D;
    private KeyCode up_move = KeyCode.W;
    private KeyCode down_move = KeyCode.S;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    float horizontalMovement;
    float verticalMovement;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        setupFlashlight();
    }

    public void setupFlashlight()
    {
        // Flashlight offsets (relative to player location) assuming facing down
        flashlightXOffset = flashlight.localPosition.x;
        flashlightYOffset = flashlight.localPosition.y;
    }

    // Update is called once per frame
    void Update()
    {
        // Check if game is paused
        if (PauseController.isGamePaused)
        {
            // Revert to appropriate idle animation
            horizontalMovement = 0;
            verticalMovement = 0;
            // Stop Movement
            rb.linearVelocity = Vector2.zero;
            // Change values for Animator as needed
            animator.SetInteger("Vertical Direction", (int)(verticalMovement));
            animator.SetInteger("Horizontal Direction", (int)(horizontalMovement));
            return;
        }
        horizontalMovement = 0;
        verticalMovement = 0;
        float xPos = rb.position.x;
        float yPos = rb.position.y;

        // Move to the Top - extra cnodition so if already holding down, cannot switch to up
        if (Input.GetKey(up_move) && verticalMovement == 0)
        {
            spriteRenderer.flipX = false;
            verticalMovement = 1;
            flashlight.localPosition = new Vector2(-flashlightXOffset, flashlightYOffset);
        }
        // Move to the Bottom - implied not moving up already
        else if (Input.GetKey(down_move))
        {
            spriteRenderer.flipX = false;
            verticalMovement = -1;
            flashlight.localPosition = new Vector2(flashlightXOffset, flashlightYOffset);
        }
        // Reset Vertical Movement if neither Top nor Bottom
        else
        {
            verticalMovement = 0;
        }

        // Move to the Left - extra condition so if already holding right, cannot switch to left
        if (Input.GetKey(left_move) && horizontalMovement == 0)
        {
            spriteRenderer.flipX = true;
            horizontalMovement = -1;
            flashlight.localPosition = new Vector2(-flashlightXOffset, flashlightYOffset);
        }
        // Move to the Right - implied not moving left already
        else if (Input.GetKey(right_move))
        {
            spriteRenderer.flipX = false;
            horizontalMovement = 1;
            flashlight.localPosition = new Vector2(+flashlightXOffset, flashlightYOffset);
        }
        // Reset Horizontal Movement if neither Left nor Right
        else
        {
            horizontalMovement = 0;
        }

        // Apply velocities for movement
        rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, verticalMovement * moveSpeed);
        movementDirection = rb.linearVelocity.normalized;

            // Move flashlight to appropriate side of sprite
            if (movementDirection != Vector2.zero)
        {
            float angle = Mathf.Atan2(movementDirection.y, movementDirection.x) * Mathf.Rad2Deg - 90;
            flashlight.rotation = Quaternion.Euler(0, 0, angle);
        }

        // Change values for Animator as needed
        animator.SetInteger("Vertical Direction", (int)(verticalMovement));
        animator.SetInteger("Horizontal Direction", (int)(horizontalMovement));
    }
}
