using UnityEngine;

public class PlayerSoundController : MonoBehaviour
{
    private enum PlayerState
    {
        Idle=1,
        Crouching=2,
        Walking=3,
        Running=7,
    }

    private PlayerState _currentState;
    private PlayerMovementController _playerMovementController;
    private float _noiseMeter;
    void Start()
    {
        _playerMovementController = GetComponent<PlayerMovementController>();
    }
    void Update()
    {
        if (_playerMovementController.isRunning)
        {
            _currentState = PlayerState.Running;
        }
        else if (_playerMovementController.isCrouching)
        {
            _currentState = PlayerState.Crouching;
        }
        else if (_playerMovementController.isWalking)
        {
            _currentState = PlayerState.Walking;
        }
        else
        {
            _currentState=PlayerState.Idle;
        }
        _noiseMeter = (float)_currentState;
        //print(_noiseMeter);
    }

    public float GetSoundMultiplier()
    {
        return _noiseMeter;
    }
}
