using System;
using UnityEngine;

public class PlayerControlsAbilityController:MonoBehaviour
{
    private PlayerJumpController _playerPlayerJumpController;
    private PlayerMovementController _playerMovementController;
    private PlayerLookingController _playerPlayerLookingController;

    private void Start()
    {
        _playerPlayerLookingController=GetComponent<PlayerLookingController>();
        _playerMovementController=GetComponent<PlayerMovementController>();
        _playerPlayerJumpController=GetComponent<PlayerJumpController>();
    }

    public void DisableControls()
    {
        _playerPlayerJumpController.DisableJumpAbility();
        _playerMovementController.DisableMovement();
        _playerPlayerLookingController.DisableLooking(); 
    }

    public void EnableControls()
    {
        _playerPlayerJumpController.EnableJumpAbility();
        _playerMovementController.EnableMovement();
        _playerPlayerLookingController.EnableLooking();
    }
}