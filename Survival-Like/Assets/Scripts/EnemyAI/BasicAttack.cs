using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicAttack : MonoBehaviour
{
    [Header("Ai values")]
    public int strength;
    public float attackRange;
    public float attackCooldown;
    public float cooldownTime;
    public GameObject raycastPoint;

    [Header("Player values")]
    public Health playerHP;
    public LayerMask playerLayer;

    private void Start()
    {
        //Reset Cooldown
        cooldownTime = 0f;
        playerHP = GameObject.Find("Player").GetComponent<Health>();
        
    }

    void FixedUpdate()
    {
        //Is not frame dependent
    }

    private void Update()
    {
        // Check for a player in front
        bool playerAhead = Physics.Raycast(
            raycastPoint.transform.position + Vector3.up * 0.5f,
            transform.forward,
            attackRange,
            playerLayer
        );
        //If you meet requirements to attack;
        if (playerAhead && cooldownTime <= Time.time)
        {
            Attack();
            //Reset Cooldown
            cooldownTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        playerHP.health -= strength;

        //Reset cooldown
        cooldownTime = 0f;
    }
}
