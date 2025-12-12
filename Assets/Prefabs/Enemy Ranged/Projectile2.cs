using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public int damage = 1;
    public float speed = 10f;
    public float lifeTime = 6f;
    public float knockbackForce = 0f;

    [Header("Behavior")]
    public bool destroyOnHit = true;
    public bool ignoreOwnerCollisions = true;

    Rigidbody rb;
    GameObject owner = null;
    Vector3 initialVelocity = Vector3.zero;
    bool hasInitializedVelocity = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        Destroy(gameObject, lifeTime);
    }

    void Start()
    {
        if (!hasInitializedVelocity)
        {
            if (rb != null)
                rb.linearVelocity = transform.forward * speed;
        }
        else
        {
            if (rb != null)
                rb.linearVelocity = initialVelocity;
        }
    }

    public void Initialize(Vector3 velocity, GameObject owner = null, int damageOverride = -1, float knockbackOverride = float.NaN)
    {
        initialVelocity = velocity;
        hasInitializedVelocity = true;
        this.owner = owner;

        if (damageOverride >= 0) damage = damageOverride;
        if (!float.IsNaN(knockbackOverride)) knockbackForce = knockbackOverride;
    }

    void OnTriggerEnter(Collider other) => HandleHit(other.gameObject);
    void OnCollisionEnter(Collision collision) => HandleHit(collision.gameObject);

    void HandleHit(GameObject other)
    {
        if (other == null) return;

        if (ignoreOwnerCollisions && owner != null && other == owner)
            return;

        var hurtbox = other.GetComponent<PlayerHurtbox>();
        if (hurtbox != null)
        {
            PlayerHealth ph = hurtbox.GetComponentInParent<PlayerHealth>();

            if (ph != null)
            {
                ph.TakeDamage(damage);
                Debug.Log($"{name} hit player for {damage} damage.");
            }

            if (knockbackForce != 0f)
            {
                Rigidbody prb = ph != null ? ph.GetComponent<Rigidbody>() : null;

                if (prb != null)
                {
                    Vector3 kbDir = (prb.transform.position - transform.position).normalized;
                    kbDir.y = 0.25f;
                    prb.AddForce(kbDir * knockbackForce, ForceMode.Impulse);
                }
            }
        }

        if (destroyOnHit)
            Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 0.5f);
        Gizmos.DrawWireSphere(transform.position, 0.1f);
    }
}