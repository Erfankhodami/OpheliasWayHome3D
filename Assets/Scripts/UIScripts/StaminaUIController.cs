using System;
using UnityEngine;
using UnityEngine.UI;

public class StaminaUIController : MonoBehaviour
{
    private RunningController _runningController;
    private Slider _slider;
    private void Start()
    {
        _runningController = FindFirstObjectByType<RunningController>();
        _slider = GetComponentInChildren<Slider>();
    }

    private void Update()
    {
        _slider.value = _runningController.GetStamina();
    }
}
