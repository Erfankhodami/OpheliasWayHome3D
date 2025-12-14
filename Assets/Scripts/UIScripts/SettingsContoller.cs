using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsContoller : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider mouseSensitivitySlider;

    PlayerLookingController _playerLookingController;
    private void Start()
    {
        _playerLookingController = FindFirstObjectByType<PlayerLookingController>();
    }

    private void Update()
    {
        mouseSensitivitySlider.onValueChanged.AddListener(ChangeMouseSensitivity);
        volumeSlider.onValueChanged.AddListener(ChangeVolume);
    }

    private void ChangeMouseSensitivity(float value)
    {
        _playerLookingController.ChangeSensitivity(value);
        PlayerPrefs.SetFloat("MouseSensitivity",value);
    }

    private void ChangeVolume(float value)
    {
        //needs implementaion
    }
}
