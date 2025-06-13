using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class RunningController : MonoBehaviour
{
    public float maxStamina = 5;
    private PlayerMovementController playerMovementController;
    private float stamina;
    private KeyCode runKey= KeyCode.LeftShift;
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
        playerMovementController.moveSpeed = playerMovementController.runningSpeed;
    }

    void StopRunning()
    {
        playerMovementController.moveSpeed = playerMovementController.normalSpeed;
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
        while (stamina<maxStamina)
        {
            if (Input.GetKey(runKey))
            {
                yield break;
            }
            stamina+=Time.deltaTime;
            yield return null;
        }
    }
}
