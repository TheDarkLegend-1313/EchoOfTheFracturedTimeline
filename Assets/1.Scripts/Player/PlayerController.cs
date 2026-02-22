using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float jumpForce = 7f;

    private Animator anim;

    [Header("Combat")]
    public Collider2D[] hit_Enemies;
    public float attackRange = 0.5f;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public float attackDamage = 1f;

    [Header("Ground Check")]
    public bool isGrounded;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Echo")]
    public GameObject echoPrefab;
    public float echoDuration = 3f;
    public bool EchoSpawned = false;

    private Rigidbody2D rb;
    private float moveInput;
    private bool facingRight = true;
    private bool canMove = true;
    private bool canJump = true;

    void Start()
    {
        echoPrefab.SetActive(false);
        rb = GetComponent<Rigidbody2D>();
        anim=GetComponent<Animator>();
    }

    void Update()
    {
        HandleCollision();
        HandleInput();
        HandleFlip();
        HandleAnimation();
    }

    void FixedUpdate()
    {
        // Apply movement using physics update loop
        HandleMovement();
    }

    void HandleInput()
    {
        // Get horizontal input:
        // -1 = left, 0 = none, 1 = right
        moveInput = Input.GetAxisRaw("Horizontal");

        // Jump only if jump button pressed AND player is grounded
        if (Input.GetButtonDown("Jump") && isGrounded && canJump)
        {
            // Set vertical velocity while keeping current horizontal velocity
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
            isGrounded = false;
        }
        
        if (Input.GetKeyDown(KeyCode.E) && isGrounded)
        {
            HandleAttack();
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Echo Spawned");
            SpawnEcho();
        }
    }

    void HandleMovement()
    {
        if(canMove)
        {
            // Apply horizontal movement while preserving vertical velocity
            rb.linearVelocity = new Vector2(
                moveInput * moveSpeed,
                rb.linearVelocity.y
            );
        }
    }

    void HandleFlip()
    {
        // If moving right but not facing right → flip
        if (moveInput > 0 && !facingRight)
            Flip();

        // If moving left but facing right → flip
        else if (moveInput < 0 && facingRight)
            Flip();
    }

    void Flip()
    {
        // Toggle facing direction
        facingRight = !facingRight;

        // Invert X scale to mirror sprite
        transform.localScale = new Vector3(
            -transform.localScale.x,
            transform.localScale.y,
            transform.localScale.z
        );
    }
    void HandleAnimation()
    {
        // Set "isRunning" parameter based on horizontal input
        anim.SetFloat("xvelocity", rb.linearVelocity.x);
        anim.SetBool("isGrounded", isGrounded);
    }

    void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckRadius, groundLayer);
    }
    
    private void HandleAttack()
    {
        anim.SetTrigger("attack");
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        HandleDamangeEnemy();

    }

    private void HandleDamangeEnemy()
    {
        // Detect enemies in range of attack
        hit_Enemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hit_Enemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(attackDamage);
                Debug.Log("Hit " + enemy.name);
                Debug.Log("Enemy Health: " + enemyScript.currentHealth);
            }
        }
    }
    public void EnableMovementandJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }

    private void DisableMovementandJumps()
    {
        EnableMovementandJump(false);
    }

    private void EnableMovementandJumps()
    {
        EnableMovementandJump(true);
    }

    private void SpawnEcho()
    {
        // Implement echo spawning logic here
        Debug.Log("Echo spawned!");
        echoPrefab.SetActive(true);
        Invoke("DisableEcho", echoDuration);
    }

    private void DisableEcho()
    {
        echoPrefab.SetActive(false);
    }

    private void OnDrawGizmos()
    {
        // Visualize ground check area in editor
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckRadius);
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}