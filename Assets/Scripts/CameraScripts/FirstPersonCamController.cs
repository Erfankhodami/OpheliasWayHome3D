using System;
using UnityEngine;

public class FirstPersonCamController : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    private PlayerMovementController playerMovementController;
    void Start()
    {
        playerMovementController = FindFirstObjectByType<PlayerMovementController>();
        FindFirstObjectByType<LookingController>().firstPersonCamController=this;
    }


    private void LateUpdate()
    {
        transform.position=playerMovementController.transform.position+offset;
    }
}
