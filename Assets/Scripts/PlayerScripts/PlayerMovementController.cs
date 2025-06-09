using System;
using UnityEngine;

public class PlayerMovementController : MonoBehaviour
{
    [SerializeField] private float normalSpeed;
    [SerializeField] private float crouchSpeed;
    private float moveSpeed;
    private Rigidbody playerRigidbody;
    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody>();
        moveSpeed=normalSpeed;
    }

    private void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 movement=Vector3.zero;
        movement += transform.forward * v;
        movement += transform.right * h;
        movement = Vector3.ClampMagnitude(movement, 1);
        playerRigidbody.AddForce(movement*moveSpeed,ForceMode.Force);
    }
}
