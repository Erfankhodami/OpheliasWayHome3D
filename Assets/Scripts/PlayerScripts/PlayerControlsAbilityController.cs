using System;
using UnityEngine;

public class PlayerControlsAbilityController:MonoBehaviour
{
    private PlayerJumpController _playerPlayerJumpController;
    private PlayerMovementController _playerMovementController;
    private PlayerLookingController _playerPlayerLookingController;
    private PlayerCrouchingController _playerCrouchingController;

    private void Start()
    {
        _playerPlayerLookingController=GetComponent<PlayerLookingController>();
        _playerMovementController=GetComponent<PlayerMovementController>();
        _playerPlayerJumpController=GetComponent<PlayerJumpController>();
        _playerCrouchingController=GetComponent<PlayerCrouchingController>();
    }

    public void DisableControls()
    {
        _playerPlayerJumpController.DisableJumpAbility();
        _playerMovementController.DisableMovement();
        _playerPlayerLookingController.DisableLooking(); 
        _playerCrouchingController.DisableCrouching();
    }

    public void EnableControls()
    {
        _playerPlayerJumpController.EnableJumpAbility();
        _playerMovementController.EnableMovement();
        _playerPlayerLookingController.EnableLooking();
        _playerCrouchingController.EnableCrouching();
    }
}