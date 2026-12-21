using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 10f;
    public float height = 1.5f;
    public float mouseSensitivity = 3f;
    public float smoothSpeed = 12f;

    private float yaw;
    private float pitch = 15f;

    private void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked;
        //Cursor.visible = false;

        yaw = transform.eulerAngles.y;
    }

    private void LateUpdate()
    {
        // Mouse input
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -20f, 60f);

        // Camera rotation
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        // Camera position
        Vector3 offset = rotation * new Vector3(0, 0, -distance);

        Vector3 desiredPosition =
            target.position + Vector3.up * height + offset;

        // Smooth follow
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * height);
    }
}
