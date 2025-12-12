using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PlayerAttackHitbox : MonoBehaviour
{
    [Header("Attack Settings")]
    public int attackDamage = 1;
    public float attackCooldown = 0.5f;
    public float activeTime = 0.1f;

    private bool canAttack = true;
    private BoxCollider hitboxCollider;

    void Start()
    {
        hitboxCollider = GetComponent<BoxCollider>();
        hitboxCollider.isTrigger = true;
        hitboxCollider.enabled = false;
    }


    //Input.GetButtonDown("Fire1")
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && canAttack)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private System.Collections.IEnumerator AttackRoutine()
    {
        canAttack = false;

        hitboxCollider.enabled = true;
        yield return new WaitForSeconds(activeTime);
        hitboxCollider.enabled = false;

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            //EnemyAI2_5D enemy = other.GetComponent<EnemyAI2_5D>();
            EnemyMelee2_5D enemy = other.GetComponent<EnemyMelee2_5D>();
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
                Debug.Log($"Hit enemy: {other.name}");
            }
        }
    }

    //Gizmo
    private void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.color = (box.enabled) ? Color.green : Color.red;

        Matrix4x4 cubeTransform = Matrix4x4.TRS(
            box.transform.position + box.center,
            box.transform.rotation,
            box.transform.lossyScale
        );

        Gizmos.matrix = cubeTransform;
        Gizmos.DrawWireCube(Vector3.zero, box.size);
    }
}
