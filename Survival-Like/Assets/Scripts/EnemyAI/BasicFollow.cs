using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BasicFollow : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    //Can set to value if ranged enemy
    public float stopDist;

    [Header("Vertical Movement")]
    public bool canClimb;
    public float climbForce = 15f;
    public float wallCheckDistance = 1f;
    public LayerMask wallLayer;

    [Header("Player")]
    public Transform player;

    //This unit's rb
    private Rigidbody rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player").transform;
    }

    void FixedUpdate()
    {

        //Call Basic Movement Functions
        Move();
        if (canClimb)
        {
            Climb();
        }
    }

    void Move()
    {
        //Move x and z
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;

        float dist = dir.magnitude;

        //If youre close enough
        if (dist <= stopDist)
        {
            Vector3 velo = rb.velocity;
            velo.x = 0f;
            velo.z = 0f;
            rb.velocity = velo;
            
        }
        else
        {
            //Move Towards Player
            dir.Normalize();
            Vector3 velo = rb.velocity;

            velo.x = dir.x * moveSpeed;
            velo.z = dir.z * moveSpeed;

            rb.velocity = velo;

            // Rotate toward player
            Quaternion targetRotation =
                Quaternion.LookRotation(dir);

            //Change number later
            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    8 * Time.fixedDeltaTime
                )
            );
        }
    }

    void Climb()
    {
        // Check for a wall in front
        bool wallAhead = Physics.Raycast(
            transform.position + Vector3.up * 0.5f,
            transform.forward,
            wallCheckDistance,
            wallLayer
        );

        if (wallAhead)
        {
            // Push enemy upwards
            rb.AddForce(Vector3.up * climbForce, ForceMode.Acceleration);
        }
    }
}
