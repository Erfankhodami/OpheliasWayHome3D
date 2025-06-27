using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class RunningController : MonoBehaviour
{
    public float maxStamina = 5;
    [SerializeField] private float runningSpeed = 20;
    private PlayerMovementController playerMovementController;
    private float stamina;
    private KeyCode runKey = KeyCode.LeftShift;
    private Coroutine fillStaminaRoutine;

    void Start()
    {
        playerMovementController = GetComponent<PlayerMovementController>();
        stamina = maxStamina;
    }

    void Update()
    {
        HandleRunning();
    }

    void HandleRunning()
    {
        if (Input.GetKeyDown(runKey))
        {
            //run
            Run();
            StopFillingStamina();
        }

        if (Input.GetKey(runKey))
        {
            if (stamina <= 0)
            {
                StopRunning();
                return;
            }

            //drain stamina
            DrainStamina();
        }

        if (Input.GetKeyUp(runKey))
        {
            //normal walk
            //start filling stamina
            StopRunning();
            StartFillingStamina();
        }
    }

    void Run()
    {
        if (playerMovementController.isCrouching)
        {
            return;
        }
        playerMovementController.moveSpeed = runningSpeed;
        playerMovementController.isRunning = true;
    }

    void StopRunning()
    {
        if (playerMovementController.isCrouching)
        {
            return;
        }
        playerMovementController.moveSpeed = playerMovementController.normalSpeed;
        playerMovementController.isRunning = false;
    }

    void DrainStamina()
    {
        stamina -= Time.deltaTime;
    }

    void StopFillingStamina()
    {
        if (fillStaminaRoutine != null)
        {
            StopCoroutine(fillStaminaRoutine);
            fillStaminaRoutine = null;
        }
    }

    void StartFillingStamina()
    {
        if (fillStaminaRoutine == null)
        {
            fillStaminaRoutine = StartCoroutine(FillStamina());
        }
    }

    IEnumerator FillStamina()
    {
        while (stamina < maxStamina)
        {
            if (Input.GetKey(runKey))
            {
                yield break;
            }

            //filling speed is 1.5 times greater than draining it
            stamina += Time.deltaTime*1.5f;
            yield return null;
        }
    }
}