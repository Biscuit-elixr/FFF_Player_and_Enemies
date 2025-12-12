using UnityEngine;

public class DebugHurtbox : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("HURTBOX HIT BY: " + other.name);
    }
}
public class PlayerHurtbox : MonoBehaviour
{
    [HideInInspector] public PlayerHealth playerHealth;

    private void Awake()
    {
        playerHealth = GetComponentInParent<PlayerHealth>();
    }
}