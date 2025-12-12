using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public GameObject playerGameObject;
    public int currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    /**private void Update()
    {
        TakeDamage();
    }**/

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"Player took {amount} damage! HP: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player died!");
        Destroy(playerGameObject);
    }
}
