using System;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    public bool isWalking;
    public float normalSpeed = 10;
    public float runningSpeed = 20;
    public float moveSpeed;
    private Rigidbody playerRigidbody;

    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        moveSpeed = normalSpeed;
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 movement = Vector3.zero;
        movement += transform.forward * v;
        movement += transform.right * h;
        if (movement.magnitude > 0)
        {
            isWalking = true;
        }
        else
        {
            isWalking = false;
        }
        movement.Normalize();
        playerRigidbody.AddForce(movement * moveSpeed, ForceMode.Force);
    }
}