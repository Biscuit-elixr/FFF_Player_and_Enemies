using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI2_5D : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public float attackCooldown = 1f;
    public int attackDamage = 1;
    private bool canAttack = true;

    [Header("Detection & Movement")]
    public Transform player;
    public float detectionRange = 5f;
    public float moveSpeed = 3f;

    [Header("Health")]
    public int maxHealth = 3;
    public int currentHealth;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentHealth = maxHealth;
    }

    void FixedUpdate()
    {
        if (!player) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectionRange)
        {
            Vector3 direction = (player.position - transform.position);
            direction.y = 0;
            direction.Normalize();

            rb.MovePosition(transform.position + moveSpeed * Time.fixedDeltaTime * direction);
        }
        
        TryAttack();

    }
    private void TryAttack()
    {
        if (!canAttack) return;

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private System.Collections.IEnumerator AttackRoutine()
    {
        canAttack = false;

        Debug.Log($"{gameObject.name} attacks the player!");

        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= attackRange)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }
    public void TakeDamage(int damage)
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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}