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

    [Header("Player")]
    public PlayerStats stats;

    // Start is called before the first frame update
    void Start()
    {
        //Reset Cooldown
        cooldownTime = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        // Check if cooldown has finished
        if (cooldownTime <= Time.time)
        {
            // Detect all enemies within reach
            Collider[] enemies = Physics.OverlapSphere(
                transform.position + transform.forward * reach * 0.5f,
                reach,
                enemyLayer
            );

            // If enemies are detected
            if (enemies.Length > 0)
            {
                Attack(enemies);

                // Reset cooldown
                cooldownTime = Time.time + (attackCooldown / stats.attackSpeedDiv);
            }
        }
    }

    void Attack(Collider[] enemies)
    {
        foreach (Collider enemyCollider in enemies)
        {
            EnemyHP enemy = enemyCollider.GetComponent<EnemyHP>();

            // Check if enemy has EnemyHP component
            if (enemy != null)
            {
                enemy.health -= (int)(strength * stats.strengthMult);
                Debug.Log("Hit Enemy");
            }
        }
    }
    //Debug Tool
    /*
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position + transform.forward * reach * 0.5f,
            reach
        );
    }
    */
}
