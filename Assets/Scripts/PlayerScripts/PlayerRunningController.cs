using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerRunningController : MonoBehaviour
{
    public float maxStamina = 5;
    [SerializeField] private float runningSpeed = 20;
    private PlayerMovementController _playerMovementController;
    private float _stamina;
    private readonly KeyCode _runKey = KeyCode.LeftShift;
    private Coroutine _fillStaminaRoutine;

    void Start()
    {
        _playerMovementController = GetComponent<PlayerMovementController>();
        _stamina = maxStamina;
    }

    void Update()
    {
        HandleRunning();
    }

    void HandleRunning()
    {
        if (Input.GetKeyDown(_runKey))
        {
            //run
            Run();
            StopFillingStamina();
        }

        if (Input.GetKey(_runKey))
        {
            if (_stamina <= 0)
            {
                StopRunning();
                return;
            }

            //drain stamina
            DrainStamina();
        }

        if (Input.GetKeyUp(_runKey))
        {
            //normal walk
            //start filling stamina
            StopRunning();
            StartFillingStamina();
        }
    }

    void Run()
    {
        if (_playerMovementController.isCrouching)
        {
            return;
        }
        _playerMovementController.moveSpeed = runningSpeed;
        _playerMovementController.isRunning = true;
    }

    void StopRunning()
    {
        if (_playerMovementController.isCrouching)
        {
            return;
        }
        _playerMovementController.moveSpeed = _playerMovementController.normalSpeed;
        _playerMovementController.isRunning = false;
    }

    void DrainStamina()
    {
        _stamina -= Time.deltaTime;
    }

    void StopFillingStamina()
    {
        if (_fillStaminaRoutine != null)
        {
            StopCoroutine(_fillStaminaRoutine);
            _fillStaminaRoutine = null;
        }
    }

    void StartFillingStamina()
    {
        if (_fillStaminaRoutine == null)
        {
            _fillStaminaRoutine = StartCoroutine(FillStamina());
        }
    }

    IEnumerator FillStamina()
    {
        while (_stamina < maxStamina)
        {
            if (Input.GetKey(_runKey))
            {
                yield break;
            }

            //filling speed is 1.5 times greater than draining it
            _stamina += Time.deltaTime*1.5f;
            yield return null;
        }
    }

    public float GetStamina()
    {
        return _stamina/maxStamina;
    }
    
}