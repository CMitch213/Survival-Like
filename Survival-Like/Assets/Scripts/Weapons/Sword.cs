using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : MonoBehaviour
{
    [Header("Stats")]
    public float reach;
    public int strength;
    public float attackCooldown;
    public float cooldownTime;
    public LayerMask enemyLayer;

    [Header("Enemy")]
    public EnemyHP enemy;

    // Start is called before the first frame update
    void Start()
    {
        //Reset Cooldown
        cooldownTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;

        // Check for a enemy in front
        bool enemyAhead = Physics.Raycast(
            transform.position + Vector3.up * 0.5f,
            transform.forward,
            out hit,
            reach,
            enemyLayer
        );
        //If you meet requirements to attack;
        if (enemyAhead && cooldownTime <= Time.time)
        {
            enemy = hit.collider.GetComponent<EnemyHP>();
            //If you actually hit an enemy
            if(enemy != null)
            {
                Attack();
                //Reset Cooldown
                cooldownTime = Time.time + attackCooldown;
            }
        }
    }

    void Attack()
    {
        enemy.health -= strength;
        Debug.Log("Hit Enemy");
    }
}
