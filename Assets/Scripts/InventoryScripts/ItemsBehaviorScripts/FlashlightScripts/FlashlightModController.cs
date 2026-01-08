using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public class FlashlightModController : ItemBehaviour
{
    private FlashlightManager _flashlightManager;
    private PlayerInventoryController _playerInventoryController;

    private void Start()
    {
        _flashlightManager=FindFirstObjectByType<FlashlightManager>();
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
        
    }

    public override void Interact()
    {
        bool result=_flashlightManager.InstallMod();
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
