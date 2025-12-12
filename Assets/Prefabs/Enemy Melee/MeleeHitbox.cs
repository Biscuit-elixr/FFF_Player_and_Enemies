using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class EnemyHitbox : MonoBehaviour
{
    [Header("Fallback Damage (will be overridden by parent if present)")]
    public int damage = 1;

    private HashSet<GameObject> hitThisWindow = new HashSet<GameObject>();

    private BoxCollider box;
    private void Awake()
    {
        box = GetComponent<BoxCollider>();
        box.isTrigger = true;
       
    }

    private void OnEnable()
    {
        hitThisWindow.Clear();

        var parentMelee = GetComponentInParent<EnemyMelee2_5D>();

        if (parentMelee != null)
            damage = parentMelee.attackDamage;
        else
        {
            //var parentLegacy = GetComponentInParent<EnemyAI2_5D>();
            var parentLegacy = GetComponentInParent<EnemyMelee2_5D>();

            if (parentLegacy != null)
            {
                var field = parentLegacy.GetType().GetField("attackDamage");
                if (field != null)
                {
                    object val = field.GetValue(parentLegacy);
                    if (val is int i) damage = i;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hitThisWindow.Contains(other.gameObject)) return;

        if (other.CompareTag("Player"))
        {
            var ph = other.GetComponent<PlayerHealth>();
            if (ph != null)
            {
                ph.TakeDamage(damage);
                Debug.Log($"{name} hit player for {damage} damage.");
            }
            else
            {
                Debug.LogWarning($"{name} hit Player but no PlayerHealth found on {other.name}.");
            }

            hitThisWindow.Add(other.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        BoxCollider boxRef = box ? box : GetComponent<BoxCollider>();
        if (boxRef == null) return;

        Gizmos.color = (boxRef.enabled && gameObject.activeInHierarchy) ? Color.green : Color.red;

        Matrix4x4 cubeTransform = Matrix4x4.TRS(
            boxRef.transform.position + boxRef.center,
            boxRef.transform.rotation,
            boxRef.transform.lossyScale
        );

        Gizmos.matrix = cubeTransform;
        Gizmos.DrawWireCube(Vector3.zero, boxRef.size);
    }
}
