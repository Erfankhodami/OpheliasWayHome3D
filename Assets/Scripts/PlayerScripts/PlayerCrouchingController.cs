using UnityEngine;

public class PlayerCrouchingController : MonoBehaviour
{
    [SerializeField] private float crouchSize;
    [SerializeField] private float crouchSpeed = 5;
    [SerializeField] private bool _canCrouch;
    public KeyCode crouchKey = KeyCode.LeftControl;
    private PlayerMovementController _playerMovementController;
    private CapsuleCollider _playerCollider;
    private float _normalSize;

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
        if (Input.GetKeyDown(crouchKey))
        {
            _playerCollider.height = crouchSize;
            _playerMovementController.moveSpeed = crouchSpeed;
            _playerMovementController.isCrouching = true;
        }

        if (Input.GetKeyUp(crouchKey))
        {
            _playerCollider.height = _normalSize;
            _playerMovementController.moveSpeed = _playerMovementController.normalSpeed;
            _playerMovementController.isCrouching = false;
        }
    }

    public void DisableCrouching()
    {
        _canCrouch = false;
    }

    public void EnableCrouching()
    {
        _canCrouch = true;
    }
}