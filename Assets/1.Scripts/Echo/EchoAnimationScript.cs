using UnityEngine;

public class EchoAnimationScript : MonoBehaviour
{
    public float groundCheckRadius = 0.2f;

    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Animator anim;
    public bool isGrounded;
    public LayerMask groundLayer;
    void Start()
    {
        rb = GetComponentInParent<Rigidbody2D>();
        anim = GetComponentInParent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        handleGroundCheck();
        HandleAnimation();
    }

    private void HandleAnimation()
    {
        anim.SetFloat("xvelocity", rb.linearVelocity.x);
        anim.SetBool("isGrounded", isGrounded);
    }

    private void handleGroundCheck()
    {
        // Check if player is grounded by checking for overlap with ground layer
       isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckRadius, groundLayer);
    }

    private void OnDrawGizmos()
    {
        // Visualize ground check area in editor
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckRadius);
    }
}
