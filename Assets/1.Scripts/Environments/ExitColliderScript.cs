using UnityEngine;

public class ExitColliderScript : MonoBehaviour
{
    [Header("Exit Collider")]
    public Transform ExitCollider;
    public float doorRange = 0.5f;
    public LayerMask playerLayer;  


    public Collider2D[] playerCollider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        HandleCollision();
    }
    
    private void HandleCollision()
    {
        playerCollider = Physics2D.OverlapCircleAll(ExitCollider.position, doorRange, playerLayer);
        if (playerCollider.Length > 0)
        {
            Debug.Log("Player has reached the exit!");
            Enemy playerScript = playerCollider[0].GetComponent<Enemy>();
            Destroy(playerCollider[0].gameObject);
            // You can add code here to trigger level completion, load next level, etc.
        }
    }
    private void OnDrawGizmos()
    {
        // Visualize ground check area in editor
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(ExitCollider.position, doorRange);
    }

}
