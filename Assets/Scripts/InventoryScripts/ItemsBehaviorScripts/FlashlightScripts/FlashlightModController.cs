using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public class FlashlightModController : ItemBehaviour
{
    private FlashlightModInstaller _flashlightModInstaller;
    private PlayerInventoryController _playerInventoryController;

    private void Start()
    {
        _flashlightModInstaller=FindFirstObjectByType<FlashlightModInstaller>();
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
    }

    public override void Interact()
    {
        bool result=_flashlightModInstaller.InstallMod();
        if (result)
        {
            print("Mod installed");
            _playerInventoryController.ConsumeItem(GetComponent<ItemHolder>().item);
        }
        else
        {
            print("find a flashlight first!");
        }
    }
}
