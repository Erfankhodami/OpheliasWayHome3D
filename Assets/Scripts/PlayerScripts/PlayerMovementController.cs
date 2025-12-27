using System;
using System.Collections;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    public float normalSpeed = 10;
    public float moveSpeed;
    [SerializeField] private float drag = 5;
    [SerializeField] private float movementDeadzone = .8f;
    private Rigidbody _playerRigidbody;
    [HideInInspector] public bool isCrouching = false;
    [HideInInspector] public bool isWalking;
    [HideInInspector] public bool isRunning = false;
    [SerializeField] private bool _canMove = true;
    void Start()
    {
        _playerRigidbody = GetComponent<Rigidbody>();
        moveSpeed = normalSpeed;
    }

    private void FixedUpdate()
    {
        if (!_canMove)
        {
            return;
        }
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
        //using 50 as multiplier
        _playerRigidbody.AddForce(movement * moveSpeed*50, ForceMode.Force);
        _playerRigidbody.linearVelocity *= drag / 10;
    }
    public GameObject CheckOverlapSphere(float radius,LayerMask mask)
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, radius, mask);
        if (hits.Length > 0)
        {
            return hits[0].gameObject;
        }

        return null;
    }
    public void DisableMovement()
    {
        _canMove=false;
    }
    
    public void EnableMovement()
    {
        _canMove=true;
    }
}