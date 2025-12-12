using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMelee2_5D : MonoBehaviour
{
    [Header("Detection & Movement")]
    public Transform player;
    public float detectionRange = 5f;
    public float moveSpeed = 3f;

    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public float attackWindupTime = 0.3f;
    public int damage = 1;
    public int attackDamage => damage;
    public GameObject attackHitbox;

    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth;

    private Rigidbody rb;
    private bool isAttacking = false;
    private bool canAttack = true;


   // [SerializeField] private SpriteRenderer spriteRenderer;
   // private float xPosLastFrame;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        currentHealth = maxHealth;

        if (attackHitbox) attackHitbox.SetActive(false);

        if (!player)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;

        /**if (transform.position.x > xPosLastFrame)
        {
            //Moving right
            spriteRenderer.flipX = true;
        }
        else if (transform.position.x < xPosLastFrame)
        {
            //Moving left
            spriteRenderer.flipX = false;
        }

        xPosLastFrame = transform.position.x;**/
    }

    void FixedUpdate()
    {
        if (!player) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (!isAttacking && distance < detectionRange && distance > attackRange)
        {
            MoveTowardPlayer();
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }

        if (!isAttacking && canAttack && distance <= attackRange)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    void MoveTowardPlayer()
    {
        Vector3 direction = (player.position - transform.position);
        direction.y = 0;
        direction.Normalize();

        rb.MovePosition(transform.position + direction * moveSpeed * Time.fixedDeltaTime);
        FacePlayer();
    }

    void FacePlayer()
    {
        Vector3 lookPos = player.position - transform.position;
        lookPos.y = 0;
        if (lookPos != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(lookPos);
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        canAttack = false;

        rb.linearVelocity = Vector3.zero;

        Debug.Log($"{gameObject.name} prepares to attack...");

        yield return new WaitForSeconds(attackWindupTime);

        Debug.Log($"{gameObject.name} attacks!");
        if (attackHitbox) attackHitbox.SetActive(true);

        yield return new WaitForSeconds(0.2f);
        if (attackHitbox) attackHitbox.SetActive(false);

        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
        canAttack = true;
    }

    public void TakeDamage(int attackDamage)
    {
        currentHealth -= attackDamage;
        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
