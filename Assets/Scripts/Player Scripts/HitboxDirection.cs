using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitboxDirection : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public float distanceFromPlayer = 1f;

    private Vector2 lastInput = Vector2.zero;

    void Update()
    {

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector2 input = new Vector2(h, v);

        if (input != Vector2.zero)
        {
            lastInput = input.normalized;

            float angle = Mathf.Atan2(lastInput.x, lastInput.y) * Mathf.Rad2Deg;

            Vector3 offset = new Vector3(lastInput.x, 0f, lastInput.y) * distanceFromPlayer;
            transform.position = player.position + offset;

            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }
    }
}