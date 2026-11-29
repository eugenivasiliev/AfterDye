using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PlayerController : MonoBehaviour, IColourable
{
    private InputSystem_Actions input;

    [Header("External")]
    [SerializeField] private GameObject projectile;

    [Header("Local")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private CircleCollider2D groundCheckCollider;
    [SerializeField] private SpriteRenderer sr;
    public Renderer Renderer => sr;
    [SerializeField] private CombatController combat;
    public CombatController Combat => combat;

    [Header("Variables")]
    [SerializeField] private AnimationCurve horizontalMoveForce;
    [SerializeField] private AnimationCurve jumpForce;
    [SerializeField] private float maxHorizontalSpeed;
    [SerializeField] private float maxJumpSpeed;

    private Vector2 movement => input.Player.Move.ReadValue<Vector2>();

    private Vector2 horizontalMovement => movement.x * Vector2.right;
    private int horizontalMoveDir => (int)Mathf.Sign(horizontalMovement.x);
    private int prevHorizontalMoveDir;
    private bool isMovingHorizontal => horizontalMovement.x != 0.0f;
    private float horizontalMovementT;

    private List<Collider2D> groundContacts = new List<Collider2D>();
    private bool isGrounded => groundCheckCollider.GetContacts(groundContacts) > 0;


    void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();

        input.Player.Jump.performed += (ctx) => Jump();
        input.Player.Attack.performed += (ctx) => Attack();
    }

    void Update()
    {
        if(combat.isDead)
        {
        #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
        #endif
            Application.Quit();
        }

        if(isMovingHorizontal) Move();

        rb.linearVelocity = 
            Mathf.Clamp(rb.linearVelocity.x, -maxHorizontalSpeed, maxHorizontalSpeed) * Vector2.right +
            Mathf.Clamp(rb.linearVelocity.y, float.NegativeInfinity, maxJumpSpeed) * Vector2.up; //Clamp velocity
    }

    private void Move()
    {
        bool hasTurned = horizontalMoveDir != prevHorizontalMoveDir;
        if(hasTurned)
        {
            rb.linearVelocity = rb.linearVelocity.y * Vector2.up; //Instant turnaround, set x to 0
            horizontalMovementT = 0.0f;
        }

        Vector2 horizontalForce = horizontalMoveForce.Evaluate(horizontalMovementT) * horizontalMovement;
        rb.AddForce(horizontalForce);

        if(horizontalMoveDir != 0) {
            Vector2 scale = transform.localScale;
            scale.x = -horizontalMoveDir * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }

        prevHorizontalMoveDir = horizontalMoveDir;
        horizontalMovementT += Time.deltaTime;
    }

    private void Jump()
    {
        if(isGrounded) rb.AddForce(jumpForce.Evaluate(0.0f) * Vector2.up);
    }

    private void Attack()
    {
        GameObject instance = Instantiate(projectile, this.transform.position, Quaternion.identity);
        instance.GetComponent<Projectile>().Direction = Vector2.up - Mathf.Sign(transform.localScale.x) * Vector2.right;
        instance.GetComponent<Projectile>().Shoot();
    }
}
