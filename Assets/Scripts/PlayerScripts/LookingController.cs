using System;
using UnityEngine;

public class LookingController : MonoBehaviour
{
    public FirstPersonCamController firstPersonCamController;
    [SerializeField] private float sensitivity;
    private PlayerMovementController _playerMovementController;
    private float _xRotation;
    private bool _lock;
    private void Start()
    {
        _playerMovementController=GetComponent<PlayerMovementController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (_lock)
        {
            return;
        }
        float inputX = Input.GetAxis("Mouse X")*Time.deltaTime*sensitivity;
        float inputY = Input.GetAxis("Mouse Y")*Time.deltaTime*sensitivity;
        
        _xRotation-= inputY;
        _xRotation = Mathf.Clamp(_xRotation, -75f, 75f);
        firstPersonCamController.transform.localRotation = Quaternion.Euler(_xRotation, _playerMovementController.transform.localEulerAngles.y, 0f);
        
        _playerMovementController.transform.Rotate(Vector3.up*inputX);
    }

    public void DisableLooking()
    {
        _lock=true;
    }

    public void EnableLooking()
    {
        _lock=false;
    }
}
