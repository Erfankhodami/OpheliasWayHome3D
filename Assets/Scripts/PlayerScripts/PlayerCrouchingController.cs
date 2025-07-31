using UnityEngine;

public class PlayerCrouchingController : MonoBehaviour
{
    [SerializeField] private float crouchSize;
    [SerializeField] private float crouchSpeed = 5;
    private PlayerMovementController _playerMovementController;
    private CapsuleCollider _playerCollider;
    private float _normalSize;
    private bool _canCrouch;
    void Start()
    {
        _playerMovementController = GetComponent<PlayerMovementController>();
        _playerCollider = GetComponent<CapsuleCollider>();
        _normalSize = _playerCollider.height;
        _canCrouch = true;
    }

    void Update()
    {
        if (!_canCrouch)
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.LeftControl))
        {
            _playerCollider.height = crouchSize;
            _playerMovementController.moveSpeed = crouchSpeed;
            _playerMovementController.isCrouching = true;
        }

        if (Input.GetKeyUp(KeyCode.LeftControl))
        {
            _playerCollider.height = _normalSize;
            _playerMovementController.moveSpeed = _playerMovementController.normalSpeed;
            _playerMovementController.isCrouching = false;
        }
    }

    public void DisableCrouching()
    {
        _canCrouch=false;
    }

    public void EnableCrouching()
    {
        _canCrouch=true;
    }
}