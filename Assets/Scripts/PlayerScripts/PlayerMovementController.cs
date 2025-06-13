using System;
using System.Collections;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    [HideInInspector] public bool isWalking;
    public float normalSpeed = 10;
    public float runningSpeed = 20;
    public float moveSpeed;
    [SerializeField] private float drag = 5;
    [SerializeField] private float movementDeadzone = .8f;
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
        if (Mathf.Abs(v) > movementDeadzone)
        {
            movement += transform.forward*v;    
        }
        if (Mathf.Abs(h) > movementDeadzone)
        {
            movement += transform.right*h;    
        }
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
        playerRigidbody.linearVelocity *= drag / 10;
    }
}