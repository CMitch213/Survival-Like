using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class Movement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float rotationSpeed = 12f;

    [Header("Jumping")]
    public float jumpForce = 7f;
    public float groundCheckDistance = 0.15f;
    public LayerMask groundLayer;

    [Header("Crouching")]
    public bool isCrouched = false;
    public PhysicMaterial playerMat;
    public float friction = 0.6f;

    [Header("Sprint")]
    public float sprintDuration;
    public float stamina;
    public int speedMult;
    public int sprintSpeed;
    public bool isSprinting;
    public Slider sprintUI;

    [Header("Camera")]
    public Transform cameraTransform;

    [Header("Player")]
    public PlayerStats stats;
    public bool cursorLocked = false;

    private Rigidbody rb;

    private float horizontal;
    private float vertical;

    private bool jumpPressed;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        //Reset Friction Value
        friction = 0.6f;
        playerMat.dynamicFriction = friction;
        playerMat.staticFriction = friction;

        //Reset speed
        speedMult = 1;
        //Sprint UI set max
        sprintUI.maxValue = stamina;
    }

    private void Update()
    {
        // Read movement input
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        // Jump input
        if (Input.GetButtonDown("Jump") || Input.GetKeyDown(KeyCode.Space))
        {
            jumpPressed = true;
        }
        

        //Call here if checking for input in the method (learnt after so long ): )
        Crouch();
        Sprint();
        MouseLock();
    }

    private void FixedUpdate()
    {
        CheckGround();

        MovePlayer();
        RotatePlayer();
        Jump();
    }

    private void CheckGround()
    {
        isGrounded = Physics.Raycast(
            transform.position,
            Vector3.down,
            groundCheckDistance + 0.5f,
            groundLayer
        );
    }

    private void MovePlayer()
    {
        // Camera directions
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        // Calculate movement direction
        Vector3 moveDirection =
            forward * vertical +
            right * horizontal;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        // Preserve vertical velocity
        Vector3 velocity = rb.velocity;

        velocity.x = moveDirection.x * moveSpeed * speedMult * stats.speedMult;
        velocity.z = moveDirection.z * moveSpeed * speedMult * stats.speedMult;

        rb.velocity = velocity;
    }

    private void RotatePlayer()
    {
        Vector3 direction = new Vector3(
            horizontal,
            0,
            vertical
        );

        if (direction.magnitude > 0.1f)
        {
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            forward.y = 0;
            right.y = 0;

            Vector3 moveDirection =
                forward.normalized * vertical +
                right.normalized * horizontal;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            Quaternion newRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(newRotation);
        }
    }

    private void Jump()
    {
        if (jumpPressed && isGrounded)
        {
            Vector3 velocity = rb.velocity;

            velocity.y = jumpForce;

            rb.velocity = velocity;
        }

        jumpPressed = false;
    }

    void Crouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl) && !isCrouched)
        {
            //Start Crouch
            Vector3 scale = transform.localScale;
            scale.y /= 2f;
            transform.localScale = scale;
            isCrouched = true;
            //Slide Effect
            friction = 0.3f;
            playerMat.dynamicFriction = friction;
            playerMat.staticFriction = friction;
            
        }
        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            //End Crouch
            Vector3 scale = transform.localScale;
            scale.y *= 2f;
            transform.localScale = scale;
            isCrouched = false;
            //Cancel Slide Effect
            friction = 0.6f;
            playerMat.dynamicFriction = friction;
            playerMat.staticFriction = friction;
        }
    }

    void Sprint()
    {
        //Sprint Imput  Can not sprint if youre crouched
        if (Input.GetKey(KeyCode.LeftShift) && !isCrouched)
        {
            isSprinting = true;
        }
        //Cancel sprint if you start crouch
        else if (isCrouched)
        {
            isSprinting = false;
        }
        else
        {
            isSprinting = false;
        }

        //Sprint if you can sprint
        if (isSprinting && sprintDuration > 0f)
        {
            //Subtract from cooldown
            sprintDuration -= Time.deltaTime;

            //Affect speed
            speedMult = sprintSpeed;
        }
        //If you're not sprinting
        else
        {
            //Add to cooldown
            sprintDuration += Time.deltaTime;

            //Reset speed
            speedMult = 1;
        }

        //Set cap
        if(sprintDuration >= stamina)
        {
            sprintDuration = stamina;
        }
        //Update UI
        sprintUI.value = sprintDuration;
    }

    void MouseLock()
    {
        if (Input.GetKeyDown(KeyCode.C) && cursorLocked == false)
        {
            //Lock cursor
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            cursorLocked = true;
        }
        else if(Input.GetKeyDown(KeyCode.C) && cursorLocked == true)
        {
            //Unlock Cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            cursorLocked = false;
        }
    }
}
