using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class FlashlightController : ItemBehaviour
{
    private static bool _hasChargingMod = false;
    [SerializeField] private Light _light;
    [SerializeField] private float maxCharge = 100;
    private static bool _isActive = false;
    private static float _chargeAmount = 100;
    private bool _isCharging = false;
    private FlashlightUIController _flashlightUIController;
    private LayerMask _lightLayerMask;
    private FlashlightModInstaller _flashlightModInstaller;

    private void Start()
    {
        _flashlightModInstaller = FindFirstObjectByType<FlashlightModInstaller>();
        _lightLayerMask = LayerMask.GetMask("Light");
        _flashlightUIController = FindFirstObjectByType<FlashlightUIController>();
        _light = transform.GetChild(0).gameObject.GetComponent<Light>();
        if (_isActive)
        {
            TurnOn();
        }
        else
        {
            TurnOff();
        }

        _flashlightUIController.EnableFlashlightUI();
        StartCoroutine(ManageCharging());
        //hasChargingMod = true;
    }

    private void Update()
    {
        if (!_hasChargingMod)
        {
            return;
        }

        Collider[] hit = Physics.OverlapSphere(transform.position, 1, _lightLayerMask);
        if (hit.Length > 0)
        {
            _isCharging = true;
            return;
        }

        _isCharging = false;
    }

    public override void Interact()
    {
        if (!_isActive)
        {
            TurnOn();
        }
        else
        {
            TurnOff();
        }
    }

    public void InstallMod()
    {
        _hasChargingMod = true;
    }

    IEnumerator ManageCharging()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            if (!_isCharging)
            {
                if (_isActive)
                {
                    UpdateCharge(-2f);
                }
            }
            else
            {
                UpdateCharge(10f);
            }
        }
    }

    void UpdateCharge(float amount)
    {
        if (amount > 0)
        {
            if (_chargeAmount > maxCharge)
            {
                return;
            }

            if (!_hasChargingMod)
            {
                return;
            }
        }

        if (amount < 0)
        {
            if (_chargeAmount < 0)
            {
                return;
            }
        }

        _chargeAmount += amount;
        _flashlightUIController.UpdateFlashlightChargeSlider(
            MathUtilities.MapNumberToPercent(_chargeAmount, maxCharge));
        UpdateIntensity(_chargeAmount);
    }

    private void TurnOn()
    {
        _light.enabled = true;
        _isActive = true;
        _flashlightModInstaller.isFlashlightEnabled=true;
    }

    private void TurnOff()
    {
        _light.enabled = false;
        _isActive = false;
        _flashlightModInstaller.isFlashlightEnabled=false;
    }

    void UpdateIntensity(float intensity)
    {
        _light.intensity = intensity;
    }

    private void OnDestroy()
    {
        if (_flashlightUIController != null && _flashlightUIController.gameObject != null)
        {
            _flashlightUIController.DisableFlashlightUI();
        }
    }
}