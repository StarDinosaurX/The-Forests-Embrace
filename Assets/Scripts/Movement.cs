using UnityEngine;

public class player1 : MonoBehaviour
{
    private const float iFrameLength = 0.25f;

    private Rigidbody2D rb;
    
    public Transform flashlight;
    private float flashlightXOffset;
    private float flashlightYOffset;
    private Vector2 movementDirection;

/*    [Header("Health and iFrames")]
    [SerializeField] private HealthBar healthBar;
    private bool iFrames = false;
    private double endTime = 0;
    public Player1Health hp; */

    [Header("KeyBinds")]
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

        // Flashlight offsets assuming facing down
        flashlightXOffset = rb.position.x - flashlight.position.x;
        flashlightYOffset = rb.position.y - flashlight.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMovement = 0;
        verticalMovement = 0;
        float xPos = rb.position.x;
        float yPos = rb.position.y;

        if (Input.GetKey(up_move))
        {
            verticalMovement = 1;
            flashlight.position = new Vector2(rb.position.x + flashlightXOffset, rb.position.y + flashlightYOffset);
        }
        if (Input.GetKey(down_move))
        {
            verticalMovement = -1;
            flashlight.position = new Vector2(rb.position.x - flashlightXOffset, rb.position.y - flashlightYOffset);
        }
        if (Input.GetKey(left_move))
        {
            horizontalMovement = -1;
            flashlight.position = new Vector2(rb.position.x - flashlightYOffset, rb.position.y + flashlightXOffset);
        }
        if (Input.GetKey(right_move))
        {
            horizontalMovement = 1;
            flashlight.position = new Vector2(rb.position.x + flashlightYOffset, rb.position.y - flashlightXOffset);
        }
        rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, verticalMovement * moveSpeed);
        movementDirection = rb.linearVelocity.normalized;
        if (movementDirection != Vector2.zero)
        {
            float angle = Mathf.Atan2(movementDirection.y, movementDirection.x) * Mathf.Rad2Deg - 90;
            flashlight.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
    
/*    public void hit(int damage)
    {
        if (!iFrames)
        {
            hp.TakeDamage(damage);
            rb.position += new Vector2(-2f, 0.5f);
            healthBar.takeDamage(damage);
            iFrames = true;
            Invoke("iFramesOff", iFrameLength);
        }
    }

    private void iFramesOff()
    {
        iFrames = false;
    } */
}
