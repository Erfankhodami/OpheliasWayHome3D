using System;
using UnityEngine;

public class PlayerLookingController : MonoBehaviour
{
    public FirstPersonCamController firstPersonCamController;
    [SerializeField] private float sensitivity;
    [SerializeField] private float rayDistance;
    private PlayerMovementController _playerMovementController;
    private float _xRotation;
    private bool _lock;
    
    private void Start()
    {
        _playerMovementController=GetComponent<PlayerMovementController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (PlayerPrefs.HasKey("MouseSensitivity"))
        {
            sensitivity=PlayerPrefs.GetFloat("MouseSensitivity");    
        }
        else
        {
            sensitivity=100;
        }
        
        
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
    
    public GameObject GetInSightGameObject(LayerMask mask)
    {
        Ray ray = new Ray(transform.position, Camera.main!.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayDistance, mask))
        {
            return hit.transform.gameObject;
        }

        return null;
    }

    public GameObject GetInSightGameObject()
    {
        Ray ray = new Ray(transform.position, Camera.main!.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, rayDistance))
        {
            return hit.transform.gameObject;
        }

        return null;
    }

    

    public void DisableLooking()
    {
        _lock=true;
    }

    public void EnableLooking()
    {
        _lock=false;
    }

    public void ChangeSensitivity(float value)
    {
        sensitivity=value;
    }
}
