using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EnemyRanged2_5D : MonoBehaviour
{
    [Header("Attack Settings")]
    public float attackRange = 6f;
    public float attackCooldown = 1.5f;
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 10f;
    public float attackWindupTime = 0.4f;
    private bool canAttack = true;
    private bool isAttacking = false;

    [Header("Detection & Movement")]
    public Transform player;
    public float detectionRange = 10f;
    public float moveSpeed = 2f;

    [Header("Health")]
    public int maxHealth = 3;
    private int currentHealth;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;
        currentHealth = maxHealth;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
    }

    void FixedUpdate()
    {
        if (!player) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (!isAttacking && distance <= detectionRange && distance > attackRange)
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

        Vector3 newPosition = transform.position + direction * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPosition);

        FacePlayer();
    }

    void FacePlayer()
    {
        Vector3 lookPos = player.position - transform.position;
        lookPos.y = 0;
        if (lookPos.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(lookPos);
    }

    IEnumerator AttackRoutine()
    {
        canAttack = false;
        isAttacking = true;

        Debug.Log($"{gameObject.name} prepares to shoot...");

        yield return new WaitForSeconds(attackWindupTime);

        if (projectilePrefab && firePoint && player)
        {
            Vector3 dir = (player.position - firePoint.position).normalized;
            GameObject projectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(dir));

            Rigidbody prb = projectile.GetComponent<Rigidbody>();
            if (prb)
            {
                prb.linearVelocity = dir * projectileSpeed;
            }
        }

        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
        canAttack = true;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) Die();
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
