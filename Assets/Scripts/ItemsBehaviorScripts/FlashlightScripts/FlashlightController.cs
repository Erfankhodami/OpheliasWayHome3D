using System;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class FlashlightController : ItemBehaviour
{
    [SerializeField] private Light _light;
    [SerializeField] private bool _isActive = false;
    private static bool _hasChargingMod = false;


    private void Start()
    {
        _light=transform.GetChild(0).gameObject.GetComponent<Light>();
        print(_light.name);
    }

    private void Update()
    {
        _light=transform.GetChild(0).gameObject.GetComponent<Light>();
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
        _light.intensity = 100;
        _isActive = true;
    }

    private void TurnOff()
    {
        _light.intensity = 0;
        _isActive = false;
    }
}