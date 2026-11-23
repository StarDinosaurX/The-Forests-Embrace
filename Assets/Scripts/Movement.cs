using UnityEngine;

public class player1 : MonoBehaviour
{
    private const float iFrameLength = 0.25f;
    private Rigidbody2D rb;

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
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMovement = 0;
        verticalMovement = 0;

        if (Input.GetKey(up_move))
        {
            verticalMovement = 1;
        }
        if (Input.GetKey(down_move))
        {
            verticalMovement = -1;
        }
        if (Input.GetKey(left_move))
        {
            horizontalMovement = -1;
        }
        if (Input.GetKey(right_move))
        {
            horizontalMovement = 1;
        }
        rb.linearVelocity = new Vector2(horizontalMovement * moveSpeed, verticalMovement * moveSpeed);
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
