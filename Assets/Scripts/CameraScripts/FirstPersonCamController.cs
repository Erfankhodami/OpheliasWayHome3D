using System;
using Unity.Cinemachine;
using UnityEngine;

public class FirstPersonCamController : MonoBehaviour
{
    public Vector3 offset;
    private PlayerMovementController playerMovementController;
    void Start()
    {
        playerMovementController = FindFirstObjectByType<PlayerMovementController>();
        FindFirstObjectByType<PlayerLookingController>().firstPersonCamController=this;
    }
    private void LateUpdate()
    {
        transform.position=playerMovementController.transform.position+offset;
    }

    public CinemachineCamera GetAttachedCamera()
    {
        return GetComponent<CinemachineCamera>();
    }
}
