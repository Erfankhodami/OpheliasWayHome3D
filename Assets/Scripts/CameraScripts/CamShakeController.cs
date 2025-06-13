using UnityEngine;

public class CamShakeController : MonoBehaviour
{
    [SerializeField] private float shakeFrequency;
    [SerializeField] private float shakeAmount;
    [SerializeField] private float movementDeadzone=.1f;
    private PlayerMovementController _playerMovementController;
    private Rigidbody _playerRigidbody;
    private FirstPersonCamController _firstPersonCamController;
    private float shakeTime;
    void Start()
    {
        _playerMovementController = FindFirstObjectByType<PlayerMovementController>();
        _firstPersonCamController = GetComponent<FirstPersonCamController>();
        _playerRigidbody=_playerMovementController.GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (_playerRigidbody.linearVelocity.magnitude > movementDeadzone)
        {
            if (_playerMovementController.isWalking)
            {
                shakeTime += Time.deltaTime * shakeFrequency;
                //_firstPersonCamController.offset.z = Mathf.PerlinNoise1D(shakeTime) * shakeAmount;
                float speedRelativeness = _playerMovementController.moveSpeed / _playerMovementController.normalSpeed;
                _firstPersonCamController.offset.y = Mathf.Sin(shakeTime) * shakeAmount * speedRelativeness*_playerRigidbody.linearVelocity.normalized.magnitude;
            }
        }
    }
}
