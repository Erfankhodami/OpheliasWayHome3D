using System;
using UnityEngine;

public class LookingController : MonoBehaviour
{
    public FirstPersonCamController firstPersonCamController;
    [SerializeField] private float Sensitivity;
    private PlayerMovementController playerMovementController;
    private float xRotation;
    private void Start()
    {
        playerMovementController=GetComponent<PlayerMovementController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        float inputX = Input.GetAxis("Mouse X")*Time.deltaTime*Sensitivity;
        float inputY = Input.GetAxis("Mouse Y")*Time.deltaTime*Sensitivity;
        
        xRotation-= inputY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        firstPersonCamController.transform.localRotation = Quaternion.Euler(xRotation, playerMovementController.transform.localEulerAngles.y, 0f);
        
        playerMovementController.transform.Rotate(Vector3.up*inputX);
    }
}
