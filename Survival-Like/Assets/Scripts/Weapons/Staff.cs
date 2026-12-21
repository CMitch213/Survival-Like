using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Staff : MonoBehaviour
{
    [Header("Stats")]
    public float attackCooldown;
    public float cooldownTime;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    void Start()
    {
        cooldownTime = 0f;
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && cooldownTime <= Time.time)
        {
            Shoot();

            cooldownTime = Time.time + attackCooldown;
        }
    }

    void Shoot()
    {
        Instantiate(
            projectilePrefab,
            firePoint.position,
            firePoint.rotation
        );
    }
}
