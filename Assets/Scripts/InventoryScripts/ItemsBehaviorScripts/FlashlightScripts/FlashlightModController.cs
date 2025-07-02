using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
public class FlashlightModController : ItemBehaviour
{
    private FlashlightController flashlightController;
    private PlayerInventoryController _playerInventoryController;

    private void Start()
    {
        _playerInventoryController = FindFirstObjectByType<PlayerInventoryController>();
    }

    public override void Interact()
    {
        bool hasFlashlight = false;
        List<InventoryItem> inventoryItems = _playerInventoryController.GetInventoryItems();
        foreach (InventoryItem item in inventoryItems)
        {
            if (item.name == "Flashlight")
            {
                //flashlightController._hasChargingMod = true;
                hasFlashlight = true;
                print("installed mod");
            }
        }
        if (!hasFlashlight)
        {
            print("find flashlight first!");   
        }
    }
}
