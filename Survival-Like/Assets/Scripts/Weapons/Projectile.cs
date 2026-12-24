using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Stats")]
    public float speed;
    public float lifetime;
    public float hitRadius;
    public int strength;

    [Header("Knockback")]
    public float knockbackForce;
    public float upwardForce;

    [Header("LayerMasks")]
    public LayerMask enemyLayer;
    public LayerMask terrainLayer;

    [Header("Player")]
    public PlayerStats stats;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Move projectile forward
        transform.position += transform.forward * speed * Time.deltaTime;

        // Check for enemies near projectile
        Collider[] enemies = Physics.OverlapSphere(
            transform.position,
            hitRadius,
            enemyLayer
        );
        //Check for interactable terrain near projectile
        Collider[] boxes = Physics.OverlapSphere(
            transform.position,
            hitRadius,
            terrainLayer
        );

        // Damage every enemy nearby
        foreach (Collider enemyCollider in enemies)
        {
            EnemyHP enemy = enemyCollider.GetComponent<EnemyHP>();
            Rigidbody rb = enemyCollider.GetComponent<Rigidbody>();
            //Launch enemy a little
            if(rb != null)
            {
                Vector3 knockbackDirection =
                        (enemyCollider.transform.position - transform.position).normalized;

                Vector3 force =
                    knockbackDirection * knockbackForce +
                    Vector3.up * upwardForce;

                rb.AddForce(force, ForceMode.Impulse);
            }
            //If what you hit is an enemy
            if (enemy != null)
            {
                enemy.health -= (int)(strength * stats.strengthMult);
                Debug.Log("Projectile hit enemy");

                // Destroy projectile after hitting
                Destroy(gameObject);
                return;
            }
        }
        //Launch boxes
        foreach (Collider box in boxes)
        {
            Rigidbody rb = box.GetComponent<Rigidbody>();
            //Launch it a little
            if (rb != null)
            {
                Vector3 knockbackDirection =
                        (box.transform.position - transform.position).normalized;

                //Multiplied by 2 because you should be able to move terrain more than enemies.
                Vector3 force =
                    knockbackDirection * knockbackForce*2 +
                    Vector3.up * upwardForce*2;

                rb.AddForce(force, ForceMode.Impulse);
                // Destroy projectile after hitting
                Destroy(gameObject);
                return;
            }
        }
    }
    //Debug Tool
    /*
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position + transform.forward * hitRadius * 0.5f,
            hitRadius
        );
    }
    */
}
