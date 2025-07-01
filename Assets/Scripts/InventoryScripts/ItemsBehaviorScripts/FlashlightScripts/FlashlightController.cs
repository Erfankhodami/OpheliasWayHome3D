using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class FlashlightController : ItemBehaviour
{
    [SerializeField] private Light _light;
    private static bool _isActive = false;
    private static bool _hasChargingMod = false;
    private static float _chargePercentage=100;
    private bool _isCharging = false;
    private FlashlightUIController _flashlightUIController;
    private LayerMask _lightLayerMask;


    private void Start()
    {
        _lightLayerMask=LayerMask.GetMask("Light");
        _flashlightUIController = FindFirstObjectByType<FlashlightUIController>();
        _light=transform.GetChild(0).gameObject.GetComponent<Light>();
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
        _hasChargingMod=true;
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

    IEnumerator ManageCharging()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            if (!_isCharging)
            {
                if (_isActive)
                {
                    Decharge(5f);
                }
            }
            else
            {
                Charge(10f);
            }
        }
    }

    void Charge(float amount)
    {
        _chargePercentage += amount;
        _flashlightUIController.UpdateFlashlightChargeSlider(_chargePercentage);
        UpdateIntensity(_chargePercentage);

    }

    void Decharge(float amount)
    {
        _chargePercentage -= amount;
        _flashlightUIController.UpdateFlashlightChargeSlider(_chargePercentage);
        UpdateIntensity(_chargePercentage);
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
    private void TurnOn()
    {
        _light.enabled = true;
        _isActive = true;
    }

    private void TurnOff()
    {
        _light.enabled=false;
        _isActive = false;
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