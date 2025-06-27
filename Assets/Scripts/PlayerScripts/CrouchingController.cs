using UnityEngine;

public class CrouchingController : MonoBehaviour
{
    [SerializeField] private float crouchSize;
    [SerializeField] private float crouchSpeed = 5;
    private PlayerMovementController playerMovementController;
    private CapsuleCollider _playerCollider;
    private float normalSize;

    void Start()
    {
        playerMovementController = GetComponent<PlayerMovementController>();
        _playerCollider = GetComponent<CapsuleCollider>();
        normalSize = _playerCollider.height;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            _playerCollider.height = crouchSize;
            playerMovementController.moveSpeed = crouchSpeed;
            playerMovementController.isCrouching = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            _playerCollider.height = normalSize;
            playerMovementController.moveSpeed = playerMovementController.normalSpeed;
            playerMovementController.isCrouching = false;
        }
    }
}