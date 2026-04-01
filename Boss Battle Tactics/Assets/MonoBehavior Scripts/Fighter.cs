using System;
using UnityEngine;
public class Fighter : MonoBehaviour
{
    [Header("Moving Settings")]
    public float speed = 15;
    public float jumpHeight = 5;
    public float jumpCancelDelta = 0.25f;
    public float coyoteWindow = 0.15f;


    [Header("Checks")]
    public LayerMask groundLayer; // Faster than tags
    public event Action<bool> GroundedChange;
    private bool _isGrounded = false;
    public bool IsGrounded { set { _isGrounded = value; GroundedChange?.Invoke(value); } get => _isGrounded; }
    public bool canCoyote = false;

    [Header("Objects")]
    public ControlSet.PlayerActions controls;
    RTimer CoyoteWindowTimer;
    private Vector2 moveInput;

    Rigidbody2D rig;
    void Awake()
    {
        rig = GetComponent<Rigidbody2D>();

        controls = new ControlSet().Player;
        
        controls.Jump.performed += c => Jump();
        controls.Jump.canceled += c => JumpCancel();
        CoyoteWindowTimer = new RTimer(coyoteWindow);

        GroundedChange += o => { if (o) CoyoteWindowTimer.Resume(); };

    }
    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    void Move()
    {
        float x = controls.Move.ReadValue<Vector2>().x;
        rig.linearVelocity = new Vector2(x * speed, rig.linearVelocityY);
    }

    void Jump()
    {
        float jump = controls.Jump.ReadValue<float>();
        float jumpVel = Mathf.Sqrt(2 * Physics2D.gravity.magnitude * rig.gravityScale * jumpHeight);
        if (IsGrounded || canCoyote)
        {
            rig.linearVelocity = new Vector2(rig.linearVelocityX, jump * jumpVel);
            if (canCoyote)
            {
                CoyoteWindowTimer.Stop();
                CoyoteWindowTimer.Reset();
            }
        }


    }
    void CheckGrounded()
    {
        // Optimization: Use a single BoxCast instead of 3 Raycasts.
        // It covers the same area with one physics query.
        Vector2 size = new Vector2(0.9f, 0.1f); // Adjust based on player width
        RaycastHit2D hit = Physics2D.BoxCast(transform.position, size, 0f, Vector2.down, 0.5f, groundLayer);

        IsGrounded = hit.collider != null;
    }
    void JumpCancel()
    {
        if (rig.linearVelocityY > 0)
        {
            rig.linearVelocity = new Vector2(rig.linearVelocityX, rig.linearVelocityY * jumpCancelDelta);
        }
    }
    void Update()
    {

        // Capture input in Update (more responsive)
        moveInput = controls.Move.ReadValue<Vector2>();
        if (controls.Jump.inProgress) Jump();
        // Update Timers
        canCoyote = CoyoteWindowTimer.Running;
        CoyoteWindowTimer.TickTime(true, Time.deltaTime);

        CheckGrounded();





    }

    private void FixedUpdate()
    {
        Move();
    }
}
