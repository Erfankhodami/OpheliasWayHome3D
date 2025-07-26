using System;
using UnityEngine;
using UnityEngine.UI;

public class StaminaUIController : MonoBehaviour
{
    private PlayerRunningController _playerRunningController;
    private Slider _slider;
    private void Start()
    {
        _playerRunningController = FindFirstObjectByType<PlayerRunningController>();
        _slider = GetComponentInChildren<Slider>();
    }

    private void Update()
    {
        _slider.value = _playerRunningController.GetStamina();
    }
}
