// 文件：Assets/_Project/Scripts/Player/PlayerMover.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Animator))]

public class PlayerMover : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    private Rigidbody2D body;
    private Collider2D bodyCollider;
    private Vector3 initialScale;
    private float horizontalInput;
    private bool jumpRequested;
    private float lastGroundedTime = float.NegativeInfinity;
    Animator anim;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();
        initialScale = transform.localScale;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump"))
        {
            jumpRequested = true;
        }

        UpdateFacing(horizontalInput);
    }

    private void FixedUpdate()
    {
        if (playerStats == null || body == null)
        {
            jumpRequested = false;
            return;
        }

        bool grounded = IsGrounded();
        if (grounded)
        {
            lastGroundedTime = Time.time;
        }

        Vector2 velocity = body.velocity;
        float targetSpeed = horizontalInput * playerStats.moveMaxSpeed;
        float accelerationStep = playerStats.moveAcceleration * Time.fixedDeltaTime;
        velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, accelerationStep);

        bool canJump = jumpRequested && (grounded || Time.time - lastGroundedTime <= playerStats.coyoteTime);
        if (canJump)
        {
            velocity.y = playerStats.jumpForce;
            jumpRequested = false;
        }

        body.velocity = velocity;
        jumpRequested = false;


        anim.SetBool("isGround", grounded);
        anim.SetFloat("speed", Mathf.Abs(velocity.x));
        anim.SetFloat("yVelocity", velocity.y);
        
    }

    private bool IsGrounded()
    {
        if (bodyCollider == null || playerStats == null)
        {
            return false;
        }

        return bodyCollider.IsTouchingLayers(playerStats.groundMask);
    }

    private void UpdateFacing(float input)
    {
        if (Mathf.Abs(input) <= 0.01f)
        {
            return;
        }

        float direction = Mathf.Sign(input);
        Vector3 scale = initialScale;
        scale.x = Mathf.Abs(initialScale.x) * direction;
        transform.localScale = scale;
    }
}
