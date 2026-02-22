using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float detectionRange = 6f;
    public float attackRange = 1.2f;

    [Header("Combat")]
    public int maxHealth = 3;
    public float attackCooldown = 1.5f;

    public float currentHealth;
    private Transform target;
    private Rigidbody2D rb;
    private Animator animator;

    private float lastAttackTime;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            target = playerObj.transform;
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector2.Distance(transform.position, target.position);

        if (distance <= detectionRange)
        {
            if (distance > attackRange)
            {
                Chase();
            }
            else
            {
                Attack();
            }
        }
        else
        {
            StopMoving();
        }
    }

    void Chase()
    {
        animator.SetBool("walk", true);

        Vector2 direction = (target.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        // Flip sprite
        if (direction.x > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (direction.x < 0)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    void StopMoving()
    {
        animator.SetBool("walk", false);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void Attack()
    {
        StopMoving();

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            float randomAttack = Random.Range(1, 4); // 1,2,3
            Debug.Log("Enemy attacks with attack index: " + randomAttack);

            animator.SetFloat("AttackIndex", randomAttack);
            animator.SetTrigger("Attack");

            lastAttackTime = Time.time;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }
}
